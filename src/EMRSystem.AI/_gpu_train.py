"""Minimal GPU training script for routing classifier."""
import json, os, re, sys, warnings
os.environ["HF_HOME"] = "/tmp/hf"
sys.stdout.reconfigure(encoding="utf-8")
warnings.filterwarnings("ignore")

import torch, torch.nn as nn, torch.optim as optim
from transformers import AutoTokenizer, AutoModel
from sklearn.model_selection import train_test_split
from sklearn.utils.class_weight import compute_class_weight
from sklearn.metrics import accuracy_score, f1_score
from sklearn.preprocessing import LabelEncoder
import numpy as np

with open("/tmp/clinical_routing_groups.json", encoding="utf-8") as f:
    d2g = json.load(f)["disease_to_group"]

with open("/tmp/vimedical.jsonl", encoding="utf-8") as f:
    data = [json.loads(l) for l in f]

texts, labels, seen = [], [], set()
for d in data:
    g = d2g.get(d["disease"])
    if not g: continue
    q = d["question"].replace("\r\n"," ").replace("\n"," ")
    q = re.sub(r"\s+"," ",q).strip()
    if q in seen: continue
    seen.add(q); texts.append(q); labels.append(g)
print(f"Data: {len(texts)}")

le = LabelEncoder()
y = le.fit_transform(labels)
nc = len(le.classes_)
print(f"Classes: {nc}")

X_tr, X_te, y_tr, y_te = train_test_split(texts, y, test_size=0.1, stratify=y, random_state=42)
X_tr, X_va, y_tr, y_va = train_test_split(X_tr, y_tr, test_size=0.111, stratify=y_tr, random_state=42)
print(f"Split: {len(X_tr)}/{len(X_va)}/{len(X_te)}")

device = torch.device("cuda")
tok = AutoTokenizer.from_pretrained("demdecuong/vihealthbert-base-syllable")

class DS(torch.utils.data.Dataset):
    def __init__(self, t, l): self.t = t; self.l = l
    def __len__(self): return len(self.t)
    def __getitem__(self, i):
        e = tok(self.t[i], padding="max_length", truncation=True, max_length=128, return_tensors="pt")
        return {k:v.squeeze(0) for k,v in e.items()}, torch.tensor(self.l[i])

class Model(nn.Module):
    def __init__(self, nc):
        super().__init__()
        self.bert = AutoModel.from_pretrained("demdecuong/vihealthbert-base-syllable")
        self.drop = nn.Dropout(0.3)
        self.clf = nn.Linear(768, nc)
    def forward(self, ids, mask):
        h = self.bert(input_ids=ids, attention_mask=mask).last_hidden_state[:,0,:]
        return self.clf(self.drop(h))

model = Model(nc).to(device)
opt = optim.AdamW(model.parameters(), lr=2e-5)
sch = optim.lr_scheduler.CosineAnnealingLR(opt, T_max=10)
cw = compute_class_weight("balanced", classes=np.unique(y_tr), y=y_tr)
cri = nn.CrossEntropyLoss(weight=torch.tensor(cw, dtype=torch.float32).to(device))
B = 32
tr_loader = torch.utils.data.DataLoader(DS(X_tr, y_tr), B, shuffle=True)
va_loader = torch.utils.data.DataLoader(DS(X_va, y_va), B)

bf, bs = 0, None
for ep in range(10):
    model.train(); ls = 0
    for b in tr_loader:
        inp, lbl = b; ids = inp["input_ids"].to(device); am = inp["attention_mask"].to(device); lbl = lbl.to(device)
        opt.zero_grad(); l = cri(model(ids, am), lbl); l.backward()
        nn.utils.clip_grad_norm_(model.parameters(), 1.0); opt.step(); ls += l.item()
    sch.step()
    model.eval(); p, t = [], []
    with torch.no_grad():
        for b in va_loader:
            inp, lbl = b; ids = inp["input_ids"].to(device); am = inp["attention_mask"].to(device)
            p.extend(torch.argmax(model(ids,am), dim=1).cpu().numpy()); t.extend(lbl.numpy())
    f1 = f1_score(t, p, average="macro")
    if f1 > bf: bf = f1; bs = {k:v.cpu().clone() for k,v in model.state_dict().items()}
    print(f"Ep {ep+1}: ls={ls/len(tr_loader):.4f} f1={f1:.4f} best={bf:.4f}")

model.load_state_dict(bs); model.eval()
te_loader = torch.utils.data.DataLoader(DS(X_te, y_te), B)
p, t = [], []
with torch.no_grad():
    for b in te_loader:
        inp, lbl = b; ids = inp["input_ids"].to(device); am = inp["attention_mask"].to(device)
        p.extend(torch.argmax(model(ids,am), dim=1).cpu().numpy()); t.extend(lbl.numpy())
acc = accuracy_score(t, p); f1 = f1_score(t, p, average="macro")
print(f"\nTest: acc={acc:.4f} f1={f1:.4f}")

import joblib
os.makedirs("/tmp/routing_out", exist_ok=True)
torch.save(model.clf.cpu().state_dict(), "/tmp/routing_out/classifier_head.pt")
torch.save(model.bert.state_dict(), "/tmp/routing_out/bert_weights.pt")
joblib.dump(le, "/tmp/routing_out/label_encoder.pkl")
with open("/tmp/routing_out/label_classes.txt","w",encoding="utf-8") as f:
    for n in le.classes_: f.write(f"{n}\n")
res = {"test_acc": round(acc,4), "test_f1": round(f1,4), "classes": list(le.classes_)}
with open("/tmp/routing_out/results.json","w",encoding="utf-8") as f:
    json.dump(res, f, ensure_ascii=False)
print("Saved.")
