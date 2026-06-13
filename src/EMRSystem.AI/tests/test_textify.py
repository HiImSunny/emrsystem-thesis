"""Unit tests for textify function."""

import unittest
from pathlib import Path
import sys

PROJECT_ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(PROJECT_ROOT))

from services.textify import textify, _lookup_symptom_names, _format_vitals_text  # noqa: E402  # noqa: E402


class TextifySymptomLookupTests(unittest.TestCase):
    """Tests for symptom ID to name lookup."""

    def test_lookup_returns_correct_names(self):
        """Known symptom IDs should resolve to Vietnamese names."""
        result = _lookup_symptom_names([1, 2, 3])
        self.assertIn("Ngứa", result)
        self.assertIn("Phát ban da", result)
        self.assertIn("Nốt sần trên da", result)

    def test_lookup_empty_list_returns_empty(self):
        """Empty symptom list should return empty string."""
        self.assertEqual(_lookup_symptom_names([]), "")

    def test_lookup_none_returns_empty(self):
        """None symptom list should return empty string."""
        self.assertEqual(_lookup_symptom_names(None), "")

    def test_lookup_unknown_id_skipped(self):
        """Unknown symptom ID should be silently skipped."""
        result = _lookup_symptom_names([1, 9999])
        self.assertEqual(result, "Ngứa")

    def test_lookup_single_symptom(self):
        """Single symptom ID returns just that name."""
        result = _lookup_symptom_names([32])
        self.assertEqual(result, "Đau đầu")

    def test_lookup_all_unknown_ids(self):
        """All unknown IDs should return empty string."""
        result = _lookup_symptom_names([999, 888, 777])
        self.assertEqual(result, "")


class TextifyVitalsFormatTests(unittest.TestCase):
    """Tests for vital signs formatting."""

    def test_all_vitals_present(self):
        """All 4 vital signs should be formatted correctly."""
        result = _format_vitals_text(
            temperature=38.5,
            blood_pressure="140/90",
            heart_rate=95,
            respiratory_rate=22,
        )
        self.assertIn("Nhiet do 38.5C", result)
        self.assertIn("Huyet ap 140/90", result)
        self.assertIn("Nhip tim 95 l/p", result)
        self.assertIn("Nhip tho 22 l/p", result)

    def test_vitals_none_returns_empty(self):
        """No vitals should return empty string."""
        result = _format_vitals_text()
        self.assertEqual(result, "")

    def test_vitals_partial_temperature(self):
        """Only temperature should produce partial vitals text."""
        result = _format_vitals_text(temperature=37.0)
        self.assertEqual(result, "Sinh hieu: Nhiet do 37.0C")

    def test_vitals_partial_blood_pressure_with_mmhg(self):
        """Blood pressure with mmHg suffix should be cleaned."""
        result = _format_vitals_text(blood_pressure="120/80 mmHg")
        self.assertEqual(result, "Sinh hieu: Huyet ap 120/80")

    def test_vitals_partial_heart_rate_and_respiratory(self):
        """Only heart rate and respiratory rate."""
        result = _format_vitals_text(heart_rate=80, respiratory_rate=18)
        self.assertIn("Nhip tim 80 l/p", result)
        self.assertIn("Nhip tho 18 l/p", result)


class TextifyFunctionTests(unittest.TestCase):
    """Tests for the main textify function."""

    def test_all_fields_present(self):
        """All fields should produce a complete Vietnamese clinical text."""
        result = textify(
            chief_complaint="Dau dau va chong mat",
            symptom_ids=[32, 65, 15],
            clinical_notes="Benh nhan dau dau 3 ngay, kem met moi",
            temperature=38.5,
            blood_pressure="140/90",
            heart_rate=95,
            respiratory_rate=22,
        )
        self.assertIn("Ly do kham: Dau dau va chong mat", result)
        self.assertIn("Trieu chung: Đau đầu", result)
        self.assertIn("Chóng mặt", result)
        self.assertIn("Mệt mỏi", result)
        self.assertIn("Ghi chu lam sang: Benh nhan dau dau 3 ngay", result)
        self.assertIn("Sinh hieu: Nhiet do 38.5C", result)
        self.assertIn("Huyet ap 140/90", result)
        self.assertIn("Nhip tim 95 l/p", result)
        self.assertIn("Nhip tho 22 l/p", result)

    def test_only_chief_complaint(self):
        """Only chief complaint should produce minimal text."""
        result = textify(chief_complaint="Dau bung")
        self.assertEqual(result, "Ly do kham: Dau bung")

    def test_only_symptoms(self):
        """Only symptoms should produce text with symptom names."""
        result = textify(symptom_ids=[25, 26, 28])
        self.assertIn("Trieu chung: Ho", result)
        self.assertIn("Sốt cao", result)
        self.assertIn("Khó thở", result)

    def test_only_clinical_notes(self):
        """Only clinical notes should produce text."""
        result = textify(clinical_notes="Benh nhan sot cao 3 ngay")
        self.assertEqual(result, "Ghi chu lam sang: Benh nhan sot cao 3 ngay")

    def test_only_vitals(self):
        """Only vitals should produce text."""
        result = textify(
            temperature=37.5,
            blood_pressure="120/80",
            heart_rate=72,
            respiratory_rate=16,
        )
        self.assertIn("Sinh hieu:", result)
        self.assertIn("Nhiet do 37.5C", result)
        self.assertIn("Huyet ap 120/80", result)

    def test_all_fields_none_returns_empty(self):
        """All fields None should return empty string."""
        result = textify()
        self.assertEqual(result, "")

    def test_empty_strings_omitted(self):
        """Empty string fields should be omitted."""
        result = textify(
            chief_complaint="",
            symptom_ids=[],
            clinical_notes="",
        )
        self.assertEqual(result, "")

    def test_mixed_empty_and_present(self):
        """Mix of empty and present fields should only include present ones."""
        result = textify(
            chief_complaint="Ho",
            clinical_notes="",
            temperature=38.0,
        )
        self.assertIn("Ly do kham: Ho", result)
        self.assertNotIn("Ghi chu lam sang", result)
        self.assertIn("Sinh hieu: Nhiet do 38.0C", result)

    def test_chief_complaint_with_whitespace(self):
        """Chief complaint with only whitespace should be omitted."""
        result = textify(chief_complaint="   ")
        self.assertEqual(result, "")

    def test_coherent_vietnamese_sentence(self):
        """Result should read as a coherent Vietnamese clinical sentence."""
        result = textify(
            chief_complaint="Dau dau",
            symptom_ids=[32, 15],
            clinical_notes="Met moi, mat ngu",
            temperature=36.8,
            blood_pressure="110/70",
            heart_rate=75,
            respiratory_rate=18,
        )
        # Should join with ". " and end without trailing punctuation issue
        self.assertTrue(result.startswith("Ly do kham:"))
        self.assertGreater(len(result), 20)

    def test_blood_pressure_without_mmhg(self):
        """Blood pressure without mmHg suffix should still work."""
        result = textify(blood_pressure="160/100")
        self.assertIn("Huyet ap 160/100", result)

    def test_symptom_ids_empty_skipped(self):
        """Empty symptom_ids list should skip symptoms section."""
        result = textify(chief_complaint="Dau dau", symptom_ids=[])
        self.assertNotIn("Trieu chung", result)

    def test_age_and_gender_included(self):
        """Age and gender should appear in clinical text."""
        result = textify(
            chief_complaint="Dau dau",
            age=35,
            gender="Nam",
        )
        self.assertIn("Tuoi: 35", result)
        self.assertIn("Gioi tinh: Nam", result)

    def test_age_none_skipped(self):
        """None age should be skipped."""
        result = textify(
            chief_complaint="Dau dau",
            gender="Nam",
        )
        self.assertNotIn("Tuoi:", result)
        self.assertIn("Gioi tinh: Nam", result)

    def test_gender_none_skipped(self):
        """None gender should be skipped."""
        result = textify(
            chief_complaint="Dau dau",
            age=35,
        )
        self.assertIn("Tuoi: 35", result)
        self.assertNotIn("Gioi tinh:", result)

    def test_temperature_none_skipped(self):
        """None temperature should skip temperature in vitals."""
        result = textify(
            chief_complaint="Test",
            heart_rate=80,
        )
        self.assertIn("Ly do kham: Test", result)
        self.assertIn("Nhip tim 80 l/p", result)
        self.assertNotIn("Nhiet do", result)


if __name__ == "__main__":
    unittest.main()
