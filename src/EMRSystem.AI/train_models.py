from __future__ import annotations

import argparse
import json
from datetime import datetime, timezone

import joblib
import numpy as np
from sklearn.base import clone
from sklearn.ensemble import RandomForestClassifier
from sklearn.linear_model import LogisticRegression
from sklearn.metrics import accuracy_score, classification_report, confusion_matrix, f1_score
from sklearn.model_selection import KFold, cross_val_score, train_test_split
from sklearn.preprocessing import LabelEncoder, MultiLabelBinarizer
from sklearn.svm import SVC

from services.data_assets import (
    MODELS_DIR,
    build_demographic_feature_matrix,
    filter_supported_symptom_ids,
    generate_synthetic_dataset,
    get_feature_symptom_ids,
    load_icd10_catalog,
    load_supported_diseases,
)


MODEL_FILES = {
    "random_forest": "rf_model.pkl",
    "svm": "svm_model.pkl",
    "logistic_regression": "lr_model.pkl",
}

PREPROCESSING_FILES = {
    "symptom_binarizer": "symptom_binarizer.pkl",
    "label_encoder": "label_encoder.pkl",
}


def train_models(sample_count: int, random_seed: int) -> dict[str, object]:
    rows, feature_symptom_ids, dataset_summary = generate_synthetic_dataset(
        sample_count=sample_count,
        random_seed=random_seed,
    )
    supported_payload = load_supported_diseases()
    catalog_payload = load_icd10_catalog()

    MODELS_DIR.mkdir(parents=True, exist_ok=True)

    symptom_binarizer = MultiLabelBinarizer(classes=get_feature_symptom_ids())
    filtered_symptom_lists = [
        filter_supported_symptom_ids(row["symptom_ids"], feature_symptom_ids)
        for row in rows
    ]
    x_symptoms = symptom_binarizer.fit_transform(filtered_symptom_lists)
    x_demographics = build_demographic_feature_matrix(rows)
    x = np.hstack([x_symptoms, x_demographics])

    label_encoder = LabelEncoder()
    y = label_encoder.fit_transform([row["icd10_code"] for row in rows])

    x_train, x_test, y_train, y_test = train_test_split(
        x,
        y,
        test_size=0.2,
        random_state=random_seed,
        stratify=y,
    )

    models = {
        "random_forest": RandomForestClassifier(
            n_estimators=300,
            max_depth=12,
            min_samples_leaf=2,
            random_state=random_seed,
            class_weight="balanced",
        ),
        "svm": SVC(
            kernel="rbf",
            C=1.5,
            gamma="scale",
            probability=True,
            random_state=random_seed,
        ),
        "logistic_regression": LogisticRegression(
            max_iter=2500,
            solver="lbfgs",
            class_weight="balanced",
            random_state=random_seed,
        ),
    }

    cv = KFold(n_splits=5, shuffle=True, random_state=random_seed)
    metrics: dict[str, dict[str, object]] = {}

    for model_name, model in models.items():
        model.fit(x_train, y_train)
        predictions = model.predict(x_test)
        decoded_truth = label_encoder.inverse_transform(y_test)
        decoded_predictions = label_encoder.inverse_transform(predictions)
        cv_scores = cross_val_score(clone(model), x, y, cv=cv, scoring="accuracy")

        metrics[model_name] = {
            "accuracy": round(float(accuracy_score(y_test, predictions)), 4),
            "macro_f1": round(float(f1_score(y_test, predictions, average="macro")), 4),
            "classification_report": classification_report(
                decoded_truth,
                decoded_predictions,
                output_dict=True,
                zero_division=0,
            ),
            "confusion_matrix": confusion_matrix(
                y_test,
                predictions,
                labels=list(range(len(label_encoder.classes_))),
            ).tolist(),
            "confusion_matrix_labels": label_encoder.classes_.tolist(),
            "cross_val_score": {
                "method": "KFold",
                "splits": 5,
                "scores": [round(float(score), 4) for score in cv_scores],
                "mean_accuracy": round(float(cv_scores.mean()), 4),
                "std_accuracy": round(float(cv_scores.std()), 4),
            },
            "artifact": MODEL_FILES[model_name],
        }

        joblib.dump(model, MODELS_DIR / MODEL_FILES[model_name])

    joblib.dump(symptom_binarizer, MODELS_DIR / PREPROCESSING_FILES["symptom_binarizer"])
    joblib.dump(label_encoder, MODELS_DIR / PREPROCESSING_FILES["label_encoder"])

    dataset_file = MODELS_DIR / "synthetic_training_dataset.json"
    dataset_payload = {
        "catalog_version": supported_payload["catalog_version"],
        "generated_at_utc": datetime.now(timezone.utc).isoformat(),
        "rows": rows,
        "summary": dataset_summary,
    }
    dataset_file.write_text(json.dumps(dataset_payload, ensure_ascii=False, indent=2), encoding="utf-8")

    evaluation_file = MODELS_DIR / "evaluation_report.json"
    evaluation_file.write_text(json.dumps(metrics, ensure_ascii=False, indent=2), encoding="utf-8")

    metadata = {
        "model_version": "EMR-AI-2026.05-real",
        "catalog_version": supported_payload["catalog_version"],
        "icd10_catalog_version": catalog_payload["catalog_version"],
        "icd10_catalog_entry_count": catalog_payload["entry_count"],
        "trained_at_utc": datetime.now(timezone.utc).isoformat(),
        "synthetic_sample_count": len(rows),
        "training_random_seed": random_seed,
        "feature_count": int(x.shape[1]),
        "symptom_encoding": {
            "method": "MultiLabelBinarizer",
            "artifact": PREPROCESSING_FILES["symptom_binarizer"],
            "classes": symptom_binarizer.classes_.tolist(),
        },
        "label_encoding": {
            "method": "LabelEncoder",
            "artifact": PREPROCESSING_FILES["label_encoder"],
            "classes": label_encoder.classes_.tolist(),
        },
        "gender_encoding": {
            "Nam": 0.0,
            "Nữ": 1.0,
            "Khác": 0.5,
        },
        "supported_icd10_codes": [row["icd10_code"] for row in supported_payload["diseases"]],
        "models": metrics,
        "dataset_file": dataset_file.name,
        "evaluation_file": evaluation_file.name,
    }

    metadata_file = MODELS_DIR / "model_metadata.json"
    metadata_file.write_text(json.dumps(metadata, ensure_ascii=False, indent=2), encoding="utf-8")
    return metadata


def main():
    parser = argparse.ArgumentParser(description="Train EMRSystem AI models from synthetic data.")
    parser.add_argument("--samples", type=int, default=800, help="Synthetic sample count.")
    parser.add_argument("--seed", type=int, default=20260514, help="Random seed.")
    args = parser.parse_args()

    metadata = train_models(sample_count=args.samples, random_seed=args.seed)
    print(json.dumps(metadata["models"], ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
