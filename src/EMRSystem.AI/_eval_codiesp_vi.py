"""Evaluate V4 pipeline on CodiEsp Vietnamese test set."""
import os, sys, json, time, re
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.pipeline_v3 import V3Pipeline
from services.pipeline_v4 import V4Pipeline

base_dir = os.path.dirname(os.path.abspath(__file__))

# Load CodiEsp test set
test_path = os.path.join(base_dir, "data", "codiesp_test_vi.json")
with open(test_path, "r", encoding="utf-8") as f:
    data = json.load(f)

cases = data["cases"]
print(f"Loaded {len(cases)} CodiEsp cases.")

# Init V3 + V4
emb_path = os.path.join(base_dir, Config.ICD10_EMBEDDINGS_PATH)
idx_path = os.path.join(base_dir, Config.ICD10_INDEX_PATH)

print("Loading V3 + V4...")
retriever = ICD10Retriever.load(emb_path, idx_path)
v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, retriever)
v4 = V4Pipeline(v3, retriever)
print("V4 pipeline loaded.")

api_key = os.environ.get("GEMINI_API_KEY", "")
model = "gemini/gemini-3.1-flash-lite"
base_url = "http://localhost:20128/v1"

ai_settings = {
    "gemini_api_key": api_key,
    "gemini_model": model,
    "gemini_base_url": base_url,
    "ollama_base_url": "http://localhost:11434",
    "ollama_model": "qwen3:8b",
    "provider_priority": "gemini_first",
}

def normalize_code(code):
    """Normalize ICD-10 code: uppercase, strip whitespace."""
    return code.strip().upper()

def extract_icd10(text):
    """Extract ICD-10 code from text like 'I10' or 'A90 - Dengue'."""
    if not text:
        return None
    m = re.search(r'\b([A-Z]\d{2,3}(?:\.\d)?)\b', text.upper())
    return m.group(1) if m else None

results = []
n = len(cases)
hit_1 = 0
hit_3 = 0
hit_5 = 0

for idx, case in enumerate(cases):
    t0 = time.perf_counter()
    
    case_text = case.get("history_of_present_illness", "")
    if not case_text:
        case_text = case.get("history_of_present_illness", "")
    
    try:
        result = v4.diagnose(case_text, {}, ai_settings)
    except Exception as e:
        result = {"suggested_diagnosis": "", "confidence": 0, "candidates": [],
                  "reasoning": [], "recommended_tests": [], "warnings": []}
    
    elapsed = time.perf_counter() - t0
    
    # Collect predicted codes (primary + candidates)
    predicted_codes = []
    ai_primary = result.get("suggested_diagnosis", "")
    if ai_primary:
        code = extract_icd10(ai_primary)
        if code:
            predicted_codes.append(code)
        else:
            predicted_codes.append(ai_primary)
    
    for c in result.get("candidates", []):
        code = c.get("icd10_code", "") or c.get("disease_name", "")
        if code and code not in predicted_codes:
            predicted_codes.append(code)
    
    # Ground truth codes
    gt_codes = [normalize_code(c) for c in case.get("icd10_codes", [])]
    
    # Hit@k: any predicted code matches any ground truth code
    hit_1_flag = any(extract_icd10(p) in [extract_icd10(g) for g in gt_codes if extract_icd10(g)] 
                     for p in predicted_codes[:1])
    hit_3_flag = any(extract_icd10(p) in [extract_icd10(g) for g in gt_codes if extract_icd10(g)] 
                     for p in predicted_codes[:3])
    hit_5_flag = any(extract_icd10(p) in [extract_icd10(g) for g in gt_codes if extract_icd10(g)] 
                     for p in predicted_codes[:5])
    
    if hit_1_flag:
        hit_1 += 1
    if hit_3_flag:
        hit_3 += 1
    if hit_5_flag:
        hit_5 += 1
    
    results.append({
        "case_id": idx + 1,
        "article_id": case["article_id"],
        "gt_codes": gt_codes,
        "predicted_codes": predicted_codes[:5],
        "hit_1": hit_1_flag,
        "hit_3": hit_3_flag,
        "hit_5": hit_5_flag,
        "confidence": result.get("confidence", 0.5),
        "execution_time": elapsed,
        "suggested_diagnosis": ai_primary,
    })
    
    if (idx + 1) % 25 == 0 or idx == n - 1:
        current_hit_1 = hit_1 / (idx + 1) * 100
        current_hit_3 = hit_3 / (idx + 1) * 100
        print(f"Progress: {idx+1}/{n} | Hit@1={current_hit_1:.1f}% Hit@3={current_hit_3:.1f}%")

# Final metrics
avg_time = sum(r["execution_time"] for r in results) / n
total_icd = set()
for c in cases:
    for code in c["icd10_codes"]:
        total_icd.add(normalize_code(code))

print(f"\n{'='*55}")
print(f"V4 Evaluation on CodiEsp-Vi Test Set ({n} cases)")
print(f"{'='*55}")
print(f"  Hit@1: {hit_1/n*100:.1f}% ({hit_1}/{n})")
print(f"  Hit@3: {hit_3/n*100:.1f}% ({hit_3}/{n})")
print(f"  Hit@5: {hit_5/n*100:.1f}% ({hit_5}/{n})")
print(f"  Avg Latency: {avg_time:.2f}s")
print(f"  Unique ICD-10 codes in GT: {len(total_icd)}")

# Save
output_path = os.path.join(base_dir, "data", "evaluation_codiesp_vi.json")
with open(output_path, "w", encoding="utf-8") as f:
    json.dump({
        "n_cases": n,
        "dataset": "codiesp_vi_test",
        "pipeline": "v4",
        "llm_model": model,
        "metrics": {
            "hit_1": hit_1/n*100,
            "hit_3": hit_3/n*100,
            "hit_5": hit_5/n*100,
            "avg_time": avg_time,
            "n_cases": n,
            "unique_icd10_gt": len(total_icd),
        },
        "results": results,
    }, f, ensure_ascii=False, indent=2)
print(f"\nResults saved to {output_path}")
