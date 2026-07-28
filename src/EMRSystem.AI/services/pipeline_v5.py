"""V5 Pipeline: Prototype ICD Retrieval (PURE RETRIEVER).

V5 is the ONLY component that produces ICD-10 candidates.
Gemini is NOT involved in ICD generation, ranking, or selection.

Architecture:
    Question
        |
        v
    ViHealthBERT Encoder (PrototypeICDRetriever)
        |
        v
    Prototype ICD Retriever (centroid search over 412 ICD prototypes)
        |
        v
    Top-K ICD Candidates (ranked by cosine similarity)

No Level-1, Level-2, disease classifier, disease-to-ICD heuristic mapping,
or LLM reranker involvement.
"""
from __future__ import annotations

import time
from typing import Any

from services.prototype_retriever import PrototypeICDRetriever


class V5Pipeline:
    """Prototype-based ICD retrieval pipeline (V5) — pure retriever, no LLM.

    Parameters
    ----------
    prototype_retriever : PrototypeICDRetriever
        Loaded prototype retriever with centroid embeddings.
    top_k : int
        Number of candidates to retrieve (default 10).
    """

    def __init__(
        self,
        prototype_retriever: PrototypeICDRetriever,
        top_k: int = 10,
    ):
        self.retriever = prototype_retriever
        self.top_k = top_k

    @property
    def is_loaded(self) -> bool:
        return self.retriever.is_loaded

    def predict(
        self,
        text: str,
        top_k: int | None = None,
    ) -> dict[str, Any]:
        t_total = time.perf_counter()
        k = top_k or self.top_k

        candidates = self.retriever.search(text, top_k=k)

        result = {
            "candidates": candidates,
            "candidate_count": len(candidates),
            "retriever_top1": candidates[0]["icd10_code"] if candidates else None,
            "retriever_top1_similarity": candidates[0]["similarity"] if candidates else 0.0,
            "inference_time_ms": round((time.perf_counter() - t_total) * 1000.0, 2),
        }
        return result

    def get_info(self) -> dict:
        return {
            "pipeline": "v5-prototype-icd-retriever",
            "pipeline_version": "5.0",
            "prototype_retriever": {
                "n_prototypes": len(self.retriever.icd_codes) if self.retriever.icd_codes else 0,
                "is_loaded": self.retriever.is_loaded,
            },
            "top_k": self.top_k,
        }
