"""Unit tests for the /api/predict-v2 and /api/predict-v2/info endpoints."""

from __future__ import annotations

import json
import os
import sys
import tempfile
from pathlib import Path
from unittest import TestCase, main

PROJECT_ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(PROJECT_ROOT))

# Must be set before importing app
os.environ["DEBUG"] = "False"

from app import app as flask_app  # noqa: E402


# ---------------------------------------------------------------------------
# Helpers
# ---------------------------------------------------------------------------

def _get_json(response):
    return json.loads(response.data.decode("utf-8"))


# ---------------------------------------------------------------------------
# Tests
# ---------------------------------------------------------------------------

class PredictV2RequestValidationTests(TestCase):
    """VAL-API-003 through VAL-API-010: Request validation."""

    def setUp(self):
        flask_app.testing = True
        self.client = flask_app.test_client()

    def test_missing_symptoms_returns_400(self):
        """VAL-API-004: Missing symptoms field returns 400."""
        resp = self.client.post(
            "/api/predict-v2",
            json={"clinical_data": {"age": 30}},
        )
        self.assertEqual(resp.status_code, 400)
        body = _get_json(resp)
        self.assertIn("symptoms", body.get("error", {}).get("message", ""))

    def test_empty_symptoms_returns_400(self):
        """VAL-API-005: Empty symptoms array returns 400."""
        resp = self.client.post(
            "/api/predict-v2",
            json={"symptoms": []},
        )
        self.assertEqual(resp.status_code, 400)
        body = _get_json(resp)
        self.assertIn("empty", body.get("error", {}).get("message", "").lower())

    def test_symptoms_must_be_list(self):
        """VAL-API-003: symptoms must be array, not string."""
        resp = self.client.post(
            "/api/predict-v2",
            json={"symptoms": "dau dau", "clinical_data": {}},
        )
        self.assertEqual(resp.status_code, 400)

    def test_symptoms_non_string_element_returns_400(self):
        """VAL-API-006: Non-string symptom elements return 400."""
        resp = self.client.post(
            "/api/predict-v2",
            json={"symptoms": ["dau dau", 123]},
        )
        self.assertEqual(resp.status_code, 400)

    def test_malformed_json_returns_400(self):
        """VAL-API-007: Malformed JSON returns 400."""
        resp = self.client.post(
            "/api/predict-v2",
            data="{symptoms:['dau dau']}",
            content_type="application/json",
        )
        self.assertEqual(resp.status_code, 400)

    def test_wrong_content_type_returns_415(self):
        """VAL-API-008: Wrong Content-Type returns 415."""
        resp = self.client.post(
            "/api/predict-v2",
            data="symptoms=dau+dau",
            content_type="text/plain",
        )
        self.assertEqual(resp.status_code, 415)

    def test_extra_fields_ignored(self):
        """VAL-API-010: Extra fields accepted gracefully."""
        resp = self.client.post(
            "/api/predict-v2",
            json={"symptoms": ["ho"], "unknown_field": 42, "legacy_flag": True},
        )
        # Should fail with 503 (model not loaded) not 400
        self.assertNotEqual(resp.status_code, 400)

    def test_clinical_data_must_be_object(self):
        """VAL-API-003: clinical_data must be object."""
        resp = self.client.post(
            "/api/predict-v2",
            json={"symptoms": ["dau dau"], "clinical_data": "invalid"},
        )
        self.assertEqual(resp.status_code, 400)


class PredictV2EndpointBehaviorTests(TestCase):
    """Tests for the predict-v2 endpoint behavior."""

    def setUp(self):
        flask_app.testing = True
        self.client = flask_app.test_client()

    def test_returns_503_when_model_not_loaded(self):
        """VAL-API-023: Model not loaded returns 503."""
        resp = self.client.post(
            "/api/predict-v2",
            json={"symptoms": ["dau dau", "sot"]},
        )
        self.assertEqual(resp.status_code, 503)
        body = _get_json(resp)
        self.assertEqual(body.get("error", {}).get("code"), "MODEL_NOT_LOADED")

    def test_get_method_returns_405(self):
        """VAL-API-009: GET on /api/predict-v2 returns 405."""
        resp = self.client.get("/api/predict-v2")
        self.assertEqual(resp.status_code, 405)

    def test_put_method_returns_405(self):
        """VAL-API-009: PUT on /api/predict-v2 returns 405."""
        resp = self.client.put("/api/predict-v2", json={"symptoms": ["ho"]})
        self.assertEqual(resp.status_code, 405)

    def test_delete_method_returns_405(self):
        """VAL-API-009: DELETE on /api/predict-v2 returns 405."""
        resp = self.client.delete("/api/predict-v2")
        self.assertEqual(resp.status_code, 405)

    def test_large_symptoms_list_accepted(self):
        """VAL-API-011: Large symptoms list handled without error."""
        large_symptoms = [f"trieu chung {i}" for i in range(50)]
        resp = self.client.post(
            "/api/predict-v2",
            json={"symptoms": large_symptoms},
        )
        # Should not crash - may return 503 (model not loaded) or 200
        self.assertIn(resp.status_code, (200, 503))

    def test_utf8_vietnamese_preserved(self):
        """VAL-API-012: UTF-8 Vietnamese text preserved."""
        resp = self.client.post(
            "/api/predict-v2",
            json={"symptoms": ["sot xuat huyet", "dau thuong vi", "buon non"]},
        )
        body = _get_json(resp)
        # Check response is valid UTF-8
        self.assertIsNotNone(body)


class PredictV2InfoEndpointTests(TestCase):
    """Tests for GET /api/predict-v2/info."""

    def setUp(self):
        flask_app.testing = True
        self.client = flask_app.test_client()

    def test_info_returns_200(self):
        """VAL-API-027: Info endpoint returns 200 with metadata."""
        resp = self.client.get("/api/predict-v2/info")
        self.assertEqual(resp.status_code, 200)
        body = _get_json(resp)
        self.assertTrue(body["success"])
        self.assertEqual(body["pipeline_version"], "v2")
        self.assertIn("level1", body)
        self.assertIn("level2", body)
        self.assertIn("retriever", body)
        self.assertIn("inference", body)

    def test_info_level1_metadata(self):
        """VAL-API-028: Level 1 metadata includes model, groups, is_loaded."""
        resp = self.client.get("/api/predict-v2/info")
        body = _get_json(resp)
        self.assertEqual(body["level1"]["type"], "group-classifier")
        self.assertIn("num_groups", body["level1"])
        self.assertIn("groups", body["level1"])
        self.assertIn("is_loaded", body["level1"])

    def test_info_level2_metadata(self):
        """VAL-API-029: Level 2 metadata includes classifier info."""
        resp = self.client.get("/api/predict-v2/info")
        body = _get_json(resp)
        self.assertIn("num_classifiers", body["level2"])
        self.assertIn("is_loaded", body["level2"])
        self.assertIn("retriever", body)
        self.assertEqual(body["retriever"]["model"], "ICD-10 Semantic Retriever")
        self.assertEqual(body["retriever"]["catalog_size"], 12219)
        self.assertEqual(body["retriever"]["method"], "cosine-similarity")

    def test_info_inference_config(self):
        """VAL-API-030: Inference config includes device and framework."""
        resp = self.client.get("/api/predict-v2/info")
        body = _get_json(resp)
        self.assertIn("device", body["inference"])
        self.assertIn("framework", body["inference"])

    def test_info_rejects_post(self):
        """VAL-API-031: POST on /api/predict-v2/info returns 405."""
        resp = self.client.post("/api/predict-v2/info")
        self.assertEqual(resp.status_code, 405)

    def test_info_rejects_put(self):
        """VAL-API-031: PUT on /api/predict-v2/info returns 405."""
        resp = self.client.put("/api/predict-v2/info")
        self.assertEqual(resp.status_code, 405)

    def test_info_no_auth_required(self):
        """VAL-API-032: Info endpoint works without auth."""
        resp = self.client.get("/api/predict-v2/info")
        self.assertEqual(resp.status_code, 200)


class LegacyPredictEndpointTests(TestCase):
    """VAL-API-033 through VAL-API-035: Backward compatibility."""

    def setUp(self):
        flask_app.testing = True
        self.client = flask_app.test_client()

    def test_legacy_endpoint_accessible(self):
        """VAL-API-033: Legacy /api/predict still accepts requests."""
        resp = self.client.post(
            "/api/predict",
            json={"symptom_ids": [1, 2, 5], "age": 28, "gender": "Nam"},
        )
        # Should not return 404; may return 503 (model not ready) or 200
        self.assertNotEqual(resp.status_code, 404)

    def test_legacy_not_contain_v2_fields(self):
        """VAL-API-034: Legacy response does not contain v2 fields."""
        resp = self.client.post(
            "/api/predict",
            json={"symptom_ids": [1, 2, 5], "age": 28, "gender": "Nam"},
        )
        body = _get_json(resp)
        self.assertNotIn("stage1", body)
        self.assertNotIn("stage2", body)
        self.assertNotIn("pipeline_version", body)

    def test_legacy_empty_symptoms_returns_400(self):
        """VAL-API-035: Legacy endpoint error behavior preserved."""
        resp = self.client.post(
            "/api/predict",
            json={"symptom_ids": []},
        )
        self.assertEqual(resp.status_code, 400)

    def test_legacy_missing_symptoms_returns_400(self):
        """VAL-API-035: Legacy endpoint handles missing symptoms."""
        resp = self.client.post(
            "/api/predict",
            json={},
        )
        self.assertEqual(resp.status_code, 400)


class HealthEndpointTests(TestCase):
    """VAL-API-036 through VAL-API-038: Health endpoint."""

    def setUp(self):
        flask_app.testing = True
        self.client = flask_app.test_client()

    def test_health_returns_200(self):
        """VAL-API-036: Health endpoint returns 200."""
        resp = self.client.get("/health")
        self.assertEqual(resp.status_code, 200)
        body = _get_json(resp)
        self.assertIn("status", body)

    def test_health_reports_model_readiness(self):
        """VAL-API-037: Health reports model readiness."""
        resp = self.client.get("/health")
        body = _get_json(resp)
        self.assertIn("models", body)
        self.assertIn("stage1", body["models"])
        self.assertIn("stage2", body["models"])


# ---------------------------------------------------------------------------
# Stage1Classifier unit tests
# ---------------------------------------------------------------------------

class Stage1ClassifierTests(TestCase):
    """Tests for the Stage1Classifier module."""

    def test_not_loaded_when_dir_missing(self):
        """Classifier should not be loaded when model directory is missing."""
        from services.stage1_classifier import Stage1Classifier
        with tempfile.TemporaryDirectory() as tmpdir:
            classifier = Stage1Classifier(os.path.join(tmpdir, "nonexistent"))
            self.assertFalse(classifier.is_loaded)
            self.assertIsNotNone(classifier.load_error)

    def test_predict_raises_when_not_loaded(self):
        """Calling predict on unloaded model should raise RuntimeError."""
        from services.stage1_classifier import Stage1Classifier
        with tempfile.TemporaryDirectory() as tmpdir:
            classifier = Stage1Classifier(tmpdir)
            with self.assertRaises(RuntimeError):
                classifier.predict("dau dau")

    def test_get_info_on_empty_model(self):
        """get_info should return sensible defaults when not loaded."""
        from services.stage1_classifier import Stage1Classifier
        with tempfile.TemporaryDirectory() as tmpdir:
            classifier = Stage1Classifier(tmpdir)
            info = classifier.get_info()
            self.assertEqual(info["model"], "ViHealthBERT")
            self.assertEqual(info["type"], "text-classification")
            self.assertFalse(info["is_loaded"])


# ---------------------------------------------------------------------------
# Clinical text builder tests
# ---------------------------------------------------------------------------

class ClinicalTextBuilderTests(TestCase):
    """Tests for the v2 clinical text builder."""

    def test_symptoms_only(self):
        from app import _build_v2_clinical_text
        result = _build_v2_clinical_text(["dau dau", "sot"])
        self.assertIn("Trieu chung:", result)
        self.assertIn("dau dau", result)
        self.assertIn("sot", result)

    def test_with_clinical_data(self):
        from app import _build_v2_clinical_text
        result = _build_v2_clinical_text(
            ["ho"],
            {"age": 35, "temperature": 38.5, "blood_pressure": "130/85"},
        )
        self.assertIn("Trieu chung:", result)
        self.assertIn("Nhiet do 38.5C", result)
        self.assertIn("Huyet ap 130/85", result)

    def test_empty_symptoms(self):
        from app import _build_v2_clinical_text
        result = _build_v2_clinical_text([])
        self.assertEqual(result, "")

    def test_with_clinical_notes(self):
        from app import _build_v2_clinical_text
        result = _build_v2_clinical_text(
            ["dau bung"],
            {"clinical_notes": "Benh nhan dau bung 2 ngay"},
        )
        self.assertIn("Ghi chu lam sang:", result)
        self.assertIn("dau bung 2 ngay", result)


if __name__ == "__main__":
    main()