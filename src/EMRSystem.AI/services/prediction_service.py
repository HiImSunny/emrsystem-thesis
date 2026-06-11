from __future__ import annotations

import json
from pathlib import Path
from typing import Any

import joblib
import numpy as np

from services.data_assets import (
    UNKNOWN_ICD10,
    build_enhanced_feature_matrix,
    build_simple_feature_matrix,
    filter_supported_symptom_ids,
    get_feature_symptom_ids,
    load_supported_disease_map,
    KAGGLE_DISEASE_ICD10,
)


# Reverse mapping: Kaggle disease name -> ICD-10 code
_KAGGLE_NAME_TO_CODE: dict[str, str] = {}
for _name, (_code, _) in KAGGLE_DISEASE_ICD10.items():
    _normalized = _name.strip()
    _KAGGLE_NAME_TO_CODE[_normalized] = _code



MODEL_FILES = {
    "xgboost": "xgb_model.pkl",
    "lightgbm": "lgb_model.pkl",
}

OPTIONAL_MODEL_FILES = {
    "random_forest": "rf_model.pkl",
    "mlp": "mlp_model.pkl",
    "stacking": "stacking_model.pkl",
}

PREPROCESSING_FILES = {
    "label_encoder": "label_encoder.pkl",
}

CONFIDENCE_THRESHOLD = 60.0
CONFIDENCE_LOW_THRESHOLD = 40.0
DEFAULT_ENSEMBLE_MAJORITY_THRESHOLD = 2


class PredictionUnavailableError(RuntimeError):
    pass


class PredictionService:
    def __init__(self, model_path: str | Path):
        self.model_path = Path(model_path)
        self.models: dict[str, Any] = {}
        self.metadata: dict[str, Any] | None = None
        self.supported_diseases = load_supported_disease_map()
        self.feature_symptom_ids: list[int] = []
        self.label_encoder: Any | None = None
        self.readiness = self._build_default_readiness()
        self._load_models()

    @property
    def model_version(self) -> str:
        if self.metadata:
            return str(self.metadata.get("model_version", "unavailable"))
        return "unavailable"

    def get_models_info(self) -> dict[str, Any]:
        return {
            "ready": self.readiness["ready"],
            "message": self.readiness["message"],
            "version": self.model_version,
            "catalog_version": self.readiness["catalog_version"],
            "ai_supported_count": len(self.supported_diseases),
            "artifacts": self.readiness["artifacts"],
            "feature_count": self.readiness["feature_count"],
            "supported_icd10_codes": sorted(self.supported_diseases.keys()),
        }

    def predict(
        self,
        symptom_ids: list[int],
        age: int,
        gender: str,
        temperature: float | None = None,
        blood_pressure: str | None = None,
        heart_rate: int | None = None,
        respiratory_rate: int | None = None,
        weight: float | None = None,
        height: float | None = None,
        clinical_notes: str | None = None,
    ) -> dict[str, Any]:
        if not self.readiness["ready"]:
            raise PredictionUnavailableError(self.readiness["message"])

        filtered_symptom_ids = filter_supported_symptom_ids(symptom_ids, self.feature_symptom_ids)
        if not filtered_symptom_ids:
            raise ValueError("No supported symptoms in request.")

        features = self._build_runtime_features(
            filtered_symptom_ids,
            age,
            gender,
            temperature=temperature,
            blood_pressure=blood_pressure,
            heart_rate=heart_rate,
            respiratory_rate=respiratory_rate,
            weight=weight,
            height=height,
            clinical_notes=clinical_notes,
        )

        predictions: dict[str, dict[str, Any]] = {}
        probability_map: dict[str, list[float]] = {}

        for model_name, model in self.models.items():
            probabilities = model.predict_proba(features)[0]
            if self.label_encoder is None:
                raise PredictionUnavailableError('Label encoder not loaded')
            encoded_classes = np.array(model.classes_, dtype=int)
            decoded_classes = self.label_encoder.inverse_transform(encoded_classes)
            ranked = sorted(
                zip(decoded_classes, probabilities),
                key=lambda item: float(item[1]),
                reverse=True,
            )
            predicted_code, predicted_probability = ranked[0]
            # Map Kaggle disease name to ICD-10 code if applicable
            mapped_code = _KAGGLE_NAME_TO_CODE.get(predicted_code, predicted_code)
            disease = self.supported_diseases.get(mapped_code)

            predictions[model_name] = {
                "disease_id": disease.get("disease_id") if disease else None,
                "disease_name": disease["disease_name"] if disease else predicted_code,
                "icd10_code": mapped_code,
                "confidence": round(float(predicted_probability) * 100, 2),
                "model": self._display_name(model_name),
                "top_codes": [
                    {
                        "icd10_code": _KAGGLE_NAME_TO_CODE.get(code, code),
                        "confidence": round(float(probability) * 100, 2),
                    }
                    for code, probability in ranked[:3]
                ],
            }

            for code, probability in ranked:
                mapped = _KAGGLE_NAME_TO_CODE.get(code, code)
                probability_map.setdefault(mapped, []).append(float(probability))

        ensemble = self._ensemble_vote(predictions, probability_map)

        is_low_confidence = (
            ensemble["confidence"] < CONFIDENCE_THRESHOLD
            or ensemble["votes"] < self._required_majority_votes()
        )

        status_message = None
        if is_low_confidence:
            if ensemble["confidence"] < CONFIDENCE_LOW_THRESHOLD:
                status_message = (
                    "TriÃ¡Â»â€¡u chÃ¡Â»Â©ng khÃƒÂ´ng Ã„â€˜Ã¡Â»Â§ Ã„â€˜Ã¡ÂºÂ·c trÃ†Â°ng Ã„â€˜Ã¡Â»Æ’ chÃ¡ÂºÂ©n Ã„â€˜oÃƒÂ¡n. "
                    "AI khÃƒÂ´ng tÃ¡Â»Â± tin vÃ¡Â»Â kÃ¡ÂºÂ¿t quÃ¡ÂºÂ£ nÃƒÂ y. "
                    "Vui lÃƒÂ²ng tham khÃ¡ÂºÂ£o ÃƒÂ½ kiÃ¡ÂºÂ¿n bÃƒÂ¡c sÃ„Â© chuyÃƒÂªn khoa."
                )
            else:
                status_message = (
                    "KÃ¡ÂºÂ¿t quÃ¡ÂºÂ£ AI cÃƒÂ³ Ã„â€˜Ã¡Â»â„¢ tin cÃ¡ÂºÂ­y thÃ¡ÂºÂ¥p. "
                    "Ã„ÂÃƒÂ¢y chÃ¡Â»â€° lÃƒÂ  gÃ¡Â»Â£i ÃƒÂ½ tham khÃ¡ÂºÂ£o, cÃ¡ÂºÂ§n Ã„â€˜Ã†Â°Ã¡Â»Â£c bÃƒÂ¡c sÃ„Â© Ã„â€˜ÃƒÂ¡nh giÃƒÂ¡ thÃƒÂªm."
                )

        result = {
            "predictions": predictions,
            "ensemble": ensemble,
            "confidence": ensemble["confidence"],
            "is_available": True,
            "status_message": status_message,
            "model_version": self.model_version,
            "low_confidence_warning": is_low_confidence,
        }

        return result

    def _build_runtime_features(
        self,
        symptom_ids: list[int],
        age: int,
        gender: str,
        temperature: float | None = None,
        blood_pressure: str | None = None,
        heart_rate: int | None = None,
        respiratory_rate: int | None = None,
        weight: float | None = None,
        height: float | None = None,
        clinical_notes: str | None = None,
    ) -> np.ndarray:
        feature_count = self.metadata.get("feature_count", 0) if self.metadata else 0

        # Kaggle model: simple 132-dim one-hot symptom vector
        if feature_count == 132:
            return build_simple_feature_matrix(symptom_ids, self.feature_symptom_ids)

        # Original enhanced model
        dummy_row = {
            "symptom_ids": symptom_ids,
            "age": age,
            "gender": gender,
            "temperature": temperature,
            "blood_pressure": blood_pressure,
            "heart_rate": heart_rate,
            "respiratory_rate": respiratory_rate,
            "weight": weight,
            "height": height,
            "clinical_notes": clinical_notes,
        }
        return build_enhanced_feature_matrix(
            rows=[dummy_row],
            feature_symptom_ids=self.feature_symptom_ids,
            include_triple_interactions=True,
        )

    def _load_models(self):
        self.models = {}
        self.metadata = None
        self.label_encoder = None

        metadata_path = self.model_path / "model_metadata.json"
        if not metadata_path.exists():
            self.readiness = self._build_unavailable_readiness(
                "ThiÃ¡ÂºÂ¿u model_metadata.json. HÃƒÂ£y chÃ¡ÂºÂ¡y train_models.py trÃ†Â°Ã¡Â»â€ºc khi dÃƒÂ¹ng AI.",
                metadata_found=False,
            )
            return

        self.metadata = json.loads(metadata_path.read_text(encoding="utf-8"))
        self.feature_symptom_ids = get_feature_symptom_ids()
        declared_models = set((self.metadata.get("models") or {}).keys())

        if not self.feature_symptom_ids:
            self.readiness = self._build_unavailable_readiness(
                "Metadata model khÃƒÂ´ng chÃ¡Â»Â©a feature_symptom_ids hÃ¡Â»Â£p lÃ¡Â»â€¡.",
                metadata_found=True,
            )
            return

        artifact_status: dict[str, str] = {}
        missing_artifacts: list[str] = []

        for artifact_name, filename in PREPROCESSING_FILES.items():
            artifact_file = self.model_path / filename
            if not artifact_file.exists():
                artifact_status[artifact_name] = "missing"
                missing_artifacts.append(filename)
                continue

            if artifact_name == "label_encoder":
                self.label_encoder = joblib.load(artifact_file)
            artifact_status[artifact_name] = "ready"

        for model_name, filename in MODEL_FILES.items():
            model_file = self.model_path / filename
            if not model_file.exists():
                artifact_status[model_name] = "missing"
                missing_artifacts.append(filename)
                continue

            self.models[model_name] = joblib.load(model_file)
            artifact_status[model_name] = "ready"

        missing_optional = []
        for model_name, filename in OPTIONAL_MODEL_FILES.items():
            if declared_models and model_name not in declared_models:
                artifact_status[model_name] = "ignored"
                continue

            model_file = self.model_path / filename
            if not model_file.exists():
                artifact_status[model_name] = "missing"
                missing_optional.append(filename)
                continue

            self.models[model_name] = joblib.load(model_file)
            artifact_status[model_name] = "ready"

        if missing_artifacts:
            self.readiness = self._build_unavailable_readiness(
                "ThiÃ¡ÂºÂ¿u model artifact: " + ", ".join(missing_artifacts),
                metadata_found=True,
                artifact_status=artifact_status,
            )
            return

        if missing_optional:
            print(f"Optional models missing: {chr(44).join(missing_optional)}")

        missing_supported_codes = [
            code
            for code in self.metadata.get("supported_icd10_codes", [])
            if code not in self.supported_diseases and code != UNKNOWN_ICD10
        ]
        if missing_supported_codes:
            self.readiness = self._build_unavailable_readiness(
                "Danh mÃ¡Â»Â¥c AI-supported khÃƒÂ´ng khÃ¡Â»â€ºp metadata model.",
                metadata_found=True,
                artifact_status=artifact_status,
            )
            return

        self.readiness = {
            "ready": True,
            "message": "AI models are ready.",
            "metadata_found": True,
            "catalog_version": self.metadata.get("catalog_version"),
            "feature_count": self.metadata.get("feature_count", 0),
            "artifacts": artifact_status,
        }

    def _ensemble_vote(
        self,
        predictions: dict[str, dict[str, Any]],
        probability_map: dict[str, list[float]],
    ) -> dict[str, Any]:
        votes: dict[str, dict[str, Any]] = {}

        for prediction in predictions.values():
            code = prediction["icd10_code"]
            votes.setdefault(
                code,
                {
                    "count": 0,
                    "confidence_sum": 0.0,
                    "disease_name": prediction["disease_name"],
                    "icd10_code": _KAGGLE_NAME_TO_CODE.get(code, code),
                },
            )
            votes[code]["count"] += 1
            votes[code]["confidence_sum"] += prediction["confidence"]

        winner = max(
            votes.items(),
            key=lambda item: (
                item[1]["count"],
                round(sum(probability_map.get(item[0], [])) / max(len(probability_map.get(item[0], [])), 1), 6),
                item[1]["confidence_sum"],
            ),
        )

        winning_code, winning_data = winner
        candidate_scores = [
            (
                code,
                sum(probabilities) / len(probabilities),
            )
            for code, probabilities in probability_map.items()
            if probabilities
        ]
        candidate_scores.sort(key=lambda item: item[1], reverse=True)

        top_candidates = []
        for code, score in candidate_scores[:3]:
            disease = self.supported_diseases.get(code)

            top_candidates.append(
                {
                    "disease_id": disease.get("disease_id") if disease else None,
                    "disease_name": disease["disease_name"] if disease else code,
                    "icd10_code": _KAGGLE_NAME_TO_CODE.get(code, code),
                    "confidence": round(float(score) * 100, 2),
                }
            )

        winning_disease = self.supported_diseases.get(winning_code)

        return {
            "disease_id": winning_disease.get("disease_id") if winning_disease else None,
            "disease_name": winning_data["disease_name"],
            "icd10_code": winning_code,
            "confidence": round(winning_data["confidence_sum"] / winning_data["count"], 2),
            "votes": winning_data["count"],
            "top_candidates": top_candidates,
        }

    def _required_majority_votes(self) -> int:
        return max(1, min(DEFAULT_ENSEMBLE_MAJORITY_THRESHOLD, len(self.models)))

    @staticmethod
    def _display_name(model_name: str) -> str:
        if model_name == "random_forest":
            return "Random Forest"
        if model_name == "xgboost":
            return "XGBoost"
        if model_name == "lightgbm":
            return "LightGBM"
        if model_name == "mlp":
            return "MLP"
        if model_name == "stacking":
            return "Stacking Ensemble"
        return model_name

    @staticmethod
    def _build_default_readiness() -> dict[str, Any]:
        return {
            "ready": False,
            "message": "AI models have not been initialized.",
            "metadata_found": False,
            "catalog_version": None,
            "feature_count": 0,
            "artifacts": {
                **{artifact_name: "missing" for artifact_name in PREPROCESSING_FILES},
                **{model_name: "missing" for model_name in MODEL_FILES},
                **{model_name: "missing" for model_name in OPTIONAL_MODEL_FILES},
            },
        }

    def _build_unavailable_readiness(
        self,
        message: str,
        metadata_found: bool,
        artifact_status: dict[str, str] | None = None,
    ) -> dict[str, Any]:
        return {
            "ready": False,
            "message": message,
            "metadata_found": metadata_found,
            "catalog_version": None if self.metadata is None else self.metadata.get("catalog_version"),
            "feature_count": 0 if self.metadata is None else self.metadata.get("feature_count", 0),
            "artifacts": artifact_status or {
                **{artifact_name: "missing" for artifact_name in PREPROCESSING_FILES},
                **{model_name: "missing" for model_name in MODEL_FILES},
                **{model_name: "missing" for model_name in OPTIONAL_MODEL_FILES},
            },
        }
