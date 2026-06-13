import unittest
from pathlib import Path
import sys
import json

PROJECT_ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(PROJECT_ROOT))

from services.data_assets import UNKNOWN_ICD10, generate_synthetic_dataset, load_supported_diseases  # noqa: E402
from services.prediction_service import PredictionService  # noqa: E402


class SyntheticDatasetTests(unittest.TestCase):
    def test_default_generator_produces_12000_rows(self):
        rows, _, summary = generate_synthetic_dataset(sample_count=12000, random_seed=20260514)
        self.assertEqual(len(rows), 12000)
        self.assertEqual(summary["sample_count"], 12000)

    def test_dataset_uses_supported_codes_and_known_symptoms(self):
        rows, feature_symptom_ids, _ = generate_synthetic_dataset(sample_count=250, random_seed=42)
        supported_codes = {
            disease["icd10_code"]
            for disease in load_supported_diseases()["diseases"]
        }
        supported_codes.add(UNKNOWN_ICD10)
        known_symptoms = set(feature_symptom_ids)

        for row in rows:
            self.assertIn(row["icd10_code"], supported_codes)
            self.assertTrue(set(row["symptom_ids"]).issubset(known_symptoms))


class PredictionServiceTests(unittest.TestCase):
    def test_model_metadata_mentions_mlb_and_label_encoder(self):
        metadata_path = Path(__file__).resolve().parents[1] / "models" / "model_metadata.json"
        metadata = json.loads(metadata_path.read_text(encoding="utf-8"))

        self.assertEqual(metadata["symptom_encoding"]["method"], "MultiLabelBinarizer")
        self.assertEqual(metadata["label_encoding"]["method"], "LabelEncoder")
        self.assertIn("classification_report", metadata["models"]["xgboost"])
        self.assertIn("confusion_matrix", metadata["models"]["xgboost"])
        self.assertIn("cross_val_score", metadata["models"]["xgboost"])
        self.assertIn("best_params", metadata["models"]["xgboost"])

    def test_prediction_service_loads_real_models(self):
        model_path = Path(__file__).resolve().parents[1] / "models"
        service = PredictionService(model_path)

        self.assertTrue(service.get_models_info()["ready"])

        result = service.predict([1, 2, 5], 28, "Nam")
        self.assertTrue(result["is_available"])
        self.assertIn(result["ensemble"]["icd10_code"], service.supported_diseases)

    def test_prediction_service_includes_low_confidence_warning(self):
        model_path = Path(__file__).resolve().parents[1] / "models"
        service = PredictionService(model_path)

        result = service.predict([1], 80, "Nam")
        self.assertIn("low_confidence_warning", result)

    def test_prediction_service_rejects_requests_without_supported_symptoms(self):
        model_path = Path(__file__).resolve().parents[1] / "models"
        service = PredictionService(model_path)

        with self.assertRaises(ValueError):
            service.predict([999], 28, "Nam")


if __name__ == "__main__":
    unittest.main()
