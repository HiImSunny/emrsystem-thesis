import os
import json
import logging
from typing import List, Dict, Any, Optional
from services.icd10_retriever import ICD10Retriever

logger = logging.getLogger(__name__)

class RAGEngine:
    """Retrieves ICD-10 codes and clinical guidelines to augment LLM generation prompts."""
    
    def __init__(self, icd10_retriever: Optional[ICD10Retriever] = None, guidelines_path: Optional[str] = None):
        self.retriever = icd10_retriever
        
        # Load guidelines
        if guidelines_path is None:
            base_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
            guidelines_path = os.path.join(base_dir, "data", "medical_guidelines.json")
            
        self.guidelines_path = guidelines_path
        self.guidelines: List[Dict[str, Any]] = []
        self._load_guidelines()
        
    def _load_guidelines(self) -> None:
        """Load clinical guidelines from JSON file"""
        try:
            if os.path.exists(self.guidelines_path):
                with open(self.guidelines_path, "r", encoding="utf-8") as f:
                    self.guidelines = json.load(f)
                logger.info(f"Loaded {len(self.guidelines)} medical guidelines from {self.guidelines_path}")
            else:
                # Create default empty guidelines file if it doesn't exist
                logger.warning(f"Guidelines file not found at {self.guidelines_path}. Creating default.")
                self._create_default_guidelines()
        except Exception as e:
            logger.error(f"Error loading guidelines: {e}")
            self.guidelines = []
            
    def _create_default_guidelines(self) -> None:
        """Create a default set of guidelines if none exists"""
        default_guidelines = [
            {
                "disease": "Sốt xuất huyết Dengue",
                "keywords": ["sốt xuất huyết", "dengue", "muỗi truyền", "phát ban", "chảy máu cam"],
                "icd10": "A90",
                "diagnosis_criteria": "Sốt cao đột ngột, liên tục từ 2-7 ngày và có ít nhất 2 trong các dấu hiệu: Biểu hiện xuất huyết (nghiệm pháp dây thắt dương tính, chấm xuất huyết dưới da, chảy máu chân răng...), Đau đầu, đau hốc mắt, đau cơ, đau khớp, Vật vã, lừ đừ, li bì, Gan to...",
                "treatment_principles": "1. Điều trị triệu chứng là chủ yếu: hạ sốt bằng Paracetamol (không dùng Ibuprofen hay Aspirin vì nguy cơ gây xuất huyết dạ dày).\n2. Bồi phụ nước và điện giải bằng đường uống (Oresol) hoặc truyền dịch khi có chỉ định.\n3. Theo dõi sát công thức máu (HCT và tiểu cầu) hàng ngày.",
                "tests": ["Công thức máu (HCT, Tiểu cầu, Bạch cầu)", "Test nhanh NS1 (ngày 1-5)", "Kháng thể IgM/IgG Dengue (từ ngày 5)"]
            },
            {
                "disease": "Tăng huyết áp vô căn",
                "keywords": ["tăng huyết áp", "cao huyết áp", "huyết áp cao", "đau đầu", "chóng mặt"],
                "icd10": "I10",
                "diagnosis_criteria": "Huyết áp tâm thu >= 140 mmHg và/hoặc huyết áp tâm trương >= 90 mmHg, đo ít nhất 2 lần riêng biệt ở trạng thái nghỉ ngơi hoàn toàn.",
                "treatment_principles": "1. Thay đổi lối sống: hạn chế muối (<5g/ngày), giảm cân, tập thể dục, hạn chế bia rượu.\n2. Thuốc hạ áp phối hợp: Ước chế men chuyển (ACEi), Chẹn thụ thể (ARB), Chẹn kênh calci (CCB) hoặc Lợi tiểu thiazid.\n3. Mục tiêu huyết áp điều trị: < 140/90 mmHg (hoặc < 130/80 mmHg ở bệnh nhân đái tháo đường hoặc suy thận).",
                "tests": ["Đo huyết áp tư thế nằm và đứng", "Điện tâm đồ (ECG)", "Sinh hóa máu (Creatinine, Kali, Natri, Glucose, Lipid máu)", "Phân tích nước tiểu"]
            },
            {
                "disease": "Đái tháo đường tuýp 2",
                "keywords": ["đái tháo đường", "tiểu đường", "khát nước", "sụt cân", "tiểu nhiều"],
                "icd10": "E11",
                "diagnosis_criteria": "1. Glucose huyết tương lúc đói (FPG) >= 7.0 mmol/L (126 mg/dL).\n2. Glucose huyết tương >= 11.1 mmol/L (200 mg/dL) ở thời điểm 2 giờ sau nghiệm pháp dung nạp glucose đường uống.\n3. HbA1c >= 6.5% (48 mmol/mol).\n4. Glucose huyết tương ở thời điểm bất kỳ >= 11.1 mmol/L kèm theo các triệu chứng lâm sàng kinh điển.",
                "treatment_principles": "1. Giáo dục chế độ ăn và luyện tập thể dục.\n2. Thuốc hạ đường huyết uống: Metformin là lựa chọn đầu tay nếu không chống chỉ định, phối hợp với SGLT2i, GLP-1 RA, hoặc Sulfonylurea.\n3. Insulin khi HbA1c quá cao (>9.0%) kèm triệu chứng mất bù rõ rệt hoặc suy gan, suy thận.",
                "tests": ["HbA1c (mỗi 3-6 tháng)", "Glucose máu đói", "Chức năng thận (eGFR, Albumin niệu)", "Khám đáy mắt định kỳ"]
            },
            {
                "disease": "Nhiễm khuẩn hô hấp cấp tính (Viêm họng, Viêm phế quản cấp)",
                "keywords": ["viêm họng", "viêm phế quản", "ho", "sốt", "đau họng", "đờm"],
                "icd10": "J06",
                "diagnosis_criteria": "Sốt nhẹ hoặc trung bình, ho khan hoặc ho có đờm đục, đau rát họng, khàn tiếng. Khám thấy niêm mạc họng đỏ, có thể nghe tiếng ran ẩm/ran rít phế quản khi nghe phổi.",
                "treatment_principles": "1. Phần lớn là do virus (80-90%): điều trị triệu chứng (hạ sốt, giảm ho, long đờm, súc họng nước muối).\n2. Chỉ dùng kháng sinh khi có bằng chứng nhiễm khuẩn (đờm mủ đục, sốt cao kéo dài, CRP tăng cao, bạch cầu trung tính tăng).\n3. Kháng sinh lựa chọn: Amoxicillin, Amoxicillin-Clavulanate hoặc Macrolide (nếu dị ứng Penicillin).",
                "tests": ["Công thức máu", "CRP", "X-quang ngực thẳng (nếu nghi ngờ viêm phổi)", "Cấy dịch họng (nếu cần thiết)"]
            },
            {
                "disease": "Đau đầu Migraine",
                "keywords": ["đau đầu migraine", "đau nửa đầu", "migraine", "nhạy cảm ánh sáng", "buồn nôn"],
                "icd10": "G43",
                "diagnosis_criteria": "Đau đầu từng cơn kéo dài 4-72 giờ. Đau khu trú ở một bên đầu, tính chất giật nhói theo nhịp mạch, cường độ từ vừa đến nặng, tăng lên khi vận động thể lực, kèm buồn nôn/nôn hoặc sợ ánh sáng, sợ tiếng động.",
                "treatment_principles": "1. Cắt cơn đau: dùng NSAID (Ibuprofen, Naproxen) hoặc Triptan (Sumatriptan) sớm khi bắt đầu có cơn.\n2. Dự phòng cơn (nếu >= 2 cơn/tháng): dùng Amitriptyline, Beta-blocker (Propranolol), hoặc Chẹn kênh calci (Flunarizine).\n3. Tránh các yếu tố khởi phát: căng thẳng, mất ngủ, sô-cô-la, pho-mát, bột ngọt.",
                "tests": ["Khám lâm sàng thần kinh toàn diện", "Chụp cộng hưởng từ (MRI) hoặc CT sọ não (để loại trừ tổn thương thực thể nếu có dấu hiệu cảnh báo đỏ)"]
            }
        ]
        
        try:
            os.makedirs(os.path.dirname(self.guidelines_path), exist_ok=True)
            with open(self.guidelines_path, "w", encoding="utf-8") as f:
                json.dump(default_guidelines, f, ensure_ascii=False, indent=2)
            self.guidelines = default_guidelines
            logger.info(f"Created default medical guidelines file at {self.guidelines_path}")
        except Exception as e:
            logger.error(f"Failed to create default guidelines file: {e}")

    def retrieve_icd10(self, query: str, top_k: int = 5) -> List[Dict[str, Any]]:
        """Retrieve matching ICD-10 codes usingsemantic retriever"""
        if self.retriever and self.retriever.is_loaded:
            try:
                return self.retriever.search(query, top_k=top_k)
            except Exception as e:
                logger.error(f"Error searching ICD-10 retriever: {e}")
                
        # Simple keyword matching fallback if retriever is not loaded
        logger.warning("ICD10Retriever not loaded. Using simple fallback search.")
        return []

    def retrieve_guidelines(self, symptoms: List[str], chief_complaint: str) -> List[Dict[str, Any]]:
        """Retrieve matching clinical guidelines based on patient symptoms and complaint"""
        matched = []
        search_terms = [chief_complaint.lower()] + [s.lower() for s in symptoms]
        
        for g in self.guidelines:
            score = 0
            # Check keywords
            for keyword in g.get("keywords", []):
                for term in search_terms:
                    if keyword in term:
                        score += 2
                        
            # Check disease name in chief complaint
            if g["disease"].lower() in chief_complaint.lower():
                score += 5
                
            if score > 0:
                matched.append((score, g))
                
        # Sort by match score desc
        matched.sort(key=lambda x: x[0], reverse=True)
        return [g for score, g in matched[:2]] # Return top 2 matching guidelines

    def build_rag_context_raw(self, symptoms: List[str], chief_complaint: str,
                              clinical_notes: Optional[str] = None) -> Dict[str, Any]:
        """Retrieve all assets and return as a raw dict (for structured JSON consumption)."""
        search_query = chief_complaint
        if symptoms:
            search_query += " " + " ".join(symptoms)
        if clinical_notes:
            search_query += " " + clinical_notes

        icd10_results = self.retrieve_icd10(search_query, top_k=5)
        guideline_results = self.retrieve_guidelines(symptoms, chief_complaint)

        return {
            "icd10_matches": [
                {
                    "icd10_code": r["icd10_code"],
                    "disease_name_vi": r["disease_name_vi"],
                    "similarity": r["similarity"],
                }
                for r in icd10_results
            ],
            "guidelines": [
                {
                    "disease": g["disease"],
                    "icd10": g["icd10"],
                    "diagnosis_criteria": g["diagnosis_criteria"],
                    "treatment_principles": g["treatment_principles"],
                    "tests": g["tests"],
                }
                for g in guideline_results
            ],
        }

    def build_rag_context(self, symptoms: List[str], chief_complaint: str, 
                          clinical_notes: Optional[str] = None) -> str:
        """Retrieve all assets and format them into a context block for the LLM prompt"""
        # 1. Retrieve ICD-10 suggestions
        search_query = chief_complaint
        if symptoms:
            search_query += " " + " ".join(symptoms)
        if clinical_notes:
            search_query += " " + clinical_notes
            
        icd10_results = self.retrieve_icd10(search_query, top_k=5)
        
        # 2. Retrieve guidelines
        guideline_results = self.retrieve_guidelines(symptoms, chief_complaint)
        
        # 3. Format context
        context_parts = []
        
        if icd10_results:
            context_parts.append("### GỢI Ý MÃ ICD-10 LIÊN QUAN (TRA CỨU TỪ CƠ SỞ DỮ LIỆU ICD-10 VIỆT NAM):")
            for i, r in enumerate(icd10_results):
                context_parts.append(f"{i+1}. Mã ICD-10: {r['icd10_code']} - Tên bệnh: {r['disease_name_vi']} (Độ tương đồng ngữ nghĩa: {r['similarity']:.2f})")
            context_parts.append("")
            
        if guideline_results:
            context_parts.append("### PHÁC ĐỒ ĐIỀU TRỊ VÀ HƯỚNG DẪN LÂM SÀNG LIÊN QUAN:")
            for g in guideline_results:
                context_parts.append(f"● Bệnh lý gợi ý: {g['disease']} (Mã ICD-10 tham khảo: {g['icd10']})")
                context_parts.append(f"  - Tiêu chuẩn chẩn đoán: {g['diagnosis_criteria']}")
                context_parts.append(f"  - Nguyên tắc điều trị: {g['treatment_principles']}")
                context_parts.append(f"  - Các xét nghiệm/cận lâm sàng đề xuất: {', '.join(g['tests'])}")
                context_parts.append("")
                
        if not context_parts:
            return "Không tìm thấy tài liệu hướng dẫn lâm sàng phù hợp cho ca bệnh này."
            
        return "\n".join(context_parts)
