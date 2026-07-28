import pytest
from evaluation.metrics import extract_icd10_3char, hit_at_k, wilson_ci, compute_completeness_semantic

def test_extract_3char_from_full_code():
    assert extract_icd10_3char("A90.1") == "A90"
    assert extract_icd10_3char("I10") == "I10"
    assert extract_icd10_3char("E11.9") == "E11"
    assert extract_icd10_3char("A90 - Sốt xuất huyết Dengue") == "A90"

def test_extract_3char_returns_none_for_noise():
    assert extract_icd10_3char("Dengue fever") is None
    assert extract_icd10_3char("") is None
    assert extract_icd10_3char(None) is None

def test_hit_at_k_exact_match():
    assert hit_at_k(["A90", "I10", "E11"], "A90", 1) is True

def test_hit_at_k_not_in_top1():
    assert hit_at_k(["I10", "A90", "E11"], "A90", 1) is False

def test_hit_at_k_in_top3():
    assert hit_at_k(["I10", "E11", "A90"], "A90", 3) is True

def test_wilson_ci_midpoint():
    low, high = wilson_ci(90, 100)
    assert 0.82 < low < 0.90
    assert 0.94 < high < 0.98

def test_wilson_ci_zero():
    low, high = wilson_ci(0, 10)
    assert low == 0.0
    assert high < 0.35

def test_hit_at_k_uses_3char_extraction():
    assert hit_at_k(["A90.1", "I10.0"], "A90", 1) is True

def test_completeness_identical_strings():
    score = compute_completeness_semantic("fever headache", "fever headache")
    assert score > 0.95

def test_completeness_unrelated_strings():
    score = compute_completeness_semantic("fever headache nausea", "hypertension cardiac")
    assert score < 0.5

def test_completeness_cross_lingual():
    score = compute_completeness_semantic("sot dau dau buon non", "fever headache nausea")
    assert isinstance(score, float)
