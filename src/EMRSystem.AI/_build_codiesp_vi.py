"""Translate CodiEsp test set (English -> Vietnamese) for V4 evaluation."""
import os, sys, json, time, re
sys.stdout.reconfigure(encoding='utf-8')
import requests

BASE = os.path.dirname(os.path.abspath(__file__))
TEST_DIR = os.path.join(BASE, "data", "final_dataset_v4_to_publish", "test")
TXT_DIR = os.path.join(TEST_DIR, "text_files_en")
D_FILE = os.path.join(TEST_DIR, "testD.tsv")
OUTPUT = os.path.join(BASE, "data", "codiesp_test_vi.json")

API_URL = "http://localhost:20128/v1/chat/completions"
API_KEY = os.environ.get("GEMINI_API_KEY", "")
MODEL = "ag/gemini-3-flash-agent"

# Load ICD-10 codes
article_codes = {}
with open(D_FILE, "r", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        parts = line.split("\t")
        if len(parts) >= 2:
            aid, code = parts[0].strip(), parts[1].strip()
            article_codes.setdefault(aid, []).append(code)

print(f"Articles with ICD-10 codes: {len(article_codes)}")

files = sorted([f for f in os.listdir(TXT_DIR) if f.endswith(".txt")])
files = [f for f in files if f.replace(".txt", "") in article_codes]
print(f"Files to translate: {len(files)}")

# Limit for testing
files = files[:]  # full 250 test cases

def translate_text(text, attempt=0):
    if attempt >= 5:
        return ""
    prompt = f"Dịch toàn bộ ca bệnh sau từ tiếng Anh sang tiếng Việt. Giữ nguyên thuật ngữ y khoa, số liệu, tên xét nghiệm. CHỈ trả về bản dịch tiếng Việt đầy đủ, không thêm bất kỳ giải thích hay ghi chú nào.\n\nEnglish:\n{text}\n\nVietnamese:"
    try:
        resp = requests.post(API_URL,
            headers={"Authorization": f"Bearer {API_KEY}"},
            json={"model": MODEL, "messages": [{"role": "user", "content": prompt}],
                  "temperature": 0.1, "max_tokens": 4096, "stream": False},
            timeout=120)
        if resp.status_code != 200:
            print(f"  HTTP {resp.status_code}, retrying...")
            time.sleep(2)
            return translate_text(text, attempt + 1)
        result = resp.json()
        content = result["choices"][0]["message"]["content"].strip()
        content = re.sub(r'^```[\s\S]*?\n', '', content)
        content = re.sub(r'\n```\s*$', '', content)
        if len(content) < 50:
            print(f"  Too short ({len(content)} chars), retrying...")
            time.sleep(3)
            return translate_text(text, attempt + 1)
        return content
    except Exception as e:
        print(f"  Error: {e}, retrying...")
        time.sleep(5)
        return translate_text(text, attempt + 1)

print(f"\nTranslating {len(files)} cases...")
cases = []
for idx, fname in enumerate(files):
    article_id = fname.replace(".txt", "")
    with open(os.path.join(TXT_DIR, fname), "r", encoding="utf-8") as f:
        english = f.read().strip()

    print(f"[{idx+1}/{len(files)}] {article_id} ({len(english)} chars)...", end=" ", flush=True)
    vietnamese = translate_text(english)
    print(f"done ({len(vietnamese)} chars)", flush=True)

    case = {
        "case_id": idx + 1,
        "article_id": article_id,
        "icd10_codes": article_codes[article_id],
        "history_of_present_illness": vietnamese if vietnamese else f"[TRANSLATION FAILED] {english[:300]}",
        "expected_diagnoses": article_codes[article_id],
        "_source": "codiesp_test_en_to_vi",
    }
    cases.append(case)

with open(OUTPUT, "w", encoding="utf-8") as f:
    json.dump({"n_cases": len(cases), "cases": cases}, f, ensure_ascii=False, indent=2)

total_chars = sum(len(c["history_of_present_illness"]) for c in cases)
all_icd = set()
for c in cases:
    for code in c["icd10_codes"]:
        all_icd.add(code)
print(f"\nDone! {len(cases)} cases, avg {total_chars//len(cases)} chars/case, {len(all_icd)} unique ICD-10 codes")
