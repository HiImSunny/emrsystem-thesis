"""
train_hierarchical.py - Hierarchical Training for ICD-10 Classification
=====================================================================

Level 1: ViHealthBERT 10-group classifier (ICD-10 chapter groups)
Level 2: 10 per-group disease classifiers (fine-grained disease prediction)

Pipeline:
  Level 1 (10 groups) -> predicts group
  Level 2 (per-group) -> predicts disease within predicted group

Usage (Lightning.ai Studio):
    1. pip install -r requirements_lightning.txt
    2. python train_hierarchical.py
    3. Download models/hierarchical/ folder

Saves to:
    models/hierarchical/level1_group/  (10-group classifier)
    models/hierarchical/level2_{group_name}/  (per-group classifiers)
    models/hierarchical/hierarchical_metadata.json  (overall summary)
"""

import json
import time
from collections import defaultdict
from datetime import datetime
from pathlib import Path

import numpy as np
import torch
from sklearn.metrics import accuracy_score, f1_score, classification_report
from sklearn.preprocessing import LabelEncoder
from transformers import (
    AutoModelForSequenceClassification,
    AutoTokenizer,
    EarlyStoppingCallback,
    Trainer,
    TrainingArguments,
    set_seed,
)
from datasets import Dataset, load_dataset

# ---------------------------------------------------------------------------
# Paths
# ---------------------------------------------------------------------------
BASE_DIR = Path(__file__).resolve().parent
DATA_DIR = BASE_DIR / "data"
MODELS_DIR = BASE_DIR / "models"
HIERARCHICAL_DIR = MODELS_DIR / "hierarchical"

# ---------------------------------------------------------------------------
# Constants
# ---------------------------------------------------------------------------

# Group name normalization: merge "Khác (Tiết niệu/...)" into "Khác"
GROUP_MERGE = {
    "Khác": "Khác",
    "Khác (Tiết niệu/Sinh dục/Da liễu/Chấn thương...)": "Khác",
}

# ViHealthBERT is the primary model specified in the architecture
MODEL_NAME = "demdecuong/vihealthbert-base-word"

# Training hyperparameters (from architecture.md: 5 epochs, batch_size=16, lr=2e-5)
LEARNING_RATE: float = 2e-5
PER_DEVICE_TRAIN_BATCH_SIZE: int = 16
PER_DEVICE_EVAL_BATCH_SIZE: int = 16
NUM_TRAIN_EPOCHS: int = 5
WEIGHT_DECAY: float = 0.01
WARMUP_STEPS: int = 100
MAX_SEQ_LENGTH: int = 128
FP16: bool = True
LOAD_BEST_MODEL_AT_END: bool = True
METRIC_FOR_BEST_MODEL: str = "accuracy"
GREATER_IS_BETTER: bool = True
LOGGING_STEPS: int = 50
SAVE_TOTAL_LIMIT: int = 1
REPORT_TO: str = "none"
DATALOADER_NUM_WORKERS: int = 2

set_seed(42)


# ---------------------------------------------------------------------------
# Data loading
# ---------------------------------------------------------------------------

def _load_group_mapping() -> dict[str, str]:
    """Load disease-to-group mapping from icd10_group_mapping.json.

    Returns
    -------
    dict[str, str]
        {disease_name: merged_group_name}
    """
    mapping_path = DATA_DIR / "icd10_group_mapping.json"
    if not mapping_path.exists():
        raise FileNotFoundError(
            f"Group mapping not found at {mapping_path}. "
            "Ensure icd10_group_mapping.json exists in data/."
        )
    raw = json.loads(mapping_path.read_text(encoding="utf-8"))
    # Normalize group names via GROUP_MERGE
    merged = {}
    for disease, group in raw.items():
        merged[disease] = GROUP_MERGE.get(group, group)
    return merged


def load_data(
    test_split: float = 0.2,
    max_samples: int | None = None,
) -> tuple[
    list[str],          # train texts
    list[str],          # train disease names
    list[str],          # train group labels
    list[str],          # test texts
    list[str],          # test disease names
    list[str],          # test group labels
    list[str],          # unique groups (sorted)
    dict[str, list[str]],  # group -> diseases mapping
]:
    """Load ViMedical dataset and map to hierarchical labels.

    Parameters
    ----------
    test_split : float
        Fraction of data to use for testing (default 0.2).
    max_samples : int | None
        Maximum number of samples to use (for quick testing).

    Returns
    -------
    tuple containing train/test splits, labels, groups, and group mapping.
    """
    print("=" * 70)
    print("Loading ViMedical_Disease dataset")
    print("=" * 70)

    # Load group mapping
    disease_to_group = _load_group_mapping()
    print(f"  Loaded {len(disease_to_group)} disease-to-group mappings")

    # Try local JSONL files first, then HuggingFace
    local_train = BASE_DIR / "vimedical_train.jsonl"
    local_test = BASE_DIR / "vimedical_test.jsonl"

    if local_train.exists() and local_test.exists():
        print("  Found local data files, loading...")
        train_data = [
            json.loads(line)
            for line in local_train.read_text(encoding="utf-8").strip().splitlines()
        ]
        test_data = [
            json.loads(line)
            for line in local_test.read_text(encoding="utf-8").strip().splitlines()
        ]
        # Expected format: {"question": "...", "disease": "..."}
        train_texts_raw = [r["question"].strip() for r in train_data]
        train_diseases_raw = [r["disease"] for r in train_data]
        test_texts_raw = [r["question"].strip() for r in test_data]
        test_diseases_raw = [r["disease"] for r in test_data]
    else:
        print("  Downloading from HuggingFace: PB3002/ViMedical_Disease...")
        dataset = load_dataset("PB3002/ViMedical_Disease", split="train")
        data = dataset.to_list()
        np.random.seed(42)
        indices = np.random.permutation(len(data))
        split = int((1 - test_split) * len(data))
        train_indices = indices[:split]
        test_indices = indices[split:]
        if max_samples:
            train_indices = train_indices[:max_samples]
        train_data = [data[i] for i in train_indices]
        test_data = [data[i] for i in test_indices]
        print(f"  Downloaded {len(data)} samples total")
        # HuggingFace dataset uses "Question" and "Disease" fields
        train_texts_raw = [r["Question"].strip() for r in train_data]
        train_diseases_raw = [r["Disease"] for r in train_data]
        test_texts_raw = [r["Question"].strip() for r in test_data]
        test_diseases_raw = [r["Disease"] for r in test_data]

    print(f"  Total samples: {len(train_texts_raw) + len(test_texts_raw)}")
    print(f"  Train: {len(train_texts_raw)} | Test: {len(test_texts_raw)}")

    # Map each disease to its group
    train_groups_raw = [
        disease_to_group.get(d, "Khác") for d in train_diseases_raw
    ]
    test_groups_raw = [
        disease_to_group.get(d, "Khác") for d in test_diseases_raw
    ]

    # Get all unique groups
    all_groups = sorted(set(train_groups_raw))
    print(f"\n  Unique groups ({len(all_groups)}):")
    for g in all_groups:
        count = train_groups_raw.count(g)
        print(f"    {g}: {count}")

    # Build group -> diseases mapping for Level 2
    group_diseases: dict[str, set[str]] = defaultdict(set)
    for disease, group_raw in train_diseases_raw + test_diseases_raw:
        pass  # we'll use raw data below

    for d, g in zip(train_diseases_raw, train_groups_raw):
        group_diseases[g].add(d)
    for d, g in zip(test_diseases_raw, test_groups_raw):
        group_diseases[g].add(d)

    # Convert to sorted lists
    group_diseases_sorted: dict[str, list[str]] = {
        g: sorted(diseases) for g, diseases in group_diseases.items()
    }

    print("\n  Diseases per group:")
    for g, diseases in sorted(group_diseases_sorted.items()):
        print(f"    {g}: {len(diseases)} diseases")

    return (
        train_texts_raw,
        train_diseases_raw,
        train_groups_raw,
        test_texts_raw,
        test_diseases_raw,
        test_groups_raw,
        all_groups,
        group_diseases_sorted,
    )


# ---------------------------------------------------------------------------
# Training helpers
# ---------------------------------------------------------------------------

def _compute_metrics_fn(eval_pred):
    """Compute accuracy for HuggingFace Trainer."""
    logits, labels = eval_pred
    preds = np.argmax(logits, axis=-1)
    return {"accuracy": accuracy_score(labels, preds)}


def _get_device() -> str:
    """Get the best available device."""
    if torch.cuda.is_available():
        return "cuda"
    return "cpu"


def train_classifier(
    model_dir: Path,
    model_name: str,
    train_texts: list[str],
    train_labels: list[int],
    test_texts: list[str],
    test_labels: list[int],
    class_names: list[str],
    classifier_name: str,
    hf_model_name: str = MODEL_NAME,
) -> dict:
    """Train a HuggingFace text classifier.

    Parameters
    ----------
    model_dir : Path
        Directory to save the trained model artifacts.
    model_name : str
        Display name for logging.
    train_texts : list[str]
        Training texts.
    train_labels : list[int]
        Encoded training labels.
    test_texts : list[str]
        Test texts.
    test_labels : list[int]
        Encoded test labels.
    class_names : list[str]
        Human-readable class names.
    classifier_name : str
        Description of classifier (e.g., "Level 1: Group").
    hf_model_name : str
        HuggingFace model identifier.

    Returns
    -------
    dict
        Training metrics and metadata.
    """
    num_labels = len(class_names)
    device = _get_device()

    print()
    print("=" * 70)
    print(f"TRAINING: {classifier_name}")
    print(f"  Model: {hf_model_name}")
    print(f"  Classes: {num_labels} ({classifier_name})")
    print(f"  Device: {device}")
    print("=" * 70)
    start_time = time.time()

    # Load tokenizer and model
    print("\n  Loading tokenizer...")
    tokenizer = AutoTokenizer.from_pretrained(hf_model_name, use_fast=True)
    print(f"  Vocab size: {len(tokenizer)}")

    print("  Loading model...")
    model = AutoModelForSequenceClassification.from_pretrained(
        hf_model_name,
        num_labels=num_labels,
        ignore_mismatched_sizes=True,
    )
    total_params = sum(p.numel() for p in model.parameters())
    trainable_params = sum(p.numel() for p in model.parameters() if p.requires_grad)
    print(f"  Parameters: {total_params:,} total | {trainable_params:,} trainable")

    # Tokenize
    print("  Tokenizing dataset...")

    def tokenize_fn(examples):
        return tokenizer(
            examples["text"],
            padding="max_length",
            truncation=True,
            max_length=MAX_SEQ_LENGTH,
        )

    train_ds = Dataset.from_dict({"text": train_texts, "label": train_labels})
    test_ds = Dataset.from_dict({"text": test_texts, "label": test_labels})
    train_ds = train_ds.map(tokenize_fn, batched=True).remove_columns(["text"])
    test_ds = test_ds.map(tokenize_fn, batched=True).remove_columns(["text"])

    # Training arguments
    training_args = TrainingArguments(
        output_dir=str(model_dir),
        eval_strategy="epoch",
        save_strategy="epoch",
        learning_rate=LEARNING_RATE,
        per_device_train_batch_size=PER_DEVICE_TRAIN_BATCH_SIZE,
        per_device_eval_batch_size=PER_DEVICE_EVAL_BATCH_SIZE,
        num_train_epochs=NUM_TRAIN_EPOCHS,
        weight_decay=WEIGHT_DECAY,
        warmup_steps=WARMUP_STEPS,
        fp16=FP16 and device == "cuda",
        load_best_model_at_end=LOAD_BEST_MODEL_AT_END,
        metric_for_best_model=METRIC_FOR_BEST_MODEL,
        greater_is_better=GREATER_IS_BETTER,
        logging_steps=LOGGING_STEPS,
        save_total_limit=SAVE_TOTAL_LIMIT,
        report_to=REPORT_TO,
        dataloader_num_workers=DATALOADER_NUM_WORKERS,
    )

    trainer = Trainer(
        model=model,
        args=training_args,
        train_dataset=train_ds,
        eval_dataset=test_ds,
        compute_metrics=_compute_metrics_fn,
        callbacks=[EarlyStoppingCallback(early_stopping_patience=3)],
    )

    # Train
    print(f"\n  Starting training ({NUM_TRAIN_EPOCHS} epochs)...")
    train_result = trainer.train()
    elapsed = time.time() - start_time
    print(f"  Training completed in {elapsed / 60:.1f} min")
    print(f"  Training loss: {train_result.training_loss:.4f}")

    # Evaluate
    print("  Running final evaluation...")
    preds = trainer.predict(test_ds)
    y_pred = np.argmax(preds.predictions, axis=-1)
    y_true = preds.label_ids

    acc = accuracy_score(y_true, y_pred)
    f1_macro = f1_score(y_true, y_pred, average="macro", zero_division=0)
    f1_weighted = f1_score(y_true, y_pred, average="weighted", zero_division=0)

    print(f"\n  Result: Acc={acc:.4f} ({acc*100:.1f}%) F1_macro={f1_macro:.4f} F1_w={f1_weighted:.4f}")

    # Per-class metrics
    class_report = classification_report(
        y_true, y_pred, target_names=class_names, zero_division=0, output_dict=True,
    )
    print("\n  Per-class F1 scores:")
    for cls_name in class_names:
        if cls_name in class_report:
            f1_val = class_report[cls_name]["f1-score"]
            sup = int(class_report[cls_name]["support"])
            print(f"    {cls_name:<40s} F1={f1_val:.4f}  (n={sup})")

    # Save model artifacts
    print(f"\n  Saving model to {model_dir}...")
    model_dir.mkdir(parents=True, exist_ok=True)
    trainer.save_model(str(model_dir))
    tokenizer.save_pretrained(str(model_dir))

    # Save metadata
    metadata = {
        "classifier_name": classifier_name,
        "model_name": model_name,
        "hf_model_name": hf_model_name,
        "num_classes": num_labels,
        "classes": class_names,
        "train_samples": len(train_texts),
        "test_samples": len(test_texts),
        "accuracy": float(acc),
        "f1_macro": float(f1_macro),
        "f1_weighted": float(f1_weighted),
        "training_loss": float(train_result.training_loss),
        "training_time_min": round(elapsed / 60, 1),
        "hyperparameters": {
            "learning_rate": LEARNING_RATE,
            "batch_size": PER_DEVICE_TRAIN_BATCH_SIZE,
            "num_epochs": NUM_TRAIN_EPOCHS,
            "max_seq_length": MAX_SEQ_LENGTH,
        },
        "timestamp": datetime.now().isoformat(),
        "per_class_f1": {
            cls_name: round(float(class_report[cls_name]["f1-score"]), 4)
            for cls_name in class_names
            if cls_name in class_report
        },
    }
    with open(model_dir / "training_metadata.json", "w", encoding="utf-8") as f:
        json.dump(metadata, f, indent=2, ensure_ascii=False)

    # Save label encoder classes and class names
    np.save(model_dir / "label_encoder_classes.npy", np.array(class_names, dtype=object))

    # Save class names as text (for easy inspection)
    with open(model_dir / "label_classes.txt", "w", encoding="utf-8") as f:
        for cls_name in class_names:
            f.write(f"{cls_name}\n")

    # Print saved files
    print("\n  Saved files:")
    for fp in sorted(model_dir.iterdir()):
        if fp.is_file() and fp.stat().st_size > 0:
            size_mb = fp.stat().st_size / 1024**2
            print(f"    {fp.name} ({size_mb:.2f} MB)")

    return metadata


# ---------------------------------------------------------------------------
# Level 2 training helpers
# ---------------------------------------------------------------------------

def _normalize_dirname(name: str) -> str:
    """Normalize a group name for use as a directory name.

    Replaces spaces with underscores, removes special chars.
    """
    result = name.lower()
    result = result.replace(" ", "_")
    result = result.replace("/", "_")
    result = result.replace("(", "").replace(")", "")
    result = result.replace(".", "")
    # Remove Vietnamese diacritics for safety
    replacements = {
        "à": "a", "á": "a", "ả": "a", "ã": "a", "ạ": "a",
        "â": "a", "ầ": "a", "ấ": "a", "ẩ": "a", "ẫ": "a", "ậ": "a",
        "ă": "a", "ằ": "a", "ắ": "a", "ẳ": "a", "ẵ": "a", "ặ": "a",
        "è": "e", "é": "e", "ẻ": "e", "ẽ": "e", "ẹ": "e",
        "ê": "e", "ề": "e", "ế": "e", "ể": "e", "ễ": "e", "ệ": "e",
        "ì": "i", "í": "i", "ỉ": "i", "ĩ": "i", "ị": "i",
        "ò": "o", "ó": "o", "ỏ": "o", "õ": "o", "ọ": "o",
        "ô": "o", "ồ": "o", "ố": "o", "ổ": "o", "ỗ": "o", "ộ": "o",
        "ơ": "o", "ờ": "o", "ớ": "o", "ở": "o", "ỡ": "o", "ợ": "o",
        "ù": "u", "ú": "u", "ủ": "u", "ũ": "u", "ụ": "u",
        "ư": "u", "ừ": "u", "ứ": "u", "ử": "u", "ữ": "u", "ự": "u",
        "ỳ": "y", "ý": "y", "ỷ": "y", "ỹ": "y", "ỵ": "y",
        "đ": "d",
    }
    for char, repl in replacements.items():
        result = result.replace(char, repl)
    return result


# ---------------------------------------------------------------------------
# Main training pipeline
# ---------------------------------------------------------------------------

def main():
    """Run the full hierarchical training pipeline."""
    print("=" * 70)
    print("EMRSystem - Hierarchical ICD-10 Training")
    print("Platform: Lightning.ai Studio / Local CPU")
    print(f"Date: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}")
    print("=" * 70)

    # ------------------------------------------------------------------
    # Step 1: Load data
    # ------------------------------------------------------------------
    (
        train_texts,
        train_diseases,
        train_groups,
        test_texts,
        test_diseases,
        test_groups,
        all_groups,
        group_diseases,
    ) = load_data()

    # ------------------------------------------------------------------
    # Step 2: Train Level 1 - Group Classifier
    # ------------------------------------------------------------------
    print()
    print("=" * 70)
    print("LEVEL 1: Training 10-Group Classifier")
    print("=" * 70)

    level1_dir = HIERARCHICAL_DIR / "level1_group"
    label_encoder_l1 = LabelEncoder()
    label_encoder_l1.fit(all_groups)
    train_labels_l1 = label_encoder_l1.transform(train_groups)
    test_labels_l1 = label_encoder_l1.transform(test_groups)

    level1_metadata = train_classifier(
        model_dir=level1_dir,
        model_name="ViHealthBERT",
        train_texts=train_texts,
        train_labels=train_labels_l1.tolist(),
        test_texts=test_texts,
        test_labels=test_labels_l1.tolist(),
        class_names=all_groups,
        classifier_name="Level 1: 10-Group Classifier",
    )

    # Save group mapping alongside Level 1 model
    with open(level1_dir / "icd10_groups.json", "w", encoding="utf-8") as f:
        json.dump(all_groups, f, indent=2, ensure_ascii=False)

    # Save disease-to-group mapping
    disease_to_group = _load_group_mapping()
    with open(level1_dir / "disease_to_group.json", "w", encoding="utf-8") as f:
        json.dump(disease_to_group, f, indent=2, ensure_ascii=False)

    print(f"\n  Level 1 Accuracy: {level1_metadata['accuracy']*100:.1f}%")
    print(f"  Level 1 F1 Macr: {level1_metadata['f1_macro']:.4f}")

    # ------------------------------------------------------------------
    # Step 3: Train Level 2 - Per-Group Disease Classifiers
    # ------------------------------------------------------------------
    print()
    print("=" * 70)
    print("LEVEL 2: Training 10 Per-Group Disease Classifiers")
    print("=" * 70)

    level2_metadata: dict[str, dict] = {}
    all_group_results: list[dict] = []

    for group_name in sorted(all_groups):
        print()
        print("-" * 70)
        print(f"  Group: {group_name}")
        print("-" * 70)

        # Get diseases in this group
        diseases_in_group = group_diseases.get(group_name, [])
        if len(diseases_in_group) < 2:
            print(f"  SKIP: Only {len(diseases_in_group)} disease(s) in group (need >=2)")
            continue

        # Filter samples belonging to this group
        train_indices = [i for i, g in enumerate(train_groups) if g == group_name]
        test_indices = [i for i, g in enumerate(test_groups) if g == group_name]

        if len(train_indices) < 2:
            print(f"  SKIP: Only {len(train_indices)} training samples")
            continue

        train_texts_g = [train_texts[i] for i in train_indices]
        train_diseases_g = [train_diseases[i] for i in train_indices]
        test_texts_g = [test_texts[i] for i in test_indices]
        test_diseases_g = [test_diseases[i] for i in test_indices]

        # Encode disease labels within this group
        label_encoder_g = LabelEncoder()
        label_encoder_g.fit(diseases_in_group)
        train_labels_g = label_encoder_g.transform(train_diseases_g)
        test_labels_g = label_encoder_g.transform(test_diseases_g)

        print(f"  Diseases: {len(diseases_in_group)} unique")
        print(f"  Train samples: {len(train_texts_g)}")
        print(f"  Test samples: {len(test_texts_g)}")

        # Train the per-group classifier
        group_dirname = _normalize_dirname(group_name)
        group_model_dir = HIERARCHICAL_DIR / f"level2_{group_dirname}"

        group_meta = train_classifier(
            model_dir=group_model_dir,
            model_name=f"ViHealthBERT-{group_dirname}",
            train_texts=train_texts_g,
            train_labels=train_labels_g.tolist(),
            test_texts=test_texts_g,
            test_labels=test_labels_g.tolist(),
            class_names=list(diseases_in_group),
            classifier_name=f"Level 2: {group_name} ({len(diseases_in_group)} diseases)",
        )

        # Save group-specific metadata
        with open(group_model_dir / "icd10_diseases.json", "w", encoding="utf-8") as f:
            json.dump(sorted(diseases_in_group), f, indent=2, ensure_ascii=False)

        # Save group name reference
        with open(group_model_dir / "group_name.txt", "w", encoding="utf-8") as f:
            f.write(group_name)

        level2_metadata[group_name] = group_meta
        all_group_results.append({
            "group_name": group_name,
            "disease_count": len(diseases_in_group),
            "train_samples": len(train_texts_g),
            "test_samples": len(test_texts_g),
            "accuracy": group_meta["accuracy"],
            "f1_macro": group_meta["f1_macro"],
            "f1_weighted": group_meta["f1_weighted"],
        })

        print(f"\n  >> Group {group_name}: Acc={group_meta['accuracy']*100:.1f}%")

    # ------------------------------------------------------------------
    # Step 4: Save hierarchical metadata
    # ------------------------------------------------------------------
    print()
    print("=" * 70)
    print("SAVING HIERARCHICAL METADATA")
    print("=" * 70)

    # Compute overall end-to-end accuracy estimate:
    # A sample is correct if: Level 1 predicts correct group AND
    # Level 2 predicts correct disease (we estimate from individual accuracies)
    level1_acc = level1_metadata["accuracy"]

    hierarchical_metadata = {
        "pipeline": "hierarchical-icd10",
        "pipeline_version": "2.0",
        "timestamp": datetime.now().isoformat(),
        "model": MODEL_NAME,
        "training_hyperparameters": {
            k: {"learning_rate": LEARNING_RATE, "per_device_train_batch_size": PER_DEVICE_TRAIN_BATCH_SIZE, "num_train_epochs": NUM_TRAIN_EPOCHS, "max_seq_length": MAX_SEQ_LENGTH}[k]
            for k in ["learning_rate", "per_device_train_batch_size",
                       "num_train_epochs", "max_seq_length"]
        },
        "level1": {
            "type": "group-classifier",
            "num_groups": len(all_groups),
            "groups": all_groups,
            "accuracy": level1_metadata["accuracy"],
            "f1_macro": level1_metadata["f1_macro"],
            "f1_weighted": level1_metadata["f1_weighted"],
            "training_loss": level1_metadata["training_loss"],
            "training_time_min": level1_metadata["training_time_min"],
            "artifact_path": "level1_group/",
        },
        "level2": {
            "type": "per-group-disease-classifiers",
            "num_classifiers": len(all_group_results),
            "groups": all_group_results,
            "average_accuracy": (
                sum(r["accuracy"] for r in all_group_results) / len(all_group_results)
                if all_group_results else 0.0
            ),
            "average_f1_macro": (
                sum(r["f1_macro"] for r in all_group_results) / len(all_group_results)
                if all_group_results else 0.0
            ),
        },
        "end_to_end_estimated_accuracy": (
            level1_acc * (
                sum(r["accuracy"] for r in all_group_results) / len(all_group_results)
                if all_group_results else 0.0
            )
        ),
        "total_diseases": sum(
            len(diseases) for diseases in group_diseases.values()
        ),
        "groups_summary": {
            g: {
                "disease_count": len(group_diseases[g]),
                "level2_accuracy": (
                    level2_metadata[g]["accuracy"]
                    if g in level2_metadata else None
                ),
            }
            for g in sorted(all_groups)
        },
    }

    HIERARCHICAL_DIR.mkdir(parents=True, exist_ok=True)
    metadata_path = HIERARCHICAL_DIR / "hierarchical_metadata.json"
    with open(metadata_path, "w", encoding="utf-8") as f:
        json.dump(hierarchical_metadata, f, indent=2, ensure_ascii=False)
    print(f"  Saved: {metadata_path}")

    # ------------------------------------------------------------------
    # Step 5: Print summary
    # ------------------------------------------------------------------
    print()
    print("=" * 70)
    print("HIERARCHICAL TRAINING SUMMARY")
    print("=" * 70)

    print("\nLevel 1 (Group Classifier):")
    print(f"  Groups: {len(all_groups)}")
    print(f"  Accuracy: {level1_metadata['accuracy']*100:.1f}%")
    print(f"  F1 Macro: {level1_metadata['f1_macro']:.4f}")

    print("\nLevel 2 (Per-Group Classifiers):")
    for r in all_group_results:
        print(f"  {r['group_name']:<40s} Acc={r['accuracy']*100:>5.1f}%  (n={r['disease_count']:>3d} diseases)")

    if all_group_results:
        avg_acc = sum(r["accuracy"] for r in all_group_results) / len(all_group_results)
        print(f"\n  Average Level 2 Accuracy: {avg_acc*100:.1f}%")

    e2e = hierarchical_metadata["end_to_end_estimated_accuracy"]
    print(f"\n  Estimated End-to-End Accuracy: {e2e*100:.1f}%")
    print("  (Level 1 Acc) * (Avg Level 2 Acc)")

    print()
    print("=" * 70)
    print("TRAINING COMPLETE!")
    print("=" * 70)
    print(f"\nArtifacts saved to: {HIERARCHICAL_DIR}")
    print(f"\n  Level 1: {HIERARCHICAL_DIR / 'level1_group'}/")
    print(f"  Level 2: {HIERARCHICAL_DIR / 'level2_*'}/")
    print(f"  Metadata: {metadata_path}")


if __name__ == "__main__":
    main()

