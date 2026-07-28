"""Evaluate V5 pipeline on ViMedical-ICD10 test set."""
import os, sys, json, time
import numpy as np
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.prototype_retriever import PrototypeICDRetriever

print("Loading prototype index...")
t0 = time.time()
proto_ret = PrototypeICDRetriever.load("data/prototype_index_train.json")
print(f"  {len(proto_ret.icd_codes)} prototypes loaded in {time.time()-t0:.1f}s")

with open('data/vimedical_icd10_test.json', 'r', encoding='utf-8') as f:
    test_data = json.load(f)['cases']
n_test = len(test_data)
print(f"Test cases: {n_test}")

# Pre-encode all test questions
qs = [c['question'] for c in test_data]
q_embs = proto_ret.encode_batch(qs, batch_size=256)

from collections import defaultdict
gt_to_indices = defaultdict(list)
for i, c in enumerate(test_data):
    gt_to_indices[c['icd10_code']].append(i)

# Collect coverages
covered_indices = [i for i, c in enumerate(test_data) if c['icd10_code'] in proto_ret.icd_codes]
n_covered = len(covered_indices)
print(f"Covered: {n_covered}/{n_test}")

results_by_k = {}
for top_k in [3, 5, 10, 20]:
    hit1 = hit3 = hit5 = hit10 = 0
    mrr_sum = 0.0

    for idx in covered_indices:
        c = test_data[idx]
        gt = c['icd10_code']
        q_emb = q_embs[idx]
        sims = np.dot(proto_ret.prototypes, q_emb)  # use stored prototypes
        top_indices = np.argsort(sims)[::-1][:top_k]
        codes = [proto_ret.icd_codes[i] for i in top_indices]

        if gt in codes[:1]: hit1 += 1
        if gt in codes[:3]: hit3 += 1
        if gt in codes[:5]: hit5 += 1
        if gt in codes[:10]: hit10 += 1
        if gt in codes:
            mrr_sum += 1.0 / (codes.index(gt) + 1)

    mrr = mrr_sum / n_covered
    print(f"\n  Top-{top_k}")
    print(f"    Hit@1:  {hit1/n_covered*100:.1f}%")
    print(f"    Hit@3:  {hit3/n_covered*100:.1f}%")
    print(f"    Hit@5:  {hit5/n_covered*100:.1f}%")
    print(f"    Hit@10: {hit10/n_covered*100:.1f}%")
    print(f"    MRR:    {mrr:.4f}")
    results_by_k[str(top_k)] = {
        "hit1_pct": round(hit1/n_covered*100, 1),
        "hit3_pct": round(hit3/n_covered*100, 1),
        "hit5_pct": round(hit5/n_covered*100, 1),
        "hit10_pct": round(hit10/n_covered*100, 1),
        "mrr": round(mrr, 4),
        "n_covered": n_covered,
    }

out = {
    "method": "prototype_icd_retrieval",
    "n_test": n_test,
    "n_covered": n_covered,
    "n_prototypes": len(proto_ret.icd_codes),
    "results_by_k": results_by_k,
}
with open("data/v5_eval_results.json", "w", encoding="utf-8") as f:
    json.dump(out, f, ensure_ascii=False, indent=2)
print(f"\nResults saved to data/v5_eval_results.json")
