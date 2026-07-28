import logging
from typing import Dict, Any, Optional
from services.llm_client import LLMRouter, LLMClientError

logger = logging.getLogger(__name__)

class ClinicalSummaryService:
    """Service to handle AI Clinical Summary Generator (AI #3)"""
    
    def generate_summary(self, record_data: Dict[str, Any], ai_settings: Dict[str, Any]) -> Dict[str, Any]:
        """
        Generate a structured clinical summary from medical record details.
        """
        # Extract fields
        patient_name = record_data.get("patient_name", "Chưa rõ")
        age = record_data.get("age", "Chưa rõ")
        gender = record_data.get("gender", "Chưa rõ")
        visit_date = record_data.get("visit_date", "Chưa rõ")
        chief_complaint = record_data.get("chief_complaint", "Chưa ghi nhận")
        symptoms = record_data.get("symptoms", [])
        clinical_notes = record_data.get("clinical_notes", "Chưa ghi nhận")
        history_of_present_illness = record_data.get("history_of_present_illness", "Chưa ghi nhận")
        physical_examination = record_data.get("physical_examination", "Chưa ghi nhận")
        
        vitals = record_data.get("vitals", {})
        temp = vitals.get("temperature", "Chưa đo")
        bp = vitals.get("blood_pressure", "Chưa đo")
        hr = vitals.get("heart_rate", "Chưa đo")
        rr = vitals.get("respiratory_rate", "Chưa đo")
        weight = vitals.get("weight", "Chưa đo")
        height = vitals.get("height", "Chưa đo")
        
        diagnosis_text = record_data.get("diagnosis_text", "Chưa ghi nhận")
        disease_name = record_data.get("disease_name", "")
        icd10_code = record_data.get("icd10_code", "")
        differential_diagnoses = record_data.get("differential_diagnoses", "Chưa ghi nhận")
        treatment_plan = record_data.get("treatment_plan", "Chưa ghi nhận")
        follow_up_plan = record_data.get("follow_up_plan", "Chưa ghi nhận")
        
        prescriptions = record_data.get("prescriptions", [])
        
        # Build prompt formatting patient details
        prompt = f"""
Hãy tạo một văn bản Tóm tắt bệnh án lâm sàng dựa trên dữ liệu bệnh án sau:

THÔNG TIN BỆNH NHÂN:
- Họ tên: {patient_name}
- Tuổi: {age} | Giới tính: {gender}
- Ngày khám: {visit_date}

TÌNH TRẠNG LÂM SÀNG:
- Lý do vào viện: {chief_complaint}
- Triệu chứng ghi nhận: {", ".join(symptoms) if symptoms else "Không có triệu chứng cụ thể"}
- Bệnh sử (HPI): {history_of_present_illness}
- Ghi chú lâm sàng: {clinical_notes}

KHÁM THỰC THỂ & SINH HIỆU:
- Khám thực thể: {physical_examination}
- Chỉ số sinh hiệu:
  + Nhiệt độ: {temp}°C
  + Huyết áp: {bp} mmHg
  + Nhịp tim: {hr} lần/phút
  + Nhịp thở: {rr} lần/phút
  + Cân nặng: {weight} kg | Chiều cao: {height} cm

CHẨN ĐOÁN & ĐIỀU TRỊ:
- Bệnh chính (ICD-10): {disease_name} ({icd10_code})
- Chẩn đoán lâm sàng khác: {diagnosis_text}
- Chẩn đoán phân biệt: {differential_diagnoses}
- Hướng xử trí/Điều trị: {treatment_plan}
- Đơn thuốc kê toa: {", ".join(prescriptions) if prescriptions else "Chưa kê đơn hoặc không có thông tin"}
- Kế hoạch tái khám & theo dõi: {follow_up_plan}
"""

        # System instruction defining the discharge summary format
        system_instruction = (
            "Bạn là một Trợ lý Bác sĩ AI chuyên nghiệp tại Việt Nam. "
            "Nhiệm vụ của bạn là tổng hợp toàn bộ thông tin bệnh án của bệnh nhân "
            "để tạo ra một văn bản 'TÓM TẮT BỆNH ÁN LÂM SÀNG' (Discharge/Clinical Summary) chuyên nghiệp, "
            "khoa học và chuẩn y tế Việt Nam.\n\n"
            "HƯỚNG DẪN TRÌNH BÀY:\n"
            "1. Sử dụng ngôn ngữ tiếng Việt y khoa trang trọng, chuẩn xác.\n"
            "2. Trình bày thông tin theo các mục rõ ràng bằng Markdown:\n"
            "   - **I. THÔNG TIN CHUNG**: Họ tên bệnh nhân, tuổi, giới tính, ngày khám.\n"
            "   - **II. TÌNH TRẠNG VÀO VIỆN**: Lý do khám, các triệu chứng ghi nhận, bệnh sử (HPI) diễn tiến nổi bật.\n"
            "   - **III. KẾT QUẢ KHÁM LÂM SÀNG & SINH HIỆU**: Mô tả tóm tắt khám thực thể và chỉ số sinh hiệu (HA, Mạch, Nhiệt độ...).\n"
            "   - **IV. CHẨN ĐOÁN LÂM SÀNG**: Bệnh chính (Mã ICD-10), mô tả chẩn đoán lâm sàng và chẩn đoán phân biệt.\n"
            "   - **V. PHƯƠNG HƯỚNG ĐIỀU TRỊ**: Hướng xử trí, tóm tắt các thuốc đã được kê đơn (liều lượng, đường dùng nếu có).\n"
            "   - **VI. LỜI KHUYÊN & LỊCH TÁI KHÁM**: Hướng dẫn tự theo dõi tại nhà, chế độ ăn uống/sinh hoạt, lịch hẹn tái khám và các dấu hiệu bất thường cần quay lại viện ngay.\n"
            "3. Hãy chắt lọc và viết ngắn gọn, súc tích, phản ánh đúng tình trạng thực tế của bệnh nhân.\n"
            "4. Đặc biệt lưu ý: Ở mục '**IV. CHẨN ĐOÁN LÂM SÀNG**', phần Bệnh chính và Mã ICD-10 bắt buộc phải ghi đúng thông tin được cung cấp ở phần đầu vào. Tuyệt đối không tự suy diễn hoặc tự tiện thay đổi mã ICD-10 hay tên bệnh chính này sang mã khác (ví dụ: nếu đầu vào là Viêm phổi thùy J18.1 thì trong văn bản tóm tắt mục IV phải ghi đúng Viêm phổi thùy J18.1, không được tự động đổi thành J18.9).\n"
            "5. Cuối văn bản, luôn đính kèm cảnh báo nguyên văn ở một dòng riêng biệt: '*Bản tóm tắt được hỗ trợ tổng hợp bởi AI, bác sĩ cần đối chiếu và xác nhận tính chính xác trước khi ký.*'"
        )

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
            logger.info(
                "CLINICAL SUMMARY: Generated by provider=%s (Gemini or Qwen fallback). "
                "NO ICD codes were generated or modified.",
                provider
            )
            return {
                "success": True,
                "summary": response_text,
                "provider_used": provider
            }
        except Exception as e:
            logger.error(f"Clinical summary generation failed: {e}")
            raise e
