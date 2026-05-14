from __future__ import annotations

import json
from pathlib import Path
from typing import Any

import joblib
import numpy as np

from services.data_assets import encode_gender_value, filter_supported_symptom_ids, load_supported_disease_map


MODEL_FILES = {
    "random_forest": "rf_model.pkl",
    "svm": "svm_model.pkl",
    "logistic_regression": "lr_model.pkl",
}

PREPROCESSING_FILES = {
    "symptom_binarizer": "symptom_binarizer.pkl",
    "label_encoder": "label_encoder.pkl",
}


class PredictionUnavailableError(RuntimeError):
    pass


class PredictionService:
    """Runtime ensemble prediction service backed by trained sklearn models."""

    def __init__(self, model_path: str | Path):
        self.model_path = Path(model_path)
        self.models: dict[str, Any] = {}
        self.metadata: dict[str, Any] | None = None
        self.supported_diseases = load_supported_disease_map()
        self.feature_symptom_ids: list[int] = []
        self.symptom_binarizer: Any | None = None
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
            "symptom_encoding": None if self.metadata is None else self.metadata.get("symptom_encoding"),
            "label_encoding": None if self.metadata is None else self.metadata.get("label_encoding"),
        }

    def predict(self, symptom_ids: list[int], age: int, gender: str) -> dict[str, Any]:
        if not self.readiness["ready"]:
            raise PredictionUnavailableError(self.readiness["message"])

        filtered_symptom_ids = filter_supported_symptom_ids(symptom_ids, self.feature_symptom_ids)
        if not filtered_symptom_ids:
            raise ValueError("No supported symptoms in request.")

        features = self._build_runtime_features(filtered_symptom_ids, age, gender)

        predictions: dict[str, dict[str, Any]] = {}
        probability_map: dict[str, list[float]] = {}

        for model_name, model in self.models.items():
            probabilities = model.predict_proba(features)[0]
            encoded_classes = np.array(model.classes_, dtype=int)
            decoded_classes = self.label_encoder.inverse_transform(encoded_classes)
            ranked = sorted(
                zip(decoded_classes, probabilities),
                key=lambda item: float(item[1]),
                reverse=True,
            )
            predicted_code, predicted_probability = ranked[0]
            disease = self.supported_diseases[predicted_code]

            predictions[model_name] = {
                "disease_id": None,
                "disease_name": disease["disease_name"],
                "icd10_code": predicted_code,
                "confidence": round(float(predicted_probability) * 100, 2),
                "model": self._display_name(model_name),
                "top_codes": [
                    {
                        "icd10_code": code,
                        "confidence": round(float(probability) * 100, 2),
                    }
                    for code, probability in ranked[:3]
                ],
            }

            for code, probability in ranked:
                probability_map.setdefault(code, []).append(float(probability))

        ensemble = self._ensemble_vote(predictions, probability_map)

        return {
            "predictions": predictions,
            "ensemble": ensemble,
            "confidence": ensemble["confidence"],
            "is_available": True,
            "status_message": None,
            "model_version": self.model_version,
        }

    def _build_runtime_features(self, symptom_ids: list[int], age: int, gender: str) -> np.ndarray:
        symptoms = self.symptom_binarizer.transform([symptom_ids])
        demographics = np.array(
            [[max(0.0, min(int(age), 100)) / 100.0, encode_gender_value(gender)]],
            dtype=float,
        )
        return np.hstack([symptoms, demographics])

    def _load_models(self):
        self.models = {}
        self.metadata = None
        self.symptom_binarizer = None
        self.label_encoder = None

        metadata_path = self.model_path / "model_metadata.json"
        if not metadata_path.exists():
            self.readiness = self._build_unavailable_readiness(
                "Thiếu model_metadata.json. Hãy chạy train_models.py trước khi dùng AI.",
                metadata_found=False,
            )
            return

        self.metadata = json.loads(metadata_path.read_text(encoding="utf-8"))
        self.feature_symptom_ids = [
            int(value)
            for value in self.metadata.get("symptom_encoding", {}).get("classes", [])
        ]

        if not self.feature_symptom_ids:
            self.readiness = self._build_unavailable_readiness(
                "Metadata model không chứa MultiLabelBinarizer classes hợp lệ.",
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

            if artifact_name == "symptom_binarizer":
                self.symptom_binarizer = joblib.load(artifact_file)
            else:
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

        if missing_artifacts:
            self.readiness = self._build_unavailable_readiness(
                "Thiếu model artifact: " + ", ".join(missing_artifacts),
                metadata_found=True,
                artifact_status=artifact_status,
            )
            return

        missing_supported_codes = [
            code
            for code in self.metadata.get("supported_icd10_codes", [])
            if code not in self.supported_diseases
        ]
        if missing_supported_codes:
            self.readiness = self._build_unavailable_readiness(
                "Danh mục AI-supported không khớp metadata model.",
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
                    "icd10_code": code,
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
            if disease is None:
                continue

            top_candidates.append(
                {
                    "disease_id": None,
                    "disease_name": disease["disease_name"],
                    "icd10_code": code,
                    "confidence": round(float(score) * 100, 2),
                }
            )

        return {
            "disease_id": None,
            "disease_name": winning_data["disease_name"],
            "icd10_code": winning_code,
            "confidence": round(winning_data["confidence_sum"] / winning_data["count"], 2),
            "votes": winning_data["count"],
            "top_candidates": top_candidates,
        }

    @staticmethod
    def _display_name(model_name: str) -> str:
        if model_name == "random_forest":
            return "Random Forest"
        if model_name == "svm":
            return "SVM"
        return "Logistic Regression"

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
            },
        }
