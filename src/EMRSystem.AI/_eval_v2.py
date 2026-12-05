"""Evaluate V4 on v2 test cases."""
import os, sys, json, time, re
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.pipeline_v3 import V3Pipeline
from services.pipeline_v4 import V4Pipeline

base = os.path.dirname(os.path.abspath(__file__))
cases_path = os.path.join(base, "data", "test_cases_v2.json")

with open(cases_path, "r", encoding="utf-8") as f:
    cases = json.load(f)

print(f"Loaded {len(cases)} v2 cases.")

emb_path = os.path.join(base, Config.ICD10_EMBEDDINGS_PATH)
idx_path = os.path.join(base, Config.ICD10_INDEX_PATH)

print("Loading V3 + V4...")
retriever = ICD10Retriever.load(emb_path, idx_path)
v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, retriever)
v4 = V4Pipeline(v3, retriever)

ai_settings = {
    "gemini_api_key": os.environ.get("GEMINI_API_KEY", ""),
    "gemini_model": "ag/gemini-3-flash-agent",
    "gemini_base_url": "http://localhost:20128/v1",
    "provider_priority": "gemini_first",
}

def extract_icd10(text):
    if not text:
        return None
    m = re.search(r'\b([A-Z]\d{2,3}(?:\.\d)?)\b', str(text).upper())
    return m.group(1) if m else None

results = []
hit_1 = hit_3 = hit_5 = 0
n = len(cases)

for idx, case in enumerate(cases):
    t0 = time.perf_counter()
    clinical = case.get("history_of_present_illness", "")
    vitals = case.get("vitals", {})
    
    try:
        result = v4.diagnose(clinical, vitals, ai_settings)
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
    h5 = any(extract_icd10(p) == gt_code for p in predicted[:5])
    
    if h1: hit_1 += 1
    if h3: hit_3 += 1
    if h5: hit_5 += 1
    
    results.append({
        "case_id": idx + 1,
        "gt": gt_code,
        "predicted": predicted[:5],
        "hit_1": h1,
        "suggested": primary,
        "time": elapsed,
    })
    
    if (idx + 1) % 30 == 0:
        print(f"  {idx+1}/{n} | Hit@1={hit_1/(idx+1)*100:.1f}%")

avg_time = sum(r["time"] for r in results) / n
print(f"\n{'='*50}")
print(f"V4 on v2 test cases ({n} cases, flash-agent)")
print(f"{'='*50}")
print(f"  Hit@1: {hit_1/n*100:.1f}% ({hit_1}/{n})")
print(f"  Hit@3: {hit_3/n*100:.1f}% ({hit_3}/{n})")
print(f"  Hit@5: {hit_5/n*100:.1f}% ({hit_5}/{n})")
print(f"  Avg Latency: {avg_time:.2f}s")

# Save
out = os.path.join(base, "data", "evaluation_v4_v2.json")
with open(out, "w", encoding="utf-8") as f:
    json.dump({
        "n_cases": n,
        "dataset": "test_cases_v2",
        "pipeline": "v4",
        "llm": "ag/gemini-3-flash-agent",
        "metrics": {"hit_1": hit_1/n*100, "hit_3": hit_3/n*100, "hit_5": hit_5/n*100, "avg_time": avg_time},
        "results": results,
    }, f, ensure_ascii=False, indent=2)
print(f"Saved to {out}")
