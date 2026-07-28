"""Train ViHealthBERT clinical routing classifier.

15-group classification: Vietnamese symptom → clinical routing group.
Compare B0 (TF-IDF+LR), B1 (frozen ViHealthBERT), B2 (fine-tuned ViHealthBERT).
"""
from __future__ import annotations
import json, sys, os, time, math, warnings
from collections import Counter
from pathlib import Path

import numpy as np
import torch
import torch.nn as nn
import torch.optim as optim
from torch.utils.data import Dataset, DataLoader

sys.stdout.reconfigure(encoding="utf-8")
warnings.filterwarnings("ignore")

BASE = Path(__file__).resolve().parent
os.chdir(str(BASE))

device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
print(f"Device: {device}")

from transformers import AutoTokenizer, AutoModel

# ── 1. Load mapping and data ────────────────────────────────────────────────
print("=" * 60)
print("Clinical Routing Classifier Training")
print("=" * 60)

with open("research/icd_corpus_poc/clinical_routing_groups.json", encoding="utf-8") as f:
    routing = json.load(f)

disease_to_group = routing["disease_to_group"]
group_names = sorted(set(disease_to_group.values()))
num_classes = len(group_names)
print(f"Groups: {num_classes}")

# Load ViMedical data with routing labels
import re
def clean_question(q: str) -> str:
    q = q.replace("\r\n", " ").replace("\n", " ")
    q = re.sub(r"\s+", " ", q).strip()
    return q

with open("data/vimedical.jsonl", encoding="utf-8") as f:
    vimedical = [json.loads(l) for l in f]

texts = []
labels = []
sample_counts = {}
for d in vimedical:
    g = disease_to_group.get(d["disease"])
    if g:
        texts.append(clean_question(d["question"]))
        labels.append(g)
        sample_counts[g] = sample_counts.get(g, 0) + 1

for g in group_names:
    print(f"  {g}: {sample_counts.get(g, 0)} samples")

print(f"\nTotal labeled samples: {len(texts)}")

# ── 2. Train/val/test split ─────────────────────────────────────────────────
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import LabelEncoder
from sklearn.utils.class_weight import compute_class_weight

label_encoder = LabelEncoder()
label_encoder.fit(group_names)
y = label_encoder.transform(labels)

X_train, X_temp, y_train, y_temp = train_test_split(
    texts, y, test_size=0.2, stratify=y, random_state=42
)
X_val, X_test, y_val, y_test = train_test_split(
    X_temp, y_temp, test_size=0.5, stratify=y_temp, random_state=42
)

print(f"\nSplit: Train={len(X_train)} Val={len(X_val)} Test={len(X_test)}")

# ── 3. Class weights ────────────────────────────────────────────────────────
cw = compute_class_weight("balanced", classes=np.unique(y_train), y=y_train)
class_weights = torch.tensor(cw, dtype=torch.float32).to(device)
print("\nClass weights:")
for i in range(num_classes):
    print(f"  {label_encoder.classes_[i]}: {cw[i]:.3f}")

# ── 4. Load tokenizer ──────────────────────────────────────────────────────
MODEL_NAME = "demdecuong/vihealthbert-base-syllable"
tokenizer = AutoTokenizer.from_pretrained(MODEL_NAME)
MAX_LEN = 128
BATCH_SIZE = 32
EPOCHS = 5
LR = 2e-5

class TextDataset(Dataset):
    def __init__(self, texts, labels):
        self.texts = texts
        self.labels = labels
    def __len__(self):
        return len(self.texts)
    def __getitem__(self, idx):
        enc = tokenizer(self.texts[idx], padding="max_length", truncation=True,
                        max_length=MAX_LEN, return_tensors="pt")
        return {k: v.squeeze(0) for k, v in enc.items()}, torch.tensor(self.labels[idx])

train_dataset = TextDataset(X_train, y_train)
val_dataset = TextDataset(X_val, y_val)
test_dataset = TextDataset(X_test, y_test)

train_loader = DataLoader(train_dataset, batch_size=BATCH_SIZE, shuffle=True)
val_loader = DataLoader(val_dataset, batch_size=BATCH_SIZE)
test_loader = DataLoader(test_dataset, batch_size=BATCH_SIZE)

# ── 5. B0: TF-IDF + Logistic Regression baseline ───────────────────────────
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
dt = time.time() - t0

b0_results = {
    "Accuracy": round(accuracy_score(y_test, y_pred_lr), 4),
    "Macro_F1": round(f1_score(y_test, y_pred_lr, average="macro"), 4),
    "Weighted_F1": round(f1_score(y_test, y_pred_lr, average="weighted"), 4),
    "Macro_Precision": round(precision_score(y_test, y_pred_lr, average="macro", zero_division=0), 4),
    "Macro_Recall": round(recall_score(y_test, y_pred_lr, average="macro"), 4),
    "latency_ms": round(dt * 1000 / len(X_test), 1),
}
print(f"  B0: acc={b0_results['Accuracy']:.4f} macro_f1={b0_results['Macro_F1']:.4f} w_f1={b0_results['Weighted_F1']:.4f} ({b0_results['latency_ms']:.0f}ms/test)")

# ── 6. B1: Frozen ViHealthBERT + Linear classifier ─────────────────────────
print("\n" + "─" * 60)
print("B1: Frozen ViHealthBERT + Linear classifier")

class FrozenBertClassifier(nn.Module):
    def __init__(self, num_classes, hidden_dim=768):
        super().__init__()
        self.bert = AutoModel.from_pretrained(MODEL_NAME)
        for p in self.bert.parameters():
            p.requires_grad = False
        self.classifier = nn.Linear(hidden_dim, num_classes)
    def forward(self, input_ids, attention_mask):
        with torch.no_grad():
            out = self.bert(input_ids=input_ids, attention_mask=attention_mask)
        cls = out.last_hidden_state[:, 0, :]
        return self.classifier(cls)

model_b1 = FrozenBertClassifier(num_classes).to(device)
optimizer_b1 = optim.AdamW(model_b1.classifier.parameters(), lr=1e-3)
crit = nn.CrossEntropyLoss(weight=class_weights.to(device))

t0 = time.time()
for epoch in range(EPOCHS):
    model_b1.train()
    for batch in train_loader:
        inputs, labels = batch
        input_ids = inputs["input_ids"].to(device)
        attention_mask = inputs["attention_mask"].to(device)
        labels = labels.to(device)
        optimizer_b1.zero_grad()
        logits = model_b1(input_ids, attention_mask)
        loss = crit(logits, labels)
        loss.backward()
        optimizer_b1.step()
    
    model_b1.eval()
    all_preds, all_true = [], []
    with torch.no_grad():
        for batch in val_loader:
            inputs, labels = batch
            input_ids = inputs["input_ids"].to(device)
            attention_mask = inputs["attention_mask"].to(device)
            logits = model_b1(input_ids, attention_mask)
            preds = torch.argmax(logits, dim=1)
            all_preds.extend(preds.cpu().numpy())
            all_true.extend(labels.numpy())
    f1 = f1_score(all_true, all_preds, average="macro")
    print(f"  Epoch {epoch+1}/{EPOCHS}: val_f1={f1:.4f}")
train_time_b1 = time.time() - t0

# Test B1
model_b1.eval()
all_preds_b1, all_true_b1 = [], []
t0_test = time.time()
with torch.no_grad():
    for batch in test_loader:
        inputs, labels = batch
        input_ids = inputs["input_ids"].to(device)
        attention_mask = inputs["attention_mask"].to(device)
        logits = model_b1(input_ids, attention_mask)
        preds = torch.argmax(logits, dim=1)
        all_preds_b1.extend(preds.cpu().numpy())
        all_true_b1.extend(labels.numpy())
dt_test = time.time() - t0_test

b1_results = {
    "Accuracy": round(accuracy_score(all_true_b1, all_preds_b1), 4),
    "Macro_F1": round(f1_score(all_true_b1, all_preds_b1, average="macro"), 4),
    "Weighted_F1": round(f1_score(all_true_b1, all_preds_b1, average="weighted"), 4),
    "Macro_Precision": round(precision_score(all_true_b1, all_preds_b1, average="macro", zero_division=0), 4),
    "Macro_Recall": round(recall_score(all_true_b1, all_preds_b1, average="macro"), 4),
    "latency_ms": round(dt_test * 1000 / len(X_test), 1),
}
print(f"\n  B1 (frozen): acc={b1_results['Accuracy']:.4f} macro_f1={b1_results['Macro_F1']:.4f} w_f1={b1_results['Weighted_F1']:.4f} ({b1_results['latency_ms']:.0f}ms/test)")

# ── 7. B2: Fine-tuned ViHealthBERT ─────────────────────────────────────────
print("\n" + "─" * 60)
print("B2: Fine-tuned ViHealthBERT")

class BertClassifier(nn.Module):
    def __init__(self, num_classes, hidden_dim=768):
        super().__init__()
        self.bert = AutoModel.from_pretrained(MODEL_NAME)
        self.dropout = nn.Dropout(0.3)
        self.classifier = nn.Linear(hidden_dim, num_classes)
    def forward(self, input_ids, attention_mask):
        out = self.bert(input_ids=input_ids, attention_mask=attention_mask)
        cls = self.dropout(out.last_hidden_state[:, 0, :])
        return self.classifier(cls)

model_b2 = BertClassifier(num_classes).to(device)
optimizer_b2 = optim.AdamW(model_b2.parameters(), lr=LR)
scheduler = optim.lr_scheduler.CosineAnnealingLR(optimizer_b2, T_max=EPOCHS)

t0 = time.time()
best_val_f1 = 0
best_state = None

for epoch in range(EPOCHS):
    model_b2.train()
    epoch_loss = 0
    for batch in train_loader:
        inputs, labels = batch
        input_ids = inputs["input_ids"].to(device)
        attention_mask = inputs["attention_mask"].to(device)
        labels = labels.to(device)
        optimizer_b2.zero_grad()
        logits = model_b2(input_ids, attention_mask)
        loss = crit(logits, labels)
        loss.backward()
        torch.nn.utils.clip_grad_norm_(model_b2.parameters(), 1.0)
        optimizer_b2.step()
        epoch_loss += loss.item()
    scheduler.step()
    
    model_b2.eval()
    all_preds, all_true = [], []
    with torch.no_grad():
        for batch in val_loader:
            inputs, labels = batch
            input_ids = inputs["input_ids"].to(device)
            attention_mask = inputs["attention_mask"].to(device)
            logits = model_b2(input_ids, attention_mask)
            preds = torch.argmax(logits, dim=1)
            all_preds.extend(preds.cpu().numpy())
            all_true.extend(labels.numpy())
    f1 = f1_score(all_true, all_preds, average="macro")
    acc = accuracy_score(all_true, all_preds)
    print(f"  Epoch {epoch+1}/{EPOCHS}: loss={epoch_loss/len(train_loader):.4f} val_acc={acc:.4f} val_f1={f1:.4f}")
    
    if f1 > best_val_f1:
        best_val_f1 = f1
        best_state = {k: v.cpu().clone() for k, v in model_b2.state_dict().items()}

train_time_b2 = time.time() - t0

# Load best model
model_b2.load_state_dict(best_state)
model_b2.to(device)
model_b2.eval()

all_preds_b2, all_true_b2 = [], []
all_probs_b2 = []
t0_test = time.time()
with torch.no_grad():
    for batch in test_loader:
        inputs, labels = batch
        input_ids = inputs["input_ids"].to(device)
        attention_mask = inputs["attention_mask"].to(device)
        logits = model_b2(input_ids, attention_mask)
        probs = torch.softmax(logits, dim=1)
        preds = torch.argmax(logits, dim=1)
        all_preds_b2.extend(preds.cpu().numpy())
        all_true_b2.extend(labels.numpy())
        all_probs_b2.extend(probs.cpu().numpy())
dt_test = time.time() - t0_test

b2_results = {
    "Accuracy": round(accuracy_score(all_true_b2, all_preds_b2), 4),
    "Macro_F1": round(f1_score(all_true_b2, all_preds_b2, average="macro"), 4),
    "Weighted_F1": round(f1_score(all_true_b2, all_preds_b2, average="weighted"), 4),
    "Macro_Precision": round(precision_score(all_true_b2, all_preds_b2, average="macro", zero_division=0), 4),
    "Macro_Recall": round(recall_score(all_true_b2, all_preds_b2, average="macro"), 4),
    "latency_ms": round(dt_test * 1000 / len(X_test), 1),
}
print(f"\n  B2 (fine-tuned): acc={b2_results['Accuracy']:.4f} macro_f1={b2_results['Macro_F1']:.4f} w_f1={b2_results['Weighted_F1']:.4f} ({b2_results['latency_ms']:.0f}ms/test)")

# ── 8. Per-class metrics ──────────────────────────────────────────────────
print("\n" + "─" * 60)
print("Per-class F1 (B2 fine-tuned):")
per_class_f1 = f1_score(all_true_b2, all_preds_b2, average=None)
for i in range(num_classes):
    print(f"  {label_encoder.classes_[i]:<40} F1={per_class_f1[i]:.4f}")

# ── 9. Top-2 and Top-3 accuracy ────────────────────────────────────────────
probs_array = np.array(all_probs_b2)
top2_correct = sum(1 for i in range(len(all_true_b2)) if all_true_b2[i] in set(np.argsort(probs_array[i])[-2:]))
top3_correct = sum(1 for i in range(len(all_true_b2)) if all_true_b2[i] in set(np.argsort(probs_array[i])[-3:]))
n_test = len(all_true_b2)
print(f"\n  Top-2 accuracy: {top2_correct/n_test*100:.1f}%")
print(f"  Top-3 accuracy: {top3_correct/n_test*100:.1f}%")

# ── 10. Confidence calibration ──────────────────────────────────────────
max_confs = np.max(probs_array, axis=1)
print(f"\n  Mean confidence: {np.mean(max_confs):.4f}")
print(f"  Median confidence: {np.median(max_confs):.4f}")
for thresh in [0.3, 0.5, 0.7, 0.9]:
    selected = max_confs >= thresh
    if selected.sum() > 0:
        acc_sel = accuracy_score(np.array(all_true_b2)[selected], np.array(all_preds_b2)[selected])
        print(f"  Confidence≥{thresh:.1f}: {selected.sum()/n_test*100:.0f}% coverage, acc={acc_sel:.4f}")

# ── 11. Comparison table ──────────────────────────────────────────────────
print("\n" + "=" * 70)
print("BASELINE COMPARISON")
print("=" * 70)
print(f"{'Method':<35} {'Acc':>8} {'MacroF1':>8} {'W F1':>8} {'Prec':>8} {'Recall':>8} {'Lat':>6}")
print("-" * 70)
for name, res in [("B0_TFIDF_LR", b0_results), ("B1_Frozen_BERT", b1_results), ("B2_FineTuned", b2_results)]:
    print(f"{name:<35} {res['Accuracy']:.4f}  {res['Macro_F1']:.4f}  {res['Weighted_F1']:.4f}  {res['Macro_Precision']:.4f}  {res['Macro_Recall']:.4f}  {res['latency_ms']:.0f}ms")

# ── 12. Save model artifacts ──────────────────────────────────────────────
output_dir = BASE / "models" / "routing_classifier"
output_dir.mkdir(parents=True, exist_ok=True)

model_b2.bert.save_pretrained(str(output_dir))
tokenizer.save_pretrained(str(output_dir))
torch.save(model_b2.classifier.state_dict(), output_dir / "classifier_head.pt")

import joblib
joblib.dump(label_encoder, output_dir / "label_encoder.pkl")

with open(output_dir / "label_classes.txt", "w", encoding="utf-8") as f:
    for cls_name in label_encoder.classes_:
        f.write(f"{cls_name}\n")

training_metadata = {
    "model": "ViHealthBERT + Linear head (routing)",
    "num_classes": num_classes,
    "classes": list(label_encoder.classes_),
    "train_samples": len(X_train),
    "val_samples": len(X_val),
    "test_samples": len(X_test),
    "hyperparameters": {
        "batch_size": BATCH_SIZE,
        "learning_rate": LR,
        "epochs": EPOCHS,
        "max_seq_length": MAX_LEN,
        "optimizer": "AdamW",
        "scheduler": "CosineAnnealingLR",
        "loss": "CrossEntropyLoss (weighted)",
        "class_weights": {label_encoder.classes_[i]: float(cw[i]) for i in range(num_classes)},
    },
    "results": {
        "B0_TFIDF_LR": b0_results,
        "B1_Frozen_BERT": b1_results,
        "B2_FineTuned": b2_results,
        "per_class_f1": {label_encoder.classes_[i]: float(per_class_f1[i]) for i in range(num_classes)},
        "top2_accuracy": round(top2_correct / n_test, 4),
        "top3_accuracy": round(top3_correct / n_test, 4),
    },
    "training_time_seconds": round(train_time_b2, 1),
}
with open(output_dir / "training_metadata.json", "w", encoding="utf-8") as f:
    json.dump(training_metadata, f, ensure_ascii=False, indent=2)

print(f"\nModel saved to {output_dir}")
print("Done.")
