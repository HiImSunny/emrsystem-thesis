"""Medical Analysis Service — ViHealthBERT-based structured clinical reasoning.

Sits between RAG retrieval and LLM text generation in the chat pipeline:
    RAG → ViHealthBERT ANALYSIS → LLM (text tuning only)

ViHealthBERT models used:
    1. Clinical Routing (15-group classifier) → specialty group + confidence
    2. V5 Prototype ICD Retriever → top-K ICD candidates by centroid similarity
    3. ICD-10 Semantic Retriever → broad ICD matches (via RAG engine)
    4. Clinical Guidelines → keyword-matched treatment protocols (via RAG engine)

The LLM receives structured JSON and ONLY formats/polishes it into natural
Vietnamese — it NEVER generates medical content independently.
"""

from __future__ import annotations

import json
import logging
import time
from typing import Any

logger = logging.getLogger(__name__)


class MedicalAnalysisService:
    """Orchestrates ViHealthBERT models into structured clinical analysis.

    Parameters
    ----------
    clinical_routing : ClinicalRoutingService or None
        15-group ViHealthBERT specialty classifier.
    v5_pipeline : V5Pipeline or None
        Prototype ICD retriever (412 ICD centroids).
    rag_engine : RAGEngine or None
        ICD-10 semantic retriever + clinical guidelines.
    """

    def __init__(
        self,
        clinical_routing=None,
        v5_pipeline=None,
        rag_engine=None,
    ):
        self.clinical_routing = clinical_routing
        self.v5_pipeline = v5_pipeline
        self.rag_engine = rag_engine

    def analyze(
        self,
        chat_query: str,
        record_context: str | None = None,
        top_k_icd: int = 5,
    ) -> dict[str, Any]:
        """Run full ViHealthBERT analysis pipeline on a chat query.

        Returns a structured dict ready for JSON serialization and LLM consumption.
        """
        t0 = time.perf_counter()

        result: dict[str, Any] = {
            "clinical_group": None,
            "group_confidence": 0.0,
            "confidence_level": "unavailable",
            "show_suggestion": False,
            "icd_candidates": [],
            "retriever_top1": None,
            "retriever_top1_similarity": 0.0,
            "rag_icd_matches": [],
            "rag_guidelines": [],
            "available": False,
            "inference_time_ms": 0.0,
        }

        lived = 0

        # --- Stage 1: Clinical Routing (ViHealthBERT 15-group classifier) ---
        if self.clinical_routing is not None and self.clinical_routing.loaded:
            try:
                routing_result = self.clinical_routing.predict(chat_query)
                result["clinical_group"] = routing_result["group"]
                result["group_confidence"] = routing_result["confidence"]
                result["confidence_level"] = routing_result["confidence_level"]
                result["show_suggestion"] = routing_result["show_suggestion"]
                lived += 1
                logger.debug(
                    "ViHealthBERT Routing: group=%s confidence=%.4f",
                    routing_result["group"],
                    routing_result["confidence"],
                )
            except Exception:
                logger.warning("Clinical routing failed", exc_info=True)

        # --- Stage 2: V5 Prototype ICD Retrieval (ViHealthBERT centroids) ---
        if self.v5_pipeline is not None and self.v5_pipeline.is_loaded:
            try:
                v5_result = self.v5_pipeline.predict(chat_query, top_k=top_k_icd)
                result["icd_candidates"] = v5_result.get("candidates", [])
                result["retriever_top1"] = v5_result.get("retriever_top1")
                result["retriever_top1_similarity"] = v5_result.get(
                    "retriever_top1_similarity", 0.0
                )
                lived += 1
                logger.debug(
                    "V5 Prototype: top1=%s similarity=%.4f candidates=%d",
                    result["retriever_top1"],
                    result["retriever_top1_similarity"],
                    len(result["icd_candidates"]),
                )
            except Exception:
                logger.warning("V5 prototype retrieval failed", exc_info=True)

        # --- Stage 3: RAG Context (ICD-10 semantic search + guidelines) ---
        if self.rag_engine is not None:
            try:
                rag_raw = self.rag_engine.build_rag_context_raw(
                    symptoms=[],
                    chief_complaint=chat_query,
                    clinical_notes=record_context or "",
                )
                result["rag_icd_matches"] = rag_raw.get("icd10_matches", [])
                result["rag_guidelines"] = rag_raw.get("guidelines", [])
                if result["rag_icd_matches"] or result["rag_guidelines"]:
                    lived += 1
                logger.debug(
                    "RAG: icd_matches=%d guidelines=%d",
                    len(result["rag_icd_matches"]),
                    len(result["rag_guidelines"]),
                )
            except Exception:
                logger.warning("RAG context build failed", exc_info=True)

        result["available"] = lived > 0
        result["components_live"] = lived
        result["inference_time_ms"] = round(
            (time.perf_counter() - t0) * 1000.0, 2
        )

        if not result["available"]:
            logger.warning(
                "MedicalAnalysisService: no ViHealthBERT components available"
            )

        return result

    def format_for_llm(self, analysis: dict[str, Any]) -> str:
        """Serialize analysis dict as a formatted JSON block for the LLM prompt."""
        return json.dumps(analysis, ensure_ascii=False, indent=2)

    def build_analysis_prompt(
        self,
        analysis: dict[str, Any],
        history: list[dict[str, str]],
        record_context: str | None = None,
    ) -> str:
        """Build the full analysis prompt with structured data for the LLM.

        The LLM receives this structured JSON and only formats/explains it.
        """
        analysis_json = self.format_for_llm(analysis)

        prompt_parts = [
            "DƯỚI ĐÂY LÀ KẾT QUẢ PHÂN TÍCH Y KHOA CÓ CẤU TRÚC TỪ VIHEALTHBERT.\n"
            "NHIỆM VỤ CỦA BẠN LÀ ĐỊNH DẠNG VÀ DIỄN GIẢI LẠI THÀNH VĂN BẢN "
            "TIẾNG VIỆT TỰ NHIÊN, MẠCH LẠC CHO BÁC SĨ.\n"
            "KHÔNG TỰ Ý THÊM KIẾN THỨC Y KHOA NGOÀI NỘI DUNG NÀY.",
        ]

        if record_context and record_context.strip():
            prompt_parts.append(
                f"\nBỐI CẢNH LÂM SÀNG BỆNH NHÂN:\n{record_context}"
            )

        prompt_parts.append(
            f"\nPHÂN TÍCH VIHEALTHBERT:\n```json\n{analysis_json}\n```"
        )

        if history:
            prompt_parts.append("\nLỊCH SỬ CUỘC HỘI THOẠI:")
            for msg in history:
                role_display = "Bác sĩ" if msg["role"] == "user" else "Trợ lý AI"
                prompt_parts.append(f"{role_display}: {msg['content']}")

        prompt_parts.append(
            "\nHãy trình bày phân tích trên thành câu trả lời y khoa "
            "bằng tiếng Việt, sử dụng Markdown để định dạng."
        )
        prompt_parts.append("Trợ lý AI: ")

        return "\n".join(prompt_parts)
