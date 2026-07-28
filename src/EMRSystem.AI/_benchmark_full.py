"""
Full-scale benchmark: ICD Centroid Retrieval
- 2000 test cases
- MRR, Hit@K, cosine distribution
- Weighted mean (TF-IDF) vs simple mean
- Per-prototype-size breakdown
"""
import os, sys, json, time, re
import numpy as np
from collections import defaultdict
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever

ret = ICD10Retriever.load(Config.ICD10_EMBEDDINGS_PATH, Config.ICD10_INDEX_PATH)

# ── Load ViMedical ─────────────────────────────────────────────────
with open('data/vimedical.jsonl', 'r', encoding='utf-8') as f:
    all_data = [json.loads(l.strip()) for l in f]

disease_questions = defaultdict(list)
for d in all_data:
    disease_questions[d['disease']].append(d['question'])
unique_diseases = sorted(disease_questions.keys())

# ── Disease -> ICD mapping ─────────────────────────────────────────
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

hardcoded = {
    "alzheimer": "G30.9", "buồng trứng đa nang": "E28.2",
    "bệnh parkinson": "G20", "bệnh sốt xuất huyết": "A90",
    "bệnh tăng huyết áp": "I10", "bệnh tiểu đường": "E11.9",
    "suy tim": "I50.9", "tăng huyết áp": "I10", "trầm cảm": "F32.9",
    "viêm phổi": "J15.9", "sốt xuất huyết": "A90", "mất ngủ": "G47.0",
    "bệnh tim": "I51.9", "tai biến mạch máu não": "I64",
    "thoái hóa cột sống": "M48.9", "loãng xương": "M81.9",
    "bệnh crohn": "K50.9",
}
for k, v in hardcoded.items():
    code_map[k.strip().lower()] = v

def disease_to_icd(disease_name):
    nd = normalize(disease_name)
    nd_no_prefix = re.sub(r'^bệnh\s+', '', nd)
    for name in [nd, nd_no_prefix, disease_name.strip().lower()]:
        if name in code_map:
            return code_map[name]
    for key, code in code_map.items():
        if nd in key or key in nd or (nd_no_prefix and (nd_no_prefix in key or key in nd_no_prefix)):
            return code
    tokens_nd = set(nd.split())
    best_code, best_score = None, 0
    for key, code in code_map.items():
        tokens_key = set(key.split())
        overlap = len(tokens_nd & tokens_key)
        total = len(tokens_nd | tokens_key)
        score = overlap / total if total > 0 else 0
        if score > best_score:
            best_score = score
            best_code = code
    if best_score >= 0.3:
        return best_code
    return None

disease_to_icd_map = {}
for d in unique_diseases:
    icd = disease_to_icd(d)
    if icd:
        disease_to_icd_map[d] = icd
print(f"Diseases mapped to ICD: {len(disease_to_icd_map)}/{len(unique_diseases)}")

icd_to_diseases = defaultdict(list)
for disease, icd in disease_to_icd_map.items():
    icd_to_diseases[icd].append(disease)

# ── Load test set ──────────────────────────────────────────────────
with open('data/vimedical_icd10_test.json', 'r', encoding='utf-8') as f:
    test_data = json.load(f)['cases']
n_test = len(test_data)
print(f"Test cases: {n_test}")

# ── Pre-encode ALL questions ───────────────────────────────────────
print("Step 1/3: Encoding all ViMedical questions...")
all_unique_questions = list(set(d['question'] for d in all_data))
t0 = time.time()
all_q_embs = ret.encode_batch(all_unique_questions, batch_size=256)
q_to_emb = dict(zip(all_unique_questions, all_q_embs))
print(f"  {len(all_unique_questions)} questions in {time.time()-t0:.1f}s")

# ── Build prototypes ───────────────────────────────────────────────
print("Step 2/3: Building ICD prototypes...")

# Collect raw embeddings per ICD
icd_embeddings = defaultdict(list)  # for simple mean
icd_tfidf_embeddings = defaultdict(list)  # for weighted mean

# Build TF-IDF weights: for each term, count how many ICD codes it appears in
from collections import Counter

# Simple approach: weight = inverse frequency of the question among all diseases
# A question's IDF = log(total_icd / num_icd_code_this_question_appears_in)
question_icd_count = Counter()  # how many ICD codes each question maps to
icd_question_map = defaultdict(list)

for d in all_data:
    disease = d['disease']
    question = d['question']
    icd = disease_to_icd_map.get(disease)
    if icd:
        icd_question_map[icd].append(question)

# Count questions that appear across multiple ICD codes
question_icd_coverage = defaultdict(set)
for icd, questions in icd_question_map.items():
    for q in questions:
        question_icd_coverage[q].add(icd)

total_icd_codes = len(icd_question_map)

for icd, questions in icd_question_map.items():
    for q in questions:
        if q in q_to_emb:
            emb = q_to_emb[q]
            icd_embeddings[icd].append(emb)
            # TF-IDF weight: fewer ICD codes sharing this question = higher weight
            n_icd = len(question_icd_coverage.get(q, {icd}))
            weight = np.log(total_icd_codes / max(n_icd, 1))
            icd_tfidf_embeddings[icd].append((emb, weight))

# Build simple mean prototypes
print("  Computing simple mean prototypes...")
icd_codes_sorted = sorted(icd_embeddings.keys())
simple_centroids = []
prototype_sizes = {}
for icd in icd_codes_sorted:
    embs = icd_embeddings[icd]
    prototype_sizes[icd] = len(embs)
    centroid = np.mean(embs, axis=0)
    norm = np.linalg.norm(centroid)
    if norm > 0:
        centroid = centroid / norm
    simple_centroids.append(centroid)
simple_matrix = np.array(simple_centroids, dtype=np.float32)
print(f"  {len(icd_codes_sorted)} prototypes, matrix {simple_matrix.shape}")

# Build TF-IDF weighted mean prototypes
print("  Computing TF-IDF weighted mean prototypes...")
weighted_centroids = []
for icd in icd_codes_sorted:
    pairs = icd_tfidf_embeddings.get(icd, [])
    if pairs:
        embs, weights = zip(*pairs)
        w = np.array(weights, dtype=np.float32)
        w = w / w.sum()  # normalize weights
        centroid = np.average(np.array(embs), axis=0, weights=w)
    else:
        centroid = np.mean(icd_embeddings.get(icd, [np.zeros(768)]), axis=0)
    norm = np.linalg.norm(centroid)
    if norm > 0:
        centroid = centroid / norm
    weighted_centroids.append(centroid)
weighted_matrix = np.array(weighted_centroids, dtype=np.float32)

# ── Evaluate ───────────────────────────────────────────────────────
print("Step 3/3: Evaluating on full test set...")

def evaluate(centroid_matrix, icd_codes, name=""):
    q_embs = []
    gt_codes = []
    covered_idx = []
    
    for i, c in enumerate(test_data):
        gt = c['icd10_code']
        if gt not in icd_codes:
            continue
        q_embs.append(c['question'])
        gt_codes.append(gt)
        covered_idx.append(i)
    
    # Batch encode questions
    q_emb_matrix = ret.encode_batch(q_embs, batch_size=256)
    
    hit1 = hit3 = hit5 = hit10 = 0
    mrr_sum = 0
    pos_cosines = []
    top1_cosines = []
    
    n = len(q_emb_matrix)
    for qi in range(n):
        q_emb = q_emb_matrix[qi]
        gt = gt_codes[qi]
        
        sims = np.dot(centroid_matrix, q_emb)
        top_indices = np.argsort(sims)[::-1][:10]
        top_codes = [icd_codes[i] for i in top_indices]
        
        top1_cosines.append(float(sims[top_indices[0]]))
        
        if gt in top_codes[:1]: hit1 += 1
        if gt in top_codes[:3]: hit3 += 1
        if gt in top_codes[:5]: hit5 += 1
        if gt in top_codes[:10]: hit10 += 1
        
        # MRR
        if gt in top_codes:
            rank = top_codes.index(gt) + 1
            mrr_sum += 1.0 / rank
            pos_cosines.append(float(sims[top_indices[rank-1]]))
        else:
            pos_cosines.append(0.0)
    
    mrr = mrr_sum / n
    
    print(f"\n{'='*60}")
    print(f"  {name}")
    print(f"{'='*60}")
    print(f"  Test cases covered: {n}/{n_test}")
    print(f"  Hit@1:  {hit1/n*100:.1f}%  ({hit1}/{n})")
    print(f"  Hit@3:  {hit3/n*100:.1f}%  ({hit3}/{n})")
    print(f"  Hit@5:  {hit5/n*100:.1f}%  ({hit5}/{n})")
    print(f"  Hit@10: {hit10/n*100:.1f}%  ({hit10}/{n})")
    print(f"  MRR:    {mrr:.4f}")
    print(f"  Mean cosine (correct): {np.mean(pos_cosines):.4f}")
    print(f"  Mean cosine (top-1):   {np.mean(top1_cosines):.4f}")
    
    return {"hit1": hit1, "hit3": hit3, "hit5": hit5, "hit10": hit10,
            "mrr": mrr, "n": n, "pos_cosine": float(np.mean(pos_cosines)),
            "top1_cosine": float(np.mean(top1_cosines))}

# Run both methods
simple_results = evaluate(simple_matrix, icd_codes_sorted, "SIMPLE MEAN PROTOTYPE")
weighted_results = evaluate(weighted_matrix, icd_codes_sorted, "TF-IDF WEIGHTED PROTOTYPE")

# ── Prototype size analysis ────────────────────────────────────────
print("\n" + "="*60)
print("  PROTOTYPE SIZE vs PERFORMANCE")
print("="*60)

bins = [(1, 5), (6, 10), (11, 15), (16, 20)]
for lo, hi in bins:
    covered_codes = [c for c in icd_codes_sorted if lo <= prototype_sizes[c] <= hi]
    if not covered_codes:
        continue
    mask = [i for i, c in enumerate(icd_codes_sorted) if lo <= prototype_sizes[c] <= hi]
    sub_matrix = simple_matrix[mask]
    sub_codes = [icd_codes_sorted[i] for i in mask]
    r = evaluate(sub_matrix, sub_codes, f"Prototype size [{lo}-{hi}] ({len(covered_codes)} codes)")

# Also show per-size bucket table
print("\n" + "-"*60)
print(f"  {'Size bucket':<20s}  {'Codes':>6s}  {'Hit@1':>8s}  {'Hit@5':>8s}  {'MRR':>6s}")
print(f"  {'-'*20}  {'-'*6}  {'-'*8}  {'-'*8}  {'-'*6}")
for lo, hi in bins:
    covered_codes = [c for c in icd_codes_sorted if lo <= prototype_sizes[c] <= hi]
    if not covered_codes:
        continue
    mask = [i for i, c in enumerate(icd_codes_sorted) if lo <= prototype_sizes[c] <= hi]
    sub_matrix = simple_matrix[mask]
    sub_codes = [icd_codes_sorted[i] for i in mask]
    r = evaluate(sub_matrix, sub_codes, "")
    # extract values from last line
    print(f"  {f'[{lo}-{hi}]':<20s}  {len(covered_codes):>6d}  {r['hit1']/r['n']*100:>7.1f}%  {r['hit5']/r['n']*100:>7.1f}%  {r['mrr']:>6.4f}")

# ── Final comparison table ─────────────────────────────────────────
print("\n")
print("="*60)
print("  FINAL RESULTS")
print("="*60)
print(f"  {'Method':<35s}  {'Hit@1':>8s}  {'Hit@5':>8s}  {'MRR':>8s}")
print(f"  {'-'*35}  {'-'*8}  {'-'*8}  {'-'*8}")
print(f"  {'Simple Mean Prototype':<35s}  {simple_results['hit1']/simple_results['n']*100:>7.1f}%  {simple_results['hit5']/simple_results['n']*100:>7.1f}%  {simple_results['mrr']:>8.4f}")
print(f"  {'TF-IDF Weighted Prototype':<35s}  {weighted_results['hit1']/weighted_results['n']*100:>7.1f}%  {weighted_results['hit5']/weighted_results['n']*100:>7.1f}%  {weighted_results['mrr']:>8.4f}")

# ── Save results for thesis ────────────────────────────────────────
results_json = {
    "n_total": n_test,
    "n_covered_simple": simple_results["n"],
    "n_icd_prototypes": len(icd_codes_sorted),
    "simple_mean": {
        "hit1_pct": round(simple_results["hit1"] / simple_results["n"] * 100, 1),
        "hit3_pct": round(simple_results["hit3"] / simple_results["n"] * 100, 1),
        "hit5_pct": round(simple_results["hit5"] / simple_results["n"] * 100, 1),
        "hit10_pct": round(simple_results["hit10"] / simple_results["n"] * 100, 1),
        "mrr": round(simple_results["mrr"], 4),
        "mean_pos_cosine": round(simple_results["pos_cosine"], 4),
        "mean_top1_cosine": round(simple_results["top1_cosine"], 4),
    },
    "tfidf_weighted": {
        "hit1_pct": round(weighted_results["hit1"] / weighted_results["n"] * 100, 1),
        "hit3_pct": round(weighted_results["hit3"] / weighted_results["n"] * 100, 1),
        "hit5_pct": round(weighted_results["hit5"] / weighted_results["n"] * 100, 1),
        "hit10_pct": round(weighted_results["hit10"] / weighted_results["n"] * 100, 1),
        "mrr": round(weighted_results["mrr"], 4),
    },
    "prototype_size_buckets": {},
}
for lo, hi in bins:
    covered_codes = [c for c in icd_codes_sorted if lo <= prototype_sizes[c] <= hi]
    if covered_codes:
        mask = [i for i, c in enumerate(icd_codes_sorted) if lo <= prototype_sizes[c] <= hi]
        sub_matrix = simple_matrix[mask]
        sub_codes = [icd_codes_sorted[i] for i in mask]
        r = evaluate(sub_matrix, sub_codes, "")
        results_json["prototype_size_buckets"][f"{lo}-{hi}"] = {
            "n_codes": len(covered_codes),
            "hit1_pct": round(r["hit1"] / r["n"] * 100, 1),
            "hit5_pct": round(r["hit5"] / r["n"] * 100, 1),
            "mrr": round(r["mrr"], 4),
        }

with open("data/centroid_benchmark_results.json", "w", encoding="utf-8") as f:
    json.dump(results_json, f, ensure_ascii=False, indent=2)
print(f"\nResults saved to data/centroid_benchmark_results.json")
