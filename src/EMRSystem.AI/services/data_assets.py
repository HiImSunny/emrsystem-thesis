from __future__ import annotations

import json
from collections import defaultdict
from pathlib import Path
from typing import Any

import numpy as np


BASE_DIR = Path(__file__).resolve().parents[1]
DATA_DIR = BASE_DIR / "data"
MODELS_DIR = BASE_DIR / "models"


def _load_json(file_path: Path) -> dict[str, Any]:
    return json.loads(file_path.read_text(encoding="utf-8"))


def load_symptom_vocabulary() -> dict[str, Any]:
    payload = _load_json(DATA_DIR / "symptom_vocabulary.json")
    payload["symptoms"] = sorted(payload["symptoms"], key=lambda item: item["symptom_id"])
    return payload


def load_supported_diseases() -> dict[str, Any]:
    payload = _load_json(DATA_DIR / "ai_supported_diseases.json")
    payload["diseases"] = sorted(payload["diseases"], key=lambda item: item["icd10_code"])
    return payload


def load_icd10_catalog() -> dict[str, Any]:
    payload = _load_json(DATA_DIR / "icd10_catalog.json")
    payload["entries"] = sorted(payload["entries"], key=lambda item: item["icd10_code"])
    return payload


def load_supported_disease_map() -> dict[str, dict[str, Any]]:
    return {
        disease["icd10_code"]: disease
        for disease in load_supported_diseases()["diseases"]
    }


def get_feature_symptom_ids() -> list[int]:
    return [item["symptom_id"] for item in load_symptom_vocabulary()["symptoms"]]


def filter_supported_symptom_ids(symptom_ids: list[int] | tuple[int, ...], feature_symptom_ids: list[int]) -> list[int]:
    supported_lookup = set(feature_symptom_ids)
    return sorted({int(symptom_id) for symptom_id in symptom_ids if int(symptom_id) in supported_lookup})


def encode_gender_value(gender: str) -> float:
    normalized = (gender or "").strip().lower()
    if normalized in {"nu", "nữ", "female", "f"}:
        return 1.0
    if normalized in {"nam", "male", "m"}:
        return 0.0
    return 0.5


def build_demographic_feature_matrix(rows: list[dict[str, Any]]) -> np.ndarray:
    return np.array(
        [
            [
                max(0.0, min(int(row["age"]), 100)) / 100.0,
                encode_gender_value(str(row["gender"])),
            ]
            for row in rows
        ],
        dtype=float,
    )


def generate_synthetic_dataset(
    sample_count: int | None = None,
    random_seed: int | None = None,
) -> tuple[list[dict[str, Any]], list[int], dict[str, Any]]:
    supported_payload = load_supported_diseases()
    feature_symptom_ids = get_feature_symptom_ids()
    diseases = supported_payload["diseases"]
    defaults = supported_payload["dataset_defaults"]
    sample_count = sample_count or defaults["synthetic_sample_count"]
    random_seed = random_seed or defaults["random_seed"]

    rng = np.random.default_rng(random_seed)
    base_count = sample_count // len(diseases)
    remainder = sample_count % len(diseases)

    rows: list[dict[str, Any]] = []
    distribution: dict[str, int] = defaultdict(int)

    for index, disease in enumerate(diseases):
        disease_samples = base_count + (1 if index < remainder else 0)

        for _ in range(disease_samples):
            age = _sample_age(
                rng=rng,
                age_mean=disease["age_mean"],
                age_stddev=disease["age_stddev"],
                age_min=disease["age_min"],
                age_max=disease["age_max"],
            )
            gender = "Nữ" if rng.random() <= disease["female_probability"] else "Nam"
            symptom_ids = _sample_symptoms(
                rng=rng,
                disease=disease,
                feature_symptom_ids=feature_symptom_ids,
            )

            rows.append(
                {
                    "icd10_code": disease["icd10_code"],
                    "disease_name": disease["disease_name"],
                    "age": age,
                    "gender": gender,
                    "symptom_ids": symptom_ids,
                }
            )
            distribution[disease["icd10_code"]] += 1

    rng.shuffle(rows)

    dataset_summary = {
        "sample_count": len(rows),
        "random_seed": random_seed,
        "distribution": dict(sorted(distribution.items())),
    }

    return rows, feature_symptom_ids, dataset_summary


def _sample_age(
    rng: np.random.Generator,
    age_mean: int,
    age_stddev: int,
    age_min: int,
    age_max: int,
) -> int:
    sampled = int(round(rng.normal(loc=age_mean, scale=max(age_stddev, 1))))
    return max(age_min, min(age_max, sampled))


def _sample_symptoms(
    rng: np.random.Generator,
    disease: dict[str, Any],
    feature_symptom_ids: list[int],
) -> list[int]:
    selected: set[int] = set()
    probabilities = disease["symptom_probabilities"]
    core_symptom_ids = disease.get("core_symptom_ids", [])

    for symptom_id in feature_symptom_ids:
        probability = float(probabilities.get(str(symptom_id), 0.0))
        if rng.random() <= probability:
            selected.add(symptom_id)

    if core_symptom_ids and not any(symptom_id in selected for symptom_id in core_symptom_ids):
        selected.add(int(rng.choice(core_symptom_ids)))

    if not selected:
        ranked = sorted(
            feature_symptom_ids,
            key=lambda symptom_id: float(probabilities.get(str(symptom_id), 0.0)),
            reverse=True,
        )
        selected.add(ranked[0])

    if rng.random() <= 0.08:
        low_probability_symptoms = [
            symptom_id
            for symptom_id in feature_symptom_ids
            if symptom_id not in selected and float(probabilities.get(str(symptom_id), 0.0)) < 0.2
        ]
        if low_probability_symptoms:
            selected.add(int(rng.choice(low_probability_symptoms)))

    return sorted(selected)
