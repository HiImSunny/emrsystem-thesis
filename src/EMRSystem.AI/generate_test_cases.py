# Test-case generation script for EMRSystem AI evaluation.
#
# DECONTAMINATION AND TEST INDEPENDENCE NOTE:
# Test-case generation uses Ollama Qwen-2.5:3B (specifically, the qwen2.5:3b-instruct model).
# This is a different model family than the Gemini and Ollama models being evaluated
# in evaluate_all_ai.py. This separation prevents distributional overlap (i.e. decontamination):
# if the test generator and the evaluated system share training data or weights,
# the evaluated model might recognize its own generation style rather than demonstrating
# clinical reasoning. See Section 4.1 of the paper for details.

import os
import json
import time
import requests
import sys
import re

# Configure stdout to use UTF-8 for Vietnamese characters
if hasattr(sys.stdout, 'reconfigure'):
    sys.stdout.reconfigure(encoding='utf-8')

OLLAMA_HOST = os.environ.get("OLLAMA_HOST", "http://localhost:11434")
OLLAMA_MODEL = os.environ.get("GENERATOR_MODEL", "qwen2.5:3b-instruct")

# Expanded 10 disease scenarios (5 original + 5 new):
DISEASE_SCENARIOS = [
    # Original 5
    {
        "icd10": "A90",
        "name": "Dengue fever",
        "disease_vi": "Sốt xuất huyết Dengue (A90)",
        "specialty": "Infectious Disease",
        "guidelines": "Sốt cao đột ngột liên tục từ 2-7 ngày, có chấm xuất huyết dưới da, nghiệm pháp dây thắt dương tính, đau đầu, đau hốc mắt, đau cơ khớp. Bạch cầu bình thường hoặc giảm, tiểu cầu giảm, HCT tăng."
    },
    {
        "icd10": "I10",
        "name": "Essential hypertension",
        "disease_vi": "Tăng huyết áp vô căn (I10)",
        "specialty": "Cardiology",
        "guidelines": "Huyết áp tâm thu >= 140 mmHg và/hoặc huyết áp tâm trương >= 90 mmHg đo tại phòng khám. Thường kèm theo đau đầu vùng chẩm, chóng mặt, hoa mắt, hồi hộp đánh trống ngực."
    },
    {
        "icd10": "E11",
        "name": "Type 2 diabetes mellitus",
        "disease_vi": "Đái tháo đường týp 2 (E11)",
        "specialty": "Endocrinology",
        "guidelines": "Ăn nhiều, uống nhiều, tiểu nhiều, sụt cân không rõ nguyên nhân. Glucose máu đói >= 7.0 mmol/L hoặc HbA1c >= 6.5%."
    },
    {
        "icd10": "J06",
        "name": "Upper respiratory infection",
        "disease_vi": "Nhiễm khuẩn đường hô hấp trên cấp tính (J06)",
        "specialty": "General Medicine",
        "guidelines": "Ho khan hoặc ho có đờm, đau rát họng, sổ mũi, ngạt mũi, sốt nhẹ hoặc vừa, niêm mạc họng đỏ, không có giả mạc, phổi không có ran ẩm ran nổ."
    },
    {
        "icd10": "G43",
        "name": "Migraine",
        "disease_vi": "Cơn đau nửa đầu Migraine (G43)",
        "specialty": "Neurology",
        "guidelines": "Đau đầu một bên, đau kiểu mạch đập, cường độ trung bình đến nặng, tăng lên khi hoạt động thể lực, kèm theo buồn nôn/nôn, sợ ánh sáng/tiếng động. Đau kéo dài 4-72 giờ."
    },
    # New 5
    {
        "icd10": "K29",
        "name": "Gastritis",
        "disease_vi": "Viêm dạ dày (K29)",
        "specialty": "Gastroenterology",
        "guidelines": "Đau vùng thượng vị âm ỉ hoặc nóng rát khó chịu, tăng lên hoặc giảm bớt sau khi ăn. Ợ hơi, ợ chua, cảm giác buồn nôn hoặc nôn nhẹ sau ăn, đầy bụng chậm tiêu hóa."
    },
    {
        "icd10": "N39",
        "name": "Urinary tract infection",
        "disease_vi": "Nhiễm trùng đường tiết niệu (N39)",
        "specialty": "Urology",
        "guidelines": "Tiểu buốt, tiểu rắt, đi tiểu nhiều lần trong ngày, nước tiểu có màu đục hoặc mùi hôi khó chịu, đau hoặc tức nhẹ ở vùng hạ vị. Xét nghiệm nước tiểu thấy bạch cầu, hồng cầu hoặc vi khuẩn dương tính."
    },
    {
        "icd10": "M54",
        "name": "Low back pain",
        "disease_vi": "Đau lưng dưới (M54)",
        "specialty": "Orthopedics",
        "guidelines": "Đau mỏi khu trú ở vùng thắt lưng, đau tăng khi cúi ngửa, xoay người hoặc mang vác vật nặng, giảm đau khi nghỉ ngơi nằm phẳng. Không có đau lan xuống chân, không có tê bì chân (không chèn ép rễ)."
    },
    {
        "icd10": "J18",
        "name": "Pneumonia",
        "disease_vi": "Viêm phổi (J18)",
        "specialty": "Pulmonology",
        "guidelines": "Sốt cao kèm theo run rẩy hoặc rét run, ho nhiều có đờm đục hoặc màu rỉ sắt, đau ngực khi hít thở sâu, khó thở nhẹ, nhịp thở nhanh (>20 lần/phút). Nghe phổi phát hiện có ran ẩm hoặc ran nổ khu trú."
    },
    {
        "icd10": "F32",
        "name": "Depressive episode",
        "disease_vi": "Giai đoạn trầm cảm (F32)",
        "specialty": "Psychiatry",
        "guidelines": "Khí sắc trầm buồn, giảm hoặc mất mọi hứng thú hoặc sở thích trong sinh hoạt kéo dài ít nhất 2 tuần. Mệt mỏi thường xuyên, giảm năng lượng hoạt động, mất ngủ hoặc ngủ nhiều, chán ăn, tự ti."
    }
]

def generate_case(case_id: int, scenario: dict) -> dict:
    url = f"{OLLAMA_HOST}/api/generate"
    
    prompt = f"""Bạn là một chuyên gia y khoa lâm sàng và chuyên gia viết ca bệnh mẫu.
Hãy tạo một ca bệnh lâm sàng mẫu thực tế bằng tiếng Việt cho bệnh nhân bị: {scenario['disease_vi']}.
Học thuyết lâm sàng cần dựa trên hướng dẫn này: "{scenario['guidelines']}".

Hãy tạo đối tượng JSON khớp CHÍNH XÁC với cấu trúc sau và trả về duy nhất chuỗi JSON hợp lệ. Không được viết bất kỳ lời dẫn hay giải thích nào khác ngoài JSON:
{{
  "case_id": {case_id},
  "chief_complaint": "Lý do vào viện ngắn gọn, thực tế bằng tiếng Việt (ví dụ: 'Mệt mỏi nhiều kèm tiểu nhiều, sụt cân trong 1 tháng nay')",
  "symptoms": ["Triệu chứng 1", "Triệu chứng 2", "Triệu chứng 3", "Triệu chứng 4"],
  "vitals": {{
    "temperature": 37.2,
    "blood_pressure": "120/80",
    "heart_rate": 80,
    "respiratory_rate": 18,
    "weight": 65,
    "height": 168
  }},
  "history_of_present_illness": "Bệnh sử chi tiết mô tả đầy đủ quá trình phát triển bệnh bằng tiếng Việt văn phong y khoa lâm sàng (khoảng 2-4 câu, ghi rõ tuổi và giới tính bệnh nhân).",
  "physical_examination": "Khám thực thể lâm sàng chi tiết mô tả trạng thái bệnh nhân, các bộ phận khám được liên quan trực tiếp đến bệnh lý (khoảng 2-3 câu).",
  "expected_diagnoses": ["{scenario['icd10']} - {scenario['name']}", "Mã ICD-10 khác - Chẩn đoán phân biệt tương ứng"],
  "expected_tests": ["Tên cận lâm sàng 1", "Tên cận lâm sàng 2"]
}}

QUY TẮC:
- JSON phải hoàn toàn hợp lệ.
- Các mã ICD-10 trong 'expected_diagnoses' phải viết rõ dạng: 'MÃ - Tên bệnh', ví dụ: 'A90 - Sốt xuất huyết Dengue' hoặc 'I10 - Tăng huyết áp vô căn'.
- Tuổi bệnh nhân nên đa dạng (từ 18 đến 75 tuổi), giới tính ngẫu nhiên (Nam hoặc Nữ).
- Triệu chứng và sinh hiệu phải khớp logic với bệnh lý (ví dụ: Tăng huyết áp thì số đo huyết áp phải cao >= 140/90; Sốt xuất huyết Dengue thì nhiệt độ phải cao >= 38.5 và có chấm xuất huyết; Viêm dạ dày thì đau thượng vị, ...).
"""

    payload = {
        "model": OLLAMA_MODEL,
        "prompt": prompt,
        "stream": False,
        "format": "json"
    }
    
    headers = {"Content-Type": "application/json"}
    
    for attempt in range(5):
        try:
            response = requests.post(url, headers=headers, json=payload, timeout=60)
            if response.status_code == 200:
                resp_json = response.json()
                text = resp_json.get("response", "").strip()
                case_data = json.loads(text)
                
                # Overwrite and ensure structure is correct
                case_data["case_id"] = case_id
                case_data["icd10_code"] = scenario["icd10"]
                case_data["disease_name"] = scenario["name"]
                case_data["specialty"] = scenario["specialty"]
                
                # Check required fields
                required_fields = ["chief_complaint", "symptoms", "vitals", "history_of_present_illness", "physical_examination", "expected_diagnoses", "expected_tests"]
                if all(field in case_data for field in required_fields):
                    return case_data
                else:
                    print(f"Attempt {attempt+1} warning: Generated JSON missing some required fields. Retrying...")
            else:
                print(f"Attempt {attempt+1} error {response.status_code}: {response.text}")
        except Exception as e:
            print(f"Attempt {attempt+1} failed: {e}")
        time.sleep(2)
        
    raise Exception(f"Failed to generate case {case_id} for scenario {scenario['icd10']}")

def generate_all_cases(output_path: str = "data/test_cases_300.json", cases_per_disease: int = 30) -> None:
    base_dir = os.path.dirname(os.path.abspath(__file__))
    full_output_path = os.path.join(base_dir, output_path)
    os.makedirs(os.path.dirname(full_output_path), exist_ok=True)
    
    all_cases = []
    case_id_counter = 1
    
    print(f"Bắt đầu sinh {cases_per_disease} ca bệnh cho mỗi bệnh trong số {len(DISEASE_SCENARIOS)} bệnh lý...")
    print(f"Model generator: {OLLAMA_MODEL}")
    
    for scenario in DISEASE_SCENARIOS:
        print(f"\n--- Đang sinh các ca bệnh cho: {scenario['icd10']} - {scenario['name']} ---")
        for i in range(cases_per_disease):
            print(f"[{i+1}/{cases_per_disease}] Sinh ca bệnh ID: {case_id_counter}...")
            try:
                case = generate_case(case_id_counter, scenario)
                all_cases.append(case)
                print(f"    -> Thành công! Lý do vào viện: {case['chief_complaint']}")
                case_id_counter += 1
                time.sleep(0.1)  # brief pause
            except Exception as e:
                print(f"    -> [THẤT BẠI] Lỗi sinh ca bệnh: {e}")
                # We can choose to skip or stop, let's try to proceed to next
                continue
                
    with open(full_output_path, "w", encoding="utf-8") as f:
        json.dump(all_cases, f, ensure_ascii=False, indent=2)
    print(f"\nSinh thành công {len(all_cases)} ca bệnh và lưu vào {full_output_path}")

if __name__ == "__main__":
    generate_all_cases()
