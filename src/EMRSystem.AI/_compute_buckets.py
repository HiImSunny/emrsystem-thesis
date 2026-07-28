"""Compute prototype size buckets for real."""
import os, sys, json
import numpy as np
from collections import defaultdict
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from services.prototype_retriever import PrototypeICDRetriever

proto_ret = PrototypeICDRetriever.load("data/prototype_index.json")

with open('data/vimedical_icd10_test.json', 'r', encoding='utf-8') as f:
    test_data = json.load(f)['cases']

qs = [c['question'] for c in test_data]
q_embs = proto_ret.encode_batch(qs, batch_size=256)

# prototype_sizes is already an {icd: size} dict after load
icd_to_size = proto_ret.prototype_sizes

buckets = [(1, 5), (6, 10), (11, 15), (16, 20)]
bucket_results = {}

for lo, hi in buckets:
    codes_in_bucket = [c for c in proto_ret.icd_codes if lo <= icd_to_size.get(c, 0) <= hi]
    if not codes_in_bucket:
        continue
    
    # Find test cases matching these ICD codes
    covered_idx = []
    for i, c in enumerate(test_data):
        if c['icd10_code'] in codes_in_bucket:
            covered_idx.append(i)
    
    if not covered_idx:
        continue
    
    hit1 = hit5 = 0
    mrr_sum = 0.0
    for idx in covered_idx:
        c = test_data[idx]
        gt = c['icd10_code']
        q_emb = q_embs[idx]
        sims = np.dot(proto_ret.prototypes, q_emb)
        top_indices = np.argsort(sims)[::-1][:20]
        codes = [proto_ret.icd_codes[i] for i in top_indices]
        if gt in codes[:1]: hit1 += 1
        if gt in codes[:5]: hit5 += 1
        if gt in codes:
            mrr_sum += 1.0 / (codes.index(gt) + 1)
    
    n = len(covered_idx)
    r = {
        "n_icd_codes": len(codes_in_bucket),
        "n_test_cases": n,
        "hit1_pct": round(hit1/n*100, 1),
        "hit5_pct": round(hit5/n*100, 1),
        "mrr": round(mrr_sum/n, 4),
    }
    bucket_results[f"{lo}-{hi}"] = r
    print(f"  Bucket [{lo}-{hi}]: {len(codes_in_bucket)} codes, {n} cases -> Hit@1={r['hit1_pct']}%")

# Also compute bucket for >20
codes_in_bucket = [c for c in proto_ret.icd_codes if icd_to_size.get(c, 0) > 20]
if codes_in_bucket:
    covered_idx = [i for i, c in enumerate(test_data) if c['icd10_code'] in codes_in_bucket]
    if covered_idx:
        hit1 = hit5 = 0
        mrr_sum = 0.0
        for idx in covered_idx:
            c = test_data[idx]
            gt = c['icd10_code']
            q_emb = q_embs[idx]
            sims = np.dot(proto_ret.prototypes, q_emb)
            top_indices = np.argsort(sims)[::-1][:20]
            codes = [proto_ret.icd_codes[i] for i in top_indices]
            if gt in codes[:1]: hit1 += 1
            if gt in codes[:5]: hit5 += 1
            if gt in codes:
                mrr_sum += 1.0 / (codes.index(gt) + 1)
        n = len(covered_idx)
        r = {
            "n_icd_codes": len(codes_in_bucket),
            "n_test_cases": n,
            "hit1_pct": round(hit1/n*100, 1),
            "hit5_pct": round(hit5/n*100, 1),
            "mrr": round(mrr_sum/n, 4),
        }
        bucket_results[">20"] = r
        print(f"  Bucket >20: {len(codes_in_bucket)} codes, {n} cases -> Hit@1={r['hit1_pct']}%")

with open("data/prototype_bucket_results.json", "w", encoding="utf-8") as f:
    json.dump(bucket_results, f, ensure_ascii=False, indent=2)
print(f"\nBucket results saved.")
