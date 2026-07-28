"""V3 Pipeline: Level 1 + Retriever (no Level 2 hard classification).

Three modes:
  A. retriever_only  : Direct semantic search over ICD-10 catalog
  B. top1_filter     : Level 1 Top-1 group -> filtered retriever
  C. top3_union      : Level 1 Top-3 groups -> union -> filtered retriever

Level 2 classifiers are NOT used.
"""

from __future__ import annotations

import json
import time
from collections import defaultdict
from pathlib import Path

import numpy as np
import torch
from transformers import AutoModelForSequenceClassification, AutoTokenizer

REQUIRED_FILES = ["config.json", "model.safetensors", "label_classes.txt"]


GROUP_MERGE = {
    "Khác": "Khác",
    "Khác (Tiết niệu/Sinh dục/Da liễu/Chấn thương...)": "Khác",
}

KNOWN_GROUPS = [
    "Bệnh truyền nhiễm",
    "Cơ xương khớp",
    "Hô hấp",
    "Khác",
    "Nội tiết/Dinh dưỡng/Chuyển hóa",
    "Thần kinh",
    "Tiêu hóa",
    "Tuần hoàn",
    "Tâm thần",
    "Ung bướu",
]


def _merge_group(name: str) -> str:
    return GROUP_MERGE.get(name, name)


class V3Pipeline:
    """Level 1 soft-prior + Retriever ICD-10 pipeline (no Level 2)."""

    def __init__(self, hierarchical_dir: str, retriever, device = None):
        self.hierarchical_dir = Path(hierarchical_dir)
        self.retriever = retriever
        if device is None:
            device = "cuda" if torch.cuda.is_available() else "cpu"
        self.device = torch.device(device)
        self.level1_model = None
        self.level1_tokenizer = None
        self.level1_classes = []
        self.level1_loaded = False
        self.level1_error = None
        self.disease_to_group = {}
        self.group_to_diseases = {}
        self.disease_to_icd10_idx = {}
        self._mapping_built = False
        self._load()

    def _load(self):
        self._load_level1()
        self._load_mappings()
        self._build_disease_icd10_mapping()

    def _load_level1(self):
        l1_dir = self.hierarchical_dir / "level1_group"
        if not l1_dir.exists():
            self.level1_error = "L1 dir not found: " + str(l1_dir)
            return
        missing = [f for f in REQUIRED_FILES if not (l1_dir / f).exists()]
        if missing:
            self.level1_error = "L1 missing: " + ", ".join(missing)
            return
        try:
            cp = l1_dir / "label_classes.txt"
            if cp.exists():
                self.level1_classes = cp.read_text(encoding="utf-8").strip().splitlines()
            self.level1_tokenizer = AutoTokenizer.from_pretrained(str(l1_dir), use_fast=False)
            self.level1_model = AutoModelForSequenceClassification.from_pretrained(str(l1_dir))
            self.level1_model.to(self.device)
            self.level1_model.eval()
            self.level1_loaded = True
        except Exception as exc:
            self.level1_error = "L1 load: " + str(exc)

    def _load_mappings(self):
        d2g_path = self.hierarchical_dir / "level1_group" / "disease_to_group.json"
        if d2g_path.exists():
            raw = json.loads(d2g_path.read_text(encoding="utf-8"))
            self.disease_to_group = {d: _merge_group(g) for d, g in raw.items()}
        else:
            fb = self.hierarchical_dir.parent.parent / "data" / "icd10_group_mapping.json"
            if fb.exists():
                raw = json.loads(fb.read_text(encoding="utf-8"))
                self.disease_to_group = {d: _merge_group(g) for d, g in raw.items()}
        g2d = defaultdict(list)
        for disease, group in self.disease_to_group.items():
            g2d[group].append(disease)
        self.group_to_diseases = {g: sorted(ds) for g, ds in g2d.items()}

    def _build_disease_icd10_mapping(self):
        if not self.disease_to_group or self.retriever is None:
            return
        if not self.retriever.is_loaded:
            return
        emb = self.retriever.embeddings
        if emb is None or self.retriever.catalog_entries is None:
            return
        disease_names = list(self.disease_to_group.keys())
        if not disease_names:
            return
        disease_embs = self.retriever.encode_batch(disease_names)
        sims = np.dot(disease_embs, emb.T)
        for i, name in enumerate(disease_names):
            best_idx = int(np.argmax(sims[i]))
            self.disease_to_icd10_idx[name] = best_idx
        self._mapping_built = True
    @torch.no_grad()
    def predict_group(self, text, top_k = 3):
        if not self.level1_loaded:
            raise RuntimeError(self.level1_error or "L1 not loaded")
        t0 = time.perf_counter()
        inputs = self.level1_tokenizer(text, return_tensors="pt", truncation=True, padding=True, max_length=128).to(self.device)
        probs = torch.softmax(self.level1_model(**inputs).logits, dim=-1).cpu().numpy().flatten()
        top_indices = np.argsort(probs)[::-1][:top_k]
        classes = self.level1_classes or [f"CLASS_{i}" for i in range(len(probs))]
        groups = []
        for idx in top_indices:
            gname = classes[idx] if idx < len(classes) else f"CLASS_{idx}"
            groups.append({"group": gname, "confidence": round(float(probs[idx]), 6)})
        elapsed = (time.perf_counter() - t0) * 1000.0
        return {"groups": groups, "inference_time_ms": round(elapsed, 2)}

    def predict(self, text, mode = "top3_union", top_k = 5):
        t_total = time.perf_counter()
        if mode == "retriever_only":
            result = self._retriever_only(text, top_k)
        elif mode == "top1_filter":
            result = self._filtered_retriever(text, top_k_groups=1, top_k_out=top_k)
        elif mode == "top3_union":
            result = self._filtered_retriever(text, top_k_groups=3, top_k_out=top_k)
        else:
            raise ValueError("Unknown mode: " + mode)
        result["inference_time_ms"] = round((time.perf_counter() - t_total) * 1000.0, 2)
        result["mode"] = mode
        return result

    def _retriever_only(self, text, top_k):
        results = self.retriever.search(text, top_k=top_k)
        return {"icd10_codes": [{"code": r["icd10_code"], "description": r["disease_name_vi"], "similarity": r["similarity"], "chapter": r.get("chapter_name_vi", "")} for r in results]}

    def _filtered_retriever(self, text, top_k_groups = 3, top_k_out = 5):
        if not self.level1_loaded:
            raise RuntimeError(self.level1_error or "L1 not loaded")
        if self.retriever is None or not self.retriever.is_loaded:
            raise RuntimeError("Retriever not loaded")
        if not self._mapping_built:
            return self._retriever_only(text, top_k_out)
        group_result = self.predict_group(text, top_k=top_k_groups)
        groups = group_result["groups"]
        candidate_indices = set()
        group_priors = {}
        for g in groups:
            gname = g["group"]
            group_priors[gname] = g["confidence"]
            diseases = self.group_to_diseases.get(gname, [])
            for disease in diseases:
                idx = self.disease_to_icd10_idx.get(disease)
                if idx is not None:
                    candidate_indices.add(idx)
        # Also add top global retriever matches to avoid missing codes outside predicted groups
        global_results = self.retriever.search(text, top_k=top_k_out * 2)
        for r in global_results:
            idx = r.get("_catalog_idx")
            if idx is not None:
                candidate_indices.add(idx)

        if not candidate_indices:
            return self._retriever_only(text, top_k_out)
        query_emb = self.retriever.encode(text)
        idx_list = sorted(candidate_indices)
        filtered_embs = self.retriever.embeddings[idx_list]
        sims = np.dot(filtered_embs, query_emb)
        idx_to_gp = {}
        for g in groups:
            gname = g["group"]
            prob = g["confidence"]
            diseases = self.group_to_diseases.get(gname, [])
            for disease in diseases:
                idx = self.disease_to_icd10_idx.get(disease)
                if idx is not None:
                    idx_to_gp[idx] = max(idx_to_gp.get(idx, 0.0), prob)
        alpha = 0.7
        beta = 0.3
        scores = np.zeros(len(idx_list), dtype=np.float32)
        for i, idx in enumerate(idx_list):
            scores[i] = alpha * sims[i] + beta * idx_to_gp.get(idx, 0.0)
        top_indices = np.argsort(scores)[::-1][:top_k_out]
        results = []
        for pos in top_indices:
            idx = idx_list[pos]
            entry = self.retriever.catalog_entries[idx]
            results.append({
                "code": entry["icd10_code"],
                "description": entry["disease_name_vi"],
                "similarity": round(float(sims[pos]), 6),
                "group_prior": round(idx_to_gp.get(idx, 0.0), 6),
                "combined_score": round(float(scores[pos]), 6),
                "chapter": entry.get("chapter_name_vi", ""),
            })
        return {"icd10_codes": results, "groups": groups, "candidate_count": len(candidate_indices)}

    @property
    def is_loaded(self):
        return self.level1_loaded

    def get_info(self):
        return {"pipeline": "v3-level1-retriever", "pipeline_version": "3.0",
            "level1": {"type": "group-classifier", "num_groups": len(self.level1_classes),
                "is_loaded": self.level1_loaded, "error": self.level1_error,
                "groups": self.level1_classes[:10] if self.level1_classes else []},
            "retriever": {"catalog_size": len(self.retriever.catalog_entries) if self.retriever and self.retriever.catalog_entries else 0,
                "is_loaded": self.retriever is not None and self.retriever.is_loaded},
            "mapping": {"disease_to_icd10_built": self._mapping_built,
                "disease_count": len(self.disease_to_icd10_idx),
                "group_count": len(self.group_to_diseases)},
            "modes": ["retriever_only", "top1_filter", "top3_union"],
            "device": self.device.type, "framework": "pytorch"}