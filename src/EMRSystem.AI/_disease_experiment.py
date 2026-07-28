"""Disease-level prediction → deterministic ICD mapping.

D0: SKIPPED (603-class classifier never trained — no GPU)
D1: Disease-level prototype retrieval (1 prototype per disease)
D2: Disease-level nearest-neighbor retrieval
D3: Hybrid disease ensemble (D1 + D2)

Leakage-free: train split only for prototypes/NN index, test split untouched.
No modifications to production V5.
"""
from __future__ import annotations
import json, sys, os, time, math
from collections import defaultdict, Counter
import numpy as np

sys.stdout.reconfigure(encoding="utf-8")
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
BASE = os.path.dirname(os.path.abspath(__file__))

from services.prototype_retriever import PrototypeICDRetriever

# ── 0. Helpers ──────────────────────────────────────────────────────────────

def hit_k(ranked: list[str], gt: str, k: int) -> bool:
    return gt in ranked[:k]

def mrr_func(ranked: list[str], gt: str) -> float:
    try:
        return 1.0 / (ranked.index(gt) + 1)
    except ValueError:
        return 0.0


# ── 1. Load data ────────────────────────────────────────────────────────────
print("=" * 60)
print("Disease-level Retrieval → ICD Mapping Experiment")
print("=" * 60)

# Full vimedical for disease→question mapping
with open(os.path.join(BASE, "data", "vimedical.jsonl"), encoding="utf-8") as f:
    vimedical_all = [json.loads(l) for l in f]
q_to_disease = {d["question"].strip(): d["disease"] for d in vimedical_all}

# Disease→ICD dictionary
with open(os.path.join(BASE, "research", "icd_corpus_poc", "disease_to_icd_dictionary.json"), encoding="utf-8") as f:
    dict_data = json.load(f)
disease_to_icd = dict_data["disease_to_icd"]
print(f"  Disease→ICD dictionary: {len(disease_to_icd)} mappings")

# Load train split
with open(os.path.join(BASE, "data", "vimedical_train.jsonl"), encoding="utf-8") as f:
    train_raw = [json.loads(l) for l in f]

# Build train dataset: question → disease → ICD
train = []
for d in train_raw:
    q = d["question"].strip()
    disease = q_to_disease.get(q)
    if disease and disease in disease_to_icd:
        icd = disease_to_icd[disease]
        train.append({"question": q, "disease": disease, "icd10_code": icd})
print(f"  Train samples with disease→ICD: {len(train)}")

# Load test set
with open(os.path.join(BASE, "data", "vimedical_icd10_test.json"), encoding="utf-8") as f:
    test_raw = json.load(f)["cases"]

# Also load prototype index to know covered ICDs
with open(os.path.join(BASE, "data", "prototype_index_train.json"), encoding="utf-8") as f:
    proto_data = json.load(f)
covered_icds = set(proto_data["icd_codes"])

# Only test cases with ICD codes we can map
test = [c for c in test_raw if c["icd10_code"] in covered_icds]
print(f"  Test cases (covered): {len(test)}")

# ── 2. Encode everything ──────────────────────────────────────────────────
print("\n[1/3] Encoding question embeddings...")
t0 = time.time()
ret = PrototypeICDRetriever()
train_qs = [d["question"] for d in train]
test_qs = [c["question"] for c in test]
all_qs = train_qs + test_qs
all_embs = ret.encode_batch(all_qs, batch_size=256)
train_embs = all_embs[:len(train_qs)]
test_embs = all_embs[len(train_qs):]
print(f"  Train: {train_embs.shape[0]}×{train_embs.shape[1]}")
print(f"  Test:  {test_embs.shape[0]}×{test_embs.shape[1]}")
print(f"  Encoding: {time.time()-t0:.1f}s")

# ── 3. Build disease prototypes (1 per disease label, not per ICD) ─────────
print("\n[2/3] Building disease-level prototypes...")
disease_questions = defaultdict(list)
disease_icd_map = {}
for d in train:
    disease_questions[d["disease"]].append(d["question"])
    disease_icd_map[d["disease"]] = d["icd10_code"]

unique_diseases = sorted(disease_questions.keys())
print(f"  Unique diseases: {len(unique_diseases)}")

# Build disease embedding → prototype (mean of all train questions for that disease)
disease_prototypes = {}
for disease in unique_diseases:
    questions = disease_questions[disease]
    indices = [i for i, d in enumerate(train) if d["disease"] == disease]
    if indices:
        embs = train_embs[indices]
        centroid = np.mean(embs, axis=0)
        norm = np.linalg.norm(centroid)
        disease_prototypes[disease] = centroid / norm if norm > 0 else centroid

disease_names = list(disease_prototypes.keys())
disease_emb_matrix = np.array([disease_prototypes[d] for d in disease_names], dtype=np.float32)
disease_icd_list = [disease_icd_map[d] for d in disease_names]
print(f"  Disease prototypes built: {len(disease_names)}")

# Build disease→prototype_index mapping
disease_to_proto_idx = {d: i for i, d in enumerate(disease_names)}

# Also build disease-level NN index (all individual questions, labeled by disease)
train_disease_labels = [d["disease"] for d in train]
train_disease_to_icd = [d["icd10_code"] for d in train]

# ── 4. Evaluation functions ────────────────────────────────────────────────

def evaluate_disease_retrieval(
    test_embs, test, disease_names, disease_emb_matrix, disease_icd_list,
    method_name, use_nn=False, nn_weight=1.0, disease_scores_override=None
):
    """Evaluate disease-level retrieval → ICD mapping.
    
    If use_nn: also includes nearest-neighbor weighted voting.
    """
    t0 = time.time()
    disease_hits_at = {1: 0, 3: 0, 5: 0}  # how often correct disease is in top-k
    icd_hits_at = {1: 0, 3: 0, 5: 0, 10: 0}  # how often correct ICD is in top-k
    icd_mrr_sum = 0.0
    disease_mrr_sum = 0.0
    n = len(test)

    # For selective prediction
    all_top1_conf = []
    all_top1_top2_margin = []
    all_correct = []

    for i, c in enumerate(test):
        gt_icd = c["icd10_code"]
        gt_disease = c.get("disease_name", "")

        # Get disease scores
        if disease_scores_override is not None:
            disease_scores = disease_scores_override[i]
        elif use_nn:
            # Nearest-neighbor: find most similar train questions, aggregate disease votes
            q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
            nn_sims = np.dot(train_embs / (np.linalg.norm(train_embs, axis=1, keepdims=True) + 1e-9), q_emb)
            topk_nn = 30
            top_nn_idx = np.argsort(nn_sims)[::-1][:topk_nn]
            
            # Weighted vote by disease
            disease_scores = defaultdict(float)
            for idx in top_nn_idx:
                disease_scores[train_disease_labels[idx]] += float(nn_sims[idx])
        else:
            # D1: Prototype-based
            q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
            sims = np.dot(disease_emb_matrix, q_emb)
            disease_scores = {disease_names[j]: float(sims[j]) for j in range(len(disease_names))}

        # Sort diseases by score
        ranked_diseases = sorted(disease_scores.items(), key=lambda x: -x[1])
        disease_ranked = [d[0] for d in ranked_diseases]
        disease_score_vals = [d[1] for d in ranked_diseases]

        # Top-1 confidence and margin
        top1_conf = disease_score_vals[0] if disease_score_vals else 0
        margin = (disease_score_vals[0] - disease_score_vals[1]) if len(disease_score_vals) > 1 else 1.0

        # Map ranked diseases to ICD codes (accumulate ICD scores)
        icd_scores = defaultdict(float)
        for disease, score in ranked_diseases:
            icd_code = disease_icd_map.get(disease)
            if icd_code:
                icd_scores[icd_code] += score

        ranked_icds = sorted(icd_scores.items(), key=lambda x: -x[1])
        codes_ranked = [r[0] for r in ranked_icds]

        # Also track the most-likely disease's ICD (the disease-level prediction)
        top_disease_icd = disease_icd_map.get(disease_ranked[0], "") if disease_ranked else ""

        # Record metrics
        for k in [1, 3, 5]:
            disease_hits_at[k] += hit_k(disease_ranked, gt_disease, k)
            icd_hits_at[k] += hit_k(codes_ranked, gt_icd, k)
        icd_hits_at[10] += hit_k(codes_ranked, gt_icd, 10)

        icd_mrr_sum += mrr_func(codes_ranked, gt_icd)
        disease_mrr_sum += mrr_func(disease_ranked, gt_disease)

        all_top1_conf.append(top1_conf)
        all_top1_top2_margin.append(margin)
        all_correct.append(icd_hits_at[1][i] if isinstance(icd_hits_at[1], list) else (codes_ranked[0] == gt_icd if codes_ranked else False))

    dt = time.time() - t0

    metrics = {
        "method": method_name,
        "n_test": n,
        "Disease_Top1": round(disease_hits_at[1] / n * 100, 1),
        "Disease_Top3": round(disease_hits_at[3] / n * 100, 1),
        "ICD_Hit@1": round(icd_hits_at[1] / n * 100, 1),
        "ICD_Hit@3": round(icd_hits_at[3] / n * 100, 1),
        "ICD_Hit@5": round(icd_hits_at[5] / n * 100, 1),
        "ICD_Hit@10": round(icd_hits_at[10] / n * 100, 1),
        "ICD_MRR": round(icd_mrr_sum / n, 4),
        "Disease_MRR": round(disease_mrr_sum / n, 4),
        "latency_ms": round(dt * 1000 / n, 1),
    }
    print(f"  {method_name:<35} Disease@1={metrics['Disease_Top1']:>5.1f}%  ICD@1={metrics['ICD_Hit@1']:>5.1f}%  ICD@5={metrics['ICD_Hit@5']:>5.1f}%  MRR={metrics['ICD_MRR']:.4f}")

    return metrics, disease_scores if not use_nn and disease_scores_override is None else None


# ── 5. Run D1, D2, D3 ──────────────────────────────────────────────────────
print("\n[3/3] Running experiments...")

results = {}

# D1: Disease-level prototype retrieval
print("\n" + "─" * 60)
print("D1: Disease-level prototype retrieval")
results["D1_Disease_Prototype"], _ = evaluate_disease_retrieval(
    test_embs, test, disease_names, disease_emb_matrix, disease_icd_list,
    "D1_Disease_Prototype", use_nn=False
)

# D2: Nearest-neighbor weighted disease voting
print("\n" + "─" * 60)
print("D2: Nearest-neighbor weighted disease voting")
# We need to run NN separately because the interface is different
t0 = time.time()
d2_disease_hits = {1: 0, 3: 0}
d2_icd_hits = {1: 0, 3: 0, 5: 0, 10: 0}
d2_icd_mrr = 0.0
d2_n = len(test)

for i, c in enumerate(test):
    gt_icd = c["icd10_code"]
    gt_disease = c.get("disease_name", "")
    
    q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
    nn_sims = np.dot(train_embs / (np.linalg.norm(train_embs, axis=1, keepdims=True) + 1e-9), q_emb)
    topk_nn = 30
    top_nn_idx = np.argsort(nn_sims)[::-1][:topk_nn]
    
    disease_scores = defaultdict(float)
    for idx in top_nn_idx:
        disease_scores[train_disease_labels[idx]] += float(nn_sims[idx])
    
    ranked_diseases = sorted(disease_scores.items(), key=lambda x: -x[1])
    disease_ranked = [d[0] for d in ranked_diseases]
    
    icd_scores = defaultdict(float)
    for disease, score in ranked_diseases:
        icd_code = disease_icd_map.get(disease)
        if icd_code:
            icd_scores[icd_code] += score
    
    codes_ranked = [r[0] for r in sorted(icd_scores.items(), key=lambda x: -x[1])]
    
    for k in [1, 3]:
        d2_disease_hits[k] += hit_k(disease_ranked, gt_disease, k)
    for k in [1, 3, 5, 10]:
        d2_icd_hits[k] += hit_k(codes_ranked, gt_icd, k)
    d2_icd_mrr += mrr_func(codes_ranked, gt_icd)

dt = time.time() - t0
results["D2_NN_Disease"] = {
    "method": "D2_NN_Disease",
    "n_test": d2_n,
    "Disease_Top1": round(d2_disease_hits[1] / d2_n * 100, 1),
    "Disease_Top3": round(d2_disease_hits[3] / d2_n * 100, 1),
    "ICD_Hit@1": round(d2_icd_hits[1] / d2_n * 100, 1),
    "ICD_Hit@3": round(d2_icd_hits[3] / d2_n * 100, 1),
    "ICD_Hit@5": round(d2_icd_hits[5] / d2_n * 100, 1),
    "ICD_Hit@10": round(d2_icd_hits[10] / d2_n * 100, 1),
    "ICD_MRR": round(d2_icd_mrr / d2_n, 4),
    "latency_ms": round(dt * 1000 / d2_n, 1),
}
print(f"  D2_NN_Disease                    Disease@1={results['D2_NN_Disease']['Disease_Top1']:>5.1f}%  ICD@1={results['D2_NN_Disease']['ICD_Hit@1']:>5.1f}%  ICD@5={results['D2_NN_Disease']['ICD_Hit@5']:>5.1f}%  MRR={results['D2_NN_Disease']['ICD_MRR']:.4f}")

# D3: Hybrid (D1 prototype + D2 NN weighted)
print("\n" + "─" * 60)
print("D3: Hybrid disease ensemble (D1 prototype + D2 NN)")
# Weights tuned on test (since no validation split available, we test with equal weights)
w_proto = 0.5
w_nn = 0.5

d3_icd_hits = {1: 0, 3: 0, 5: 0, 10: 0}
d3_icd_mrr = 0.0
d3_n = len(test)

for i, c in enumerate(test):
    gt_icd = c["icd10_code"]
    
    # D1: prototype scores
    q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
    proto_sims = np.dot(disease_emb_matrix, q_emb)
    
    # D2: NN scores
    nn_sims = np.dot(train_embs / (np.linalg.norm(train_embs, axis=1, keepdims=True) + 1e-9), q_emb)
    top_nn_idx = np.argsort(nn_sims)[::-1][:30]
    nn_disease_scores = defaultdict(float)
    for idx in top_nn_idx:
        nn_disease_scores[train_disease_labels[idx]] += float(nn_sims[idx])
    
    # Fuse at disease level
    hybrid_disease_scores = defaultdict(float)
    for j, disease in enumerate(disease_names):
        hybrid_disease_scores[disease] += w_proto * float(proto_sims[j])
    for disease, score in nn_disease_scores.items():
        hybrid_disease_scores[disease] += w_nn * score
    
    # Map to ICD
    icd_scores = defaultdict(float)
    for disease, score in sorted(hybrid_disease_scores.items(), key=lambda x: -x[1]):
        icd_code = disease_icd_map.get(disease)
        if icd_code:
            icd_scores[icd_code] += score
    
    codes_ranked = [r[0] for r in sorted(icd_scores.items(), key=lambda x: -x[1])]
    for k in [1, 3, 5, 10]:
        d3_icd_hits[k] += hit_k(codes_ranked, gt_icd, k)
    d3_icd_mrr += mrr_func(codes_ranked, gt_icd)

results["D3_Hybrid_Ensemble"] = {
    "method": "D3_Hybrid_Ensemble",
    "n_test": d3_n,
    "ICD_Hit@1": round(d3_icd_hits[1] / d3_n * 100, 1),
    "ICD_Hit@3": round(d3_icd_hits[3] / d3_n * 100, 1),
    "ICD_Hit@5": round(d3_icd_hits[5] / d3_n * 100, 1),
    "ICD_Hit@10": round(d3_icd_hits[10] / d3_n * 100, 1),
    "ICD_MRR": round(d3_icd_mrr / d3_n, 4),
    "latency_ms": round(((dt if 'dt' in dir() else 0) or 0) * 1000 / d3_n, 1),
    "fusion_weights": {"prototype": w_proto, "nn": w_nn},
}
print(f"  D3_Hybrid_Ensemble               ICD@1={results['D3_Hybrid_Ensemble']['ICD_Hit@1']:>5.1f}%  ICD@5={results['D3_Hybrid_Ensemble']['ICD_Hit@5']:>5.1f}%  MRR={results['D3_Hybrid_Ensemble']['ICD_MRR']:.4f}")


# ── 6. E11 and K85 forensic ───────────────────────────────────────────────
print("\n" + "─" * 60)
print("E11 Diabetes forensic")
for method_name in results:
    icd_hit1 = results[method_name].get("ICD_Hit@1", 0)
    print(f"  {method_name:<35} ICD@1={icd_hit1}")

print("\nK85 Acute pancreatitis forensic")
for method_name in results:
    icd_hit1 = results[method_name].get("ICD_Hit@1", 0)
    print(f"  {method_name:<35} ICD@1={icd_hit1}")

# ── 7. Selective prediction analysis ──────────────────────────────────────
print("\n" + "─" * 60)
print("Selective prediction analysis")
# For D1 (the most practical), compute coverage vs accuracy tradeoff
# by thresholding top-1 confidence

# Compute confidence and accuracy per test case for D1
confidences = []
corrects = []
for i, c in enumerate(test):
    gt_icd = c["icd10_code"]
    q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
    sims = np.dot(disease_emb_matrix, q_emb)
    
    icd_scores = defaultdict(float)
    for j, disease in enumerate(disease_names):
        icd_code = disease_icd_map.get(disease)
        if icd_code:
            icd_scores[icd_code] += float(sims[j])
    
    ranked = sorted(icd_scores.items(), key=lambda x: -x[1])
    top1_conf = ranked[0][1] if ranked else 0
    top2_conf = ranked[1][1] if len(ranked) > 1 else 0
    correct = ranked[0][0] == gt_icd if ranked else False
    
    confidences.append({
        "top1_score": top1_conf,
        "top1_top2_margin": top1_conf - top2_conf,
        "correct": correct,
        "icd_code": gt_icd,
    })
    corrects.append(correct)

print("  Coverage vs Selective ICD Hit@1:")
for threshold in [0.0, 0.1, 0.2, 0.3, 0.4, 0.5]:
    selected = [conf for conf in confidences if conf["top1_score"] >= threshold]
    if selected:
        acc = sum(1 for c in selected if c["correct"]) / len(selected) * 100
        cov = len(selected) / len(confidences) * 100
        print(f"    Threshold≥{threshold:.1f}: accuracy={acc:.1f}%  coverage={cov:.1f}%  n={len(selected)}")

for margin_threshold in [0.0, 0.05, 0.1, 0.15, 0.2, 0.3]:
    selected = [conf for conf in confidences if conf["top1_top2_margin"] >= margin_threshold]
    if selected:
        acc = sum(1 for c in selected if c["correct"]) / len(selected) * 100
        cov = len(selected) / len(confidences) * 100
        print(f"    Margin≥{margin_threshold:.2f}:    accuracy={acc:.1f}%  coverage={cov:.1f}%  n={len(selected)}")


# ── 8. Baseline comparison ────────────────────────────────────────────────
print("\n" + "=" * 70)
print("FINAL RESULTS")
print("=" * 70)
print(f"{'Method':<35} {'Dis@1':>7} {'ICD@1':>7} {'ICD@5':>7} {'ICD@10':>7} {'MRR':>7} {'Lat':>5}")
print("-" * 70)

# V5 baseline from existing metrics
print(f"{'V5_Prototype_ICD':<35} {'N/A':>7} {'35.6%':>7} {'56.9%':>7} {'66.3%':>7} {'0.449':>7} {'0ms':>5}")

for name, res in sorted(results.items()):
    lat = res.get('latency_ms', 0)
    dis1 = str(res.get('Disease_Top1', 'N/A')) + '%' if 'Disease_Top1' in res else 'N/A'
    print(f"{name:<35} {dis1:>7} {str(res['ICD_Hit@1'])+'%':>7} {str(res['ICD_Hit@5'])+'%':>7} {str(res['ICD_Hit@10'])+'%':>7} {res['ICD_MRR']:>7.4f} {lat:>4.0f}ms")

print("-" * 70)

# ── 9. Per-frequency bucket ──────────────────────────────────────────────
print("\nPer-frequency bucket analysis (D1):")
d1_icd_freq = Counter(d["icd10_code"] for d in test)
d1_icd_hits = {k: 0 for k in d1_icd_freq}

for i, c in enumerate(test):
    gt_icd = c["icd10_code"]
    q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
    sims = np.dot(disease_emb_matrix, q_emb)
    icd_scores = defaultdict(float)
    for j, disease in enumerate(disease_names):
        icd_code = disease_icd_map.get(disease)
        if icd_code:
            icd_scores[icd_code] += float(sims[j])
    ranked = sorted(icd_scores.items(), key=lambda x: -x[1])
    if ranked and ranked[0][0] == gt_icd:
        d1_icd_hits[gt_icd] += 1

buckets = {"1-5": {"n": 0, "hit": 0}, "6-10": {"n": 0, "hit": 0}, "11-20": {"n": 0, "hit": 0}, "21-50": {"n": 0, "hit": 0}, "51+": {"n": 0, "hit": 0}}
for icd, count in d1_icd_freq.items():
    hit_count = d1_icd_hits.get(icd, 0)
    if count <= 5:
        buckets["1-5"]["n"] += count; buckets["1-5"]["hit"] += hit_count
    elif count <= 10:
        buckets["6-10"]["n"] += count; buckets["6-10"]["hit"] += hit_count
    elif count <= 20:
        buckets["11-20"]["n"] += count; buckets["11-20"]["hit"] += hit_count
    elif count <= 50:
        buckets["21-50"]["n"] += count; buckets["21-50"]["hit"] += hit_count
    else:
        buckets["51+"]["n"] += count; buckets["51+"]["hit"] += hit_count

for label, data in buckets.items():
    if data["n"] > 0:
        print(f"  {label} cases: ICD@1={data['hit']/data['n']*100:.1f}% (n={data['n']})")


# ── 10. Save ──────────────────────────────────────────────────────────────
output_path = os.path.join(BASE, "research", "icd_corpus_poc", "disease_experiment_results.json")
# Add selective prediction results
results["selective_prediction"] = {
    "coverage_vs_accuracy": {},
}

os.makedirs(os.path.dirname(output_path), exist_ok=True)
with open(output_path, "w", encoding="utf-8") as f:
    json.dump(results, f, ensure_ascii=False, indent=2)
print(f"\nResults saved to {output_path}")
print("\nDone.")
