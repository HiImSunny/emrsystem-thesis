"""Controlled experiment: compare retrieval methods for Vietnamese symptom-to-ICD.

B0: Prototype V5 centroid retrieval (baseline)
B1: Individual-example nearest-neighbor retrieval
B2: Fine-tuned ViHealthBERT bi-encoder retrieval (small head, triplet loss)
B3: Hybrid fusion (B0 + B1 + B2 weighted)

Leakage-free: train split only for index/training, test split only for evaluation.
No modification to production V5.

Usage:
    python experiment_benchmark.py                          # full run
    python experiment_benchmark.py --quick                  # 50 test cases
    python experiment_benchmark.py --skip-b2                # skip training B2
    python experiment_benchmark.py --load-b2 path.pt        # load pretrained B2 head
"""
from __future__ import annotations

import argparse
import json
import os
import sys
import time
from collections import defaultdict
from pathlib import Path

import numpy as np

sys.stdout.reconfigure(encoding="utf-8")
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

BASE = Path(__file__).resolve().parent

from build_prototype_index import build_code_map, disease_to_icd, normalize
from config import Config
from services.icd10_retriever import ICD10Retriever
from services.prototype_retriever import PrototypeICDRetriever

# ── 0. Helpers ──────────────────────────────────────────────────────────────

def hit_k(ranked: list[str], gt: str, k: int) -> bool:
    return gt in ranked[:k]

def mrr(ranked: list[str], gt: str) -> float:
    try:
        return 1.0 / (ranked.index(gt) + 1)
    except ValueError:
        return 0.0

# ── 1. Load data (leakage-free) ─────────────────────────────────────────────

def load_data():
    """Load train + test, map train questions → ICD codes via vimedical.jsonl."""
    # Full vimedical to get disease per question
    with open(BASE / "data" / "vimedical.jsonl", encoding="utf-8") as f:
        vimedical_all = [json.loads(l) for l in f]
    full_q_to_disease = {d["question"].strip(): d["disease"] for d in vimedical_all}

    # ICD code map
    icd_ret = ICD10Retriever.load(
        str(BASE / "data" / "icd10_embeddings.npy"),
        str(BASE / "data" / "icd10_index.json"),
    )
    code_map = build_code_map(icd_ret)

    # Train
    with open(BASE / "data" / "vimedical_train.jsonl", encoding="utf-8") as f:
        train_raw = [json.loads(l) for l in f]

    train = []
    disease_to_icd_map = {}
    for d in train_raw:
        q = d["question"].strip()
        disease = full_q_to_disease.get(q)
        if disease:
            icd = disease_to_icd(disease, code_map)
            if icd:
                train.append({"question": q, "disease": disease, "icd10_code": icd, "group": d.get("group", "")})
                disease_to_icd_map[disease] = icd

    # Test (use only covered cases)
    with open(BASE / "data" / "vimedical_icd10_test.json", encoding="utf-8") as f:
        test_raw = json.load(f)["cases"]

    # Prototype index to know which ICD codes are covered
    with open(BASE / "data" / "prototype_index_train.json", encoding="utf-8") as f:
        proto_data = json.load(f)
    covered_icds = set(proto_data["icd_codes"])

    test = [c for c in test_raw if c["icd10_code"] in covered_icds]

    print(f"  Train: {len(train)} questions → {len(set(d['icd10_code'] for d in train))} ICD codes")
    print(f"  Test:  {len(test)} cases (covered subset of {len(test_raw)})")

    return train, test, covered_icds, icd_ret


# ── 2. Encode everything ────────────────────────────────────────────────────

def encode_all(questions: list[str], batch_size: int = 256) -> np.ndarray:
    ret = PrototypeICDRetriever()
    embs = ret.encode_batch(questions, batch_size=batch_size)
    return embs

# ── 3. B0: Prototype V5 centroid retrieval ──────────────────────────────────

def run_b0(test_embs: np.ndarray, proto_ret: PrototypeICDRetriever, test: list[dict]) -> dict:
    results = {"hits": {1: [], 3: [], 5: [], 10: []}, "mrr": [], "ranked_codes": []}
    for i, c in enumerate(test):
        gt = c["icd10_code"]
        sims = np.dot(proto_ret.prototypes, test_embs[i])
        top_idx = np.argsort(sims)[::-1][:10]
        codes = [proto_ret.icd_codes[idx] for idx in top_idx]
        scores = [float(sims[idx]) for idx in top_idx]
        for k in [1, 3, 5, 10]:
            results["hits"][k].append(hit_k(codes, gt, k))
        results["mrr"].append(mrr(codes, gt))
        results["ranked_codes"].append({"codes": codes, "scores": scores, "gt": gt})
    return results


# ── 4. B1: Individual-example nearest-neighbor retrieval ────────────────────

def run_b1(train_embs: np.ndarray, train: list[dict], test_embs: np.ndarray, test: list[dict]) -> dict:
    """Index each train question individually. For each test query, find top-k most similar
    train questions and aggregate ICD codes by similarity-weighted voting."""
    train_embs_norm = train_embs / np.linalg.norm(train_embs, axis=1, keepdims=True)
    train_icds = [d["icd10_code"] for d in train]

    results = {"hits": {1: [], 3: [], 5: [], 10: []}, "mrr": [], "ranked_codes": []}

    for i, c in enumerate(test):
        gt = c["icd10_code"]
        q_emb = test_embs[i] / np.linalg.norm(test_embs[i])
        sims = np.dot(train_embs_norm, q_emb)
        top_k_idx = np.argsort(sims)[::-1][:50]  # get 50 nearest, then aggregate

        # Similarity-weighted ICD vote
        icd_scores: dict[str, float] = defaultdict(float)
        for idx in top_k_idx:
            icd_scores[train_icds[idx]] += float(sims[idx])

        # Sort ICD codes by accumulated score
        ranked = sorted(icd_scores.items(), key=lambda x: -x[1])
        codes = [r[0] for r in ranked[:10]]
        scores = [r[1] for r in ranked[:10]]

        for k in [1, 3, 5, 10]:
            results["hits"][k].append(hit_k(codes, gt, k))
        results["mrr"].append(mrr(codes, gt))
        results["ranked_codes"].append({"codes": codes, "scores": scores, "gt": gt})

    return results


# ── 5. B2: Fine-tuned ViHealthBERT bi-encoder ───────────────────────────────

def run_b2(train: list[dict], train_embs: np.ndarray, test: list[dict], test_embs: np.ndarray, load_path: str | None = None) -> dict:
    """
    Train a small linear projection head (768 → 768) with triplet loss:
      - anchor: question embedding (base ViHealthBERT)
      - positive: another question embedding with same ICD
      - negative: question embedding with different ICD

    On CPU we train a lightweight head for a few epochs.
    """
    import torch
    import torch.nn as nn
    import torch.optim as optim

    device = torch.device("cpu")
    base_emb_dim = 768

    # Build ICD → list of train indices
    icd_to_indices: dict[str, list[int]] = defaultdict(list)
    for idx, d in enumerate(train):
        icd_to_indices[d["icd10_code"]].append(idx)

    icd_codes_list = sorted(icd_to_indices.keys())
    all_icd_codes_set = set(icd_codes_list)

    # Prepare train embeddings as tensors
    train_t = torch.tensor(train_embs, dtype=torch.float32).to(device)
    test_t = torch.tensor(test_embs, dtype=torch.float32).to(device)

    # Small MLP projection head
    class ProjectionHead(nn.Module):
        def __init__(self, dim: int = 768):
            super().__init__()
            self.net = nn.Sequential(
                nn.Linear(dim, dim),
                nn.Tanh(),
                nn.Linear(dim, dim),
            )
        def forward(self, x):
            # L2 normalize both input and output
            x = x / (x.norm(p=2, dim=1, keepdim=True) + 1e-9)
            x = self.net(x)
            return x / (x.norm(p=2, dim=1, keepdim=True) + 1e-9)

    model = ProjectionHead(base_emb_dim).to(device)

    if load_path:
        model.load_state_dict(torch.load(load_path, map_location=device))
        model.eval()
        with torch.no_grad():
            test_proj = model(test_t).cpu().numpy()
            train_proj = model(train_t).cpu().numpy()
        return _b2_retrieval(train_proj, train, test_proj, test, model)

    print("  Training projection head with triplet loss (CPU)...")
    optimizer = optim.Adam(model.parameters(), lr=1e-3)
    criterion = nn.TripletMarginLoss(margin=0.3)

    n_epochs = 5 if len(train) < 10000 else 3
    batch_size = 128

    train_icds_arr = np.array([d["icd10_code"] for d in train])
    all_indices = np.arange(len(train))

    epoch_times = []
    for epoch in range(n_epochs):
        t0 = time.time()
        epoch_loss = 0.0
        n_batches = 0

        # Shuffle
        perm = np.random.permutation(len(train))

        for start in range(0, len(train), batch_size):
            batch_idx = perm[start:start + batch_size]
            anchors = train_t[batch_idx]

            positives = []
            negatives = []
            for idx in batch_idx:
                icd = train[idx]["icd10_code"]
                pos_idx = idx
                # Pick a different question with same ICD
                same_icd = [i for i in icd_to_indices[icd] if i != idx]
                if same_icd:
                    pos_idx = np.random.choice(same_icd)
                positives.append(train_t[pos_idx])

                # Pick a question with different ICD
                neg_icd = icd
                while neg_icd == icd:
                    neg_idx = np.random.choice(all_indices)
                    neg_icd = train_icds_arr[neg_idx]
                negatives.append(train_t[neg_idx])

            pos_t = torch.stack(positives)
            neg_t = torch.stack(negatives)

            optimizer.zero_grad()
            a_proj = model(anchors)
            p_proj = model(pos_t)
            n_proj = model(neg_t)
            loss = criterion(a_proj, p_proj, n_proj)
            loss.backward()
            optimizer.step()

            epoch_loss += loss.item()
            n_batches += 1

        epoch_times.append(time.time() - t0)
        print(f"    Epoch {epoch+1}/{n_epochs} loss={epoch_loss/n_batches:.4f} ({epoch_times[-1]:.1f}s)")

    # Final evaluation
    model.eval()
    with torch.no_grad():
        test_proj = model(test_t).cpu().numpy()
        train_proj = model(train_t).cpu().numpy()

    return _b2_retrieval(train_proj, train, test_proj, test, model)


def _b2_retrieval(train_proj: np.ndarray, train: list[dict], test_proj: np.ndarray, test: list[dict], model) -> dict:
    """Retrieve by computing prototypes from projected embeddings, then search."""
    # Build ICD prototypes from projected train embeddings
    icd_to_proj: dict[str, list[np.ndarray]] = defaultdict(list)
    for idx, d in enumerate(train):
        icd_to_proj[d["icd10_code"]].append(train_proj[idx])

    icd_codes = sorted(icd_to_proj.keys())
    prototypes = []
    for icd in icd_codes:
        centroid = np.mean(icd_to_proj[icd], axis=0)
        norm = np.linalg.norm(centroid)
        prototypes.append(centroid / norm if norm > 0 else centroid)
    prototypes = np.array(prototypes, dtype=np.float32)

    results = {"hits": {1: [], 3: [], 5: [], 10: []}, "mrr": [], "ranked_codes": []}

    for i, c in enumerate(test):
        gt = c["icd10_code"]
        q_emb = test_proj[i] / (np.linalg.norm(test_proj[i]) + 1e-9)
        sims = np.dot(prototypes, q_emb)
        top_idx = np.argsort(sims)[::-1][:10]
        codes = [icd_codes[idx] for idx in top_idx]
        scores = [float(sims[idx]) for idx in top_idx]

        for k in [1, 3, 5, 10]:
            results["hits"][k].append(hit_k(codes, gt, k))
        results["mrr"].append(mrr(codes, gt))
        results["ranked_codes"].append({"codes": codes, "scores": scores, "gt": gt})

    results["model"] = model
    return results


# ── 6. B3: Hybrid fusion ────────────────────────────────────────────────────

def run_b3(b0_results: dict, b1_results: dict, b2_results: dict | None, weights: tuple[float, float, float] = (0.4, 0.3, 0.3)) -> dict:
    """Weighted score fusion."""
    w0, w1, w2 = weights

    n = len(b0_results["ranked_codes"])

    results = {"hits": {1: [], 3: [], 5: [], 10: []}, "mrr": [], "ranked_codes": []}

    def _normalize(scores_list):
        mx = max(abs(s) for s in scores_list) if scores_list else 1.0
        return mx if mx > 0 else 1.0

    for i in range(n):
        gt = b0_results["ranked_codes"][i]["gt"]

        # Collect scores from each method
        all_icd_scores: dict[str, float] = defaultdict(float)

        for code, score in zip(
            b0_results["ranked_codes"][i]["codes"],
            b0_results["ranked_codes"][i]["scores"]
        ):
            all_icd_scores[code] += w0 * score

        norm1 = _normalize(b1_results["ranked_codes"][i]["scores"])
        for code, score in zip(
            b1_results["ranked_codes"][i]["codes"],
            b1_results["ranked_codes"][i]["scores"]
        ):
            all_icd_scores[code] += w1 * (score / norm1)

        if b2_results:
            norm2 = _normalize(b2_results["ranked_codes"][i]["scores"])
            for code, score in zip(
                b2_results["ranked_codes"][i]["codes"],
                b2_results["ranked_codes"][i]["scores"]
            ):
                all_icd_scores[code] += w2 * (score / norm2)

        # Re-rank
        ranked = sorted(all_icd_scores.items(), key=lambda x: -x[1])
        codes = [r[0] for r in ranked[:10]]
        scores = [r[1] for r in ranked[:10]]

        for k in [1, 3, 5, 10]:
            results["hits"][k].append(hit_k(codes, gt, k))
        results["mrr"].append(mrr(codes, gt))
        results["ranked_codes"].append({"codes": codes, "scores": scores, "gt": gt})

    return results


# ── 7. Metrics ──────────────────────────────────────────────────────────────

def compute_metrics(results: dict, name: str, timing: float, test: list[dict]) -> dict:
    n = len(results["mrr"])
    metrics = {
        "method": name,
        "n_test": n,
        "Hit@1": round(sum(results["hits"][1]) / n * 100, 1),
        "Hit@3": round(sum(results["hits"][3]) / n * 100, 1),
        "Hit@5": round(sum(results["hits"][5]) / n * 100, 1),
        "Hit@10": round(sum(results["hits"][10]) / n * 100, 1),
        "MRR": round(sum(results["mrr"]) / n, 4),
        "latency_ms": round(timing * 1000 / n, 1),
    }
    # Coverage by frequency bucket
    bucket_metrics = coverage_by_frequency(results, test)
    metrics["coverage_by_frequency"] = bucket_metrics

    # Confidence/abstention margin analysis
    margins = []
    for r in results["ranked_codes"]:
        gt = r["gt"]
        if len(r["scores"]) >= 2:
            margins.append(r["scores"][0] - r["scores"][1])
        else:
            margins.append(r["scores"][0] if r["scores"] else 0.0)
    metrics["avg_top1_top2_margin"] = round(float(np.mean(margins)), 4)

    # E11 forensic
    e11_hits = {"Hit@1": 0, "Hit@3": 0, "Hit@5": 0, "n": 0}
    for i, c in enumerate(test):
        if c["icd10_code"] == "E11" or c["icd10_code"].startswith("E11"):
            e11_hits["n"] += 1
            for k in [1, 3, 5]:
                if results["hits"][k][i]:
                    e11_hits[f"Hit@{k}"] += 1
    m = e11_hits["n"]
    metrics["E11_forensic"] = {
        "n_cases": m,
        "Hit@1": round(e11_hits["Hit@1"] / m * 100, 1) if m > 0 else 0,
        "Hit@3": round(e11_hits["Hit@3"] / m * 100, 1) if m > 0 else 0,
        "Hit@5": round(e11_hits["Hit@5"] / m * 100, 1) if m > 0 else 0,
    }

    # K85 failure analysis
    k85_analysis = {"n_cases": 0, "hit@1": 0, "hit@5": 0, "failure_examples": []}
    for i, c in enumerate(test):
        if c["icd10_code"] == "K85" or c["icd10_code"].startswith("K85"):
            k85_analysis["n_cases"] += 1
            if results["hits"][1][i]:
                k85_analysis["hit@1"] += 1
            if results["hits"][5][i]:
                k85_analysis["hit@5"] += 1
            if not results["hits"][5][i] and len(k85_analysis["failure_examples"]) < 3:
                k85_analysis["failure_examples"].append(c["question"][:100])
    nk = k85_analysis["n_cases"]
    metrics["K85_analysis"] = {
        "n_cases": nk,
        "Hit@1": round(k85_analysis["hit@1"] / nk * 100, 1) if nk > 0 else 0,
        "Hit@5": round(k85_analysis["hit@5"] / nk * 100, 1) if nk > 0 else 0,
        "failure_examples": k85_analysis["failure_examples"],
    }

    return metrics


def coverage_by_frequency(results: dict, test: list[dict]) -> dict:
    """Break down Hit@1 by how many train questions map to each ICD code."""
    from collections import Counter
    icd_freq = Counter(d["icd10_code"] for d in test)  # test frequency
    buckets = {"1-5": [], "6-20": [], "21-50": [], "51+": []}
    for i, c in enumerate(test):
        icd = c["icd10_code"]
        freq = icd_freq.get(icd, 0)
        if freq <= 5:
            buckets["1-5"].append(results["hits"][1][i])
        elif freq <= 20:
            buckets["6-20"].append(results["hits"][1][i])
        elif freq <= 50:
            buckets["21-50"].append(results["hits"][1][i])
        else:
            buckets["51+"].append(results["hits"][1][i])

    out = {}
    for label, vals in buckets.items():
        if vals:
            out[label] = {"n": len(vals), "Hit@1": round(sum(vals) / len(vals) * 100, 1)}
        else:
            out[label] = {"n": 0, "Hit@1": 0}
    return out


# ── 8. Title-only vs enriched description comparison ────────────────────────

def run_description_comparison(
    train: list[dict], test: list[dict], proto_ret: PrototypeICDRetriever
) -> dict:
    """Compare title-only ICD documents vs. enriched clinical descriptions for retrieval.

    Only uses concepts with mapping_safety='exact' from the POC corpus.
    """
    with open(BASE / "research" / "icd_corpus_poc" / "icd_corpus_poc_22.json", encoding="utf-8") as f:
        corpus_poc = json.load(f)

    exact_codes = set(r["icd_vi_code"] for r in corpus_poc if r["mapping_safety"] == "exact")

    # Subset test to exact codes
    sub_test = [c for c in test if c["icd10_code"] in exact_codes]
    sub_covered = [c for c in sub_test if c["icd10_code"] in set(proto_ret.icd_codes)]
    print(f"  Description comparison subset: {len(sub_test)} test cases, {len(sub_covered)} covered")

    if len(sub_covered) < 5:
        return {"error": "too few cases for comparison"}

    # Build enriched prototype for each exact code (keyed by ICD code string)
    enriched_protos: dict[str, dict] = {}
    for r in corpus_poc:
        if r["mapping_safety"] != "exact":
            continue
        code = r["icd_vi_code"]
        vi_text = f"{r['title_vi']}. {r['clinical_description_vi']}. Triệu chứng: {', '.join(r['key_symptoms_vi'])}."
        en_text = f"{r['title_en']}. {r['clinical_description_en']}. Symptoms: {', '.join(r['key_symptoms_en'])}."
        enriched_protos[code] = {"vi": vi_text, "en": en_text}

    # Build per-code doc lists (unique ICD codes)
    covered_codes = sorted(set(c["icd10_code"] for c in sub_covered) & set(enriched_protos.keys()))
    print(f"  Unique ICD codes for comparison: {len(covered_codes)} ({', '.join(covered_codes)})")

    vi_docs = [enriched_protos[code]["vi"] for code in covered_codes]
    en_docs = [enriched_protos[code]["en"] for code in covered_codes]
    title_docs = [enriched_protos[code]["vi"].split(".")[0] for code in covered_codes]

    ret = PrototypeICDRetriever()
    vi_embs = ret.encode_batch(vi_docs) if vi_docs else np.array([])
    en_embs = ret.encode_batch(en_docs) if en_docs else np.array([])
    title_embs = ret.encode_batch(title_docs) if title_docs else np.array([])

    # Test embeddings for the covered subset
    test_qs = [c["question"] for c in sub_covered]
    test_embs = ret.encode_batch(test_qs)

    def _eval(embeddings, doc_codes, name):
        if len(embeddings) == 0 or len(test_embs) == 0:
            return {"n": 0, "Hit@1": 0}
        hits1 = 0
        for i, c in enumerate(sub_covered):
            gt = c["icd10_code"]
            q_emb = test_embs[i] / (np.linalg.norm(test_embs[i]) + 1e-9)
            sims = np.dot(embeddings / (np.linalg.norm(embeddings, axis=1, keepdims=True) + 1e-9), q_emb)
            top_idx = np.argmax(sims)
            if doc_codes[top_idx] == gt:
                hits1 += 1
        return {"n": len(sub_covered), "Hit@1": round(hits1 / len(sub_covered) * 100, 1)}

    return {
        "title_only_VI": _eval(title_embs, covered_codes, "title_only_VI"),
        "enriched_VI": _eval(vi_embs, covered_codes, "enriched_VI"),
        "enriched_EN": _eval(en_embs, covered_codes, "enriched_EN"),
    }


# ── 9. Main ─────────────────────────────────────────────────────────────────

def main():
    parser = argparse.ArgumentParser(description="Experiment: Vietnamese symptom-to-ICD retrieval")
    parser.add_argument("--quick", action="store_true", help="Use 50 test cases for quick run")
    parser.add_argument("--skip-b2", action="store_true", help="Skip B2 training")
    parser.add_argument("--load-b2", type=str, default=None, help="Load pretrained B2 model")
    parser.add_argument("--output", type=str, default="research/icd_corpus_poc/experiment_results.json")
    args = parser.parse_args()

    print("=" * 60)
    print("Experiment: Vietnamese symptom-to-ICD retrieval comparison")
    print("=" * 60)

    # Load data
    print("\n[1/5] Loading data...")
    t0 = time.time()
    train, test, covered_icds, icd_ret = load_data()
    if args.quick:
        test = test[:50]
        print("  QUICK MODE: 50 test cases")
    print(f"  Data loaded in {time.time()-t0:.1f}s")

    # Encode
    print("\n[2/5] Encoding all questions with ViHealthBERT...")
    t0 = time.time()
    all_train_qs = [d["question"] for d in train]
    all_test_qs = [c["question"] for c in test]
    train_embs = encode_all(all_train_qs)
    test_embs = encode_all(all_test_qs)
    print(f"  Train: {train_embs.shape[0]} x {train_embs.shape[1]}")
    print(f"  Test:  {test_embs.shape[0]} x {test_embs.shape[1]}")
    print(f"  Encoding done in {time.time()-t0:.1f}s")

    # Load V5 prototype retriever
    print("\n[3/5] Loading V5 prototype index...")
    proto_ret = PrototypeICDRetriever.load(str(BASE / "data" / "prototype_index_train.json"))

    results = {}
    timing = {}

    # B0
    print("\n" + "─" * 50)
    print("B0: Prototype V5 centroid retrieval")
    t0 = time.time()
    b0 = run_b0(test_embs, proto_ret, test)
    dt = time.time() - t0
    b0_metrics = compute_metrics(b0, "B0_Prototype_V5", dt, test)
    results["B0_Prototype_V5"] = b0_metrics
    timing["B0_Prototype_V5"] = dt
    print(f"  Hit@1: {b0_metrics['Hit@1']}%  Hit@5: {b0_metrics['Hit@5']}%  MRR: {b0_metrics['MRR']}  ({dt*1000/len(test):.1f}ms/case)")

    # B1
    print("\n" + "─" * 50)
    print("B1: Individual-example nearest-neighbor")
    t0 = time.time()
    b1 = run_b1(train_embs, train, test_embs, test)
    dt = time.time() - t0
    b1_metrics = compute_metrics(b1, "B1_NN_WeightedVote", dt, test)
    results["B1_NN_WeightedVote"] = b1_metrics
    timing["B1_NN_WeightedVote"] = dt
    print(f"  Hit@1: {b1_metrics['Hit@1']}%  Hit@5: {b1_metrics['Hit@5']}%  MRR: {b1_metrics['MRR']}  ({dt*1000/len(test):.1f}ms/case)")

    # B2
    if not args.skip_b2:
        print("\n" + "─" * 50)
        print("B2: Fine-tuned ViHealthBERT bi-encoder")
        t0 = time.time()
        b2 = run_b2(train, train_embs, test, test_embs, load_path=args.load_b2)
        dt = time.time() - t0
        b2_metrics = compute_metrics(b2, "B2_FineTuned_BiEncoder", dt, test)
        results["B2_FineTuned_BiEncoder"] = b2_metrics
        timing["B2_FineTuned_BiEncoder"] = dt
        print(f"  Hit@1: {b2_metrics['Hit@1']}%  Hit@5: {b2_metrics['Hit@5']}%  MRR: {b2_metrics['MRR']}  ({dt*1000/len(test):.1f}ms/case)")
    else:
        b2 = None
        print("\n  B2 skipped (--skip-b2)")
        results["B2_FineTuned_BiEncoder"] = {"skipped": True}

    # B3
    print("\n" + "─" * 50)
    print("B3: Hybrid fusion (B0+B1+B2)")
    t0 = time.time()
    b3 = run_b3(b0, b1, b2, weights=(0.4, 0.3, 0.3))
    dt = time.time() - t0
    b3_metrics = compute_metrics(b3, "B3_Hybrid_Fusion", dt, test)
    results["B3_Hybrid_Fusion"] = b3_metrics
    timing["B3_Hybrid_Fusion"] = dt
    print(f"  Hit@1: {b3_metrics['Hit@1']}%  Hit@5: {b3_metrics['Hit@5']}%  MRR: {b3_metrics['MRR']}  ({dt*1000/len(test):.1f}ms/case)")

    # Print E11 forensic
    print("\n" + "─" * 50)
    print("E11 Diabetes forensic case ('tiểu nhiều, khát nước, mệt mỏi, sụt cân')")
    for name, res in results.items():
        if "E11_forensic" in res:
            e = res["E11_forensic"]
            print(f"  {name}: Hit@1={e['Hit@1']}% Hit@3={e['Hit@3']}% (n={e['n_cases']})")

    # Description comparison
    print("\n" + "─" * 50)
    print("Title-only vs enriched description comparison")
    desc_results = run_description_comparison(train, test, proto_ret)
    results["description_comparison"] = desc_results
    if "error" in desc_results:
        print(f"  {desc_results['error']}")
    else:
        for k, v in desc_results.items():
            if isinstance(v, dict) and "Hit@1" in v:
                print(f"  {k}: Hit@1={v['Hit@1']}% (n={v['n']})")

    # Decision table
    print("\n" + "=" * 70)
    print("DECISION TABLE")
    print("=" * 70)
    print(f"{'Method':<30} {'Hit@1':>8} {'Hit@5':>8} {'MRR':>8} {'Latency':>10} {'E11@1':>8} {'Leakage':>10}")
    print("-" * 70)
    for name, res in results.items():
        if isinstance(res, dict) and "Hit@1" in res:
            lat = f"{res['latency_ms']:.0f}ms"
            e11 = res.get("E11_forensic", {}).get("Hit@1", "N/A")
            print(f"{name:<30} {res['Hit@1']:>7.1f}% {res['Hit@5']:>7.1f}% {res['MRR']:>8.4f} {lat:>10} {str(e11)+'%':>8} {'YES':>10}")
    print("-" * 70)
    print(f"{'Coverage':<30} {b0_metrics['n_test']:>8} {'of ' + str(len(test)) + ' covered':>18}")
    print()

    # Save
    output_path = BASE / args.output
    output_path.parent.mkdir(parents=True, exist_ok=True)
    with open(output_path, "w", encoding="utf-8") as f:
        json.dump(results, f, ensure_ascii=False, indent=2)
    print(f"Results saved to {output_path}")

    print("\nDone.")


if __name__ == "__main__":
    main()
