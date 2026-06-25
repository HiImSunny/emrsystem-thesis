import json
import logging
from typing import Dict, Any, List, Optional
from services.llm_client import LLMRouter, LLMClientError
from services.rag_engine import RAGEngine

logger = logging.getLogger(__name__)

class ClinicalDiagnosisService:
    """Service to handle AI Clinical Diagnosis Assistant (AI #1)"""
    
    def __init__(self, rag_engine: RAGEngine):
        self.rag_engine = rag_engine
        
    def diagnose(self, patient_data: Dict[str, Any], ai_settings: Dict[str, Any]) -> Dict[str, Any]:
        """
        Perform RAG-augmented clinical diagnosis using LLM Router.
        Returns a dict containing the parsed JSON diagnosis or throws an error.
        """
        # 1. Retrieve RAG Context
        symptoms = patient_data.get("symptoms", [])
        chief_complaint = patient_data.get("chief_complaint", "")
        clinical_notes = patient_data.get("clinical_notes", "")
        
        if ai_settings.get("disable_rag", False):
            rag_context = "Không sử dụng phác đồ điều trị và tra cứu danh mục."
        else:
            rag_context = self.rag_engine.build_rag_context(
                symptoms=symptoms,
                chief_complaint=chief_complaint,
                clinical_notes=clinical_notes
            )
        
        # 2. Build the LLM System Instruction & Prompt
        system_instruction = (
            "Bạn là một Trợ lý Bác sĩ Lâm sàng AI chuyên nghiệp tại Việt Nam. "
            "Nhiệm vụ của bạn là phân tích thông tin bệnh án lâm sàng của bệnh nhân, "
            "sử dụng tài liệu hướng dẫn phác đồ điều trị được cung cấp (RAG) và kiến thức y khoa của mình, "
            "để đưa ra gợi ý chẩn đoán ban đầu chuẩn xác, biện luận lâm sàng chi tiết, đề xuất cận lâm sàng "
            "và tóm tắt bệnh án.\n\n"
            "QUY TẮC QUAN TRỌNG:\n"
            "1. Luôn phản hồi bằng tiếng Việt y khoa chuẩn xác, trang trọng.\n"
            "2. Luôn đính kèm cảnh báo: 'Kết quả chỉ mang tính tham khảo, không thay thế chẩn đoán của bác sĩ'.\n"
            "3. Bạn phải xuất ra kết quả ở định dạng JSON duy nhất khớp CHÍNH XÁC với cấu trúc được định nghĩa bên dưới. "
            "Không viết thêm bất kỳ lời dẫn hay giải thích nào ngoài khối JSON đó."
        )
        
        # Format patient details for prompt
        age = patient_data.get("age", "Chưa rõ")
        gender = patient_data.get("gender", "Chưa rõ")
        history_of_present_illness = patient_data.get("history_of_present_illness", "Chưa ghi nhận")
        physical_examination = patient_data.get("physical_examination", "Chưa ghi nhận")
        medical_history = patient_data.get("medical_history", "Chưa ghi nhận")
        allergies = patient_data.get("allergies", "Chưa ghi nhận")
        
        vitals = patient_data.get("vitals", {})
        temp = vitals.get("temperature", "Chưa đo")
        bp = vitals.get("blood_pressure", "Chưa đo")
        hr = vitals.get("heart_rate", "Chưa đo")
        rr = vitals.get("respiratory_rate", "Chưa đo")
        weight = vitals.get("weight", "Chưa đo")
        height = vitals.get("height", "Chưa đo")
        spo2 = vitals.get("spo2", "Chưa đo")
        
        prompt = f"""
THÔNG TIN LÂM SÀNG CỦA BỆNH NHÂN:
- Tuổi: {age} | Giới tính: {gender}
- Lý do vào viện (Chief Complaint): {chief_complaint}
- Bệnh sử (History of Present Illness - HPI): {history_of_present_illness}
- Khám thực thể (Physical Examination): {physical_examination}
- Tiền sử bệnh (Medical History): {medical_history}
- Dị ứng (Allergies): {allergies}
- Ghi chú lâm sàng khác: {clinical_notes}
- Triệu chứng ghi nhận: {", ".join(symptoms) if symptoms else "Không có ghi chú cụ thể"}
- Sinh hiệu (Vital Signs):
  + Nhiệt độ: {temp}°C
  + Huyết áp: {bp} mmHg
  + Nhịp tim: {hr} lần/phút
  + Nhịp thở: {rr} lần/phút
  + SpO2: {spo2}%
  + Cân nặng: {weight} kg | Chiều cao: {height} cm

TÀI LIỆU THAM KHẢO Y KHOA & TRA CỨU ICD-10 (RAG CONTEXT):
{rag_context}

YÊU CẦU ĐẦU RA (JSON FORMAT):
Bạn phải trả về một đối tượng JSON có các thuộc tính sau:
{{
  "suggested_diagnosis": "Tên chẩn đoán sơ bộ bằng tiếng Việt kèm mã ICD-10 trong ngoặc đơn, ví dụ: 'Sốt xuất huyết Dengue (A90)'",
  "confidence": 0.85, // Số thực từ 0.0 đến 1.0 thể hiện mức độ tin cậy
  "candidates": [
    {{
      "icd10_code": "Mã ICD-10 chính xác",
      "disease_name": "Tên bệnh tiếng Việt tương ứng",
      "confidence": 0.85,
      "source": "LLM hoặc RAG"
    }},
    // Thêm tối đa 3-4 chẩn đoán phân biệt khác
  ],
  "reasoning": [
    "Dẫn chứng 1 dựa trên triệu chứng và sinh hiệu",
    "Dẫn chứng 2 từ tiền sử/bệnh sử để củng cố chẩn đoán",
    "Lý luận loại trừ các chẩn đoán khác"
  ],
  "recommended_tests": [
    "Tên xét nghiệm 1 (lý do đề xuất)",
    "Tên xét nghiệm 2 (lý do đề xuất)"
  ],
  "clinical_summary": "Tóm tắt ngắn gọn bệnh án của bệnh nhân (HPI + khám thực thể + chẩn đoán đề xuất)",
  "warnings": [
    "Dấu hiệu cảnh báo nguy hiểm 1 cần nhập viện ngay",
    "Lưu ý chống chỉ định sử dụng thuốc (nếu có)"
  ]
}}
"""
        
        # 3. Call LLM Router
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
                json_mode=True,
                system_instruction=system_instruction
            )
            
            # Clean markdown codeblocks in case LLM wraps JSON in ```json ... ```
            cleaned_text = response_text.strip()
            if cleaned_text.startswith("```"):
                lines = cleaned_text.split("\n")
                if lines[0].startswith("```"):
                    lines = lines[1:]
                if lines and lines[-1].strip() == "```":
                    lines = lines[:-1]
                cleaned_text = "\n".join(lines).strip()
                
            # Parse JSON
            result_json = json.loads(cleaned_text)
            
            # Enrich with metadata
            result_json["provider_used"] = provider
            result_json["rag_applied"] = len(symptoms) > 0 or len(chief_complaint) > 0
            
            return result_json
            
        except json.JSONDecodeError as e:
            logger.error(f"Failed to parse JSON response from LLM: {response_text}. Error: {e}")
            raise LLMClientError(f"Phản hồi từ AI không đúng định dạng JSON: {e}")
        except Exception as e:
            logger.error(f"Diagnosis generation failed: {e}")
            raise e
