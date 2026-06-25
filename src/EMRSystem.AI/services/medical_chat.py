import logging
from typing import Dict, Any, List, Optional
from services.llm_client import LLMRouter, LLMClientError
from services.rag_engine import RAGEngine

logger = logging.getLogger(__name__)

class MedicalChatService:
    """Service to handle AI Medical Knowledge Chat (AI #2)"""
    
    def __init__(self, rag_engine: RAGEngine):
        self.rag_engine = rag_engine
        
    def chat(self, history: List[Dict[str, str]], context: Optional[str], ai_settings: Dict[str, Any]) -> Dict[str, Any]:
        """
        Chat with medical context and guidelines (RAG).
        history is a list of {'role': 'user'|'model', 'content': '...'}
        """
        latest_message = history[-1]["content"] if history else ""
        
        # 1. Dynamically retrieve guidelines using latest message as query
        rag_context = ""
        try:
            rag_context = self.rag_engine.build_rag_context(
                symptoms=[],
                chief_complaint=latest_message,
                clinical_notes=""
            )
        except Exception as e:
            logger.warning(f"Failed to build RAG context for chat: {e}")
            
        # 2. Build the System Instruction
        system_instruction = (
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
        
        # 3. Construct the prompt with context, RAG, and history
        prompt_parts = []
        if context and context.strip():
            prompt_parts.append(f"BỐI CẢNH LÂM SÀNG BỆNH NHÂN ĐANG ĐIỀU TRỊ:\n{context}\n")
            
        if rag_context and rag_context.strip():
            prompt_parts.append(f"HƯỚNG DẪN ĐIỀU TRỊ THAM KHẢO (RAG CONTEXT):\n{rag_context}\n")
            
        prompt_parts.append("LỊCH SỬ CUỘC HỘI THOẠI GIỮA BÁC SĨ VÀ AI:")
        for msg in history[:-1]:
            role_display = "Bác sĩ" if msg["role"] == "user" else "Trợ lý AI"
            prompt_parts.append(f"{role_display}: {msg['content']}")
            
        # Add latest query
        prompt_parts.append(f"Bác sĩ (câu hỏi mới): {latest_message}")
        prompt_parts.append("Trợ lý AI: ")
        
        prompt = "\n".join(prompt_parts)
        
        # 4. Route request to LLM client
        router = LLMRouter(
            gemini_key=ai_settings.get("gemini_api_key", ""),
            gemini_model=ai_settings.get("gemini_model", "gemini-3.1-flash-lite"),
            ollama_url=ai_settings.get("ollama_base_url", "http://localhost:11434"),
            ollama_model=ai_settings.get("ollama_model", "qwen3:8b"),
            priority=ai_settings.get("provider_priority", "gemini_first")
        )
        
        try:
            response_text, provider = router.generate(
                prompt=prompt,
                json_mode=False,
                system_instruction=system_instruction
            )
            
            return {
                "success": True,
                "content": response_text,
                "provider_used": provider
            }
        except Exception as e:
            logger.error(f"Chat generation failed: {e}")
            raise e
