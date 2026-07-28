"""Quick V4 evaluation on 50 ViMedical samples using disease name matching."""
import os, sys, json, time
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.pipeline_v3 import V3Pipeline
from services.pipeline_v4 import V4Pipeline

# Load 50 samples from vimedical.jsonl (has disease field)
cases = []
with open(r'data/vimedical.jsonl', 'r', encoding='utf-8') as f:
    for i, line in enumerate(f):
        if i >= 50:
            break
        d = json.loads(line.strip())
        cases.append({
            "case_id": i + 1,
            "_question": d["question"].strip(),
            "_disease": d["disease"].strip(),
            "expected_diagnoses": [d["disease"].strip()],
            "symptoms": [], "vitals": {}, "history_of_present_illness": "",
            "physical_examination": "", "expected_tests": []
        })

print(f"Loaded {len(cases)} cases.")

# Init V3 + V4
base_dir = os.path.dirname(os.path.abspath(__file__))
emb_path = os.path.join(base_dir, Config.ICD10_EMBEDDINGS_PATH)
idx_path = os.path.join(base_dir, Config.ICD10_INDEX_PATH)

print("Loading V3 + V4 pipelines...")
retriever = ICD10Retriever.load(emb_path, idx_path)
v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, retriever)
v4 = V4Pipeline(v3, retriever)

ai_settings = {
    "gemini_api_key": os.environ.get("GEMINI_API_KEY", "<REDACTED_API_KEY>"),
    "gemini_model": "ag/gemini-3-flash-agent",
    "gemini_base_url": "http://localhost:20128/v1",
    "ollama_base_url": "http://localhost:11434",
    "ollama_model": "qwen3:8b",
    "provider_priority": "gemini_first",
}

results = []
for idx, case in enumerate(cases):
    t0 = time.perf_counter()
    try:
        result = v4.diagnose(case["_question"], {}, ai_settings)
    except Exception as e:
        result = {"suggested_diagnosis": "", "confidence": 0, "candidates": [],
                  "reasoning": [], "recommended_tests": [], "warnings": []}
    elapsed = time.perf_counter() - t0

    predicted_diseases = []
    ai_primary = result.get("suggested_diagnosis", "")
    if ai_primary:
        predicted_diseases.append(ai_primary)
    for c in result.get("candidates", []):
        d = c.get("disease_name", "") or c.get("icd10_code", "")
        if d and d not in predicted_diseases:
            predicted_diseases.append(d)

    results.append({
        "case_id": idx + 1,
        "disease": case["_disease"],
        "suggested": ai_primary,
        "predicted": predicted_diseases,
        "confidence": result.get("confidence", 0.5),
        "execution_time": elapsed,
        "reasoning": result.get("reasoning", []),
        "recommended_tests": result.get("recommended_tests", []),
    })
    if (idx + 1) % 10 == 0:
        print(f"  Progress: {idx+1}/{len(cases)}")

# Compute Hit@k by disease name match (case-insensitive, partial)
def normalize(s):
    return s.strip().lower().replace("-", " ").replace(",", "")

hit_1 = 0; hit_3 = 0; hit_5 = 0
for r in results:
    gt = normalize(r["disease"])
    preds = [normalize(p) for p in r["predicted"]]
    if any(gt in p or p in gt for p in preds[:1]):
        hit_1 += 1
    if any(gt in p or p in gt for p in preds[:3]):
        hit_3 += 1
    if any(gt in p or p in gt for p in preds[:5]):
        hit_5 += 1

avg_time = sum(r["execution_time"] for r in results) / len(results)
n = len(results)

print(f"\n{'='*50}")
print(f"V4 on {n} ViMedical samples (disease name matching)")
print(f"{'='*50}")
print(f"  Hit@1: {hit_1/n*100:.1f}% ({hit_1}/{n})")
print(f"  Hit@3: {hit_3/n*100:.1f}% ({hit_3}/{n})")
print(f"  Hit@5: {hit_5/n*100:.1f}% ({hit_5}/{n})")
print(f"  Avg Latency: {avg_time:.2f}s")

# Show misclassified
print(f"\n--- Misclassified (Hit@1 miss) ---")
for r in results:
    gt = normalize(r["disease"])
    preds = [normalize(p) for p in r["predicted"]]
    if not any(gt in p or p in gt for p in preds[:1]):
        print(f"  GT: {r['disease']}")
        print(f"  Pred: {r['predicted'][:3]}")
        print(f"  ---")
