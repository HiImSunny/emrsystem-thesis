"""Prototype-based ICD Retriever using ViHealthBERT + centroid embeddings.

Each ICD code is represented as the centroid embedding of all ViMedical
question embeddings that map to that code. This creates a rich semantic
prototype that captures symptom distributions rather than just the ICD title.
"""
from __future__ import annotations

import json
from pathlib import Path
from typing import Any

import numpy as np
import torch
from transformers import AutoModel, AutoTokenizer

MODEL_NAME = "demdecuong/vihealthbert-base-syllable"
EXPECTED_DIM = 768


class PrototypeICDRetriever:
    """ViHealthBERT-based prototype ICD retriever.

    Parameters
    ----------
    model_name : str
        HuggingFace model name for ViHealthBERT.
    device : str | None
        Torch device.
    """

    def __init__(
        self,
        model_name: str = MODEL_NAME,
        device: str | None = None,
    ):
        if device is None:
            device = "cuda" if torch.cuda.is_available() else "cpu"
        self.device = torch.device(device)
        self.model_name = model_name

        self.tokenizer: Any = AutoTokenizer.from_pretrained(model_name)
        self.model: Any = AutoModel.from_pretrained(model_name)
        self.model.to(self.device)
        self.model.eval()

        self.prototypes: np.ndarray | None = None
        self.icd_codes: list[str] | None = None
        self.prototype_sizes: dict[str, int] | None = None
        self.is_loaded: bool = False

    @torch.no_grad()
    def encode(self, text: str) -> np.ndarray:
        inputs = self.tokenizer(
            text, return_tensors="pt", truncation=True, padding=True, max_length=256
        ).to(self.device)
        outputs = self.model(**inputs)
        last_hidden = outputs.last_hidden_state
        attention_mask = inputs["attention_mask"]
        input_mask_expanded = attention_mask.unsqueeze(-1).expand(last_hidden.size()).float()
        sum_embeddings = torch.sum(last_hidden * input_mask_expanded, dim=1)
        sum_mask = torch.clamp(input_mask_expanded.sum(dim=1), min=1e-9)
        embedding = sum_embeddings / sum_mask
        embedding = embedding / embedding.norm(p=2, dim=1, keepdim=True)
        return embedding.cpu().numpy().flatten().astype(np.float32)

    def encode_batch(self, texts: list[str], batch_size: int = 64) -> np.ndarray:
        all_embeddings: list[np.ndarray] = []
        for i in range(0, len(texts), batch_size):
            batch = texts[i: i + batch_size]
            inputs = self.tokenizer(
                batch, return_tensors="pt", truncation=True, padding=True, max_length=256
            ).to(self.device)
            with torch.no_grad():
                outputs = self.model(**inputs)
                last_hidden = outputs.last_hidden_state
                attention_mask = inputs["attention_mask"]
                input_mask_expanded = attention_mask.unsqueeze(-1).expand(last_hidden.size()).float()
                sum_embeddings = torch.sum(last_hidden * input_mask_expanded, dim=1)
                sum_mask = torch.clamp(input_mask_expanded.sum(dim=1), min=1e-9)
                batch_embeds = sum_embeddings / sum_mask
                batch_embeds = batch_embeds / batch_embeds.norm(p=2, dim=1, keepdim=True)
            all_embeddings.append(batch_embeds.cpu().numpy())
        return np.concatenate(all_embeddings, axis=0).astype(np.float32)

    def search(
        self,
        query: str,
        top_k: int = 10,
    ) -> list[dict[str, Any]]:
        if not self.is_loaded or self.prototypes is None or self.icd_codes is None:
            raise RuntimeError("PrototypeICDRetriever not loaded.")
        query_emb = self.encode(query)
        similarities = np.dot(self.prototypes, query_emb)
        top_indices = np.argsort(similarities)[::-1][:top_k]
        results = []
        for idx in top_indices:
            icd = self.icd_codes[idx]
            results.append({
                "icd10_code": icd,
                "similarity": float(similarities[idx]),
                "prototype_size": self.prototype_sizes.get(icd, 0) if self.prototype_sizes else 0,
            })
        return results

    @classmethod
    def load(
        cls,
        index_path: str | Path,
        model_name: str = MODEL_NAME,
        device: str | None = None,
    ) -> PrototypeICDRetriever:
        retriever = cls(model_name=model_name, device=device)
        data = json.loads(Path(index_path).read_text(encoding="utf-8"))
        retriever.prototypes = np.array(data["prototypes"], dtype=np.float32)
        retriever.icd_codes = data["icd_codes"]
        retriever.prototype_sizes = dict(zip(data["icd_codes"], data["prototype_sizes"]))
        retriever.is_loaded = True
        return retriever

    def save(self, index_path: str | Path) -> None:
        if self.prototypes is None or self.icd_codes is None:
            raise RuntimeError("Nothing to save.")
        data = {
            "prototypes": self.prototypes.tolist(),
            "icd_codes": self.icd_codes,
            "prototype_sizes": [self.prototype_sizes.get(c, 0) for c in self.icd_codes] if self.prototype_sizes else [],
            "model_name": self.model_name,
            "dim": EXPECTED_DIM,
            "n_codes": len(self.icd_codes),
        }
        Path(index_path).write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")
