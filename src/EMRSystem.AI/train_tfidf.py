"""
Train TF-IDF + LogisticRegression baseline on icd10-clinical-notes dataset.
Loads training data, vectorizes text with TF-IDF, trains a LogisticRegression
classifier directly on ICD-10 code strings, saves to models/tfidf_classifier.pkl.
"""

import json
import os
import warnings
from pathlib import Path

warnings.filterwarnings("ignore")

import joblib
import numpy as np
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression
from sklearn.preprocessing import LabelEncoder
from sklearn.pipeline import Pipeline

BASE_DIR = Path(__file__).resolve().parent
DATA_DIR = BASE_DIR / "data" / "icd10-clinical"
MODELS_DIR = BASE_DIR / "models"

os.makedirs(MODELS_DIR, exist_ok=True)

print("=" * 60)
print("TF-IDF + LogisticRegression Training")
print("=" * 60)

# Step 1: Load dataset
print("\n" + "=" * 60)
print("Step 1: Loading dataset...")
print("=" * 60)

with open(DATA_DIR / "train.jsonl", "r", encoding="utf-8") as f:
    train_raw = [json.loads(line) for line in f]

with open(DATA_DIR / "test.jsonl", "r", encoding="utf-8") as f:
    test_raw = [json.loads(line) for line in f]

print(f"  Train entries: {len(train_raw)}")
print(f"  Test entries:  {len(test_raw)}")

# Step 2: Prepare text and labels (same make_text as other training scripts)
print("\n" + "=" * 60)
print("Step 2: Preparing text and labels...")
print("=" * 60)


def make_text(entry):
    name = entry.get("name", "").strip()
    note = entry.get("journal_note", "").strip()
    if name and note:
        return f"{name}. {note}"
    return name or note or ""


train_texts = [make_text(e) for e in train_raw]
train_codes = [e["code"] for e in train_raw]

test_texts = [make_text(e) for e in test_raw]
test_codes = [e["code"] for e in test_raw]

all_codes = sorted(set(train_codes + test_codes))
num_classes = len(all_codes)
print(f"  Unique ICD-10 codes: {num_classes}")

# Fit label encoder on ALL codes (train + test) for evaluation comparison
label_encoder = LabelEncoder()
label_encoder.fit(all_codes)
train_labels_encoded = label_encoder.transform(train_codes)
test_labels_encoded = label_encoder.transform(test_codes)

# Step 3: Build TF-IDF + LogisticRegression pipeline
print("\n" + "=" * 60)
print("Step 3: Building TF-IDF + LogisticRegression Pipeline...")
print("=" * 60)

# Hyperparameters for TF-IDF
tfidf_params = {
    "max_features": 5000,
    "ngram_range": (1, 3),
    "sublinear_tf": True,
    "min_df": 2,
    "max_df": 0.95,
}

# Hyperparameters for LogisticRegression
lr_params = {
    "C": 1.0,
    "solver": "lbfgs",
    "max_iter": 1000,
    "random_state": 42,
}

print(f"  TF-IDF params: {tfidf_params}")
print(f"  LogisticRegression params: {lr_params}")

# Train directly on ICD-10 code strings so the predict() output is human-readable
pipeline = Pipeline([
    ("tfidf", TfidfVectorizer(**tfidf_params)),
    ("clf", LogisticRegression(**lr_params)),
])

# Step 4: Train
print("\n" + "=" * 60)
print("Step 4: Training...")
print("=" * 60)

pipeline.fit(train_texts, train_codes)

print(f"  Training completed!")
print(f"  TF-IDF vocabulary size: {len(pipeline.named_steps['tfidf'].vocabulary_)}")
print(f"  Number of classes: {len(pipeline.named_steps['clf'].classes_)}")

# Step 5: Evaluate
print("\n" + "=" * 60)
print("Step 5: Evaluating...")
print("=" * 60)

train_preds = pipeline.predict(train_texts)
train_accuracy = (train_preds == np.array(train_codes)).mean()

test_preds = pipeline.predict(test_texts)

# For test accuracy, only count samples whose ground-truth code was seen during training
train_code_set = set(train_codes)
seen_mask = np.array([c in train_code_set for c in test_codes])
seen_test_preds = test_preds[seen_mask]
seen_test_codes = [c for i, c in enumerate(test_codes) if seen_mask[i]]

if len(seen_test_codes) > 0:
    seen_accuracy = (seen_test_preds == np.array(seen_test_codes)).mean()
else:
    seen_accuracy = 0.0

# Overall accuracy (including codes not in training set)
overall_accuracy = (test_preds == np.array(test_codes)).mean()

print(f"  Train accuracy: {train_accuracy:.4f} ({train_accuracy * 100:.2f}%)")
print(f"  Test accuracy (overall): {overall_accuracy:.4f} ({overall_accuracy * 100:.2f}%)")
print(f"  Test accuracy (seen codes only): {seen_accuracy:.4f} ({seen_accuracy * 100:.2f}%)")
print(f"  Test samples with unseen codes: {len(test_codes) - len(seen_test_codes)}/{len(test_codes)}")

# Print per-sample results
print("\n  Per-sample predictions:")
for i in range(min(len(test_codes), 17)):
    match = "OK" if test_preds[i] == test_codes[i] else "NO"
    unseen = "" if test_codes[i] in train_code_set else " (unseen)"
    print(f"    [{i}] pred={test_preds[i]:<6} actual={test_codes[i]:<6} {match}{unseen}")

# Step 6: Save model
print("\n" + "=" * 60)
print("Step 6: Saving model...")
print("=" * 60)

model_path = MODELS_DIR / "tfidf_classifier.pkl"
joblib.dump(pipeline, model_path)
print(f"  Model saved to: {model_path}")
model_size_kb = model_path.stat().st_size / 1024
print(f"  Model size: {model_size_kb:.1f} KB")

# Step 7: Save training metadata
print("\n" + "=" * 60)
print("Step 7: Saving training metadata...")
print("=" * 60)

metadata = {
    "model_type": "TF-IDF + LogisticRegression",
    "num_classes": int(num_classes),
    "classes": sorted(set(train_codes)),
    "train_samples": int(len(train_raw)),
    "test_samples": int(len(test_raw)),
    "tfidf_vocab_size": len(pipeline.named_steps["tfidf"].vocabulary_),
    "train_accuracy": float(round(float(train_accuracy), 4)),
    "test_accuracy_overall": float(round(float(overall_accuracy), 4)),
    "test_accuracy_seen_codes": float(round(float(seen_accuracy), 4)),
    "hyperparameters": {
        "tfidf": tfidf_params,
        "logistic_regression": lr_params,
    },
}

metadata_path = MODELS_DIR / "tfidf_metadata.json"
with open(metadata_path, "w", encoding="utf-8") as f:
    json.dump(metadata, f, indent=2, ensure_ascii=False)
print(f"  Training metadata saved to: {metadata_path}")

print("\n" + "=" * 60)
print("TF-IDF TRAINING COMPLETE!")
print("=" * 60)
print(f"  Model: {model_path}")
print(f"  Metadata: {metadata_path}")
