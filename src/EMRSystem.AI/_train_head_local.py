"""Quickly train the classifier head on CPU from pre-computed frozen embeddings.

This reuses the PrototypeICDRetriever encode_batch (which is slow but unavoidable once).
The head itself (768 -> 15) trains in < 1 second.
"""
from __future__ import annotations
import json, sys, os, re, time, warnings
from pathlib import Path
import numpy as np
import torch
import torch.nn as nn
import torch.optim as optim

sys.stdout.reconfigure(encoding="utf-8")
warnings.filterwarnings("ignore")
BASE = Path(__file__).resolve().parent
os.chdir(str(BASE))

device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
print(f"Device: {device}")

from sklearn.model_selection import train_test_split
from sklearn.utils.class_weight import compute_class_weight
from sklearn.metrics import accuracy_score, f1_score

NUM_CLASSES = 15

# Load mapping
with open("research/icd_corpus_poc/clinical_routing_groups.json", encoding="utf-8") as f:
    routing = json.load(f)
disease_to_group = routing["disease_to_group"]
group_names = sorted(set(disease_to_group.values()))
print(f"Groups: {len(group_names)}")

def clean_question(q):
    q = q.replace("\r\n", " ").replace("\n", " ")
    q = re.sub(r"\s+", " ", q).strip()
    return q

# Load and dedup
with open("data/vimedical.jsonl", encoding="utf-8") as f:
    vimedical = [json.loads(l) for l in f]

texts, labels = [], []
seen = set()
for d in vimedical:
    g = disease_to_group.get(d["disease"])
    if not g: continue
    q = clean_question(d["question"])
    if q in seen: continue
    seen.add(q)
    texts.append(q)
    labels.append(g)
print(f"Unique: {len(texts)}")

# Encode labels
from sklearn.preprocessing import LabelEncoder
label_enc = LabelEncoder()
label_enc.fit(group_names)
y = label_enc.transform(labels)

# Split
X_train, X_test, y_train, y_test = train_test_split(
    texts, y, test_size=0.1, stratify=y, random_state=42
)
X_train, X_val, y_train, y_val = train_test_split(
    X_train, y_train, test_size=0.111, stratify=y_train, random_state=42
)
print(f"Split: Train={len(X_train)} Val={len(X_val)} Test={len(X_test)}")

# Class weights
cw = compute_class_weight("balanced", classes=np.unique(y_train), y=y_train)
class_weights = torch.tensor(cw, dtype=torch.float32).to(device)
for i, cw_val in enumerate(cw):
    print(f"  {label_enc.classes_[i]}: weight={cw_val:.3f}")

# Encode ALL questions with frozen ViHealthBERT
print("\nEncoding with frozen ViHealthBERT (this is the slow step)...")
t0 = time.time()
from services.prototype_retriever import PrototypeICDRetriever
ret = PrototypeICDRetriever()
all_qs = X_train + X_val + X_test
all_embs = ret.encode_batch(all_qs, batch_size=256)
print(f"  Encoded {len(all_qs)} questions in {time.time()-t0:.1f}s")

train_embs = all_embs[:len(X_train)]
val_embs = all_embs[len(X_train):len(X_train)+len(X_val)]
test_embs = all_embs[len(X_train)+len(X_val):]

train_t = torch.tensor(train_embs, dtype=torch.float32).to(device)
val_t = torch.tensor(val_embs, dtype=torch.float32).to(device)
test_t = torch.tensor(test_embs, dtype=torch.float32).to(device)
y_train_t = torch.tensor(y_train, dtype=torch.long).to(device)
y_val_t = torch.tensor(y_val, dtype=torch.long).to(device)

# Train linear head
print("\nTraining linear classification head...")
classifier = nn.Linear(768, NUM_CLASSES).to(device)
optimizer = optim.AdamW(classifier.parameters(), lr=1e-3)
criterion = nn.CrossEntropyLoss(weight=class_weights)

best_val_f1 = 0.0
best_state = None
EPOCHS = 200

t0 = time.time()
for epoch in range(EPOCHS):
    classifier.train()
    optimizer.zero_grad()
    logits = classifier(train_t)
    loss = criterion(logits, y_train_t)
    loss.backward()
    optimizer.step()

    classifier.eval()
    with torch.no_grad():
        preds = torch.argmax(classifier(val_t), dim=1).cpu().numpy()
    f1 = f1_score(y_val, preds, average="macro")
    if f1 > best_val_f1:
        best_val_f1 = f1
        best_state = {k: v.cpu().clone() for k, v in classifier.state_dict().items()}
    if epoch % 20 == 0:
        print(f"  Epoch {epoch}: val_f1={f1:.4f} (best={best_val_f1:.4f})")

print(f"  Training done in {time.time()-t0:.2f}s, best val_f1={best_val_f1:.4f}")

# Test with best
classifier.load_state_dict(best_state)
classifier.eval()
with torch.no_grad():
    test_logits = classifier(test_t)
    test_preds = torch.argmax(test_logits, dim=1).cpu().numpy()
    test_probs = torch.softmax(test_logits, dim=1).cpu().numpy()

test_acc = accuracy_score(y_test, test_preds)
test_f1 = f1_score(y_test, test_preds, average="macro")
print(f"\nTest: acc={test_acc:.4f} macro_f1={test_f1:.4f}")

# Save
output_dir = BASE / "models" / "routing_classifier"
output_dir.mkdir(parents=True, exist_ok=True)
torch.save(classifier.cpu().state_dict(), output_dir / "classifier_head.pt")

import joblib
joblib.dump(label_enc, output_dir / "label_encoder.pkl")
with open(output_dir / "label_classes.txt", "w", encoding="utf-8") as f:
    for name in label_enc.classes_:
        f.write(f"{name}\n")

# Copy config for reference
with open(output_dir / "config.json", "w", encoding="utf-8") as f:
    json.dump({
        "model": "demdecuong/vihealthbert-base-syllable",
        "num_classes": NUM_CLASSES,
        "classes": list(label_enc.classes_),
        "training": "linear head on frozen ViHealthBERT embeddings",
        "data": f"{len(texts)} unique ViMedical questions, 15 groups",
        "val_f1": round(best_val_f1, 4),
        "test_acc": round(test_acc, 4),
        "test_f1": round(test_f1, 4),
        "seed": 42,
    }, f, ensure_ascii=False, indent=2)

print(f"\nSaved to {output_dir}")
print("Done.")
