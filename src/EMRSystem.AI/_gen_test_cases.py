"""Generate 300 diverse clinical test cases using Gemini."""
import requests, json, time, re, os, sys
sys.stdout.reconfigure(encoding='utf-8')

API_URL = "http://localhost:20128/v1/chat/completions"
API_KEY = os.environ.get("GEMINI_API_KEY", "")
MODEL = "ag/gemini-3-flash-agent"
OUTPUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "data", "test_cases_v2.json")

DISEASES = [
    ("A90", "Sốt xuất huyết Dengue", "Truyền nhiễm"),
    ("J15.9", "Viêm phổi", "Hô hấp"),
    ("A15.0", "Lao phổi", "Truyền nhiễm"),
    ("E11.9", "Đái tháo đường type 2", "Nội tiết"),
    ("I10", "Tăng huyết áp vô căn", "Tim mạch"),
    ("K25.9", "Loét dạ dày", "Tiêu hóa"),
    ("B50.9", "Sốt rét", "Truyền nhiễm"),
    ("N18.9", "Suy thận mạn", "Thận học"),
    ("J44.9", "Bệnh phổi tắc nghẽn mạn tính (COPD)", "Hô hấp"),
    ("B18.1", "Viêm gan B mạn", "Tiêu hóa"),
]

BATCH_SIZE = 5
CASES_PER_DISEASE = 30  # 6 batches × 5 cases

def gen_batch(icd10_code, disease_name, specialty, batch_seed):
    prompt = f"""Bạn là bác sĩ lâm sàng. Hãy viết {BATCH_SIZE} ca bệnh lâm sàng khác nhau về bệnh: {disease_name} (ICD-10: {icd10_code}, chuyên khoa: {specialty}).

YÊU CẦU NGHIÊM NGẶT:
1. Mỗi ca bệnh phải HOÀN TOÀN KHÁC BIỆT về tuổi, giới tính, nghề nghiệp, tiền sử, triệu chứng, cách khởi phát, diễn biến
2. KHÔNG lặp lại cấu trúc câu, không dùng các câu mẫu công thức
3. Ngôn ngữ tự nhiên như bệnh án thật (có thể kể chuyện, mô tả diễn biến)
4. Mỗi case có bệnh sử (history_of_present_illness) dài 3-5 câu khác biệt
5. Triệu chứng cần đa dạng: có thể có biến chứng, bệnh kèm theo, hoặc thể bệnh khác nhau
6. Chẩn đoán phân biệt (expected_diagnoses) khác nhau giữa các case
7. Xét nghiệm đề nghị phù hợp với từng thể bệnh

VÍ DỤ case nên khác nhau như:
- Người trẻ/già, nam/nữ, có bệnh nền/không
- Khởi phát cấp/từ từ, có yếu tố nguy cơ/không rõ
- Có biến chứng/không biến chứng
- Điều trị trước đó/không điều trị

KHÔNG dùng các câu mẫu:
- 'Đã uống paracetamol nhưng chỉ hạ sốt nhẹ'
- 'Nghiệm pháp dây thắt dương tính'
- 'Tỉnh táo, tiếp xúc tốt. Da niêm mạc hồng'
- 'kèm theo nhức mỏi cơ toàn thân'

Định dạng JSON trả về LÀ MỘT MẢNG {BATCH_SIZE} object:
[
  {{
    "case_id": (số thứ tự),
    "icd10_code": "{icd10_code}",
    "disease_name": "{disease_name}",
    "specialty": "{specialty}",
    "chief_complaint": "lý do vào viện (1 câu ngắn, khác nhau mỗi case)",
    "symptoms": ["triệu chứng 1", "triệu chứng 2", ...],
    "vitals": {{"temperature": 37.5, "blood_pressure": "120/80", "heart_rate": 80, "respiratory_rate": 20, "weight": 60, "height": 165}},
    "history_of_present_illness": "bệnh sử chi tiết 3-5 câu",
    "physical_examination": "kết quả khám lâm sàng 2-3 câu",
    "expected_diagnoses": ["{icd10_code} - {disease_name}", "ICD10 - Chẩn đoán phân biệt"],
    "expected_tests": ["xét nghiệm cần làm"]
  }}
]

CHỈ trả về mảng JSON, KHÔNG thêm văn bản nào khác.
Batch seed: {batch_seed} (chỉ dùng để đảm bảo nội dung khác biệt giữa các lần gọi)"""

    for attempt in range(3):
        try:
            resp = requests.post(API_URL,
                headers={"Authorization": f"Bearer {API_KEY}"},
                json={"model": MODEL, "messages": [{"role": "user", "content": prompt}],
                      "temperature": 0.9, "max_tokens": 8192, "stream": False},
                timeout=180)
            if resp.status_code != 200:
                print(f"HTTP {resp.status_code}")
                time.sleep(5)
                continue
            result = resp.json()
            content = result["choices"][0]["message"]["content"].strip()
            content = re.sub(r'^```json\s*\n?', '', content)
            content = re.sub(r'\n?```\s*$', '', content)
            content = re.sub(r'^```\s*\n?', '', content)
            data = json.loads(content)
            if isinstance(data, list) and len(data) == BATCH_SIZE:
                return data
            print(f"Expected {BATCH_SIZE}, got {len(data) if isinstance(data, list) else 'not list'}")
            time.sleep(3)
        except Exception as e:
            print(f"Error: {e}")
            time.sleep(5)
    return []

all_cases = []
case_id_counter = 1
total_batches = (len(DISEASES) * CASES_PER_DISEASE) // BATCH_SIZE
batch_counter = 0

print(f"Generating {len(DISEASES) * CASES_PER_DISEASE} cases ({total_batches} batches)...")

for idx, (code, name, spec) in enumerate(DISEASES):
    for batch_num in range(CASES_PER_DISEASE // BATCH_SIZE):
        batch_counter += 1
        seed = f"disease_{idx}_batch_{batch_num}"
        print(f"[{batch_counter}/{total_batches}] {code} {name} (batch {batch_num+1}/6)...", end=" ", flush=True)

        cases = gen_batch(code, name, spec, seed)
        if not cases:
            print("FAILED")
            continue

        for c in cases:
            c["case_id"] = case_id_counter
            case_id_counter += 1
        all_cases.extend(cases)
        print(f"OK ({len(cases)} cases)")

        # Checkpoint
        if len(all_cases) % 50 == 0:
            with open(OUTPUT, "w", encoding="utf-8") as f:
                json.dump(all_cases, f, ensure_ascii=False, indent=2)

        time.sleep(1)

with open(OUTPUT, "w", encoding="utf-8") as f:
    json.dump(all_cases, f, ensure_ascii=False, indent=2)

# Stats
disease_counts = {}
total_chars = 0
for c in all_cases:
    d = c.get("disease_name", "?")
    disease_counts[d] = disease_counts.get(d, 0) + 1
    total_chars += len(c.get("history_of_present_illness", ""))

n = len(all_cases)
avg = total_chars / n if n else 0

print(f"\n{'='*50}")
print(f"Generated {n} cases, avg {avg:.0f} chars/case")
for d, cnt in sorted(disease_counts.items(), key=lambda x: -x[1]):
    print(f"  [{cnt}] {d}")
print(f"Saved to {OUTPUT}")
