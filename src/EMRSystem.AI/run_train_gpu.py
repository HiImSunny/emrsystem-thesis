#!/usr/bin/env python3
"""Train ViHealthBERT routing classifier on GPU. Run on Lightning.ai: python3 run_train_gpu.py"""
import json, sys, os, re, warnings
sys.stdout.reconfigure(encoding="utf-8")
warnings.filterwarnings("ignore")
os.environ["HF_HOME"] = "/tmp/hf"
os.environ["HF_HUB_CACHE"] = "/tmp/hf"

from sklearn.model_selection import train_test_split
from sklearn.utils.class_weight import compute_class_weight
from sklearn.metrics import accuracy_score, f1_score, precision_score, recall_score
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression
from sklearn.preprocessing import LabelEncoder
import numpy as np
import torch, torch.nn as nn, torch.optim as optim
from transformers import AutoTokenizer, AutoModel

with open("/tmp/clinical_routing_groups.json", encoding="utf-8") as f:
    routing = json.load(f)
d2g = routing["disease_to_group"]
group_names = sorted(set(d2g.values()))

def clean(q):
    q = q.replace("\r\n", " ").replace("\n", " ")
    return re.sub(r"\s+", " ", q).strip()

with open("/tmp/vimedical.jsonl", encoding="utf-8") as f:
    data = [json.loads(l) for l in f]

texts, labels, seen = [], [], set()
for d in data:
    g = d2g.get(d["disease"])
    if not g: continue
    q = clean(d["question"])
    if q in seen: continue
    seen.add(q)
    texts.append(q)
    labels.append(g)
print(f"Unique: {len(texts)}")

le = LabelEncoder()
le.fit(group_names)
y = le.transform(labels)
nc = len(group_names)

X_train, X_test, y_train, y_test = train_test_split(texts, y, test_size=0.1, stratify=y, random_state=42)
X_train, X_val, y_train, y_val = train_test_split(X_train, y_train, test_size=0.111, stratify=y_train, random_state=42)
print(f"Train={len(X_train)} Val={len(X_val)} Test={len(X_test)}")

# B0
print("B0: TF-IDF+LR...")
tv = TfidfVectorizer(max_features=5000, ngram_range=(1, 2))
lr = LogisticRegression(max_iter=1000, C=10, class_weight="balanced")
lr.fit(tv.fit_transform(X_train), y_train)
yp = lr.predict(tv.transform(X_test))
b0 = {"Acc": round(accuracy_score(y_test, yp), 4), "F1": round(f1_score(y_test, yp, average="macro"), 4)}
print(f"  B0: Acc={b0['Acc']} F1={b0['F1']}")

# B2
print("B2: Fine-tune ViHealthBERT...")
device = torch.device("cuda")
tokenizer = AutoTokenizer.from_pretrained("demdecuong/vihealthbert-base-syllable")

class Model(nn.Module):
    def __init__(self):
        super().__init__()
        self.bert = AutoModel.from_pretrained("demdecuong/vihealthbert-base-syllable")
        self.drop = nn.Dropout(0.3)
        self.clf = nn.Linear(768, nc)
    def forward(self, input_ids, attention_mask):
        out = self.bert(input_ids=input_ids, attention_mask=attention_mask)
        return self.clf(self.drop(out.last_hidden_state[:, 0, :]))

model = Model().to(device)

class DS(torch.utils.data.Dataset):
    def __init__(self, t, l):
        self.t = t; self.l = l
    def __len__(self):
        return len(self.t)
    def __getitem__(self, i):
        enc = tokenizer(self.t[i], padding="max_length", truncation=True, max_length=128, return_tensors="pt")
        return {k: v.squeeze(0) for k, v in enc.items()}, torch.tensor(self.l[i])

BS = 32
train_loader = torch.utils.data.DataLoader(DS(X_train, y_train), BS, shuffle=True)
val_loader = torch.utils.data.DataLoader(DS(X_val, y_val), BS)

cw = compute_class_weight("balanced", classes=np.unique(y_train), y=y_train)
criterion = nn.CrossEntropyLoss(weight=torch.tensor(cw, dtype=torch.float32).to(device))
opt = optim.AdamW(model.parameters(), lr=2e-5)
sched = optim.lr_scheduler.CosineAnnealingLR(opt, T_max=10)

best_f1, best_state = 0.0, None
for ep in range(10):
    model.train()
    loss_sum = 0.0
    for b in train_loader:
        inp, lbl = b
        ids = inp["input_ids"].to(device)
        am = inp["attention_mask"].to(device)
        lbl = lbl.to(device)
        opt.zero_grad()
        loss = criterion(model(ids, am), lbl)
        loss.backward()
        torch.nn.utils.clip_grad_norm_(model.parameters(), 1.0)
        opt.step()
        loss_sum += loss.item()
    sched.step()
    model.eval()
    preds, truths = [], []
    with torch.no_grad():
        for b in val_loader:
            inp, lbl = b
            ids = inp["input_ids"].to(device)
            am = inp["attention_mask"].to(device)
            preds.extend(torch.argmax(model(ids, am), dim=1).cpu().numpy())
            truths.extend(lbl.numpy())
    f1 = f1_score(truths, preds, average="macro")
    if f1 > best_f1:
        best_f1 = f1
        best_state = {k: v.cpu().clone() for k, v in model.state_dict().items()}
    print(f"  Ep {ep+1}: loss={loss_sum/len(train_loader):.4f} val_f1={f1:.4f} (best={best_f1:.4f})")

# Test
model.load_state_dict(best_state)
model.eval()
test_loader = torch.utils.data.DataLoader(DS(X_test, y_test), BS)
preds, truths, probs = [], [], []
with torch.no_grad():
    for b in test_loader:
        inp, lbl = b
        ids = inp["input_ids"].to(device)
        am = inp["attention_mask"].to(device)
        log = model(ids, am)
        preds.extend(torch.argmax(log, dim=1).cpu().numpy())
        truths.extend(lbl.numpy())
        probs.extend(torch.softmax(log, dim=1).cpu().numpy())

b2 = {
    "Acc": round(accuracy_score(truths, preds), 4),
    "F1": round(f1_score(truths, preds, average="macro"), 4),
    "W_F1": round(f1_score(truths, preds, average="weighted"), 4),
    "Prec": round(precision_score(truths, preds, average="macro", zero_division=0), 4),
    "Rec": round(recall_score(truths, preds, average="macro"), 4),
}
print(f"\nB2: Acc={b2['Acc']} F1={b2['F1']}")
print(f"B0: Acc={b0['Acc']} F1={b0['F1']}")
print(f"Improvement: +{(b2['F1']-b0['F1'])*100:.1f} ppt")

# Per-class
pf1 = f1_score(truths, preds, average=None)
print("\nPer-class F1:")
for i in range(nc):
    print(f"  {le.classes_[i]}: {pf1[i]:.4f}")

# Save head
import joblib
os.makedirs("/tmp/routing_out", exist_ok=True)
torch.save(model.clf.cpu().state_dict(), "/tmp/routing_out/classifier_head.pt")
torch.save(model.bert.state_dict(), "/tmp/routing_out/bert_weights.pt")
joblib.dump(le, "/tmp/routing_out/label_encoder.pkl")
with open("/tmp/routing_out/label_classes.txt", "w", encoding="utf-8") as f:
    for name in le.classes_:
        f.write(f"{name}\n")
result = {"b0": b0, "b2": b2, "per_class_f1": {le.classes_[i]: round(float(pf1[i]), 4) for i in range(nc)}}
with open("/tmp/routing_out/results.json", "w", encoding="utf-8") as f:
    json.dump(result, f, ensure_ascii=False, indent=2)
print("\nSaved to /tmp/routing_out/")
