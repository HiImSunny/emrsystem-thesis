"""Train classifier head using frozen ViHealthBERT embeddings, cached to file."""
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

from sklearn.model_selection import train_test_split
from sklearn.utils.class_weight import compute_class_weight
from sklearn.metrics import accuracy_score, f1_score
from sklearn.preprocessing import LabelEncoder

# Load mapping
with open("research/icd_corpus_poc/clinical_routing_groups.json", encoding="utf-8") as f:
    d2g = json.load(f)["disease_to_group"]

def clean(q):
    q = q.replace("\r\n", " ").replace("\n", " ")
    return re.sub(r"\s+", " ", q).strip()

with open("data/vimedical.jsonl", encoding="utf-8") as f:
    data = [json.loads(l) for l in f]

texts, labels, seen = [], [], set()
for d in data:
    g = d2g.get(d["disease"])
    if not g: continue
    q = clean(d["question"])
    if q in seen: continue
    seen.add(q); texts.append(q); labels.append(g)
print(f"Data: {len(texts)}")

le = LabelEncoder()
le.fit(sorted(set(labels)))
y = le.transform(labels)
nc = len(le.classes_)

X_train, X_test, y_train, y_test = train_test_split(texts, y, test_size=0.1, stratify=y, random_state=42)
X_train, X_val, y_train, y_val = train_test_split(X_train, y_train, test_size=0.111, stratify=y_train, random_state=42)
print(f"Split: {len(X_train)}/{len(X_val)}/{len(X_test)}")

cw = compute_class_weight("balanced", classes=np.unique(y_train), y=y_train)
class_weights = torch.tensor(cw, dtype=torch.float32)

# Encode with frozen ViHealthBERT
print("Encoding with frozen ViHealthBERT...")
from services.prototype_retriever import PrototypeICDRetriever
ret = PrototypeICDRetriever()

cache_path = BASE / "models" / "routing_classifier" / "cached_embeddings.npz"
if cache_path.exists():
    print("  Loading cached embeddings...")
    cached = np.load(str(cache_path))
    all_embs = cached["embeddings"]
    assert len(all_embs) == len(texts), f"Cache mismatch: {len(all_embs)} vs {len(texts)}"
else:
    t0 = time.time()
    all_embs = ret.encode_batch(texts, batch_size=256)
    print(f"  Encoded in {time.time()-t0:.1f}s")
    np.savez_compressed(str(cache_path), embeddings=all_embs)
    print(f"  Cached to {cache_path}")

train_idx = list(range(len(X_train)))
val_idx = list(range(len(X_train), len(X_train) + len(X_val)))
test_idx = list(range(len(X_train) + len(X_val), len(texts)))

train_embs = torch.tensor(all_embs[train_idx], dtype=torch.float32)
val_embs = torch.tensor(all_embs[val_idx], dtype=torch.float32)
test_embs = torch.tensor(all_embs[test_idx], dtype=torch.float32)
y_train_t = torch.tensor(y_train, dtype=torch.long)
y_val_t = torch.tensor(y_val, dtype=torch.long)

# Train head with stronger regularization
print("\nTraining classifier head...")
clf = nn.Linear(768, nc)
optimizer = optim.AdamW(clf.parameters(), lr=5e-3, weight_decay=0.01)
criterion = nn.CrossEntropyLoss(weight=class_weights)

best_val_f1 = 0
best_state = None
EPOCHS = 100

for epoch in range(EPOCHS):
    clf.train()
    optimizer.zero_grad()
    logits = clf(train_embs)
    loss = criterion(logits, y_train_t)
    loss.backward()
    optimizer.step()

    clf.eval()
    with torch.no_grad():
        preds = torch.argmax(clf(val_embs), dim=1).cpu().numpy()
    f1 = f1_score(y_val, preds, average="macro")
    if f1 > best_val_f1:
        best_val_f1 = f1
        best_state = {k: v.cpu().clone() for k, v in clf.state_dict().items()}
    if epoch % 20 == 0:
        print(f"  Epoch {epoch}: val_f1={f1:.4f} (best={best_val_f1:.4f})")

clf.load_state_dict(best_state)
clf.eval()
with torch.no_grad():
    preds = torch.argmax(clf(test_embs), dim=1).cpu().numpy()
    probs = torch.softmax(clf(test_embs), dim=1).cpu().numpy()

test_acc = accuracy_score(y_test, preds)
test_f1 = f1_score(y_test, preds, average="macro")
print(f"\nTest: acc={test_acc:.4f} f1={test_f1:.4f}")

# Per-class
pf1 = f1_score(y_test, preds, average=None)
print("Per-class F1:")
for i in range(nc):
    print(f"  {le.classes_[i]}: {pf1[i]:.4f}")

# Save head
output_dir = BASE / "models" / "routing_classifier"
output_dir.mkdir(parents=True, exist_ok=True)
torch.save(clf.state_dict(), output_dir / "classifier_head.pt")
import joblib
joblib.dump(le, output_dir / "label_encoder.pkl")
with open(output_dir / "label_classes.txt", "w", encoding="utf-8") as f:
    for n in le.classes_:
        f.write(f"{n}\n")
print(f"\nSaved to {output_dir}")
