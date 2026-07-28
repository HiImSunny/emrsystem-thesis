"""Official deployment validation for Clinical Routing Classifier.

Uses the EXACT deployed inference path (ClinicalRoutingService) to evaluate
on the clean held-out test split. Outputs one authoritative metrics file.
"""
from __future__ import annotations
import json, sys, os, re, time, hashlib
from pathlib import Path
from collections import Counter

sys.stdout.reconfigure(encoding="utf-8")
BASE = Path(__file__).resolve().parent

# ── 1. Load the deployed service (exact inference path) ──────────────────
sys.path.insert(0, str(BASE))
from services.clinical_routing import get_routing_service, CLASS_LABELS

print("Loading deployed ClinicalRoutingService...")
t0 = time.time()
service = get_routing_service()
print(f"  Service loaded in {time.time()-t0:.1f}s")

# ── 2. Build held-out test split ─────────────────────────────────────────
# Must use SAME seed and dedup as the GPU training

with open(BASE / "research" / "icd_corpus_poc" / "clinical_routing_groups.json", encoding="utf-8") as f:
    routing = json.load(f)
d2g = routing["disease_to_group"]
group_names = sorted(set(d2g.values()))

def clean(q: str) -> str:
    q = q.replace("\r\n", " ").replace("\n", " ")
    return re.sub(r"\s+", " ", q).strip()

with open(BASE / "data" / "vimedical.jsonl", encoding="utf-8") as f:
    data = [json.loads(l) for l in f]

texts, labels, seen = [], [], set()
dedup_count = 0
for d in data:
    g = d2g.get(d["disease"])
    if not g: continue
    q = clean(d["question"])
    if q in seen:
        dedup_count += 1
        continue
    seen.add(q)
    texts.append(q)
    labels.append(g)

print(f"\nData: {len(texts)} unique questions ({dedup_count} duplicates removed)")

from sklearn.preprocessing import LabelEncoder
le = LabelEncoder()
le.fit(group_names)
y = le.transform(labels)

# Stratified split — exact same as GPU script
from sklearn.model_selection import train_test_split
X_train, X_test, y_train, y_test = train_test_split(
    texts, y, test_size=0.1, stratify=y, random_state=42
)
X_train, X_val, y_train, y_val = train_test_split(
    X_train, y_train, test_size=0.111, stratify=y_train, random_state=42
)
print(f"Split: Train={len(X_train)} Val={len(X_val)} Test={len(X_test)}")

# Verify zero leakage
train_set = set(X_train)
test_in_train = [q for q in X_test if q in train_set]
print(f"Test questions in train: {len(test_in_train)}/{len(X_test)} ({len(test_in_train)/len(X_test)*100:.2f}%)")
assert len(test_in_train) == 0, "LEAKAGE DETECTED!"

# ── 3. Evaluate deployed model ──────────────────────────────────────────
print(f"\nEvaluating deployed model on {len(X_test)} test cases...")
from sklearn.metrics import accuracy_score, f1_score, precision_score, recall_score
import numpy as np

y_pred = []
y_probs = []
y_true = []
latencies = []

for i, (text, true_label) in enumerate(zip(X_test, y_test)):
    t0 = time.time()
    result = service.predict(text)
    latency_ms = (time.time() - t0) * 1000
    latencies.append(latency_ms)

    # Map predicted group to label index
    try:
        pred_idx = le.transform([result["group"]])[0]
    except ValueError:
        # If group not in encoder (shouldn't happen), fallback
        pred_idx = le.transform([CLASS_LABELS[0]])[0]

    y_pred.append(pred_idx)
    y_true.append(true_label)
    y_probs.append(result["confidence"])

    if (i + 1) % 200 == 0:
        print(f"  Processed {i+1}/{len(X_test)}...")

# Metrics
acc = accuracy_score(y_true, y_pred)
macro_prec = precision_score(y_true, y_pred, average="macro", zero_division=0)
macro_rec = recall_score(y_true, y_pred, average="macro")
macro_f1 = f1_score(y_true, y_pred, average="macro")
weighted_f1 = f1_score(y_true, y_pred, average="weighted")
per_class_f1 = f1_score(y_true, y_pred, average=None)

print(f"\n{'='*60}")
print(f"OFFICIAL METRICS — Deployed ClinicalRoutingService")
print(f"{'='*60}")
print(f"  Accuracy:        {acc*100:.2f}%")
print(f"  Macro Precision: {macro_prec*100:.2f}%")
print(f"  Macro Recall:    {macro_rec*100:.2f}%")
print(f"  Macro F1:        {macro_f1*100:.2f}%  ← OFFICIAL")
print(f"  Weighted F1:     {weighted_f1*100:.2f}%")
print(f"  Latency:         {np.mean(latencies):.1f}ms (median={np.median(latencies):.1f}ms)")

# Per-class
print(f"\n  Per-class F1:")
for i in range(len(group_names)):
    print(f"    {le.classes_[i]:<25} F1={per_class_f1[i]*100:.2f}%")

# Confidence analysis
y_probs_arr = np.array(y_probs)
best_prob = y_probs_arr  # already the max
correct = np.array(y_true) == np.array(y_pred)

# Recalculate confidence per sample correctly
correct_by_sample = []
conf_by_sample = []
for i in range(len(X_test)):
    correct_by_sample.append(int(y_pred[i] == y_true[i]))
    conf_by_sample.append(y_probs[i])
correct_arr = np.array(correct_by_sample, dtype=bool)
conf_arr = np.array(conf_by_sample)

print(f"\n  Confidence calibration:")
for thresh in [0.3, 0.5, 0.7, 0.9]:
    sel = conf_arr >= thresh
    if sel.sum() > 0:
        acc_sel = correct_arr[sel].mean()
        print(f"    ≥{thresh}: coverage={sel.sum()/len(sel)*100:.0f}% accuracy={acc_sel*100:.2f}% (n={sel.sum()})")

# ── 4. SHA256 checksums ─────────────────────────────────────────────────
model_dir = BASE / "models" / "routing_classifier"
checksums = {}
for fname in ["classifier_head.pt", "bert_weights.pt", "label_encoder.pkl"]:
    path = model_dir / fname
    if path.exists():
        h = hashlib.sha256()
        h.update(path.read_bytes())
        checksums[fname] = h.hexdigest()
    else:
        checksums[fname] = "NOT_FOUND"

# ── 5. Save authoritative metrics ───────────────────────────────────────
official = {
    "task": "Phân luồng lâm sàng 15 nhóm (Clinical Routing)",
    "model": "ViHealthBERT fine-tuned (demdecuong/vihealthbert-base-syllable)",
    "deployed_inference_path": "services/clinical_routing.py → ClinicalRoutingService.predict()",
    "evaluation_timestamp": time.strftime("%Y-%m-%d %H:%M:%S UTC", time.gmtime()),
    "dataset": {
        "source": "PB3002/ViMedical_Disease (HuggingFace)",
        "total_original": 12060,
        "after_dedup": len(texts),
        "duplicates_removed": dedup_count,
        "test_split_ratio": 0.1,
        "val_split_ratio": 0.111,  # 0.1 of remaining 0.9 = 0.111
        "random_seed": 42,
        "train_count": len(X_train),
        "val_count": len(X_val),
        "test_count": len(X_test),
        "n_groups": len(group_names),
        "groups": list(group_names),
        "zero_leakage_verified": len(test_in_train) == 0,
    },
    "model_artifacts": {
        "classifier_head.pt": {
            "path": str(model_dir / "classifier_head.pt"),
            "size_bytes": (model_dir / "classifier_head.pt").stat().st_size,
            "sha256": checksums["classifier_head.pt"],
        },
        "bert_weights.pt": {
            "path": str(model_dir / "bert_weights.pt"),
            "size_bytes": (model_dir / "bert_weights.pt").stat().st_size,
            "sha256": checksums["bert_weights.pt"],
        },
        "label_encoder.pkl": {
            "path": str(model_dir / "label_encoder.pkl"),
            "size_bytes": (model_dir / "label_encoder.pkl").stat().st_size,
            "sha256": checksums["label_encoder.pkl"],
        },
    },
    "metrics": {
        "Accuracy": round(acc, 4),
        "Macro_Precision": round(macro_prec, 4),
        "Macro_Recall": round(macro_rec, 4),
        "Macro_F1": round(macro_f1, 4),
        "Weighted_F1": round(weighted_f1, 4),
        "mean_latency_ms": round(float(np.mean(latencies)), 1),
        "median_latency_ms": round(float(np.median(latencies)), 1),
    },
    "per_class": {},
    "confidence_calibration": {},
}

for i in range(len(group_names)):
    official["per_class"][le.classes_[i]] = {
        "F1": round(float(per_class_f1[i]), 4),
        "support": int(np.sum(np.array(y_true) == i)),
    }

for thresh in [0.3, 0.5, 0.7, 0.9]:
    sel = conf_arr >= thresh
    if sel.sum() > 0:
        official["confidence_calibration"][str(thresh)] = {
            "coverage": round(float(sel.sum() / len(sel)), 4),
            "accuracy": round(float(correct_arr[sel].mean()), 4),
            "n_selected": int(sel.sum()),
        }

output_path = BASE / "results" / "clinical_routing_official_metrics.json"
output_path.parent.mkdir(parents=True, exist_ok=True)
with open(output_path, "w", encoding="utf-8") as f:
    json.dump(official, f, ensure_ascii=False, indent=2)
print(f"\n  Official metrics saved to {output_path}")

# ── 6. Summary ──────────────────────────────────────────────────────────
print(f"\n{'='*60}")
print(f"DEPLOYMENT VALIDATION SUMMARY")
print(f"{'='*60}")
print(f"  Official Macro F1: {macro_f1*100:.2f}%")
print(f"  Prior GPU run (test_acc=0.687, test_f1=0.679): 67.91%")
print(f"  Prior frozen-head run (test_f1=0.36): IGNORED (wrong pipeline)")
print(f"  Deployed model via ClinicalRoutingService: {macro_f1*100:.2f}%")
print(f"  Match status: {'MATCH within margin' if abs(macro_f1 - 0.6791) < 0.01 else 'MISMATCH'}")
print(f"  Leakage: {len(test_in_train)} test questions in train — {'CLEAN' if len(test_in_train)==0 else 'LEAK!'}")
print(f"  Inference path: ClinicalRoutingService.predict()")
print(f"  SHA256 recorded for all model artifacts")
print(f"\n{'='*60}")
