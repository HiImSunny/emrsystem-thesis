import pytest
from evaluation.baseline import TFIDFBaseline

@pytest.fixture
def trained_baseline():
    baseline = TFIDFBaseline()
    train_symptoms = [
        "sot cao dau dau phat ban",
        "tang huyet ap dau nguc",
        "dai thao duong khat nuoc tieu nhieu",
        "ho khan sot nhe dau hong",
        "dau dau buon non non muon",
    ]
    train_codes = ["A90", "I10", "E11", "J06", "G43"]
    baseline.fit(train_symptoms, train_codes)
    return baseline

def test_baseline_predicts_correct_top1(trained_baseline):
    preds = trained_baseline.predict(["sot cao dau dau phat ban"], k=1)
    assert preds[0][0] == "A90"

def test_baseline_predict_returns_k_candidates(trained_baseline):
    preds = trained_baseline.predict(["ho khan"], k=3)
    assert len(preds[0]) == 3

def test_baseline_hit_rate(trained_baseline):
    symptoms = [
        "sot cao dau dau phat ban",
        "tang huyet ap dau nguc",
    ]
    codes = ["A90", "I10"]
    from evaluation.metrics import hit_at_k
    hits = [
        hit_at_k(trained_baseline.predict([s], k=1)[0], c, k=1)
        for s, c in zip(symptoms, codes)
    ]
    assert sum(hits) == 2
