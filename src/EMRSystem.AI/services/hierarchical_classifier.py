"""Hierarchical Classifier: Level 1 -> Level 2."""

from __future__ import annotations
import json
import time
from pathlib import Path
import numpy as np
import torch
from transformers import AutoModelForSequenceClassification, AutoTokenizer

GROUP_MERGE = {
    "KhÃ¡c": "KhÃ¡c",
    "KhÃ¡c (Tiáº¿t niá»‡u/Sinh dá»¥c/Da liá»…u/Cháº¥n thÆ°Æ¡ng...)": "KhÃ¡c",
}

KNOWN_GROUPS = [
    "Bá»‡nh truyá»n nhiá»…m", "CÆ¡ xÆ°Æ¡ng khá»›p", "HÃ´ háº¥p",
    "KhÃ¡c", "Ná»™i tiáº¿t/Dinh dÆ°á»¡ng/Chuyá»ƒn hÃ³a",
    "Tháº§n kinh", "TiÃªu hÃ³a", "Tuáº§n hoÃ n", "TÃ¢m tháº§n", "Ung bÆ°á»›u",
]

_VIET_REPL = {"\u00e0":"a","\u00e1":"a","\u1ea3":"a","\u00e3":"a","\u1ea1":"a","\u00e2":"a","\u1ea7":"a","\u1ea5":"a","\u1ea9":"a","\u1eab":"a","\u1ead":"a","\u0103":"a","\u1eb1":"a","\u1eaf":"a","\u1eb3":"a","\u1eb5":"a","\u1eb7":"a","\u00e8":"e","\u00e9":"e","\u1ebb":"e","\u1ebd":"e","\u1eb9":"e","\u00ea":"e","\u1ec1":"e","\u1ebf":"e","\u1ec3":"e","\u1ec5":"e","\u1ec7":"e","\u00ec":"i","\u00ed":"i","\u1ec9":"i","\u0129":"i","\u1ecb":"i","\u00f2":"o","\u00f3":"o","\u1ecf":"o","\u00f5":"o","\u1ecd":"o","\u00f4":"o","\u1ed3":"o","\u1ed1":"o","\u1ed5":"o","\u1ed7":"o","\u1ed9":"o","\u01a1":"o","\u1edd":"o","\u1edb":"o","\u1edf":"o","\u1ee1":"o","\u1ee3":"o","\u00f9":"u","\u00fa":"u","\u1ee7":"u","\u0169":"u","\u1ee5":"u","\u01b0":"u","\u1eeb":"u","\u1ee9":"u","\u1eed":"u","\u1eef":"u","\u1ef1":"u","\u1ef3":"y","\u00fd":"y","\u1ef7":"y","\u1ef9":"y","\u1ef5":"y","\u0111":"d"}

def normalize_group_name(name):
    r = name.lower().replace(" ","_").replace("/","_").replace("(","").replace(")","").replace(".","")
    for c,rc in _VIET_REPL.items():
        r=r.replace(c,rc)
    return r

def merge_group_name(raw):
    return GROUP_MERGE.get(raw, raw)

REQUIRED_MODEL_FILES = ["config.json", "model.safetensors", "label_classes.txt"]


class HierarchicalClassifier:
    """Hierarchical ICD-10 classifier: Level 1 (group) -> Level 2 (disease)."""

    def __init__(self, hierarchical_dir, device=None):
        self.hierarchical_dir = Path(hierarchical_dir)
        if device is None:
            device = "cuda" if torch.cuda.is_available() else "cpu"
        self.device = torch.device(device)
        self.level1_model = None
        self.level1_tokenizer = None
        self.level1_classes = []
        self.level1_loaded = False
        self.level1_load_error = None
        self.level2_models = {}
        self.level2_tokenizers = {}
        self.level2_classes = {}
        self.level2_loaded = False
        self.level2_load_error = None
        self.metadata = {}
        self._metadata_loaded = False
        self._load()

    def _load(self):
        self._load_metadata()
        self._load_level1()
        self._load_level2()

    def _load_metadata(self):
        meta_path = self.hierarchical_dir / "hierarchical_metadata.json"
        if meta_path.exists():
            try:
                self.metadata = json.loads(meta_path.read_text(encoding="utf-8"))
                self._metadata_loaded = True
            except Exception as exc:
                print(f"Hierarchical metadata load error: {exc}")

    def _load_level1(self):
        l1_dir = self.hierarchical_dir / "level1_group"
        if not l1_dir.exists():
            self.level1_loaded = False
            self.level1_load_error = f"Level 1 directory not found: {l1_dir}"
            return
        missing = [f for f in REQUIRED_MODEL_FILES if not (l1_dir / f).exists()]
        if missing:
            self.level1_loaded = False
            self.level1_load_error = f"Level 1 missing files: {chr(44).join(missing)}"
            return
        try:
            classes_path = l1_dir / "label_classes.txt"
            if classes_path.exists():
                self.level1_classes = classes_path.read_text(encoding="utf-8").strip().splitlines()
            elif self.metadata and "level1" in self.metadata:
                self.level1_classes = self.metadata["level1"].get("groups", [])
            d2g_path = l1_dir / "disease_to_group.json"
            self._disease_to_group = {}
            if d2g_path.exists():
                self._disease_to_group = json.loads(d2g_path.read_text(encoding="utf-8"))
            self.level1_tokenizer = AutoTokenizer.from_pretrained(str(l1_dir), use_fast=False)
            self.level1_model = AutoModelForSequenceClassification.from_pretrained(str(l1_dir))
            self.level1_model.to(self.device)
            self.level1_model.eval()
            self.level1_loaded = True
            self.level1_load_error = None
        except Exception as exc:
            self.level1_loaded = False
            self.level1_load_error = f"Failed to load Level 1: {exc}"

    def _load_level2(self):
        if not self.hierarchical_dir.exists():
            self.level2_loaded = False
            self.level2_load_error = "Not found"
            return
        level2_dirs = sorted(self.hierarchical_dir.glob("level2_*"))
        loaded_count = 0
        errors = []
        for ld in level2_dirs:
            if not ld.is_dir():
                continue
            gnf = ld / "group_name.txt"
            df = ld / "icd10_diseases.json"
            if gnf.exists():
                group_name = gnf.read_text(encoding="utf-8").strip()
            else:
                group_name = ld.name.replace("level2_", "")
            missing = [f for f in REQUIRED_MODEL_FILES if not (ld / f).exists()]
            if missing:
                errors.append(f"{group_name}: missing {chr(44).join(missing)}")
                continue
            try:
                tok = AutoTokenizer.from_pretrained(str(ld), use_fast=False)
                mod = AutoModelForSequenceClassification.from_pretrained(str(ld))
                mod.to(self.device)
                mod.eval()
                cp = ld / "label_classes.txt"
                if cp.exists():
                    dc = cp.read_text(encoding="utf-8").strip().splitlines()
                elif df.exists():
                    dc = json.loads(df.read_text(encoding="utf-8"))
                else:
                    dc = []
                self.level2_models[group_name] = mod
                self.level2_tokenizers[group_name] = tok
                self.level2_classes[group_name] = dc
                loaded_count += 1
            except Exception as exc:
                errors.append(f"{group_name}: {exc}")
        self.level2_loaded = loaded_count > 0
        self.level2_load_error = "; ".join(errors) if errors else None

    @torch.no_grad()
    def predict_group(self, text):
        if not self.level1_loaded:
            raise RuntimeError(self.level1_load_error or "Level 1 model not loaded")
        t0 = time.perf_counter()
        inputs = self.level1_tokenizer(text, return_tensors="pt", truncation=True, padding=True, max_length=128).to(self.device)
        outputs = self.level1_model(**inputs)
        probs = torch.softmax(outputs.logits, dim=-1).cpu().numpy().flatten()
        elapsed_ms = (time.perf_counter() - t0) * 1000.0
        classes = self.level1_classes if self.level1_classes else [f"CLASS_{i}" for i in range(len(probs))]
        top_idx = int(np.argmax(probs))
        return {"group": classes[top_idx] if top_idx < len(classes) else f"CLASS_{top_idx}", "confidence": round(float(probs[top_idx]), 6), "all_probs": {classes[i]: round(float(probs[i]), 6) for i in range(len(probs))}, "inference_time_ms": round(elapsed_ms, 2)}

    @torch.no_grad()
    def predict_diseases(self, text, group=None, top_k=10):
        t0 = time.perf_counter()
        group_result = None
        if group is None:
            group_result = self.predict_group(text)
            group = group_result["group"]
        model = self.level2_models.get(group)
        tokenizer = self.level2_tokenizers.get(group)
        if model is None or tokenizer is None:
            merged = merge_group_name(group)
            if merged != group:
                model = self.level2_models.get(merged)
                tokenizer = self.level2_tokenizers.get(merged)
                group = merged
        if model is None or tokenizer is None:
            elapsed_ms = (time.perf_counter() - t0) * 1000.0
            return {"diseases": [], "group": group, "group_confidence": group_result["confidence"] if group_result else 0.0, "inference_time_ms": round(elapsed_ms, 2), "level2_loaded": False, "error": f"No Level 2 classifier for group {group!r}"}
        inputs = tokenizer(text, return_tensors="pt", truncation=True, padding=True, max_length=128).to(self.device)
        probs = torch.softmax(model(**inputs).logits, dim=-1).cpu().numpy().flatten()
        elapsed_ms = (time.perf_counter() - t0) * 1000.0
        top_indices = np.argsort(probs)[::-1][:top_k]
        diseases = self.level2_classes.get(group, [])
        results = [{"disease": diseases[i] if i < len(diseases) else f"DISEASE_{i}", "confidence": round(float(probs[i]), 6)} for i in top_indices]
        return {"diseases": results, "group": group, "group_confidence": group_result["confidence"] if group_result else 0.0, "inference_time_ms": round(elapsed_ms, 2), "level2_loaded": True}

    @torch.no_grad()
    def predict_full(self, text, retriever=None, top_k_diseases=10, top_k_icd10=3):
        t_total = time.perf_counter()
        grp = self.predict_group(text)
        dis = self.predict_diseases(text, group=grp["group"], top_k=top_k_diseases)
        icd10_codes = []
        if retriever is not None and hasattr(retriever, "search") and dis["diseases"]:
            candidates = []
            for de in dis["diseases"]:
                l2_conf = de["confidence"]
                try:
                    retrieved = retriever.search(de["disease"], top_k=1)
                except Exception:
                    retrieved = []
                for r in retrieved:
                    sim = r.get("similarity", 0.0)
                    candidates.append({"code": r.get("icd10_code", ""), "description": r.get("disease_name_vi", ""), "confidence": l2_conf, "similarity": round(sim, 6), "combined_score": round(l2_conf * sim, 6)})
            seen = {}
            for c in candidates:
                code = c["code"]
                if code not in seen or c["combined_score"] > seen[code]["combined_score"]:
                    seen[code] = c
            icd10_codes = sorted(seen.values(), key=lambda x: x["combined_score"], reverse=True)[:top_k_icd10]
        total_elapsed = (time.perf_counter() - t_total) * 1000.0
        return {"group": grp["group"], "group_confidence": round(grp["confidence"], 6), "diseases": dis["diseases"], "icd10_codes": icd10_codes, "pipeline_version": "hierarchical-v1", "inference_time_ms": round(total_elapsed, 2)}

    def get_info(self):
        l2_groups = sorted(self.level2_models.keys())
        total = sum(len(c) for c in self.level2_classes.values())
        info = {"pipeline": "hierarchical-icd10", "pipeline_version": "2.0", "level1": {"type": "group-classifier", "num_groups": len(self.level1_classes) if self.level1_classes else 10, "is_loaded": self.level1_loaded, "error": self.level1_load_error, "groups": self.level1_classes}, "level2": {"type": "per-group-disease-classifiers", "num_classifiers": len(l2_groups), "is_loaded": self.level2_loaded, "error": self.level2_load_error, "groups": l2_groups, "total_diseases": total}, "device": self.device.type, "framework": "pytorch"}
        return info

    def is_loaded(self):
        return self.level1_loaded