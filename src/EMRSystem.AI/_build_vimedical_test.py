"""Translate CodiEsp test set (English -> Vietnamese) for V4 evaluation.
Builds paired test cases: Vietnamese clinical narrative + ICD-10 codes."""

import os, sys, json, time, re
sys.stdout.reconfigure(encoding='utf-8')

BASE = os.path.dirname(os.path.abspath(__file__))
DATA = os.path.join(BASE, "data", "final_dataset_v4_to_publish", "test")
TXT_DIR = os.path.join(DATA, "text_files_en")
D_FILE = os.path.join(DATA, "trainD.tsv")
OUTPUT = os.path.join(BASE, "data", "codiesp_test_vi.json")

API_URL = "http://localhost:20128/v1/chat/completions"
API_KEY = os.environ.get("GEMINI_API_KEY", "")
MODEL = "oc/deepseek-v4-flash-free"

D_FILE = os.path.join(DATA, "testD.tsv")
print(f"Using diagnosis file: {D_FILE}")

# Load ICD-10 codes per article
article_codes = {}
with open(D_FILE, "r", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        parts = line.split("\t")
        if len(parts) >= 2:
            aid, code = parts[0].strip(), parts[1].strip()
            if aid not in article_codes:
                article_codes[aid] = []
            article_codes[aid].append(code)

print(f"Loaded {len(article_codes)} articles with ICD-10 codes.")

# Load English text files
files = sorted([f for f in os.listdir(TXT_DIR) if f.endswith(".txt")])
print(f"Found {len(files)} English text files.")

# Filter to only files that have ICD-10 codes
files = [f for f in files if f.replace(".txt", "") in article_codes]
print(f"Files with ICD-10 codes: {len(files)}")

# Use all test cases, but limit for now
files = files[:5]  # test 5 first

def translate_text(english_text, article_id, idx, total):
    prompt = f"""Translate the following medical case from English to Vietnamese. 
Keep all medical terminology accurate. Do NOT add or remove clinical information.
Return ONLY the Vietnamese translation, no explanations.

English:
{english_text}

Vietnamese:"""
    
    for attempt in range(3):
        try:
            import requests
            resp = requests.post(API_URL,
                headers={"Authorization": f"Bearer {API_KEY}", "Content-Type": "application/json"},
                json={
                    "model": MODEL,
                    "messages": [{"role": "user", "content": prompt}],
                    "temperature": 0.1,
                    "stream": False,
                    "max_tokens": 2048
                },
                timeout=120)
            if resp.status_code != 200:
                print(f"  Error {resp.status_code}: {resp.text[:200]}")
                time.sleep(3)
                continue
            result = resp.json()
            text = result["choices"][0]["message"]["content"].strip()
            # Remove markdown code blocks if present
            text = re.sub(r'^```(?:[Vv]ietnamese)?\s*\n?', '', text)
            text = re.sub(r'\n?```\s*$', '', text)
            return text
        except Exception as e:
            print(f"  Attempt {attempt+1} failed: {e}")
            time.sleep(5)
    return f"[TRANSLATION FAILED] {english_text[:200]}..."

print(f"\nTranslating {len(files)} cases...")
cases = []
for idx, fname in enumerate(files):
    article_id = fname.replace(".txt", "")
    with open(os.path.join(TXT_DIR, fname), "r", encoding="utf-8") as f:
        english = f.read().strip()
    
    print(f"[{idx+1}/{len(files)}] {article_id} ({len(english)} chars)...", end=" ")
    vietnamese = translate_text(english, article_id, idx, len(files))
    print(f"done ({len(vietnamese)} chars)")
    
    codes = article_codes[article_id]
    
    case = {
        "case_id": idx + 1,
        "article_id": article_id,
        "icd10_codes": codes,
        "chief_complaint": "",
        "symptoms": [],
        "vitals": {},
        "history_of_present_illness": vietnamese,
        "physical_examination": "",
        "expected_diagnoses": codes,
        "expected_tests": [],
        "_source": "codiesp_test_en_to_vi",
    }
    cases.append(case)
    
    # Save checkpoint every 25 cases
    if (idx + 1) % 25 == 0:
        with open(OUTPUT, "w", encoding="utf-8") as f:
            json.dump({"n_cases": len(cases), "cases": cases}, f, ensure_ascii=False, indent=2)
        print(f"  [Checkpoint saved: {len(cases)} cases]")
    
    # Small delay to avoid rate limit
    time.sleep(0.5)

# Final save
with open(OUTPUT, "w", encoding="utf-8") as f:
    json.dump({"n_cases": len(cases), "cases": cases}, f, ensure_ascii=False, indent=2)

print(f"\nDone! Saved {len(cases)} cases to {OUTPUT}")

# Stats
total_chars = sum(len(c["history_of_present_illness"]) for c in cases)
avg = total_chars / len(cases) if cases else 0
unique_icd = set()
for c in cases:
    for code in c["icd10_codes"]:
        unique_icd.add(code)
print(f"Avg chars/case: {avg:.0f}")
print(f"Unique ICD-10 codes: {len(unique_icd)}")
