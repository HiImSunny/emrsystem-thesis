"""Final benchmarks:
1. Latency: V3 vs Prototype
2. Distinct diseases/ICD vs Hit@1
"""
import os, sys, json, time, re
import numpy as np
from collections import defaultdict
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.prototype_retriever import PrototypeICDRetriever
from services.pipeline_v3 import V3Pipeline

# ── Load both pipelines ────────────────────────────────────────────
print("Loading V3...")
t0 = time.time()
ret = ICD10Retriever.load(Config.ICD10_EMBEDDINGS_PATH, Config.ICD10_INDEX_PATH)
v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, ret)
v3_load = time.time() - t0
print(f"  V3 loaded in {v3_load:.1f}s")

print("Loading Prototype...")
t0 = time.time()
proto_ret = PrototypeICDRetriever.load("data/prototype_index.json")
proto_load = time.time() - t0
print(f"  Prototype loaded in {proto_load:.1f}s")

# ── Load test data (first 200 for latency) ─────────────────────────
with open('data/vimedical_icd10_test.json', 'r', encoding='utf-8') as f:
    test_data = json.load(f)['cases'][:200]

# ── Latency benchmark ──────────────────────────────────────────────
print("\n" + "="*60)
print("LATENCY BENCHMARK (200 cases)")
print("="*60)

# V3 latency
v3_times = []
for c in test_data:
    t0 = time.perf_counter()
    v3.predict(c['question'], mode='top3_union', top_k=10)
    v3_times.append((time.perf_counter() - t0) * 1000)

# Prototype latency
proto_times = []
for c in test_data:
    t0 = time.perf_counter()
    proto_ret.search(c['question'], top_k=10)
    proto_times.append((time.perf_counter() - t0) * 1000)

print(f"\n  {'Method':<20s}  {'Mean':>8s}  {'Median':>8s}  {'P95':>8s}  {'Min':>8s}  {'Max':>8s}")
print(f"  {'-'*20}  {'-'*8}  {'-'*8}  {'-'*8}  {'-'*8}  {'-'*8}")
print(f"  {'V3':<20s}  {np.mean(v3_times):>7.1f}ms {np.median(v3_times):>7.1f}ms {np.percentile(v3_times,95):>7.1f}ms {np.min(v3_times):>7.1f}ms {np.max(v3_times):>7.1f}ms")
print(f"  {'Prototype':<20s}  {np.mean(proto_times):>7.1f}ms {np.median(proto_times):>7.1f}ms {np.percentile(proto_times,95):>7.1f}ms {np.min(proto_times):>7.1f}ms {np.max(proto_times):>7.1f}ms")
print(f"  {'Speedup':<20s}  {np.mean(v3_times)/np.mean(proto_times):>7.1f}x")

# ── Load disease -> ICD mapping ────────────────────────────────────
def normalize(s):
    s = s.lower().strip().replace('-', ' ')
    s = re.sub(r'[^a-z0-9\sàáảãạâầấẩẫậăằắẳẵặèéẻẽẹêềếểễệđìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ]', ' ', s)
    s = re.sub(r'\s+', ' ', s).strip()
    return s

code_map = {}
for entry in ret.catalog_entries:
    code = entry.get('icd10_code', '') or ''
    vi = entry.get('disease_name_vi', '') or ''
    en = entry.get('disease_name_en', '') or ''
    for name in [vi, en]:
        if name and name.strip():
            clean = re.sub(r'\(.*?\)', '', name).strip().lower()
            code_map[clean] = code
    if ' - ' in vi:
        short = vi.split(' - ')[0].strip().lower()
        if short not in code_map:
            code_map[short] = code

for k, v in {
    "alzheimer": "G30.9", "bệnh parkinson": "G20", "bệnh sốt xuất huyết": "A90",
    "suy tim": "I50.9", "tăng huyết áp": "I10", "trầm cảm": "F32.9",
    "bệnh tim": "I51.9", "tai biến mạch máu não": "I64", "bệnh crohn": "K50.9",
}.items():
    code_map[k.strip().lower()] = v

def disease_to_icd(dn):
    nd = normalize(dn); nd2 = re.sub(r'^bệnh\s+', '', nd)
    for n in [nd, nd2, dn.strip().lower()]:
        if n in code_map: return code_map[n]
    for k, c in code_map.items():
        if nd in k or k in nd or (nd2 and (nd2 in k or k in nd2)): return c
    return None

# ── Distinct diseases per ICD → Hit@1 ──────────────────────────────
print("\n" + "="*60)
print("DISTINCT DISEASES PER ICD vs HIT@1")
print("="*60)

with open('data/vimedical.jsonl', 'r', encoding='utf-8') as f:
    all_data = [json.loads(l.strip()) for l in f]

disease_to_diseases = defaultdict(set)
for d in all_data:
    icd = disease_to_icd(d['disease'])
    if icd:
        disease_to_diseases[icd].add(d['disease'])

# Count distinct ViMedical diseases per ICD code
icd_distinct_diseases = {icd: len(ds) for icd, ds in disease_to_diseases.items()}

# Load full test data
with open('data/vimedical_icd10_test.json', 'r', encoding='utf-8') as f:
    full_test = json.load(f)['cases']

qs = [c['question'] for c in full_test]
q_embs = proto_ret.encode_batch(qs, batch_size=256)

# Group ICD codes by distinct disease count
icd_by_distinct = defaultdict(set)
for i, c in enumerate(full_test):
    gt = c['icd10_code']
    if gt in proto_ret.icd_codes and gt in icd_distinct_diseases:
        n_d = icd_distinct_diseases[gt]
        icd_by_distinct[n_d].add(gt)

# Evaluate per bucket
n_buckets = [(1, 1), (2, 3), (4, 10), (10, 100)]
print(f"\n  {'Distinct diseases':<22s}  {'Codes':>6s}  {'Cases':>6s}  {'Hit@1':>8s}")
print(f"  {'-'*22}  {'-'*6}  {'-'*6}  {'-'*8}")
for lo, hi in n_buckets:
    codes_in_bucket = set()
    for n_d, codes in icd_by_distinct.items():
        if lo <= n_d <= hi:
            codes_in_bucket |= codes
    if not codes_in_bucket:
        continue
    
    # Test cases with these codes
    covered_indices = [i for i, c in enumerate(full_test) if c['icd10_code'] in codes_in_bucket]
    if not covered_indices:
        continue
    
    hit1 = 0
    for idx in covered_indices:
        q_emb = q_embs[idx]
        sims = np.dot(proto_ret.prototypes, q_emb)
        top_idx = int(np.argmax(sims))
        pred = proto_ret.icd_codes[top_idx]
        if pred == full_test[idx]['icd10_code']:
            hit1 += 1
    n = len(covered_indices)
    label = f" {lo}" if lo == hi else f"{lo}-{hi}"
    print(f"  {'[{}]'.format(label):<22s}  {len(codes_in_bucket):>6d}  {n:>6d}  {hit1/n*100:>7.1f}%")

# ── Save all results ───────────────────────────────────────────────
results = {
    "latency_ms": {
        "v3_mean": round(float(np.mean(v3_times)), 1),
        "v3_median": round(float(np.median(v3_times)), 1),
        "v3_p95": round(float(np.percentile(v3_times, 95)), 1),
        "prototype_mean": round(float(np.mean(proto_times)), 1),
        "prototype_median": round(float(np.median(proto_times)), 1),
        "prototype_p95": round(float(np.percentile(proto_times, 95)), 1),
        "speedup_x": round(float(np.mean(v3_times) / np.mean(proto_times)), 1),
    }
}
with open("data/final_benchmark_results.json", "w", encoding="utf-8") as f:
    json.dump(results, f, ensure_ascii=False, indent=2)
print(f"\nResults saved.")
