#!/usr/bin/env python3
"""Train ViHealthBERT clinical routing classifier on GPU.

Usage on Lightning.ai:
    python3 train_routing_gpu.py                              # full train + eval
    python3 train_routing_gpu.py --skip-b1                    # skip frozen-BERT baseline
    python3 train_routing_gpu.py --eval-only                  # load saved model & evaluate only

Output (in /tmp/routing_output/ or --output_dir):
    model.safetensors, tokenizer files, label_encoder.pkl
    training_metadata.json  (all metrics, config, per-class F1)
    confusion_matrix.json
    error_analysis.json
    loss_curves.json
"""
from __future__ import annotations
import json, sys, os, time, math, warnings, argparse, re
from collections import Counter
from pathlib import Path

import numpy as np
import torch
import torch.nn as nn
import torch.optim as optim
from torch.utils.data import Dataset, DataLoader

warnings.filterwarnings("ignore")
sys.stdout.reconfigure(encoding="utf-8")

# ── Args ────────────────────────────────────────────────────────────────────
parser = argparse.ArgumentParser()
parser.add_argument("--output-dir", default="/tmp/routing_output")
parser.add_argument("--batch-size", type=int, default=32)
parser.add_argument("--lr", type=float, default=2e-5)
parser.add_argument("--epochs", type=int, default=10)
parser.add_argument("--max-seq-len", type=int, default=128)
parser.add_argument("--seed", type=int, default=42)
parser.add_argument("--data-dir", default="data")
parser.add_argument("--skip-b1", action="store_true")
parser.add_argument("--eval-only", action="store_true")
parser.add_argument("--model-path", default=None)
args = parser.parse_args()

OUTPUT_DIR = Path(args.output_dir)
OUTPUT_DIR.mkdir(parents=True, exist_ok=True)
RANDOM_SEED = args.seed
np.random.seed(RANDOM_SEED)
torch.manual_seed(RANDOM_SEED)

DATA_DIR = Path(args.data_dir)
RULES_DIR = Path("research/icd_corpus_poc")

device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
print(f"Device: {device}")
if device.type == "cuda":
    print(f"  GPU: {torch.cuda.get_device_name(0)}")
    print(f"  VRAM: {torch.cuda.get_device_properties(0).total_memory/1024**3:.1f} GB")

# ── 1. Load data ────────────────────────────────────────────────────────────
print("=" * 60)
print("Loading data...")
print("=" * 60)

with open(RULES_DIR / "clinical_routing_groups.json", encoding="utf-8") as f:
    routing = json.load(f)
disease_to_group = routing["disease_to_group"]

def clean_question(q: str) -> str:
    q = q.replace("\r\n", " ").replace("\n", " ")
    q = re.sub(r"\s+", " ", q).strip()
    return q

with open(DATA_DIR / "vimedical.jsonl", encoding="utf-8") as f:
    vimedical = [json.loads(l) for l in f]

texts, labels = [], []
sample_counts = {}
seen_questions = set()
dup_count = 0
for d in vimedical:
    g = disease_to_group.get(d["disease"])
    if not g:
        continue
    q = clean_question(d["question"])
    # Deduplicate exact questions
    if q in seen_questions:
        dup_count += 1
        continue
    seen_questions.add(q)
    texts.append(q)
    labels.append(g)
    sample_counts[g] = sample_counts.get(g, 0) + 1
print(f"  Removed {dup_count} duplicate questions (exact match)")
print(f"  Unique questions: {len(texts)}")

group_names = sorted(set(labels))
num_classes = len(group_names)
print(f"  Groups: {num_classes}")
for g in group_names:
    print(f"    {g}: {sample_counts.get(g, 0)}")
print(f"  Total: {len(texts)}")

# Label encode
from sklearn.preprocessing import LabelEncoder
label_encoder = LabelEncoder()
label_encoder.fit(group_names)
y = label_encoder.transform(labels)
group_names_arr = label_encoder.classes_

# ── 2. Stratified split ────────────────────────────────────────────────────
from sklearn.model_selection import train_test_split
X_train, X_temp, y_train, y_temp = train_test_split(
    texts, y, test_size=0.2, stratify=y, random_state=RANDOM_SEED
)
X_val, X_test, y_val, y_test = train_test_split(
    X_temp, y_temp, test_size=0.5, stratify=y_temp, random_state=RANDOM_SEED
)
print(f"\n  Split: Train={len(X_train)} Val={len(X_val)} Test={len(X_test)}")

# ── 3. Class weights ────────────────────────────────────────────────────────
from sklearn.utils.class_weight import compute_class_weight
cw = compute_class_weight("balanced", classes=np.unique(y_train), y=y_train)
class_weights = torch.tensor(cw, dtype=torch.float32).to(device)
print("\n  Class weights:")
for i in range(num_classes):
    print(f"    {group_names_arr[i]}: {cw[i]:.3f}")

# ── 4. Tokenizer + Dataset ────────────────────────────────────────────────
from transformers import AutoTokenizer, AutoModel
MODEL_NAME = "demdecuong/vihealthbert-base-syllable"
tokenizer = AutoTokenizer.from_pretrained(MODEL_NAME)

class TextDataset(Dataset):
    def __init__(self, texts, labels):
        self.texts = texts
        self.labels = labels
    def __len__(self):
        return len(self.texts)
    def __getitem__(self, idx):
        enc = tokenizer(self.texts[idx], padding="max_length", truncation=True,
                        max_length=args.max_seq_len, return_tensors="pt")
        return {k: v.squeeze(0) for k, v in enc.items()}, torch.tensor(self.labels[idx])

train_ds = TextDataset(X_train, y_train)
val_ds = TextDataset(X_val, y_val)
test_ds = TextDataset(X_test, y_test)

train_loader = DataLoader(train_ds, batch_size=args.batch_size, shuffle=True)
val_loader = DataLoader(val_ds, batch_size=args.batch_size)
test_loader = DataLoader(test_ds, batch_size=args.batch_size)

# ── 5. B0: TF-IDF + LR ──────────────────────────────────────────────────
print("\n" + "─" * 60)
print("B0: TF-IDF + Logistic Regression")
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression
from sklearn.metrics import accuracy_score, f1_score, precision_score, recall_score

t0 = time.time()
tfidf = TfidfVectorizer(max_features=5000, ngram_range=(1, 2))
X_train_tfidf = tfidf.fit_transform(X_train)
X_test_tfidf = tfidf.transform(X_test)
lr = LogisticRegression(max_iter=1000, C=10, class_weight="balanced")
lr.fit(X_train_tfidf, y_train)
y_pred_lr = lr.predict(X_test_tfidf)
b0_time = time.time() - t0

b0 = {
    "Accuracy": round(accuracy_score(y_test, y_pred_lr), 4),
    "Macro_F1": round(f1_score(y_test, y_pred_lr, average="macro"), 4),
    "Weighted_F1": round(f1_score(y_test, y_pred_lr, average="weighted"), 4),
    "Macro_Precision": round(precision_score(y_test, y_pred_lr, average="macro", zero_division=0), 4),
    "Macro_Recall": round(recall_score(y_test, y_pred_lr, average="macro"), 4),
    "latency_ms": round(b0_time * 1000 / len(X_test), 1),
}
print(f"  Acc={b0['Accuracy']:.4f} MacroF1={b0['Macro_F1']:.4f} W_F1={b0['Weighted_F1']:.4f} ({b0['latency_ms']:.0f}ms/test)")

# ── 6. B1: Frozen ViHealthBERT ────────────────────────────────────────────
if not args.skip_b1 and not args.eval_only:
    print("\n" + "─" * 60)
    print("B1: Frozen ViHealthBERT + Linear head")
    
    class FrozenBertClassifier(nn.Module):
        def __init__(self, n_classes, dim=768):
            super().__init__()
            self.bert = AutoModel.from_pretrained(MODEL_NAME)
            for p in self.bert.parameters():
                p.requires_grad = False
            self.classifier = nn.Linear(dim, n_classes)
        def forward(self, input_ids, attention_mask):
            with torch.no_grad():
                out = self.bert(input_ids=input_ids, attention_mask=attention_mask)
            return self.classifier(out.last_hidden_state[:, 0, :])
    
    model_b1 = FrozenBertClassifier(num_classes).to(device)
    optim_b1 = optim.AdamW(model_b1.classifier.parameters(), lr=1e-3)
    criterion = nn.CrossEntropyLoss(weight=class_weights)
    
    t0 = time.time()
    val_f1s_b1 = []
    for epoch in range(args.epochs):
        model_b1.train()
        for batch in train_loader:
            inputs, labels = batch
            input_ids = inputs["input_ids"].to(device)
            attn = inputs["attention_mask"].to(device)
            labels = labels.to(device)
            optim_b1.zero_grad()
            logits = model_b1(input_ids, attn)
            criterion(logits, labels).backward()
            optim_b1.step()
        
        model_b1.eval()
        preds, truths = [], []
        with torch.no_grad():
            for batch in val_loader:
                inputs, labels = batch
                input_ids = inputs["input_ids"].to(device)
                attn = inputs["attention_mask"].to(device)
                logits = model_b1(input_ids, attn)
                preds.extend(torch.argmax(logits, dim=1).cpu().numpy())
                truths.extend(labels.numpy())
        f1 = f1_score(truths, preds, average="macro")
        val_f1s_b1.append(f1)
        print(f"  Epoch {epoch+1}/{args.epochs}: val_f1={f1:.4f}")
    
    b1_train_time = time.time() - t0
    model_b1.eval()
    preds, truths = [], []
    t0_test = time.time()
    with torch.no_grad():
        for batch in test_loader:
            inputs, labels = batch
            input_ids = inputs["input_ids"].to(device)
            attn = inputs["attention_mask"].to(device)
            logits = model_b1(input_ids, attn)
            preds.extend(torch.argmax(logits, dim=1).cpu().numpy())
            truths.extend(labels.numpy())
    b1_test_time = time.time() - t0_test
    
    b1 = {
        "Accuracy": round(accuracy_score(truths, preds), 4),
        "Macro_F1": round(f1_score(truths, preds, average="macro"), 4),
        "Weighted_F1": round(f1_score(truths, preds, average="weighted"), 4),
        "Macro_Precision": round(precision_score(truths, preds, average="macro", zero_division=0), 4),
        "Macro_Recall": round(recall_score(truths, preds, average="macro"), 4),
        "latency_ms": round(b1_test_time * 1000 / len(X_test), 1),
        "train_time_s": round(b1_train_time, 1),
    }
    print(f"  B1: Acc={b1['Accuracy']:.4f} MacroF1={b1['Macro_F1']:.4f} ({b1['latency_ms']:.0f}ms/test)")
else:
    b1 = {"skipped": True}
    print("\n  B1 skipped")

# ── 7. B2: Full fine-tune ViHealthBERT ────────────────────────────────────
if not args.eval_only:
    print("\n" + "─" * 60)
    print("B2: Full fine-tune ViHealthBERT")
    
    class BertClassifier(nn.Module):
        def __init__(self, n_classes, dim=768):
            super().__init__()
            self.bert = AutoModel.from_pretrained(MODEL_NAME)
            self.dropout = nn.Dropout(0.3)
            self.classifier = nn.Linear(dim, n_classes)
        def forward(self, input_ids, attention_mask):
            out = self.bert(input_ids=input_ids, attention_mask=attention_mask)
            return self.classifier(self.dropout(out.last_hidden_state[:, 0, :]))
    
    model = BertClassifier(num_classes).to(device)
    optimizer = optim.AdamW(model.parameters(), lr=args.lr)
    scheduler = optim.lr_scheduler.CosineAnnealingLR(optimizer, T_max=args.epochs)
    criterion = nn.CrossEntropyLoss(weight=class_weights)
    
    n_params = sum(p.numel() for p in model.parameters())
    n_trainable = sum(p.numel() for p in model.parameters() if p.requires_grad)
    print(f"  Parameters: {n_params:,} total, {n_trainable:,} trainable")
    
    best_val_f1 = 0.0
    best_state = None
    train_losses, val_f1s = [], []
    t0 = time.time()
    
    for epoch in range(args.epochs):
        model.train()
        epoch_loss = 0.0
        for batch in train_loader:
            inputs, labels = batch
            input_ids = inputs["input_ids"].to(device)
            attn = inputs["attention_mask"].to(device)
            labels = labels.to(device)
            optimizer.zero_grad()
            loss = criterion(model(input_ids, attn), labels)
            loss.backward()
            torch.nn.utils.clip_grad_norm_(model.parameters(), 1.0)
            optimizer.step()
            epoch_loss += loss.item()
        scheduler.step()
        
        model.eval()
        preds, truths = [], []
        with torch.no_grad():
            for batch in val_loader:
                inputs, labels = batch
                input_ids = inputs["input_ids"].to(device)
                attn = inputs["attention_mask"].to(device)
                logits = model(input_ids, attn)
                preds.extend(torch.argmax(logits, dim=1).cpu().numpy())
                truths.extend(labels.numpy())
        
        f1 = f1_score(truths, preds, average="macro")
        acc = accuracy_score(truths, preds)
        avg_loss = epoch_loss / len(train_loader)
        train_losses.append(avg_loss)
        val_f1s.append(f1)
        
        if f1 > best_val_f1:
            best_val_f1 = f1
            best_state = {k: v.cpu().clone() for k, v in model.state_dict().items()}
        
        print(f"  Epoch {epoch+1}/{args.epochs}: loss={avg_loss:.4f} val_acc={acc:.4f} val_f1={f1:.4f} (best={best_val_f1:.4f})")
    
    b2_train_time = time.time() - t0
    
    model.load_state_dict(best_state)
    model.to(device)
    model.eval()
    
    preds_b2, truths_b2, probs_b2 = [], [], []
    t0_test = time.time()
    with torch.no_grad():
        for batch in test_loader:
            inputs, labels = batch
            input_ids = inputs["input_ids"].to(device)
            attn = inputs["attention_mask"].to(device)
            logits = model(input_ids, attn)
            probs = torch.softmax(logits, dim=1)
            preds_b2.extend(torch.argmax(logits, dim=1).cpu().numpy())
            truths_b2.extend(labels.numpy())
            probs_b2.extend(probs.cpu().numpy())
    b2_test_time = time.time() - t0_test
    
    probs_array = np.array(probs_b2)
    
    b2 = {
        "Accuracy": round(accuracy_score(truths_b2, preds_b2), 4),
        "Macro_F1": round(f1_score(truths_b2, preds_b2, average="macro"), 4),
        "Weighted_F1": round(f1_score(truths_b2, preds_b2, average="weighted"), 4),
        "Macro_Precision": round(precision_score(truths_b2, preds_b2, average="macro", zero_division=0), 4),
        "Macro_Recall": round(recall_score(truths_b2, preds_b2, average="macro"), 4),
        "latency_ms": round(b2_test_time * 1000 / len(X_test), 1),
        "train_time_s": round(b2_train_time, 1),
        "best_val_f1": round(best_val_f1, 4),
    }
    print(f"\n  B2: Acc={b2['Accuracy']:.4f} MacroF1={b2['Macro_F1']:.4f} W_F1={b2['Weighted_F1']:.4f} ({b2['latency_ms']:.0f}ms/test)")
    
    # Top-2, Top-3
    top2 = sum(1 for i in range(len(truths_b2)) if truths_b2[i] in set(np.argsort(probs_array[i])[-2:]))
    top3 = sum(1 for i in range(len(truths_b2)) if truths_b2[i] in set(np.argsort(probs_array[i])[-3:]))
    b2["Top2_Accuracy"] = round(top2 / len(truths_b2), 4)
    b2["Top3_Accuracy"] = round(top3 / len(truths_b2), 4)
    
    # Per-class metrics
    per_class_f1 = f1_score(truths_b2, preds_b2, average=None)
    per_class_precision = precision_score(truths_b2, preds_b2, average=None, zero_division=0)
    per_class_recall = recall_score(truths_b2, preds_b2, average=None)
    b2["per_class"] = {}
    for i in range(num_classes):
        b2["per_class"][group_names_arr[i]] = {
            "F1": round(float(per_class_f1[i]), 4),
            "Precision": round(float(per_class_precision[i]), 4),
            "Recall": round(float(per_class_recall[i]), 4),
            "support": int(np.sum(truths_b2 == i)),
        }
    
    # Confusion matrix
    from sklearn.metrics import confusion_matrix
    cm = confusion_matrix(truths_b2, preds_b2)
    b2["confusion_matrix"] = cm.tolist()
    b2["classes"] = list(group_names_arr)
    
    # Error analysis: 20 incorrect predictions
    errors = []
    for i in range(len(truths_b2)):
        if preds_b2[i] != truths_b2[i]:
            errors.append({
                "index": i,
                "text": X_test[i][:100],
                "true": group_names_arr[truths_b2[i]],
                "pred": group_names_arr[preds_b2[i]],
                "confidence": float(probs_array[i][preds_b2[i]]),
            })
            if len(errors) >= 20:
                break
    b2["error_examples"] = errors
    
    # Confidence distribution
    max_confs = np.max(probs_array, axis=1)
    b2["confidence_stats"] = {
        "mean": float(np.mean(max_confs)),
        "median": float(np.median(max_confs)),
        "std": float(np.std(max_confs)),
        "buckets": {}
    }
    for thresh in [0.3, 0.5, 0.7, 0.9]:
        sel = max_confs >= thresh
        if sel.sum() > 0:
            acc_sel = accuracy_score(np.array(truths_b2)[sel], np.array(preds_b2)[sel])
            b2["confidence_stats"]["buckets"][str(thresh)] = {
                "coverage": float(sel.sum() / len(truths_b2)),
                "accuracy": round(float(acc_sel), 4),
                "n": int(sel.sum()),
            }
    
    # Leakage audit
    train_questions = set(X_train)
    test_in_train = [q for q in X_test if q in train_questions]
    b2["leakage_audit"] = {
        "n_test_questions_in_train": len(test_in_train),
        "n_train_questions": len(train_questions),
        "n_test_questions": len(X_test),
        "leakage_ratio": round(len(test_in_train) / len(X_test) * 100, 2) if len(X_test) > 0 else 0,
        "all_labels_from_deterministic_mapping": True,
    }
    
    b2["hyperparameters"] = {
        "model": MODEL_NAME,
        "batch_size": args.batch_size,
        "learning_rate": args.lr,
        "epochs": args.epochs,
        "max_seq_length": args.max_seq_len,
        "optimizer": "AdamW",
        "scheduler": "CosineAnnealingLR",
        "loss": "CrossEntropyLoss (balanced weights)",
        "gradient_clip": 1.0,
        "dropout": 0.3,
        "random_seed": RANDOM_SEED,
        "trainable_params": n_trainable,
        "total_params": n_params,
        "gpu": torch.cuda.get_device_name(0) if device.type == "cuda" else "cpu",
        "gpu_vram_gb": round(torch.cuda.get_device_properties(0).total_memory/1024**3, 1) if device.type == "cuda" else 0,
    }
    
    b2["train_val_curves"] = {
        "train_loss": [round(float(v), 4) for v in train_losses],
        "val_f1": [round(float(v), 4) for v in val_f1s],
    }
    
    b2["class_distribution"] = {group_names_arr[i]: int(np.sum(y_train == i)) for i in range(num_classes)}
    
else:
    b2 = {"skipped": True}

# ── 8. Build full report ──────────────────────────────────────────────────
print("\n" + "=" * 70)
print("FINAL COMPARISON")
print("=" * 70)
print(f"{'Metric':<25} {'B0_TFIDF':>10} {'B1_Frozen':>10} {'B2_FineTune':>12}")
print("-" * 70)
for metric in ["Accuracy", "Macro_F1", "Weighted_F1", "Macro_Precision", "Macro_Recall", "latency_ms"]:
    vals = []
    for r in [b0, b1, b2]:
        if isinstance(r, dict) and metric in r:
            vals.append(str(r[metric]))
        else:
            vals.append("N/A")
    print(f"{metric:<25} {vals[0]:>10} {vals[1]:>10} {vals[2]:>12}")

report = {
    "random_seed": RANDOM_SEED,
    "dataset": "ViMedical_Disease (12,060 samples, 15 groups)",
    "split": f"Train={len(X_train)} Val={len(X_val)} Test={len(X_test)}",
    "B0_TFIDF_LR": b0,
    "B1_Frozen_ViHealthBERT": b1,
    "B2_FineTuned_ViHealthBERT": b2,
}

# Save
with open(OUTPUT_DIR / "training_metadata.json", "w", encoding="utf-8") as f:
    json.dump(report, f, ensure_ascii=False, indent=2)

# Save model artifacts (B2 only)
if not args.eval_only:
    model.bert.save_pretrained(str(OUTPUT_DIR))
    tokenizer.save_pretrained(str(OUTPUT_DIR))
    torch.save(model.classifier.state_dict(), OUTPUT_DIR / "classifier_head.pt")
    import joblib
    joblib.dump(label_encoder, OUTPUT_DIR / "label_encoder.pkl")
    with open(OUTPUT_DIR / "label_classes.txt", "w", encoding="utf-8") as f:
        for name in group_names_arr:
            f.write(f"{name}\n")
    print(f"\nModel + results saved to {OUTPUT_DIR}")

# ── 9. Decision gate ─────────────────────────────────────────────────────
if isinstance(b2, dict) and "Macro_F1" in b2:
    b2_f1 = b2["Macro_F1"]
    b0_f1 = b0["Macro_F1"]
    improvement = b2_f1 - b0_f1
    
    print("\n" + "=" * 70)
    print("DECISION GATE")
    print("=" * 70)
    print(f"  B2 Macro F1: {b2_f1*100:.1f}%")
    print(f"  B0 Macro F1:  {b0_f1*100:.1f}%")
    print(f"  Improvement:  {improvement*100:+.1f} ppt")
    
    if b2_f1 >= 0.70 and improvement >= 0.05:
        print("\n  >>> APPROVED: B2 >= 70% Macro F1 and >= +5ppt over B0")
        print("  >>> Ready for Flowise endpoint integration")
    elif b2_f1 >= 0.65:
        print("\n  >>> EXPERIMENTAL: B2 is 65-69.9% — keep as research result")
        print("  >>> Do not replace production routing without review")
    else:
        print("\n  >>> NOT APPROVED: B2 <= B0 or below threshold")
        print("  >>> Audit mapping, label noise, class imbalance, hyperparameters")

print("\nDone.")
