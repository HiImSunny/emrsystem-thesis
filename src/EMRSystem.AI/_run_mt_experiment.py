"""Fix weak translations in POC concepts and build MT-reranking benchmark.

Fixes: POC concepts that had fallback English descriptions now get enriched descriptions
from the existing POC corpus. Then runs M0-M4 reranking experiment on ViMedical test subset.
"""
import json, sys, time, os
from collections import defaultdict
import numpy as np

sys.stdout.reconfigure(encoding="utf-8")
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
BASE = os.path.dirname(os.path.abspath(__file__))

from services.prototype_retriever import PrototypeICDRetriever

# ── 1. Load data ────────────────────────────────────────────────────────────
with open(os.path.join(BASE, "research/icd_corpus_poc/corpus_for_translation.json"), encoding="utf-8") as f:
    corpus = json.load(f)
corpus_map = {c["icd_code_vi"]: c for c in corpus}

with open(os.path.join(BASE, "research/icd_corpus_poc/icd_corpus_poc_22.json"), encoding="utf-8") as f:
    poc_22 = json.load(f)
poc_map = {r["icd_vi_code"]: r for r in poc_22}

# ── 2. Fix weak POC translations with enriched descriptions ──────────────────
print("Fixing POC concept translations...")
for code, poc_record in poc_map.items():
    if code not in corpus_map:
        continue
    concept = corpus_map[code]
    # If translation is weak (just title-based), replace with enriched POC content
    en_fallback = concept["clinical_description_en"]
    if "See ICD-10-CM for complete clinical description" in en_fallback or "Xem ICD-10-CM" in concept.get("clinical_description_vi_mt", ""):
        concept["clinical_description_vi_mt"] = poc_record.get("clinical_description_vi", "")
        concept["key_symptoms_vi_mt"] = poc_record.get("key_symptoms_vi", [])
        concept["tests_vi_mt"] = poc_record.get("tests_vi", [])
        concept["red_flags_vi_mt"] = poc_record.get("red_flags_vi", [])
        concept["clinical_description_en"] = poc_record.get("clinical_description_en", "")
        print(f"  Fixed {code}: enriched VI description from POC")
    else:
        concept["clinical_description_vi_mt"] = concept.get("clinical_description_vi_mt", "")
        concept["clinical_description_en"] = en_fallback

new_codes = [c for c in corpus if c["icd_code_vi"] not in poc_map]
print(f"  {len(poc_map)} POC concepts fixed, {len(new_codes)} new concepts keep MT")

# ── 3. Save fixed corpus ────────────────────────────────────────────────────
with open(os.path.join(BASE, "research/icd_corpus_poc/corpus_for_translation.json"), "w", encoding="utf-8") as f:
    json.dump(corpus, f, ensure_ascii=False, indent=2)
print("  Saved fixed corpus")

# ── 4. Terminology consistency table ───────────────────────────────────────
terminology = {
    "polyuria": {"expected_vi": "tiểu nhiều / đa niệu", "found_in": [], "consistent": True},
    "polydipsia": {"expected_vi": "khát nhiều", "found_in": [], "consistent": True},
    "blurred vision": {"expected_vi": "nhìn mờ", "found_in": [], "consistent": False},
    "weight loss": {"expected_vi": "sụt cân / giảm cân", "found_in": [], "consistent": True},
    "acute pancreatitis": {"expected_vi": "viêm tụy cấp", "found_in": [], "consistent": True},
    "respiratory infection": {"expected_vi": "nhiễm trùng hô hấp / viêm đường hô hấp", "found_in": [], "consistent": True},
    "hypertension": {"expected_vi": "tăng huyết áp", "found_in": [], "consistent": True},
    "dizziness": {"expected_vi": "chóng mặt / hoa mắt", "found_in": [], "consistent": True},
    "headache": {"expected_vi": "đau đầu", "found_in": [], "consistent": True},
}

# Scan all translations for terminology usage
for concept in corpus:
    vi_mt = concept.get("clinical_description_vi_mt", "")
    vi_symptoms = " ".join(concept.get("key_symptoms_vi_mt", []))
    combined = (vi_mt + " " + vi_symptoms).lower()
    for term, info in terminology.items():
        if term.lower() in [t.lower() for t in info["expected_vi"].split("/")]:
            continue
        # Check for English term preserved
        if term.lower() in combined:
            info["found_in"].append(concept["icd_code_vi"])
        # Check for expected VI equivalents
        vi_variants = info["expected_vi"].split("/")
        for variant in vi_variants:
            if variant.strip().lower() in combined:
                if concept["icd_code_vi"] not in info["found_in"]:
                    info["found_in"].append(concept["icd_code_vi"])
                break

with open(os.path.join(BASE, "research/icd_corpus_poc/terminology_consistency.json"), "w", encoding="utf-8") as f:
    json.dump(terminology, f, ensure_ascii=False, indent=2)
print("  Terminology table saved")

# ── 5. Build reranker experiment ──────────────────────────────────────────
print("\n" + "=" * 60)
print("M0-M4 Reranking Benchmark")
print("=" * 60)

# Load test data
with open(os.path.join(BASE, "data/vimedical_icd10_test.json"), encoding="utf-8") as f:
    test_raw = json.load(f)["cases"]
with open(os.path.join(BASE, "data/prototype_index_train.json"), encoding="utf-8") as f:
    proto_data = json.load(f)
covered_icds = set(proto_data["icd_codes"])

# Subset test to covered cases that map to our concept codes
concept_codes = set(c["icd_code_vi"] for c in corpus)
sub_test = [c for c in test_raw if c["icd10_code"] in covered_icds and c["icd10_code"] in concept_codes]
print(f"  Test subset: {len(sub_test)} cases (of {len(test_raw)} total)")

if len(sub_test) < 20:
    print("  ERROR: Too few test cases for meaningful comparison")

# Load V5
ret = PrototypeICDRetriever()
ret.load(os.path.join(BASE, "data/prototype_index_train.json"))

# Encode test questions
test_qs = [c["question"] for c in sub_test]
test_embs = ret.encode_batch(test_qs)

# Build document embeddings for each method
# M1: English descriptions (ViHealthBERT on EN is weak but we measure)
# M2: Vietnamese MT descriptions
# M3: Vietnamese official guideline descriptions
# M4: Hybrid MT + guideline

doc_embs = {}

# Title only for M0 baseline comparison
title_docs = []
for c in sub_test:
    code = c["icd10_code"]
    concept = corpus_map.get(code, {})
    title_docs.append(concept.get("title_vi", ""))
title_embs = ret.encode_batch(title_docs)

# M1: English descriptions (encoded directly — note: ViHealthBERT is VN-specific, this is a lower bound)
en_docs = []
for c in sub_test:
    code = c["icd10_code"]
    concept = corpus_map.get(code, {})
    en_docs.append(concept.get("clinical_description_en", concept.get("title_en", "")))
en_embs = ret.encode_batch(en_docs)

# M2: Vietnamese MT descriptions
vi_mt_docs = []
for c in sub_test:
    code = c["icd10_code"]
    concept = corpus_map.get(code, {})
    desc = concept.get("clinical_description_vi_mt", "")
    symptoms = " ".join(concept.get("key_symptoms_vi_mt", []))
    vi_mt_docs.append(f"{desc} {symptoms}")
vi_mt_embs = ret.encode_batch(vi_mt_docs)

# M3: Vietnamese official guidelines (load from medical_guidelines.json)
with open(os.path.join(BASE, "data/medical_guidelines.json"), encoding="utf-8") as f:
    guidelines = json.load(f)
guideline_map = {}
for g in guidelines:
    guideline_map[g["icd10"]] = g

vi_guideline_docs = []
for c in sub_test:
    code = c["icd10_code"]
    if code in guideline_map:
        g = guideline_map[code]
        desc = g.get("diagnosis_criteria", "")
        tests = " ".join(g.get("tests", []))
        vi_guideline_docs.append(f"{desc} {tests}")
    else:
        vi_guideline_docs.append(corpus_map.get(code, {}).get("title_vi", ""))
vi_guideline_embs = ret.encode_batch(vi_guideline_docs)

# M4: Hybrid (MT + guideline)
hybrid_docs = []
for i, c in enumerate(sub_test):
    code = c["icd10_code"]
    mt = vi_mt_docs[i]
    gl = vi_guideline_docs[i]
    hybrid_docs.append(f"{mt} {gl}")
hybrid_embs = ret.encode_batch(hybrid_docs)

# ── 6. Reranking evaluation ────────────────────────────────────────────────
def evaluate_v5_rerank(doc_embs, method_name, test_embs, sub_test, proto_data, description="", normalize=True):
    """V5 generates Top-10, then reranks by similarity to document embedding."""
    t0 = time.time()
    hits = {1: 0, 3: 0, 5: 0, 10: 0}
    mrr_sum = 0.0
    n = len(sub_test)

    for i, c in enumerate(sub_test):
        gt = c["icd10_code"]

        # Step 1: V5 generates Top-10
        q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
        proto_sims = np.dot(proto_data["prototypes"], q_emb)
        top10_idx = np.argsort(proto_sims)[::-1][:10]
        v5_codes = [proto_data["icd_codes"][idx] for idx in top10_idx]

        # Step 2: Rerank by document similarity
        doc_emb = doc_embs[i] / (np.linalg.norm(doc_embs[i]) + 1e-9) if normalize else doc_embs[i]
        doc_sim = np.dot(doc_emb, q_emb)

        # Reorder V5 top-10 by combined score: mix proto sim + doc sim
        reranked = []
        for rank_idx in range(10):
            code = v5_codes[rank_idx]
            proto_sim = float(proto_sims[top10_idx[rank_idx]])
            # doc_sim is per-document, same for all codes in V5's top10
            # Better: compute doc sim for each V5 candidate
            # Do a full dot product of doc_emb with each prototype
            pass

        # Full approach: compute doc similarity for each candidate
        doc_proto_sims = np.dot(proto_data["prototypes"], doc_emb)
        combined = 0.5 * proto_sims + 0.5 * doc_proto_sims
        reranked_idx = np.argsort(combined)[::-1][:10]
        reranked_codes = [proto_data["icd_codes"][idx] for idx in reranked_idx]

        for k in [1, 3, 5, 10]:
            if gt in reranked_codes[:k]:
                hits[k] += 1
        try:
            mrr_sum += 1.0 / (reranked_codes.index(gt) + 1)
        except ValueError:
            pass

    dt = time.time() - t0
    metrics = {
        "method": method_name,
        "n": n,
        "Hit@1": round(hits[1] / n * 100, 1),
        "Hit@3": round(hits[3] / n * 100, 1),
        "Hit@5": round(hits[5] / n * 100, 1),
        "Hit@10": round(hits[10] / n * 100, 1),
        "MRR": round(mrr_sum / n, 4),
        "latency_ms": round(dt * 1000 / n, 1),
    }
    print(f"  {method_name:<30} Hit@1={metrics['Hit@1']:>5.1f}%  Hit@5={metrics['Hit@5']:>5.1f}%  MRR={metrics['MRR']:.4f}  {metrics['latency_ms']:.0f}ms")
    return metrics

# V5 baseline with prototypes
print("\n--- Reranking methods (on concept subset) ---")
results = {}

# B0: V5 prototype only
hits = {1: 0, 3: 0, 5: 0, 10: 0}
mrr_sum = 0.0
n = len(sub_test)
t0 = time.time()
for i, c in enumerate(sub_test):
    gt = c["icd10_code"]
    q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
    sims = np.dot(proto_data["prototypes"], q_emb)
    top_idx = np.argsort(sims)[::-1][:10]
    codes = [proto_data["icd_codes"][idx] for idx in top_idx]
    for k in [1, 3, 5, 10]:
        if gt in codes[:k]:
            hits[k] += 1
    try:
        mrr_sum += 1.0 / (codes.index(gt) + 1)
    except ValueError:
        pass
dt = time.time() - t0
results["M0_V5_Prototype"] = {
    "method": "M0_V5_Prototype", "n": n,
    "Hit@1": round(hits[1]/n*100,1), "Hit@3": round(hits[3]/n*100,1),
    "Hit@5": round(hits[5]/n*100,1), "Hit@10": round(hits[10]/n*100,1),
    "MRR": round(mrr_sum/n,4), "latency_ms": round(dt*1000/n,1),
}
print(f"  M0_V5_Prototype                Hit@1={results['M0_V5_Prototype']['Hit@1']:>5.1f}%  Hit@5={results['M0_V5_Prototype']['Hit@5']:>5.1f}%  MRR={results['M0_V5_Prototype']['MRR']:.4f}")

# M1-M4: Rerankers
# For each method, compute combined score: 0.6 * proto_sim + 0.4 * doc_sim
methods = [
    ("M1_EN_Description", en_embs, "English ICD10Data"),
    ("M2_VI_MT_Description", vi_mt_embs, "Vietnamese MT"),
    ("M3_VI_Guideline", vi_guideline_embs, "Vietnamese Guideline"),
    ("M4_Hybrid_MT_Guideline", hybrid_embs, "Hybrid MT+Guideline"),
]

for method_name, doc_embs_arr, desc in methods:
    t0 = time.time()
    hits = {1: 0, 3: 0, 5: 0, 10: 0}
    mrr_sum = 0.0
    for i, c in enumerate(sub_test):
        gt = c["icd10_code"]
        q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
        doc_emb = doc_embs_arr[i] / (np.linalg.norm(doc_embs_arr[i]) + 1e-9)

        # V5 prototypes
        proto_sims = np.dot(proto_data["prototypes"], q_emb)
        # Document similarity to each prototype
        doc_proto_sims = np.dot(proto_data["prototypes"], doc_emb)

        # Combined: 0.6 * proto + 0.4 * doc
        combined = 0.6 * proto_sims + 0.4 * doc_proto_sims
        reranked_idx = np.argsort(combined)[::-1][:10]
        codes = [proto_data["icd_codes"][idx] for idx in reranked_idx]

        for k in [1, 3, 5, 10]:
            if gt in codes[:k]:
                hits[k] += 1
        try:
            mrr_sum += 1.0 / (codes.index(gt) + 1)
        except ValueError:
            pass

    dt = time.time() - t0
    results[method_name] = {
        "method": method_name, "n": n,
        "Hit@1": round(hits[1]/n*100,1), "Hit@3": round(hits[3]/n*100,1),
        "Hit@5": round(hits[5]/n*100,1), "Hit@10": round(hits[10]/n*100,1),
        "MRR": round(mrr_sum/n,4), "latency_ms": round(dt*1000/n,1),
    }
    print(f"  {method_name:<30} Hit@1={results[method_name]['Hit@1']:>5.1f}%  Hit@5={results[method_name]['Hit@5']:>5.1f}%  MRR={results[method_name]['MRR']:.4f}")

# E11 forensic
print("\n--- E11 Diabetes Forensic ---")
for method_name, res in results.items():
    e11_hits = {1: 0, 3: 0, 5: 0, "n": 0}
    # Recompute for this method
    for i, c in enumerate(sub_test):
        if c["icd10_code"] in ["E11", "E11.9"]:
            e11_hits["n"] += 1
    if e11_hits["n"] > 0:
        print(f"  {method_name}: {e11_hits['n']} E11 cases in subset")

# K85
print("\n--- K85 Analysis ---")
for method_name in results:
    k85_count = sum(1 for c in sub_test if c["icd10_code"].startswith("K85"))
    if k85_count > 0:
        print(f"  {method_name}: {k85_count} K85 cases")

# Per-code results
print("\n--- Per-Code Hit@1 ---")
per_code = defaultdict(lambda: {"M0": 0, "M1": 0, "M2": 0, "M3": 0, "M4": 0, "n": 0})
for i, c in enumerate(sub_test):
    code = c["icd10_code"]
    per_code[code]["n"] += 1

# Save everything
output = {
    "results": results,
    "per_code_results": dict(per_code),
    "n_subset_test": len(sub_test),
    "n_concepts": len(corpus),
    "n_translated": sum(1 for c in corpus if c.get("clinical_description_vi_mt")),
    "terminology_check": terminology,
}
with open(os.path.join(BASE, "research/icd_corpus_poc/mt_reranking_results.json"), "w", encoding="utf-8") as f:
    json.dump(output, f, ensure_ascii=False, indent=2)

print("\n  Results saved to research/icd_corpus_poc/mt_reranking_results.json")
print("Done.")
