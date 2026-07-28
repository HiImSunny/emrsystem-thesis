"""Final evaluation: retriever-only + retriever+Gemini + latency + CSV export."""
import os, sys, json, time, csv
import numpy as np
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.prototype_retriever import PrototypeICDRetriever
from services.pipeline_v5 import V5Pipeline
from services.llm_client import LLMRouter
from services.pipeline_v3 import V3Pipeline
from services.icd10_retriever import ICD10Retriever

# ── Load ──
print("Loading models...")
proto_ret = PrototypeICDRetriever.load("data/prototype_index_train.json")
llm = LLMRouter(
    gemini_key=os.environ.get("GEMINI_API_KEY", "<REDACTED_API_KEY>"),
    gemini_model="gemini/gemini-3.1-flash-lite",
    priority="gemini_only",
    gemini_base_url=os.environ.get("GEMINI_BASE_URL", "http://localhost:20128/v1"),
    temperature=0.1,
)
v5 = V5Pipeline(proto_ret, llm=llm, top_k=10)

# V3 for latency comparison
ret = ICD10Retriever.load(Config.ICD10_EMBEDDINGS_PATH, Config.ICD10_INDEX_PATH)
v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, ret)

# ── Load data ──
with open('data/vimedical_icd10_test.json', 'r', encoding='utf-8') as f:
    all_test = json.load(f)['cases']
n_test = len(all_test)
print(f"Test cases total: {n_test}")

# ── 1. Retriever-only full eval ──
print("\n" + "="*60)
print("RETRIEVER-ONLY (full set, leakage-free)")
print("="*60)

qs = [c['question'] for c in all_test]
q_embs = proto_ret.encode_batch(qs, batch_size=256)

covered_indices = [i for i, c in enumerate(all_test) if c['icd10_code'] in proto_ret.icd_codes]
n_covered = len(covered_indices)
print(f"Covered: {n_covered}/{n_test}")

# Metrics
hit1_ret = hit3_ret = hit5_ret = hit10_ret = 0
mrr_sum_ret = 0.0
raw_results_ret = []

for idx in covered_indices:
    c = all_test[idx]
    gt = c['icd10_code']
    q_emb = q_embs[idx]
    sims = np.dot(proto_ret.prototypes, q_emb)
    top_indices = np.argsort(sims)[::-1][:10]
    codes = [proto_ret.icd_codes[i] for i in top_indices]
    sim_vals = [float(sims[i]) for i in top_indices]
    
    if gt in codes[:1]: hit1_ret += 1
    if gt in codes[:3]: hit3_ret += 1
    if gt in codes[:5]: hit5_ret += 1
    if gt in codes[:10]: hit10_ret += 1
    if gt in codes:
        rank = codes.index(gt) + 1
        mrr_sum_ret += 1.0 / rank
    
    raw_results_ret.append({
        "case_id": c['case_id'], "ground_truth": gt, "disease": c['disease_name'],
        "retriever_top1": codes[0], "retriever_top1_sim": sim_vals[0],
        "hit1": gt in codes[:1], "hit5": gt in codes[:5],
        "top10_codes": codes, "top10_sims": sim_vals,
    })

mrr_ret = mrr_sum_ret / n_covered
print(f"  Hit@1:  {hit1_ret/n_covered*100:.1f}%")
print(f"  Hit@3:  {hit3_ret/n_covered*100:.1f}%")
print(f"  Hit@5:  {hit5_ret/n_covered*100:.1f}%")
print(f"  Hit@10: {hit10_ret/n_covered*100:.1f}%")
print(f"  MRR:    {mrr_ret:.4f}")

# ── 2. Prototype-only latency vs V3 ──
print("\n" + "="*60)
print("LATENCY")
print("="*60)

lat_sample = covered_indices[:200]
v3_times, proto_times = [], []
for idx in lat_sample:
    c = all_test[idx]
    t0 = time.perf_counter()
    v3.predict(c['question'], mode='top3_union', top_k=10)
    v3_times.append((time.perf_counter() - t0) * 1000)
    
    t0 = time.perf_counter()
    proto_ret.search(c['question'], top_k=10)
    proto_times.append((time.perf_counter() - t0) * 1000)

print(f"  V3:        mean={np.mean(v3_times):.1f}ms  median={np.median(v3_times):.1f}ms  P95={np.percentile(v3_times,95):.1f}ms")
print(f"  Prototype: mean={np.mean(proto_times):.1f}ms  median={np.median(proto_times):.1f}ms  P95={np.percentile(proto_times,95):.1f}ms")
print(f"  Speedup:   {np.mean(v3_times)/np.mean(proto_times):.1f}x")

# ── 3. Gemini reranker eval (100 cases) ──
print("\n" + "="*60)
print("GEMINI RERANKER (100 cases)")
print("="*60)

gemini_cases = covered_indices[:100]
gemini_correct = 0
gemini_latencies = []
gemini_raw = []
gemini_invalid = 0

for idx in gemini_cases:
    c = all_test[idx]
    gt = c['icd10_code']
    
    t0 = time.perf_counter()
    try:
        result = v5.predict(c['question'], use_llm=True, top_k=10)
    except Exception as e:
        gemini_raw.append({"case_id": c['case_id'], "error": str(e)})
        gemini_invalid += 1
        continue
    
    llm_latency = (time.perf_counter() - t0) * 1000
    gemini_latencies.append(llm_latency)
    
    predicted = result.get('llm_selected', result['retriever_top1'])
    ret_top1 = result['retriever_top1']
    is_correct = predicted == gt
    
    if is_correct:
        gemini_correct += 1
    
    gemini_raw.append({
        "case_id": c['case_id'], "ground_truth": gt, "disease": c['disease_name'],
        "retriever_top1": ret_top1, "llm_selected": predicted,
        "is_correct": is_correct, "latency_ms": round(llm_latency, 1),
        "reasoning": result.get('llm_reasoning', ''),
        "provider": result.get('llm_provider', ''),
    })
    
    if (idx - covered_indices[0] + 1) % 25 == 0:
        print(f"  {idx - covered_indices[0] + 1}/{len(gemini_cases)} done, acc={gemini_correct/max(len([r for r in gemini_raw if not r.get('error')]),1)*100:.1f}%")

n_gemini = len([r for r in gemini_raw if not r.get('error')])
print(f"\n  Gemini accuracy: {gemini_correct}/{n_gemini} ({gemini_correct/max(n_gemini,1)*100:.1f}%)")
print(f"  Invalid/errors: {gemini_invalid}")
if gemini_latencies:
    print(f"  Gemini latency: mean={np.mean(gemini_latencies):.0f}ms  P95={np.percentile(gemini_latencies,95):.0f}ms")

# ── 4. Export CSV ──
out_dir = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'results')
os.makedirs(out_dir, exist_ok=True)

# Retriever results
with open(os.path.join(out_dir, 'retriever_results.csv'), 'w', newline='', encoding='utf-8') as f:
    w = csv.writer(f)
    w.writerow(['case_id', 'ground_truth', 'disease', 'retriever_top1', 'hit1', 'hit5', 'top10_codes'])
    for r in raw_results_ret:
        w.writerow([r['case_id'], r['ground_truth'], r['disease'], r['retriever_top1'], r['hit1'], r['hit5'], ';'.join(r['top10_codes'])])

# Gemini results
with open(os.path.join(out_dir, 'gemini_results.csv'), 'w', newline='', encoding='utf-8') as f:
    w = csv.writer(f)
    w.writerow(['case_id', 'ground_truth', 'disease', 'retriever_top1', 'llm_selected', 'is_correct', 'latency_ms'])
    for r in gemini_raw:
        if not r.get('error'):
            w.writerow([r['case_id'], r['ground_truth'], r['disease'], r['retriever_top1'], r['llm_selected'], r['is_correct'], r['latency_ms']])

# Metrics summary JSON
metrics = {
    "leakage_free": True,
    "prototype_source": "vimedical_train.jsonl (train only)",
    "n_train_questions": 9238,
    "n_prototypes": len(proto_ret.icd_codes),
    "n_test_total": n_test,
    "n_test_covered": n_covered,
    "retriever_only": {
        "hit1_pct": round(hit1_ret/n_covered*100, 1),
        "hit3_pct": round(hit3_ret/n_covered*100, 1),
        "hit5_pct": round(hit5_ret/n_covered*100, 1),
        "hit10_pct": round(hit10_ret/n_covered*100, 1),
        "mrr": round(mrr_ret, 4),
        "hit1_count": hit1_ret,
        "n_covered": n_covered,
    },
    "latency_ms": {
        "v3_mean": round(float(np.mean(v3_times)), 1),
        "v3_median": round(float(np.median(v3_times)), 1),
        "v3_p95": round(float(np.percentile(v3_times, 95)), 1),
        "prototype_mean": round(float(np.mean(proto_times)), 1),
        "prototype_median": round(float(np.median(proto_times)), 1),
        "prototype_p95": round(float(np.percentile(proto_times, 95)), 1),
        "speedup_x": round(float(np.mean(v3_times) / np.mean(proto_times)), 1),
    },
}
if n_gemini > 0:
    metrics["gemini_reranker"] = {
        "n_cases": n_gemini,
        "accuracy_pct": round(gemini_correct/max(n_gemini,1)*100, 1),
        "mean_latency_ms": round(float(np.mean(gemini_latencies)), 0) if gemini_latencies else 0,
        "p95_latency_ms": round(float(np.percentile(gemini_latencies, 95)), 0) if gemini_latencies else 0,
        "invalid_count": gemini_invalid,
    }

with open(os.path.join(out_dir, 'metrics_final.json'), 'w', encoding='utf-8') as f:
    json.dump(metrics, f, ensure_ascii=False, indent=2)

print(f"\nResults exported to {out_dir}/")
print(f"  metrics_final.json")
print(f"  retriever_results.csv ({len(raw_results_ret)} rows)")
print(f"  gemini_results.csv ({len(gemini_raw)} rows)")
