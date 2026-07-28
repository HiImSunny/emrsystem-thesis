import pytest
from evaluation.irr import cohen_kappa, fleiss_kappa

def test_cohen_kappa_perfect_agreement():
    r1 = [1, 0, 1, 1, 0]
    r2 = [1, 0, 1, 1, 0]
    assert cohen_kappa(r1, r2) == pytest.approx(1.0)

def test_cohen_kappa_no_agreement():
    r1 = [1, 1, 1, 0, 0]
    r2 = [0, 0, 0, 1, 1]
    kappa = cohen_kappa(r1, r2)
    assert kappa < 0.0

def test_cohen_kappa_moderate():
    r1 = [1, 0, 1, 0, 1, 0]
    r2 = [1, 0, 0, 0, 1, 1]
    kappa = cohen_kappa(r1, r2)
    assert 0.0 < kappa < 0.8
