"""Evaluate V4 on ViMedical-ICD10 test set (short QA format)."""
import os, sys, json, time, re
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.pipeline_v3 import V3Pipeline
from services.pipeline_v4 import V4Pipeline

base = os.path.dirname(os.path.abspath(__file__))

# Load test set
with open(os.path.join(base, "data", "vimedical_icd10_test.json"), "r", encoding="utf-8") as f:
    data = json.load(f)

# Take a subset - e.g., 500 cases (every 4th case to spread across diseases)
all_cases = data["cases"]
print(f"Total available: {len(all_cases)}")

# Take 500 distributed samples
step = max(1, len(all_cases) // 500)
cases = all_cases[::step][:500]
print(f"Evaluating: {len(cases)} cases")

# Init V4
emb_path = os.path.join(base, Config.ICD10_EMBEDDINGS_PATH)
idx_path = os.path.join(base, Config.ICD10_INDEX_PATH)

print("Loading V3 + V4...")
retriever = ICD10Retriever.load(emb_path, idx_path)
v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, retriever)
v4 = V4Pipeline(v3, retriever)

api_key = os.environ.get("GEMINI_API_KEY", "")
ai_settings = {
    "gemini_api_key": api_key,
    "gemini_model": "gemini/gemini-3.1-flash-lite",
    "gemini_base_url": "http://localhost:20128/v1",
    "provider_priority": "gemini_first",
}

def extract_icd10(text):
    if not text:
        return None
    m = re.search(r'\b([A-Z]\d{2,3}(?:\.\d)?)\b', str(text).upper())
    return m.group(1) if m else None

results = []
hit_1 = hit_3 = 0
n = len(cases)

for idx, case in enumerate(cases):
    t0 = time.perf_counter()
    question = case.get("question", "")
    
    try:
        result = v4.diagnose(question, {}, ai_settings)
    except Exception as e:
        result = {"suggested_diagnosis": "", "confidence": 0, "candidates": []}
    
    elapsed = time.perf_counter() - t0
    
    predicted = []
    primary = result.get("suggested_diagnosis", "")
    if primary:
        code = extract_icd10(primary)
        predicted.append(code or primary)
    for c in result.get("candidates", []):
        code = c.get("icd10_code", "")
        if code and code not in predicted:
            predicted.append(code)
    
    gt_code = extract_icd10(case.get("icd10_code", ""))
    
    h1 = any(extract_icd10(p) == gt_code for p in predicted[:1])
    h3 = any(extract_icd10(p) == gt_code for p in predicted[:3])
    
    if h1: hit_1 += 1
    if h3: hit_3 += 1
    
    results.append({
        "case_id": idx + 1,
        "disease": case.get("disease_name", ""),
        "gt": gt_code,
        "predicted": predicted[:5],
        "hit_1": h1,
        "hit_3": h3,
        "time": elapsed,
        "suggested": primary[:100],
    })
    
    if (idx + 1) % 100 == 0:
        print(f"  {idx+1}/{n} | Hit@1={hit_1/(idx+1)*100:.1f}% ({hit_1}/{idx+1})")

avg_time = sum(r["time"] for r in results) / n
print(f"\n{'='*55}")
print(f"V4 on ViMedical-ICD10 ({n} cases, flash-lite)")
print(f"{'='*55}")
print(f"  Hit@1: {hit_1/n*100:.1f}% ({hit_1}/{n})")
print(f"  Hit@3: {hit_3/n*100:.1f}% ({hit_3}/{n})")
print(f"  Avg Latency: {avg_time:.2f}s")

# Save
out = os.path.join(base, "data", "evaluation_vimedical_icd10.json")
with open(out, "w", encoding="utf-8") as f:
    json.dump({
        "n_cases": n, "dataset": "vimedical_icd10_test",
        "pipeline": "v4", "llm": "gemini/gemini-3.1-flash-lite",
        "metrics": {"hit_1": hit_1/n*100, "hit_3": hit_3/n*100, "avg_time": avg_time},
        "results": results,
    }, f, ensure_ascii=False, indent=2)
print(f"Saved to {out}")
