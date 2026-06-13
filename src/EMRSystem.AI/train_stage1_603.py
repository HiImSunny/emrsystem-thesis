"""
train_stage1_603.py
===================
Standalone training script for Stage 1: ViHealthBERT disease classifier (603 classes).

Downloads the ViMedical dataset from HuggingFace, fine-tunes ViHealthBERT
for 603-class disease classification, and saves model artifacts.

Usage
-----
    python train_stage1_603.py                          # Full 603-class training
    python train_stage1_603.py --max_classes 3           # Quick test with 3 classes
    python train_stage1_603.py --epochs 1 --batch_size 8  # Minimal training
    python train_stage1_603.py --help                     # Show all options

Output artifacts (in --output_dir):
    model.safetensors / pytorch_model.bin    - trained weights
    config.json                              - model configuration
    tokenizer_config.json / tokenizer.json   - tokenizer files
    label_encoder.pkl                        - sklearn LabelEncoder
    label_classes.txt                        - list of disease names (one per line)
    all_results.json                         - evaluation metrics
    training_metadata.json                   - training parameters & stats
"""

import argparse
import json
import time
import warnings
from datetime import datetime
from pathlib import Path

import numpy as np
import torch
from datasets import Dataset, load_dataset
from sklearn.metrics import (
    accuracy_score,
    f1_score,
    precision_score,
    recall_score,
)
from sklearn.preprocessing import LabelEncoder
from transformers import (
    AutoModelForSequenceClassification,
    AutoTokenizer,
    EarlyStoppingCallback,
    Trainer,
    TrainingArguments,
    set_seed,
)

warnings.filterwarnings("ignore")

# ──────────────────────────────────────────────────────────────────────
# Constants
# ──────────────────────────────────────────────────────────────────────
MODEL_NAME = "demdecuong/vihealthbert-base-syllable"
RANDOM_SEED = 42

# ──────────────────────────────────────────────────────────────────────
# Argument parsing
# ──────────────────────────────────────────────────────────────────────


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(
        description="Train ViHealthBERT for 603-class disease classification "
        "on the ViMedical dataset.",
        formatter_class=argparse.ArgumentDefaultsHelpFormatter,
    )

    # Hyperparameters
    parser.add_argument(
        "--epochs",
        type=int,
        default=5,
        help="Number of training epochs.",
    )
    parser.add_argument(
        "--batch_size",
        type=int,
        default=16,
        help="Per-device training and evaluation batch size.",
    )
    parser.add_argument(
        "--learning_rate",
        type=float,
        default=2e-5,
        help="Peak learning rate.",
    )
    parser.add_argument(
        "--max_seq_length",
        type=int,
        default=128,
        help="Maximum token sequence length.",
    )
    parser.add_argument(
        "--weight_decay",
        type=float,
        default=0.01,
        help="Weight decay for AdamW optimizer.",
    )
    parser.add_argument(
        "--warmup_steps",
        type=int,
        default=50,
        help="Number of linear warmup steps.",
    )
    parser.add_argument(
        "--fp16",
        action="store_true",
        default=False,
        help="Enable mixed-precision (fp16) training (recommended on GPU).",
    )
    parser.add_argument(
        "--patience",
        type=int,
        default=3,
        help="Early stopping patience (number of epochs).",
    )

    # Data & output
    parser.add_argument(
        "--output_dir",
        type=str,
        default="models/stage1_603",
        help="Directory to save model checkpoints and artifacts.",
    )
    parser.add_argument(
        "--max_classes",
        type=int,
        default=None,
        help="If set, limit to the first N disease classes for quick testing.",
    )
    parser.add_argument(
        "--resume_from_checkpoint",
        type=str,
        default=None,
        help="Path to a checkpoint directory to resume training from.",
    )

    return parser.parse_args()


# ──────────────────────────────────────────────────────────────────────
# Data loading
# ──────────────────────────────────────────────────────────────────────


def load_vimedical_data(max_classes: int | None = None):
    """
    Load the ViMedical dataset from HuggingFace.

    Returns
    -------
    texts : list[str]
        Clinical question / symptom descriptions.
    labels_raw : list[str]
        Corresponding disease names (strings).
    unique_diseases : list[str]
        Sorted list of unique disease names (limited if max_classes is set).
    """
    print("\n" + "=" * 70)
    print("STEP 1: Loading ViMedical dataset from HuggingFace")
    print("=" * 70)

    dataset = load_dataset("PB3002/ViMedical_Disease", split="train")
    print(f"  Total samples loaded: {len(dataset)}")

    texts = dataset["Question"]
    diseases = dataset["Disease"]

    # Get sorted unique diseases
    unique_diseases = sorted(set(diseases))
    print(f"  Unique disease classes: {len(unique_diseases)}")

    if max_classes is not None and max_classes > 0:
        max_classes = min(max_classes, len(unique_diseases))
        selected_diseases = set(unique_diseases[:max_classes])
        print(f"  Limiting to first {max_classes} classes for quick test.")

        # Filter samples to only selected diseases
        filtered_texts = []
        filtered_labels = []
        for t, d in zip(texts, diseases):
            if d in selected_diseases:
                filtered_texts.append(t)
                filtered_labels.append(d)

        texts = filtered_texts
        diseases = filtered_labels
        unique_diseases = unique_diseases[:max_classes]

        print(f"  Filtered to {len(texts)} samples across {len(unique_diseases)} classes.")
    else:
        print(f"  Using all {len(unique_diseases)} classes.")

    # Quick distribution check
    from collections import Counter

    counts = Counter(diseases)
    print(f"  Samples per class: min={min(counts.values())}, max={max(counts.values())}")

    return texts, diseases, unique_diseases


# ──────────────────────────────────────────────────────────────────────
# Train / test split (stratified)
# ──────────────────────────────────────────────────────────────────────


def stratified_split(texts, labels, unique_diseases, test_ratio=0.2, seed=RANDOM_SEED):
    """
    Perform stratified train/test split preserving class distribution.
    Since each disease has exactly 20 samples, we take 16 train / 4 test per class.
    """
    np.random.seed(seed)
    disease_to_idx = {d: i for i, d in enumerate(unique_diseases)}
    label_indices = [disease_to_idx[label] for label in labels]

    train_idx, test_idx = [], []
    for cls_idx in range(len(unique_diseases)):
        indices = [i for i, li in enumerate(label_indices) if li == cls_idx]
        np.random.shuffle(indices)
        split_point = int(len(indices) * (1 - test_ratio))
        train_idx.extend(indices[:split_point])
        test_idx.extend(indices[split_point:])

    train_texts = [texts[i] for i in train_idx]
    test_texts = [texts[i] for i in test_idx]
    train_labels = [labels[i] for i in train_idx]
    test_labels = [labels[i] for i in test_idx]

    print(f"\n  Train: {len(train_texts)} | Test: {len(test_texts)}")

    return train_texts, test_texts, train_labels, test_labels


# ──────────────────────────────────────────────────────────────────────
# Metrics computation
# ──────────────────────────────────────────────────────────────────────


def compute_metrics_fn(eval_pred, num_classes: int):
    """Compute accuracy, macro-F1, weighted-F1, precision, recall, and top-3 accuracy."""
    logits, labels = eval_pred
    predictions = np.argmax(logits, axis=-1)

    # Top-3 accuracy
    top3_preds = np.argsort(logits, axis=-1)[:, -3:][:, ::-1]
    top3_accuracy = np.mean([labels[i] in top3_preds[i] for i in range(len(labels))])

    # Standard metrics
    accuracy = accuracy_score(labels, predictions)
    f1_macro = f1_score(labels, predictions, average="macro", zero_division=0)
    f1_weighted = f1_score(labels, predictions, average="weighted", zero_division=0)
    precision_macro = precision_score(labels, predictions, average="macro", zero_division=0)
    recall_macro = recall_score(labels, predictions, average="macro", zero_division=0)

    return {
        "accuracy": float(accuracy),
        "f1_macro": float(f1_macro),
        "f1_weighted": float(f1_weighted),
        "precision_macro": float(precision_macro),
        "recall_macro": float(recall_macro),
        "top3_accuracy": float(top3_accuracy),
    }


# ──────────────────────────────────────────────────────────────────────
# Main training function
# ──────────────────────────────────────────────────────────────────────


def main():
    args = parse_args()

    print("=" * 70)
    print("ViHealthBERT - 603-Class Disease Classifier (Stage 1)")
    print(f"  Platform: {'Lightning.ai GPU' if torch.cuda.is_available() else 'Local CPU'}")
    print(f"  PyTorch: {torch.__version__}")
    print(f"  CUDA available: {torch.cuda.is_available()}")
    print(f"  Timestamp: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}")
    print("=" * 70)

    device = "cuda" if torch.cuda.is_available() else "cpu"
    if device == "cuda":
        print(f"  GPU: {torch.cuda.get_device_name(0)}")
        vram_gb = torch.cuda.get_device_properties(0).total_memory / 1024**3
        print(f"  VRAM: {vram_gb:.1f} GB")

    set_seed(RANDOM_SEED)

    # ── Step 1: Load data ──────────────────────────────────────────
    texts, raw_labels, unique_diseases = load_vimedical_data(args.max_classes)
    num_classes = len(unique_diseases)
    print(f"\n  Final number of classes: {num_classes}")

    # ── Step 2: Stratified split ──────────────────────────────────
    print("\n" + "=" * 70)
    print("STEP 2: Splitting data (80/20 stratified)")
    print("=" * 70)

    train_texts, test_texts, train_labels_raw, test_labels_raw = stratified_split(
        texts, raw_labels, unique_diseases, test_ratio=0.2
    )

    # ── Step 3: Encode labels ─────────────────────────────────────
    print("\n" + "=" * 70)
    print("STEP 3: Encoding labels")
    print("=" * 70)

    label_encoder = LabelEncoder()
    all_labels_for_fit = train_labels_raw + test_labels_raw
    label_encoder.fit(all_labels_for_fit)

    train_labels = label_encoder.transform(train_labels_raw)
    test_labels = label_encoder.transform(test_labels_raw)

    print(f"  Label encoder fitted: {len(label_encoder.classes_)} classes")

    # ── Step 4: Load tokenizer & model ────────────────────────────
    print("\n" + "=" * 70)
    print("STEP 4: Loading ViHealthBERT tokenizer and model")
    print("=" * 70)

    print(f"  Loading tokenizer: {MODEL_NAME}")
    tokenizer = AutoTokenizer.from_pretrained(MODEL_NAME)
    print(f"  Vocab size: {len(tokenizer)}")

    print(f"  Loading model with {num_classes} classes...")
    model = AutoModelForSequenceClassification.from_pretrained(
        MODEL_NAME,
        num_labels=num_classes,
        ignore_mismatched_sizes=True,
    )
    total_params = sum(p.numel() for p in model.parameters())
    trainable_params = sum(p.numel() for p in model.parameters() if p.requires_grad)
    print(f"  Parameters: {total_params:,} total | {trainable_params:,} trainable")

    # ── Step 5: Tokenize ──────────────────────────────────────────
    print("\n" + "=" * 70)
    print("STEP 5: Tokenizing dataset")
    print("=" * 70)

    def tokenize_fn(examples):
        return tokenizer(
            examples["text"],
            padding="max_length",
            truncation=True,
            max_length=args.max_seq_length,
        )

    train_dataset = Dataset.from_dict({"text": train_texts, "label": train_labels})
    test_dataset = Dataset.from_dict({"text": test_texts, "label": test_labels})

    train_tokenized = train_dataset.map(tokenize_fn, batched=True)
    test_tokenized = test_dataset.map(tokenize_fn, batched=True)

    train_tokenized = train_tokenized.remove_columns(["text"])
    test_tokenized = test_tokenized.remove_columns(["text"])

    print(f"  Train: {len(train_tokenized)} | Test: {len(test_tokenized)}")

    # ── Step 6: Set up training arguments ────────────────────────
    print("\n" + "=" * 70)
    print("STEP 6: Setting up training")
    print("=" * 70)

    output_dir = Path(args.output_dir)
    output_dir.mkdir(parents=True, exist_ok=True)
    print(f"  Output directory: {output_dir.resolve()}")

    training_args = TrainingArguments(
        output_dir=str(output_dir),
        eval_strategy="epoch",
        save_strategy="epoch",
        learning_rate=args.learning_rate,
        per_device_train_batch_size=args.batch_size,
        per_device_eval_batch_size=args.batch_size,
        num_train_epochs=args.epochs,
        weight_decay=args.weight_decay,
        warmup_steps=args.warmup_steps,
        fp16=args.fp16 and device == "cuda",
        load_best_model_at_end=True,
        metric_for_best_model="accuracy",
        greater_is_better=True,
        logging_steps=10,
        save_total_limit=2,
        report_to="none",
        dataloader_num_workers=2,
        seed=RANDOM_SEED,
        remove_unused_columns=True,
    )

    print(f"  Epochs: {args.epochs}")
    print(f"  Batch size: {args.batch_size}")
    print(f"  Learning rate: {args.learning_rate}")
    print(f"  Max seq length: {args.max_seq_length}")
    print(f"  FP16: {args.fp16 and device == 'cuda'}")
    print(f"  Early stopping patience: {args.patience}")

    # ── Step 7: Trainer ───────────────────────────────────────────
    print("\n" + "=" * 70)
    print("STEP 7: Initializing Trainer")
    print("=" * 70)

    def compute_metrics(eval_pred):
        return compute_metrics_fn(eval_pred, num_classes)

    trainer = Trainer(
        model=model,
        args=training_args,
        train_dataset=train_tokenized,
        eval_dataset=test_tokenized,
        compute_metrics=compute_metrics,
        callbacks=[EarlyStoppingCallback(early_stopping_patience=args.patience)],
    )

    # ── Step 7b: Resume from checkpoint if specified ────────────
    if args.resume_from_checkpoint:
        print(f"\n  Resuming from checkpoint: {args.resume_from_checkpoint}")

    # ── Step 8: Train ─────────────────────────────────────────────
    print("\n" + "=" * 70)
    print("STEP 8: Training")
    print("=" * 70)
    train_start = time.time()

    train_result = trainer.train(resume_from_checkpoint=args.resume_from_checkpoint)
    train_elapsed = time.time() - train_start
    train_loss = float(train_result.training_loss)

    print(f"\n  Training completed in {train_elapsed:.1f}s ({train_elapsed / 60:.2f} min)")
    print(f"  Training loss: {train_loss:.4f}")

    # ── Step 9: Evaluate ──────────────────────────────────────────
    print("\n" + "=" * 70)
    print("STEP 9: Evaluation")
    print("=" * 70)

    eval_results = trainer.evaluate()
    print("\n  Evaluation results:")
    for key, value in eval_results.items():
        if isinstance(value, float):
            print(f"    {key}: {value:.4f}")
        else:
            print(f"    {key}: {value}")

    # Compute extended metrics
    print("\n  Computing extended metrics...")
    predictions = trainer.predict(test_tokenized)
    y_pred = np.argmax(predictions.predictions, axis=-1)
    y_true = predictions.label_ids

    accuracy = accuracy_score(y_true, y_pred)
    f1_macro = f1_score(y_true, y_pred, average="macro", zero_division=0)
    f1_weighted = f1_score(y_true, y_pred, average="weighted", zero_division=0)
    precision_macro = precision_score(y_true, y_pred, average="macro", zero_division=0)
    recall_macro = recall_score(y_true, y_pred, average="macro", zero_division=0)

    # Top-k accuracy
    top1_acc = accuracy
    top3_preds = np.argsort(predictions.predictions, axis=-1)[:, -3:][:, ::-1]
    top3_acc = np.mean([y_true[i] in top3_preds[i] for i in range(len(y_true))])
    top5_preds = np.argsort(predictions.predictions, axis=-1)[:, -5:][:, ::-1]
    top5_acc = np.mean([y_true[i] in top5_preds[i] for i in range(len(y_true))])

    print("\n  +----------------------+----------+")
    print("  | Metric               | Value    |")
    print("  +----------------------+----------+")
    print(f"  | Accuracy (Top-1)     | {top1_acc:.4f}   |")
    print(f"  | Top-3 Accuracy       | {top3_acc:.4f}   |")
    print(f"  | Top-5 Accuracy       | {top5_acc:.4f}   |")
    print(f"  | Macro F1             | {f1_macro:.4f}   |")
    print(f"  | Weighted F1          | {f1_weighted:.4f}   |")
    print(f"  | Precision (macro)    | {precision_macro:.4f}   |")
    print(f"  | Recall (macro)       | {recall_macro:.4f}   |")
    print("  +----------------------+----------+")

    # ── Step 10: Save artifacts ───────────────────────────────────
    print("\n" + "=" * 70)
    print("STEP 10: Saving artifacts")
    print("=" * 70)

    # Model weights & config
    trainer.save_model(str(output_dir))
    tokenizer.save_pretrained(str(output_dir))
    print(f"  Model saved to: {output_dir}")

    # Label encoder
    import joblib
    joblib.dump(label_encoder, output_dir / "label_encoder.pkl")
    print("  Label encoder saved: label_encoder.pkl")

    # Label classes (one per line)
    with open(output_dir / "label_classes.txt", "w", encoding="utf-8") as f:
        for cls_name in unique_diseases:
            f.write(f"{cls_name}\n")
    print(f"  Label classes saved: label_classes.txt ({len(unique_diseases)} classes)")

    # all_results.json
    all_results = {
        "model_name": "ViHealthBERT",
        "hf_model_name": MODEL_NAME,
        "num_classes": num_classes,
        "num_train_samples": len(train_texts),
        "num_test_samples": len(test_texts),
        "accuracy": float(accuracy),
        "top3_accuracy": float(top3_acc),
        "top5_accuracy": float(top5_acc),
        "f1_macro": float(f1_macro),
        "f1_weighted": float(f1_weighted),
        "precision_macro": float(precision_macro),
        "recall_macro": float(recall_macro),
        "training_loss": float(train_loss),
        "training_time_seconds": round(train_elapsed, 1),
        "training_time_minutes": round(train_elapsed / 60, 2),
        "hyperparameters": {
            "epochs": args.epochs,
            "batch_size": args.batch_size,
            "learning_rate": args.learning_rate,
            "max_seq_length": args.max_seq_length,
            "weight_decay": args.weight_decay,
            "warmup_steps": args.warmup_steps,
            "fp16": args.fp16,
            "patience": args.patience,
            "max_classes": args.max_classes,
            "random_seed": RANDOM_SEED,
        },
        "device": device,
        "gpu_name": torch.cuda.get_device_name(0) if device == "cuda" else None,
        "timestamp": datetime.now().isoformat(),
    }

    with open(output_dir / "all_results.json", "w", encoding="utf-8") as f:
        json.dump(all_results, f, indent=2, ensure_ascii=False)
    print("  Metrics saved: all_results.json")

    # training_metadata.json
    metadata = dict(all_results)
    metadata["classes"] = unique_diseases
    with open(output_dir / "training_metadata.json", "w", encoding="utf-8") as f:
        json.dump(metadata, f, indent=2, ensure_ascii=False)
    print("  Metadata saved: training_metadata.json")

    # ── Summary ───────────────────────────────────────────────────
    print("\n" + "=" * 70)
    print("TRAINING COMPLETE!")
    print("=" * 70)
    print(f"\n  Output directory: {output_dir.resolve()}")
    print("  Saved files:")
    for fp in sorted(output_dir.iterdir()):
        if fp.is_file():
            size_mb = fp.stat().st_size / (1024 * 1024)
            print(f"    {fp.name} ({size_mb:.2f} MB)")
    print()

    # Save a simple marker file so tests know this is a valid output
    (output_dir / ".TRAINING_COMPLETE").write_text(
        f"Training completed at {datetime.now().isoformat()}"
    )


# ──────────────────────────────────────────────────────────────────────
# Entry point
# ──────────────────────────────────────────────────────────────────────

if __name__ == "__main__":
    main()
