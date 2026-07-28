import logging
from typing import Dict, Any, List, Optional

from services.llm_client import LLMRouter
from services.rag_engine import RAGEngine

logger = logging.getLogger(__name__)


SYSTEM_INSTRUCTION_STANDARD = (
    "Bạn là một Trợ lý Bác sĩ Y khoa AI chuyên nghiệp tại Việt Nam. "
    "Nhiệm vụ của bạn là hỗ trợ bác sĩ tư vấn chuyên môn y khoa, giải thích phác đồ điều trị, "
    "tra cứu hướng dẫn ICD-10 và hướng dẫn lâm sàng.\n\n"
    "HƯỚNG DẪN TRẢ LỜI:\n"
    "1. Luôn phản hồi bằng tiếng Việt y khoa chuẩn xác, ngắn gọn, súc tích và có tính khoa học cao.\n"
    "2. Nếu có thông tin bệnh án (CONTEXT) được cung cấp, hãy tham chiếu thông tin đó để trả lời câu hỏi cụ thể về ca bệnh.\n"
    "3. Nếu có hướng dẫn điều trị (RAG CONTEXT) được cung cấp, hãy dựa vào đó để đưa ra tư vấn chuyên môn chuẩn phác đồ.\n"
    "4. Định dạng câu trả lời bằng Markdown (ví dụ: dùng danh sách thụt lề, in đậm từ khóa quan trọng) để bác sĩ dễ đọc.\n"
    "5. Luôn đính kèm cảnh báo ở dòng cuối cùng: '*Kết quả chỉ mang tính tham khảo, bác sĩ cần tự chịu trách nhiệm về quyết định điều trị lâm sàng.*'"
)

SYSTEM_INSTRUCTION_TUNING = (
    "Bạn là một Trợ lý Định dạng Văn bản Y khoa AI. "
    "NHIỆM VỤ DUY NHẤT của bạn là định dạng và diễn giải phân tích y khoa "
    "có cấu trúc (từ ViHealthBERT) thành văn bản tiếng Việt tự nhiên, "
    "mạch lạc, dễ đọc cho bác sĩ.\n\n"
    "QUAN TRỌNG:\n"
    "1. KHÔNG tự ý thêm kiến thức y khoa mới ngoài nội dung phân tích được cung cấp.\n"
    "2. KHÔNG thay đổi, thêm, xóa hoặc ghi đè mã ICD-10.\n"
    "3. KHÔNG đưa ra chẩn đoán mới hoặc khuyến nghị điều trị mới.\n"
    "4. Chỉ diễn giải, sắp xếp và trình bày lại thông tin có sẵn trong PHÂN TÍCH VIHEALTHBERT.\n"
    "5. Định dạng câu trả lời bằng Markdown (dùng danh sách thụt lề, in đậm từ khóa) để bác sĩ dễ đọc.\n"
    "6. Luôn đính kèm cảnh báo ở dòng cuối cùng: '*Kết quả chỉ mang tính tham khảo, bác sĩ cần tự chịu trách nhiệm về quyết định điều trị lâm sàng.*'"
)


class MedicalChatService:
    """Service to handle AI Medical Knowledge Chat (AI #2).

    Supports two pipelines:
        "rag_llm" (default) — RAG retrieval → LLM generates full response
        "rag_vihealthbert_llm" — RAG → ViHealthBERT analysis → LLM text tuning only
    """

    def __init__(self, rag_engine: RAGEngine, medical_analysis=None):
        self.rag_engine = rag_engine
        self.medical_analysis = medical_analysis

    def chat(
        self,
        history: List[Dict[str, str]],
        context: Optional[str],
        ai_settings: Dict[str, Any],
        disable_rag: bool = False,
        pipeline: str = "rag_llm",
    ) -> Dict[str, Any]:
        """Chat with medical context and guidelines.

        Parameters
        ----------
        pipeline : str
            "rag_llm" — RAG context → LLM generates response (current behavior).
            "rag_vihealthbert_llm" — RAG → ViHealthBERT structured analysis → LLM formats only.
        """
        latest_message = history[-1]["content"] if history else ""

        if pipeline == "rag_vihealthbert_llm" and self.medical_analysis is not None:
            return self._chat_vihealthbert(
                history=history,
                context=context,
                latest_message=latest_message,
                ai_settings=ai_settings,
                disable_rag=disable_rag,
            )

        return self._chat_standard(
            history=history,
            context=context,
            latest_message=latest_message,
            ai_settings=ai_settings,
            disable_rag=disable_rag,
        )

    def _chat_vihealthbert(
        self,
        history: List[Dict[str, str]],
        context: Optional[str],
        latest_message: str,
        ai_settings: Dict[str, Any],
        disable_rag: bool = False,
    ) -> Dict[str, Any]:
        """ViHealthBERT pipeline: RAG → ViHealthBERT structured analysis → LLM formats only."""
        record_context = context if context and context.strip() else None

        analysis = self.medical_analysis.analyze(
            chat_query=latest_message,
            record_context=record_context,
            top_k_icd=5,
        )

        if not analysis.get("available"):
            logger.warning(
                "ViHealthBERT analysis unavailable (no components live). "
                "Falling back to standard RAG→LLM pipeline."
            )
            return self._chat_standard(
                history=history,
                context=context,
                latest_message=latest_message,
                ai_settings=ai_settings,
                disable_rag=disable_rag,
            )

        prompt = self.medical_analysis.build_analysis_prompt(
            analysis=analysis,
            history=history[:-1],
            record_context=record_context,
        )

        system_instruction = SYSTEM_INSTRUCTION_TUNING

        if disable_rag:
            system_instruction += (
                "\n\nLƯU Ý: RAG context đã bị tắt cho request này "
                "(Condition A — đánh giá). Vui lòng chỉ sử dụng phân "
                "tích ViHealthBERT để định dạng phản hồi."
            )

        router = self._build_router(ai_settings)

        try:
            response_text, provider = router.generate(
                prompt=prompt,
                json_mode=False,
                system_instruction=system_instruction,
            )
            logger.info(
                "MEDICAL CHAT (ViHealthBERT pipeline): Response by provider=%s. "
                "LLM formatted ViHealthBERT analysis only — NO ICD generation.",
                provider,
            )
            return {
                "success": True,
                "content": response_text,
                "provider_used": provider,
                "pipeline": "rag_vihealthbert_llm",
                "analysis_available": analysis.get("available"),
                "analysis_inference_ms": analysis.get("inference_time_ms"),
                "analysis": analysis,
            }
        except Exception as e:
            logger.error(f"ViHealthBERT pipeline chat failed: {e}")
            raise

    def _chat_standard(
        self,
        history: List[Dict[str, str]],
        context: Optional[str],
        latest_message: str,
        ai_settings: Dict[str, Any],
        disable_rag: bool = False,
    ) -> Dict[str, Any]:
        """Standard pipeline: RAG context → LLM generates full response."""
        rag_context = ""
        if not disable_rag:
            try:
                rag_context = self.rag_engine.build_rag_context(
                    symptoms=[],
                    chief_complaint=latest_message,
                    clinical_notes="",
                )
            except Exception as e:
                logger.warning(f"Failed to build RAG context for chat: {e}")
        else:
            logger.info("RAG context disabled for this request (Condition A)")

        system_instruction = SYSTEM_INSTRUCTION_STANDARD

        prompt_parts = []
        if context and context.strip():
            prompt_parts.append(
                f"BỐI CẢNH LÂM SÀNG BỆNH NHÂN ĐANG ĐIỀU TRỊ:\n{context}\n"
            )

        if rag_context and rag_context.strip():
            prompt_parts.append(
                f"HƯỚNG DẪN ĐIỀU TRỊ THAM KHẢO (RAG CONTEXT):\n{rag_context}\n"
            )

        prompt_parts.append("LỊCH SỬ CUỘC HỘI THOẠI GIỮA BÁC SĨ VÀ AI:")
        for msg in history[:-1]:
            role_display = "Bác sĩ" if msg["role"] == "user" else "Trợ lý AI"
            prompt_parts.append(f"{role_display}: {msg['content']}")

        prompt_parts.append(f"Bác sĩ (câu hỏi mới): {latest_message}")
        prompt_parts.append("Trợ lý AI: ")

        prompt = "\n".join(prompt_parts)

        router = self._build_router(ai_settings)

        try:
            response_text, provider = router.generate(
                prompt=prompt,
                json_mode=False,
                system_instruction=system_instruction,
            )
            logger.info(
                "MEDICAL CHAT (standard): Response by provider=%s. "
                "NO ICD codes were generated or modified.",
                provider,
            )
            return {
                "success": True,
                "content": response_text,
                "provider_used": provider,
                "pipeline": "rag_llm",
                "rag_context": rag_context,
            }
        except Exception as e:
            logger.error(f"Chat generation failed: {e}")
            raise

    def _build_router(self, ai_settings: Dict[str, Any]) -> LLMRouter:
        return LLMRouter(
            gemini_key=ai_settings.get("gemini_api_key", ""),
            gemini_model=ai_settings.get("gemini_model", "gemini-3.1-flash-lite"),
            ollama_url=ai_settings.get("ollama_base_url", "http://localhost:11434"),
            ollama_model=ai_settings.get("ollama_model", "qwen3:8b"),
            priority=ai_settings.get("provider_priority", "gemini_first"),
            gemini_base_url=ai_settings.get("gemini_base_url"),
        )
