import pytest
from evaluation.calibration import expected_calibration_error, reliability_diagram_data

def test_ece_perfect_calibration():
    confidences = [1.0, 1.0, 0.0, 0.0]
    correct =     [True, True, False, False]
    ece = expected_calibration_error(confidences, correct, n_bins=2)
    assert ece < 0.05

def test_ece_overconfident():
    confidences = [0.95, 0.95, 0.95, 0.95]
    correct =     [True, False, True, False]
    ece = expected_calibration_error(confidences, correct)
    assert ece > 0.3

def test_reliability_diagram_returns_bins():
    confidences = [0.1, 0.3, 0.5, 0.7, 0.9]
    correct = [False, False, True, True, True]
    bins = reliability_diagram_data(confidences, correct, n_bins=5)
    assert len(bins) == 5
    assert all("confidence" in b and "accuracy" in b and "count" in b for b in bins)
