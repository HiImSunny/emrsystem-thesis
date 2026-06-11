"""
Train ViHealthBERT on icd10-clinical-notes dataset.
Loads ViHealthBERT from Hugging Face, adds classification head (53 classes),
finetunes on training data, saves to models/vihealthbert_model/.
"""

import json
import os
import warnings
from pathlib import Path

warnings.filterwarnings("ignore")

import numpy as np
import torch
from transformers import (
    AutoTokenizer,
    AutoModelForSequenceClassification,
    TrainingArguments,
    Trainer,
    EarlyStoppingCallback,
    set_seed,
)
from datasets import Dataset
from sklearn.preprocessing import LabelEncoder
import joblib

BASE_DIR = Path(__file__).resolve().parent
DATA_DIR = BASE_DIR / "data" / "icd10-clinical"
MODELS_DIR = BASE_DIR / "models"
VIHEALTHBERT_DIR = MODELS_DIR / "vihealthbert_model"

os.makedirs(VIHEALTHBERT_DIR, exist_ok=True)

print("=" * 60)
print("ViHealthBERT Training")
print("=" * 60)
print(f"PyTorch version: {torch.__version__}")
print(f"CUDA available: {torch.cuda.is_available()}")
device = "cuda" if torch.cuda.is_available() else "cpu"
print(f"Using device: {device}")
print()

# Step 1: Load dataset
print("=" * 60)
print("Step 1: Loading dataset...")
print("=" * 60)

with open(DATA_DIR / "train.jsonl", "r", encoding="utf-8") as f:
    train_raw = [json.loads(line) for line in f]

with open(DATA_DIR / "test.jsonl", "r", encoding="utf-8") as f:
    test_raw = [json.loads(line) for line in f]

print(f"  Train entries: {len(train_raw)}")
print(f"  Test entries:  {len(test_raw)}")

# Step 2: Create text + labels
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
num_labels = len(all_codes)
print(f"  Unique ICD-10 codes: {num_labels}")

label_encoder = LabelEncoder()
label_encoder.fit(all_codes)
train_labels = label_encoder.transform(train_codes)
test_labels = label_encoder.transform(test_codes)

joblib.dump(label_encoder, VIHEALTHBERT_DIR / "label_encoder.pkl")
print(f"  Label encoder saved")

code_to_idx = {code: int(idx) for idx, code in enumerate(all_codes)}
with open(VIHEALTHBERT_DIR / "code_mapping.json", "w", encoding="utf-8") as f:
    json.dump(code_to_idx, f, indent=2)

# Step 3: Load tokenizer and model
print("\n" + "=" * 60)
print("Step 3: Loading ViHealthBERT tokenizer and model...")
print("=" * 60)

MODEL_NAME = "demdecuong/vihealthbert-base-word"

tokenizer = AutoTokenizer.from_pretrained(MODEL_NAME)
print(f"  Tokenizer loaded. Vocab size: {len(tokenizer)}")

model = AutoModelForSequenceClassification.from_pretrained(
    MODEL_NAME, num_labels=num_labels, ignore_mismatched_sizes=True,
)
print(f"  Model loaded successfully.")

# Step 4: Tokenize dataset
print("\n" + "=" * 60)
print("Step 4: Tokenizing dataset...")
print("=" * 60)


def tokenize_function(examples):
    return tokenizer(
        examples["text"], padding="max_length", truncation=True, max_length=128,
    )


train_dataset = Dataset.from_dict({"text": train_texts, "label": train_labels})
test_dataset = Dataset.from_dict({"text": test_texts, "label": test_labels})

train_tokenized = train_dataset.map(tokenize_function, batched=True)
test_tokenized = test_dataset.map(tokenize_function, batched=True)

train_tokenized = train_tokenized.remove_columns(["text"])
test_tokenized = test_tokenized.remove_columns(["text"])

print(f"  Train tokenized: {len(train_tokenized)}")
print(f"  Test tokenized:  {len(test_tokenized)}")

# Step 5: Set up training
print("\n" + "=" * 60)
print("Step 5: Setting up training...")
print("=" * 60)

set_seed(42)

training_args = TrainingArguments(
    output_dir=str(VIHEALTHBERT_DIR),
    eval_strategy="epoch",
    save_strategy="epoch",
    learning_rate=2e-5,
    per_device_train_batch_size=8,
    per_device_eval_batch_size=8,
    num_train_epochs=30,
    weight_decay=0.01,
    load_best_model_at_end=True,
    metric_for_best_model="accuracy",
    logging_steps=10,
    save_total_limit=2,
    report_to="none",
    warmup_steps=50,
    fp16=False,
)


def compute_metrics(eval_pred):
    logits, labels = eval_pred
    predictions = np.argmax(logits, axis=-1)
    accuracy = (predictions == labels).mean()
    return {"accuracy": accuracy}


trainer = Trainer(
    model=model,
    args=training_args,
    train_dataset=train_tokenized,
    eval_dataset=test_tokenized,
    compute_metrics=compute_metrics,
    callbacks=[EarlyStoppingCallback(early_stopping_patience=5)],
)

# Step 6: Train
print("\n" + "=" * 60)
print("Step 6: Training...")
print("=" * 60)

train_result = trainer.train()
print(f"\n  Training completed!")
print(f"  Global step: {train_result.global_step}")
print(f"  Training loss: {train_result.training_loss:.4f}")

# Step 7: Evaluate
print("\n" + "=" * 60)
print("Step 7: Evaluating...")
print("=" * 60)

eval_results = trainer.evaluate()
print(f"\n  Evaluation results:")
for key, value in eval_results.items():
    if isinstance(value, float):
        print(f"    {key}: {value:.4f}")
    else:
        print(f"    {key}: {value}")

# Step 8: Save model
print("\n" + "=" * 60)
print("Step 8: Saving model...")
print("=" * 60)

trainer.save_model(str(VIHEALTHBERT_DIR))
tokenizer.save_pretrained(str(VIHEALTHBERT_DIR))
print(f"  Model saved to: {VIHEALTHBERT_DIR}")

print(f"\n  Saved files:")
for f in sorted(VIHEALTHBERT_DIR.iterdir()):
    if f.is_file():
        size_kb = f.stat().st_size / 1024
        print(f"    {f.name} ({size_kb:.1f} KB)")

# Step 9: Save training metadata
print("\n" + "=" * 60)
print("Step 9: Saving training metadata...")
print("=" * 60)

metadata = {
    "model_name": MODEL_NAME,
    "num_classes": num_labels,
    "classes": all_codes,
    "train_samples": len(train_raw),
    "test_samples": len(test_raw),
    "training_loss": float(train_result.training_loss),
    "eval_metrics": {k: float(v) if isinstance(v, (int, float, np.floating)) else v for k, v in eval_results.items()},
    "hyperparameters": {
        "learning_rate": training_args.learning_rate,
        "batch_size": training_args.per_device_train_batch_size,
        "epochs": training_args.num_train_epochs,
        "max_seq_length": 128,
    },
}

with open(VIHEALTHBERT_DIR / "training_metadata.json", "w", encoding="utf-8") as f:
    json.dump(metadata, f, indent=2, ensure_ascii=False)
print(f"  Training metadata saved")

with open(VIHEALTHBERT_DIR / "label_classes.txt", "w", encoding="utf-8") as f:
    for code in all_codes:
        f.write(f"{code}\n")
print(f"  Label classes saved ({len(all_codes)} codes)")

print("\n" + "=" * 60)
print("TRAINING COMPLETE!")
print("=" * 60)
