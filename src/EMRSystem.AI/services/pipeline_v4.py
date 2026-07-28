"""V4 Pipeline: V3 (L1 + Retriever) → LLM enrichment.

V3 uses trained ViHealthBERT models + semantic search over 12,219 ICD-10.
LLM enriches V3 output with reasoning, recommended tests, warnings, summary.
"""

import json
import logging
import time
from typing import Any, Dict, List, Optional

from services.llm_client import LLMRouter, LLMClientError
from services.pipeline_v3 import V3Pipeline
from services.icd10_retriever import ICD10Retriever

logger = logging.getLogger(__name__)


class V4Pipeline:
    """Hybrid: trained V3 model prior + LLM enrichment."""

    def __init__(self, v3: V3Pipeline, retriever: ICD10Retriever):
        self.v3 = v3
        self.retriever = retriever

    def diagnose(
        self,
        clinical_text: str,
        patient_data: Dict[str, Any],
        ai_settings: Dict[str, Any],
    ) -> Dict[str, Any]:
        """Run V3 prediction, then enrich with LLM. Falls back to V3-only if LLM fails."""
        t_total = time.perf_counter()

        # Step 1: V3 inference (trained model + semantic retriever)
        v3_result = self.v3.predict(clinical_text, mode="top3_union", top_k=5)
        icd10_codes = v3_result.get("icd10_codes", [])
        groups = v3_result.get("groups", [])

        # Build V3 evidence
        v3_evidence = self._build_v3_evidence(icd10_codes, groups)

        # Step 2: Try LLM enrichment
        prompt = self._build_prompt(patient_data, v3_evidence)
        system_instruction = self._build_system_instruction()

        router = LLMRouter(
            gemini_key=ai_settings.get("gemini_api_key", ""),
            gemini_model=ai_settings.get("gemini_model", "gemini-3.1-flash-lite"),
            ollama_url=ai_settings.get("ollama_base_url", "http://localhost:11434"),
            ollama_model=ai_settings.get("ollama_model", "qwen3:8b"),
            priority=ai_settings.get("provider_priority", "gemini_first"),
            gemini_base_url=ai_settings.get("gemini_base_url"),
        )

        try:
            if ai_settings.get("provider_priority", "").startswith("ollama"):
                json_mode = False
            else:
                json_mode = True

            response_text, provider = router.generate(
                prompt=prompt,
                json_mode=json_mode,
                system_instruction=system_instruction,
            )

            cleaned = response_text.strip()
            if cleaned.startswith("```"):
                lines = cleaned.split("\n")
                if lines[0].startswith("```"):
                    lines = lines[1:]
                if lines and lines[-1].strip() == "```":
                    lines = lines[:-1]
                cleaned = "\n".join(lines).strip()

            result = json.loads(cleaned)
            result["provider_used"] = provider
            result["pipeline_version"] = "v4"
            result["model_prior"] = {
                "icd10_codes": icd10_codes,
                "groups": groups,
                "v3_inference_time_ms": v3_result.get("inference_time_ms", 0),
            }
            result["total_time_ms"] = round((time.perf_counter() - t_total) * 1000, 2)
            return result

        except Exception as e:
            logger.warning(f"V4 LLM enrichment failed ({e}), falling back to V3 prior")
            # Fallback: extract top V3 code as diagnosis
            top = icd10_codes[0] if icd10_codes else None
            candidates = [
                {"icd10_code": c["code"], "disease_name": c["description"],
                 "confidence": c.get("combined_score", c.get("similarity", 0)), "source": "V3"}
                for c in icd10_codes
            ]
            conf = top.get("combined_score", top.get("similarity", 0)) if top else 0
            result = {
                "suggested_diagnosis": f"{top['description']} ({top['code']})" if top else "Không xác định",
                "confidence": conf,
                "candidates": candidates,
                "reasoning": [f"Mô hình V3 đề xuất: {g['group']} (độ tin cậy: {g['confidence']:.2%})" for g in groups],
                "recommended_tests": [],
                "clinical_summary": "",
                "warnings": ["Kết quả chỉ mang tính tham khảo, không thay thế chẩn đoán của bác sĩ"],
                "provider_used": "v3-fallback",
                "pipeline_version": "v4-fallback",
                "model_prior": {
                    "icd10_codes": icd10_codes,
                    "groups": groups,
                    "v3_inference_time_ms": v3_result.get("inference_time_ms", 0),
                },
                "total_time_ms": round((time.perf_counter() - t_total) * 1000, 2),
            }
            return result

    def _build_v3_evidence(
        self,
        icd10_codes: List[Dict[str, Any]],
        groups: List[Dict[str, Any]],
    ) -> str:
        lines = []
        if groups:
            lines.append("-- DỰ ĐOÁN NHÓM BỆNH (Level-1 Classifier):")
            for g in groups:
                lines.append(f"   - {g['group']} (độ tin cậy: {g['confidence']:.2%})")
        if icd10_codes:
            lines.append("-- DANH SÁCH MÃ ICD-10 ĐƯỢC MÔ HÌNH XẾP HẠNG:")
            for i, c in enumerate(icd10_codes, 1):
                score = c.get("combined_score", c.get("similarity", 0))
                group_prior = c.get("group_prior", 0)
                lines.append(
                    f"   {i}. {c['description']} ({c['code']}) — "
                    f"điểm kết hợp: {score:.3f} (độ tương đồng: {c['similarity']:.3f}, "
                    f"prior nhóm: {group_prior:.3f})"
                )
        return "\n".join(lines)

    def _build_prompt(
        self,
        patient_data: Dict[str, Any],
        v3_evidence: str,
    ) -> str:
        age = patient_data.get("age", "Chưa rõ")
        gender = patient_data.get("gender", "Chưa rõ")
        chief_complaint = patient_data.get("chief_complaint", "")
        symptoms = patient_data.get("symptoms", [])
        hpi = patient_data.get("history_of_present_illness", "Chưa ghi nhận")
        pe = patient_data.get("physical_examination", "Chưa ghi nhận")
        med_hx = patient_data.get("medical_history", "Chưa ghi nhận")
        allergies = patient_data.get("allergies", "Chưa ghi nhận")
        notes = patient_data.get("clinical_notes", "")

        vitals = patient_data.get("vitals", {})
        temp = vitals.get("temperature", "Chưa đo")
        bp = vitals.get("blood_pressure", "Chưa đo")
        hr = vitals.get("heart_rate", "Chưa đo")
        rr = vitals.get("respiratory_rate", "Chưa đo")
        weight = vitals.get("weight", "Chưa đo")
        height = vitals.get("height", "Chưa đo")
        spo2 = vitals.get("spo2", "Chưa đo")

        return f"""
THÔNG TIN LÂM SÀNG:
- Tuổi: {age} | Giới tính: {gender}
- Lý do vào viện: {chief_complaint}
- Bệnh sử (HPI): {hpi}
- Khám thực thể: {pe}
- Tiền sử bệnh: {med_hx}
- Dị ứng: {allergies}
- Ghi chú lâm sàng: {notes}
- Triệu chứng: {", ".join(symptoms) if symptoms else "Không có"}
- Sinh hiệu: Nhiệt độ {temp}°C, HA {bp} mmHg, Mạch {hr} l/p, Nhịp thở {rr} l/p, SpO2 {spo2}%, Cân nặng {weight} kg, Chiều cao {height} cm

KẾT QUẢ TỪ MÔ HÌNH CHẨN ĐOÁN (V3 - VHealthBERT + Tra cứu ICD-10):
{v3_evidence}

YÊU CẦU ĐẦU RA (JSON):
{{
  "suggested_diagnosis": "Tên bệnh kèm mã ICD-10 trong ngoặc, ví dụ: 'Sốt xuất huyết Dengue (A90)'",
  "confidence": 0.85,
  "candidates": [
    {{"icd10_code": "A90", "disease_name": "Sốt xuất huyết Dengue", "confidence": 0.85, "source": "V3 + LLM"}},
    {{"icd10_code": "B34.9", "disease_name": "Nhiễm siêu vi", "confidence": 0.70, "source": "LLM"}}
  ],
  "reasoning": [
    "Dẫn chứng 1 từ triệu chứng và sinh hiệu, đối chiếu với kết quả mô hình",
    "Dẫn chứng 2 từ bệnh sử củng cố chẩn đoán",
    "Lý luận loại trừ các chẩn đoán phân biệt"
  ],
  "recommended_tests": [
    "Tên xét nghiệm 1 (lý do)",
    "Tên xét nghiệm 2 (lý do)"
  ],
  "clinical_summary": "Tóm tắt ngắn gọn bệnh án",
  "warnings": [
    "Dấu hiệu cảnh báo cần nhập viện ngay",
    "Chống chỉ định thuốc (nếu có)"
  ]
}}
"""

    def _build_system_instruction(self) -> str:
        return (
            "Bạn là một Trợ lý Bác sĩ Lâm sàng AI chuyên nghiệp tại Việt Nam. "
            "Nhiệm vụ của bạn là phân tích thông tin bệnh án lâm sàng của bệnh nhân, "
            "kết hợp với kết quả dự đoán từ mô hình ViHealthBERT (V3) đã được huấn luyện "
            "trên bộ dữ liệu ViMedical 12.060 ca bệnh thực tế.\n\n"
            "QUY TẮC:\n"
            "1. Luôn ưu tiên mã ICD-10 từ kết quả của mô hình V3 (có độ tin cậy và điểm kết hợp).\n"
            "2. Sử dụng kiến thức y khoa để biện luận, đề xuất xét nghiệm, cảnh báo.\n"
            "3. Luôn đính kèm: 'Kết quả chỉ mang tính tham khảo, không thay thế chẩn đoán của bác sĩ'.\n"
            "4. Phản hồi bằng JSON đúng cấu trúc yêu cầu, không thêm chữ ngoài JSON."
        )
