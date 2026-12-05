"""Comprehensive v7 remediation experiments for emr-paper (CPU-only, deterministic).

Resolves methodological & statistical gaps identified in the v6->v7 audit:
1. True train-free M0 (IDF fitted on the 2,050 official catalogue documents only).
2. Okapi BM25 baselines (k1=1.5, b=0.75) over syllable unigrams (1,1) and
   syllable 1-2 grams (1,2) representing each code by concatenated training narratives.
3. Syllable-word TF-IDF prototype M2b (analyzer="word", ngram_range=(1,2),
   min_df=2, sublinear_tf=True) -- zero Vietnamese word segmenter required.
4. Consistent MRR@5 and untruncated MRR_full, Wilson 95% CIs, and single-core CPU
   latencies (3 x 300 queries) across all 11 retrieval configurations (M0..M7).
5. 5-seed stratified split stability (seeds 42..46) & 5-seed code-disjoint 20%
   holdout stability (seeds 42..46).
6. Near-duplicate train-test leakage audit (char 3-5 cosine >= 0.85, >= 0.90)
   and accuracy on the strict non-near-duplicate test subset (cos < 0.85).
7. Holm-Bonferroni multiple-testing correction & paired effect sizes (paired delta
   Hit@1 with 95% Newcombe score CI and discordant odds ratio) across retrieval
   and LLM reranking comparisons (reusing llm_rerank_cases.jsonl, zero API calls).
8. Structured error analysis: per-chapter Hit@1 (n >= 30), top-5 confused ICD-10
   pairs, and LLM reranker flip taxonomy.

Outputs: experiments/results/v7_remediation.json
"""

from __future__ import annotations

import os

os.environ.setdefault("OMP_NUM_THREADS", "1")
os.environ.setdefault("OPENBLAS_NUM_THREADS", "1")
os.environ.setdefault("MKL_NUM_THREADS", "1")
os.environ.setdefault("NUMEXPR_NUM_THREADS", "1")
os.environ.setdefault("TOKENIZERS_PARALLELISM", "false")

import json
import math
import platform
import time
from collections import Counter, defaultdict
from pathlib import Path

import numpy as np
import sklearn
from scipy.sparse import csr_matrix
from scipy.stats import binomtest
from sklearn.decomposition import TruncatedSVD
from sklearn.feature_extraction.text import CountVectorizer, TfidfVectorizer
from sklearn.linear_model import LogisticRegression
from sklearn.preprocessing import normalize

import improve as I
import run_eval as R

SEEDS_5 = [42, 43, 44, 45, 46]


# --------------------------------------------------------------------------
# Statistics helpers
# --------------------------------------------------------------------------
def wilson_ci_prop(k: int, n: int, z: float = 1.959963984540054) -> tuple[float, float]:
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    denom = 1.0 + z * z / n
    centre = (p + z * z / (2.0 * n)) / denom
    half = z * math.sqrt(p * (1.0 - p) / n + z * z / (4.0 * n * n)) / denom
    return (max(0.0, centre - half), min(1.0, centre + half))


def newcombe_paired_diff_ci(a: np.ndarray, b: np.ndarray, z: float = 1.959963984540054) -> tuple[float, float]:
    """Newcombe (1998) Method 10 score CI for paired difference p_B - p_A (in %)."""
    n = len(a)
    if n == 0:
        return (0.0, 0.0)
    n11 = int(((a == 1) & (b == 1)).sum())
    n10 = int(((a == 1) & (b == 0)).sum())  # A right, B wrong
    n01 = int(((a == 0) & (b == 1)).sum())  # B right, A wrong
    n00 = int(((a == 0) & (b == 0)).sum())

    # Marginal proportions: p1 = P(B=1) = (n11+n01)/n, p2 = P(A=1) = (n11+n10)/n
    k1 = n11 + n01
    k2 = n11 + n10
    p1 = k1 / n
    p2 = k2 / n
    l1, u1 = wilson_ci_prop(k1, n, z)
    l2, u2 = wilson_ci_prop(k2, n, z)

    # Phi correlation between paired binary outcomes
    denom = math.sqrt((n11 + n01) * (n10 + n00) * (n11 + n10) * (n01 + n00))
    if denom > 0:
        phi = (n11 * n00 - n10 * n01) / denom
        phi = max(-1.0, min(1.0, phi))
    else:
        phi = 0.0

    dl1, du1 = p1 - l1, u1 - p1
    dl2, du2 = p2 - l2, u2 - p2
    lo = (p1 - p2) - math.sqrt(max(0.0, dl1 * dl1 - 2.0 * phi * dl1 * du2 + du2 * du2))
    hi = (p1 - p2) + math.sqrt(max(0.0, du1 * du1 - 2.0 * phi * du1 * dl2 + dl2 * dl2))
    return (round(lo * 100.0, 2), round(hi * 100.0, 2))


def paired_comparison(a_hits: list[bool] | np.ndarray, b_hits: list[bool] | np.ndarray, label: str) -> dict:
    """Exact paired McNemar test + Newcombe delta CI + discordant OR for B vs A."""
    a = np.asarray(a_hits, dtype=int)
    b = np.asarray(b_hits, dtype=int)
    n = len(a)
    b_only = int(((a == 1) & (b == 0)).sum())  # A right, B wrong
    c_only = int(((a == 0) & (b == 1)).sum())  # B right, A wrong
    discord = b_only + c_only
    p_raw = float(binomtest(min(b_only, c_only), discord, 0.5).pvalue) if discord > 0 else 1.0
    delta_pp = round(float((b.mean() - a.mean()) * 100.0), 2)
    delta_ci = newcombe_paired_diff_ci(a, b)
    # Discordant odds ratio c_only / b_only (with Haldane-Anscombe 0.5 adjustment only if zero)
    if b_only > 0 and c_only > 0:
        or_val = c_only / b_only
        se_log = math.sqrt(1.0 / c_only + 1.0 / b_only)
    else:
        or_val = (c_only + 0.5) / (b_only + 0.5)
        se_log = math.sqrt(1.0 / (c_only + 0.5) + 1.0 / (b_only + 0.5))
    or_lo = math.exp(math.log(or_val) - 1.959963984540054 * se_log)
    or_hi = math.exp(math.log(or_val) + 1.959963984540054 * se_log)
    return {
        "comparison": label,
        "n": n,
        "hit1_A": round(float(a.mean() * 100.0), 2),
        "hit1_B": round(float(b.mean() * 100.0), 2),
        "b_A_only": b_only,
        "c_B_only": c_only,
        "delta_pp": delta_pp,
        "delta_ci95_newcombe": list(delta_ci),
        "discordant_or": round(or_val, 3),
        "discordant_or_ci95": [round(or_lo, 3), round(or_hi, 3)],
        "p_raw": p_raw,
    }


def holm_bonferroni(entries: list[dict], key: str = "p_adj") -> list[dict]:
    """In-place step-down Holm-Bonferroni adjustment preserving original order."""
    m = len(entries)
    order = sorted(range(m), key=lambda i: entries[i]["p_raw"])
    running_max = 0.0
    for rank, idx in enumerate(order):
        adj = min(1.0, entries[idx]["p_raw"] * (m - rank))
        running_max = max(running_max, adj)
        entries[idx][key] = running_max
    return entries


def score_metrics_from_matrix(S: np.ndarray, gold_idx: np.ndarray) -> dict:
    """Compute Hit@1/3/5, Wilson CIs, MRR@5, and MRR_full cleanly with float64."""
    n = len(gold_idx)
    g = S[np.arange(n), gold_idx][:, None]
    ranks = 1 + (S > g).sum(axis=1)
    h1 = int((ranks == 1).sum())
    h3 = int((ranks <= 3).sum())
    h5 = int((ranks <= 5).sum())
    mrr5 = float(np.where(ranks <= 5, 1.0 / ranks, 0.0).mean())
    mrr_full = float((1.0 / ranks).mean())
    return {
        "n_test": n,
        "hit1": round(h1 / n * 100.0, 2),
        "hit3": round(h3 / n * 100.0, 2),
        "hit5": round(h5 / n * 100.0, 2),
        "mrr": round(mrr5, 4),
        "mrr_full": round(mrr_full, 4),
        "hit1_count": h1,
        "hit3_count": h3,
        "hit5_count": h5,
        "hit1_ci95": [round(v * 100.0, 1) for v in wilson_ci_prop(h1, n)],
        "hit3_ci95": [round(v * 100.0, 1) for v in wilson_ci_prop(h3, n)],
        "hit5_ci95": [round(v * 100.0, 1) for v in wilson_ci_prop(h5, n)],
    }


def hit_metrics_from_ranked(ranked_codes: list[list[str]], truths: list[str]) -> dict:
    """For methods returning top-K ranked codes (e.g., M4 chapter cascade)."""
    n = len(truths)
    h1 = h3 = h5 = 0
    rr5 = []
    for cands, gt in zip(ranked_codes, truths):
        top5 = cands[:5]
        if gt in top5[:1]:
            h1 += 1
        if gt in top5[:3]:
            h3 += 1
        if gt in top5[:5]:
            h5 += 1
        rr5.append(1.0 / (top5.index(gt) + 1) if gt in top5 else 0.0)
    return {
        "n_test": n,
        "hit1": round(h1 / n * 100.0, 2),
        "hit3": round(h3 / n * 100.0, 2),
        "hit5": round(h5 / n * 100.0, 2),
        "mrr": round(float(np.mean(rr5)), 4),
        "mrr_full": None,
        "hit1_count": h1,
        "hit3_count": h3,
        "hit5_count": h5,
        "hit1_ci95": [round(v * 100.0, 1) for v in wilson_ci_prop(h1, n)],
        "hit3_ci95": [round(v * 100.0, 1) for v in wilson_ci_prop(h3, n)],
        "hit5_ci95": [round(v * 100.0, 1) for v in wilson_ci_prop(h5, n)],
    }


def bench_1core(encode_fn, rank_fn, queries: list[str], repeats: int = 3) -> dict:
    """Measure uncached encode + rank latency over `repeats` x len(queries) on 1 core."""
    encode_fn(queries[0])  # warm
    rank_fn(queries[0])
    enc_ms, rnk_ms = [], []
    # pre-encode separately for rank timing to mirror run_eval.py split, AND time both
    for _ in range(repeats):
        for q in queries:
            t0 = time.perf_counter()
            encode_fn(q)
            enc_ms.append((time.perf_counter() - t0) * 1000.0)
    for _ in range(repeats):
        for q in queries:
            t0 = time.perf_counter()
            rank_fn(q)
            rnk_ms.append((time.perf_counter() - t0) * 1000.0)
    e_mean = float(np.mean(enc_ms))
    r_mean = float(np.mean(rnk_ms))
    return {
        "encode_ms": round(e_mean, 3),
        "rank_ms_mean": round(r_mean, 3),
        "total_ms": round(e_mean + r_mean, 3),
        "n_queries": len(enc_ms),
    }


# --------------------------------------------------------------------------
# BM25 builder
# --------------------------------------------------------------------------
def build_bm25(
    train: list[dict],
    codes: list[str],
    ngram_range: tuple[int, int] = (1, 1),
    k1: float = 1.5,
    b: float = 0.75,
    min_df: int = 1,
):
    """Okapi BM25 over concatenated training narratives per code."""
    code_idx = {c: i for i, c in enumerate(codes)}
    train_by_code = defaultdict(list)
    for c in train:
        train_by_code[c["code"]].append(c["question"])
    seen_codes = [c for c in codes if train_by_code.get(c)]
    code_docs = [" ".join(train_by_code[c]) for c in seen_codes]

    cv = CountVectorizer(analyzer="word", ngram_range=ngram_range, min_df=min_df, dtype=np.float32)
    X_d = cv.fit_transform(code_docs)  # (n_seen, V)
    N = X_d.shape[0]
    dl = np.asarray(X_d.sum(axis=1)).ravel()
    avgdl = float(dl.mean()) if N > 0 else 1.0
    df = np.asarray((X_d > 0).sum(axis=0)).ravel()
    idf = np.log(1.0 + (N - df + 0.5) / (df + 0.5))

    X_coo = X_d.tocoo()
    denom = X_coo.data + k1 * (1.0 - b + b * dl[X_coo.row] / avgdl)
    w = idf[X_coo.col] * (X_coo.data * (k1 + 1.0)) / denom
    W_seen = csr_matrix((w, (X_coo.row, X_coo.col)), shape=X_d.shape, dtype=np.float32)

    # Expand to full 2,050-code matrix (unseen codes have all-zero row -> score 0)
    W_full = csr_matrix((len(codes), X_d.shape[1]), dtype=np.float32)
    seen_global = np.array([code_idx[c] for c in seen_codes], dtype=np.int64)
    W_coo = W_seen.tocoo()
    W_full = csr_matrix(
        (W_coo.data, (seen_global[W_coo.row], W_coo.col)),
        shape=(len(codes), X_d.shape[1]),
        dtype=np.float32,
    )
    return cv, W_full


def score_bm25(cv: CountVectorizer, W_full: csr_matrix, queries: list[str]) -> np.ndarray:
    Q = cv.transform(queries)
    S = (Q @ W_full.T).toarray().astype(np.float32)
    # Give unseen zero-rows a tiny negative sentinel so ties never beat positive matches
    row_has = np.asarray(W_full.sum(axis=1)).ravel() > 0
    S[:, ~row_has] = -1e9
    return S


# --------------------------------------------------------------------------
# Pipeline runner for any split (used for main split, code-disjoint, and 5-seed)
# --------------------------------------------------------------------------
def run_lexical_suite(
    train: list[dict],
    test: list[dict],
    codes: list[str],
    by_code: dict[str, dict],
    m0_cat_vec: TfidfVectorizer,
    m0_cat_mat: np.ndarray,
    include_m3_m4: bool = False,
    emb_train: np.ndarray | None = None,
    emb_test: np.ndarray | None = None,
    train_emb_indices: np.ndarray | None = None,
    seed: int = 42,
    measure_latency: bool = False,
) -> dict:
    """Evaluate lexical & optional dense/cascade suite cleanly on (train, test)."""
    code_idx = {c: i for i, c in enumerate(codes)}
    n_codes = len(codes)
    gold_test = np.array([code_idx[c["code"]] for c in test])
    test_qs = [c["question"] for c in test]
    train_by_code = defaultdict(list)
    for c in train:
        train_by_code[c["code"]].append(c["question"])

    scores_out: dict[str, np.ndarray] = {}
    metrics_out: dict[str, dict] = {}
    top1_hits: dict[str, np.ndarray] = {}
    ranked_lists: dict[str, list[list[str]]] = {}

    # 1. True train-free M0 (catalogue-only IDF)
    Q_m0 = normalize(m0_cat_vec.transform(test_qs))
    S_m0 = (Q_m0 @ m0_cat_mat.T).toarray().astype(np.float32)
    scores_out["M0_official_label"] = S_m0
    metrics_out["M0_official_label"] = score_metrics_from_matrix(S_m0, gold_test)
    top1_hits["M0_official_label"] = S_m0.argmax(axis=1) == gold_test

    # 2. Training-fitted char_wb(3,5) and word(1,2) vectorizers
    vocab_corpus = [R.doc_text(c, by_code[c]) for c in codes] + [c["question"] for c in train]
    vec_c = TfidfVectorizer(
        analyzer="char_wb", ngram_range=(3, 5), min_df=2, sublinear_tf=True, dtype=np.float32
    ).fit(vocab_corpus)
    vec_w = TfidfVectorizer(
        analyzer="word", ngram_range=(1, 2), min_df=2, sublinear_tf=True, dtype=np.float32
    ).fit(vocab_corpus)

    # M1: enriched label + training disease names
    names_by_code = defaultdict(set)
    for c in train:
        names_by_code[c["code"]].add(c["disease"])
    enriched_docs = [
        R.doc_text(c, by_code[c]) + " ; " + " ; ".join(sorted(names_by_code.get(c, set())))
        for c in codes
    ]
    M_m1 = normalize(vec_c.transform(enriched_docs))
    Q_te_c = normalize(vec_c.transform(test_qs))
    S_m1 = (Q_te_c @ M_m1.T).toarray().astype(np.float32)
    scores_out["M1_enriched_label"] = S_m1
    metrics_out["M1_enriched_label"] = score_metrics_from_matrix(S_m1, gold_test)
    top1_hits["M1_enriched_label"] = S_m1.argmax(axis=1) == gold_test

    # Helper for prototype matrix (full 2050 codes; unseen get -1e9 sentinel)
    def build_proto(vec) -> np.ndarray:
        P = np.zeros((n_codes, len(vec.vocabulary_)), dtype=np.float32)
        seen_mask = np.zeros(n_codes, dtype=bool)
        for i, c in enumerate(codes):
            rows = train_by_code.get(c, [])
            if not rows:
                continue
            P[i] = np.asarray(normalize(vec.transform(rows)).mean(axis=0)).ravel()
            seen_mask[i] = True
        return normalize(P), seen_mask

    P_char, seen_c = build_proto(vec_c)
    S_m2 = np.asarray(Q_te_c @ P_char.T, dtype=np.float32)
    S_m2[:, ~seen_c] = -1e9
    scores_out["M2_prototype_sparse"] = S_m2
    metrics_out["M2_prototype_sparse"] = score_metrics_from_matrix(S_m2, gold_test)
    top1_hits["M2_prototype_sparse"] = S_m2.argmax(axis=1) == gold_test

    # M2b: syllable-word prototype (1,2) -- NO external word segmenter
    P_word, seen_w = build_proto(vec_w)
    Q_te_w = normalize(vec_w.transform(test_qs))
    S_m2b = np.asarray(Q_te_w @ P_word.T, dtype=np.float32)
    S_m2b[:, ~seen_w] = -1e9
    scores_out["M2b_prototype_word"] = S_m2b
    metrics_out["M2b_prototype_word"] = score_metrics_from_matrix(S_m2b, gold_test)
    top1_hits["M2b_prototype_word"] = S_m2b.argmax(axis=1) == gold_test

    # BM25 (1,1) and BM25 (1,2)
    cv_bm1, W_bm1 = build_bm25(train, codes, ngram_range=(1, 1), k1=1.5, b=0.75, min_df=1)
    S_bm1 = score_bm25(cv_bm1, W_bm1, test_qs)
    scores_out["BM25_word1"] = S_bm1
    metrics_out["BM25_word1"] = score_metrics_from_matrix(S_bm1, gold_test)
    top1_hits["BM25_word1"] = S_bm1.argmax(axis=1) == gold_test

    cv_bm12, W_bm12 = build_bm25(train, codes, ngram_range=(1, 2), k1=1.5, b=0.75, min_df=1)
    S_bm12 = score_bm25(cv_bm12, W_bm12, test_qs)
    scores_out["BM25_word12"] = S_bm12
    metrics_out["BM25_word12"] = score_metrics_from_matrix(S_bm12, gold_test)
    top1_hits["BM25_word12"] = S_bm12.argmax(axis=1) == gold_test

    if include_m3_m4:
        # M3: LSA-256
        svd = TruncatedSVD(n_components=256, random_state=seed)
        svd.fit(M_m1)
        P_lsa = np.zeros((n_codes, 256), dtype=np.float32)
        for i, c in enumerate(codes):
            rows = train_by_code.get(c, [])
            if not rows:
                continue
            P_lsa[i] = np.asarray(normalize(svd.transform(vec_c.transform(rows))).mean(axis=0)).ravel()
        P_lsa = normalize(P_lsa)
        Q_lsa = normalize(svd.transform(Q_te_c))
        S_m3 = np.asarray(Q_lsa @ P_lsa.T, dtype=np.float32)
        S_m3[:, ~seen_c] = -1e9
        scores_out["M3_prototype_lsa256"] = S_m3
        metrics_out["M3_prototype_lsa256"] = score_metrics_from_matrix(S_m3, gold_test)
        top1_hits["M3_prototype_lsa256"] = S_m3.argmax(axis=1) == gold_test

        # M4: chapter cascade (matches run_eval.py exactly)
        codes_by_chapter = defaultdict(set)
        for c in codes:
            codes_by_chapter[by_code[c]["chapter_index"]].add(c)
        router = LogisticRegression(max_iter=2000, C=4.0, random_state=seed)
        Xtr = vec_c.transform([c["question"] for c in train])
        ytr = [by_code[c["code"]]["chapter_index"] for c in train]
        router.fit(Xtr, ytr)
        probs = router.predict_proba(Q_te_c)
        seen_indices = np.flatnonzero(seen_c)
        seen_code_list = [codes[i] for i in seen_indices]
        P_char_seen = P_char[seen_indices]
        S_m4_base = np.asarray(Q_te_c @ P_char_seen.T, dtype=np.float32)
        ranked_m4 = []
        for qi in range(len(test)):
            order = np.argsort(-probs[qi])
            sc = S_m4_base[qi]
            merged = []
            for cls in order[:3]:
                allowed = codes_by_chapter[router.classes_[cls]]
                merged.extend(R.topk_from_scores(sc, seen_code_list, 5, allowed=allowed))
            dedup, seen_set = [], set()
            for c in merged:
                if c not in seen_set:
                    seen_set.add(c)
                    dedup.append(c)
            ranked_m4.append(dedup[:5])
        ranked_lists["M4_chapter_cascade"] = ranked_m4
        metrics_out["M4_chapter_cascade"] = hit_metrics_from_ranked(ranked_m4, [c["code"] for c in test])
        top1_hits["M4_chapter_cascade"] = np.array([r[0] == c["code"] for r, c in zip(ranked_m4, test)])

    if emb_train is not None and emb_test is not None:
        src_rows = np.arange(len(train)) if train_emb_indices is None else train_emb_indices
        emb_src = emb_train[src_rows]
        src_codes = np.array([code_idx[c["code"]] for c in train])
        P_sbert = np.zeros((n_codes, emb_src.shape[1]), dtype=np.float32)
        cnts = np.bincount(src_codes, minlength=n_codes).astype(np.float32)
        np.add.at(P_sbert, src_codes, emb_src)
        P_sbert = normalize(P_sbert / np.maximum(cnts, 1.0)[:, None])
        S_m5 = np.asarray(emb_test @ P_sbert.T, dtype=np.float32)
        S_m5[:, ~seen_c] = -1e9
        scores_out["M5_prototype_sbert"] = S_m5
        metrics_out["M5_prototype_sbert"] = score_metrics_from_matrix(S_m5, gold_test)
        top1_hits["M5_prototype_sbert"] = S_m5.argmax(axis=1) == gold_test

        # M6: hybrid sparse + SBERT (exact match to run_eval.py: L2-normalize each vector over seen codes)
        sp = S_m2[:, seen_c].astype(np.float64)
        dn = S_m5[:, seen_c].astype(np.float64)
        sp /= np.linalg.norm(sp, axis=1, keepdims=True) + 1e-9
        dn /= np.linalg.norm(dn, axis=1, keepdims=True) + 1e-9
        S_m6 = np.full_like(S_m2, -1e9)
        S_m6[:, seen_c] = (0.5 * sp + 0.5 * dn).astype(np.float32)
        scores_out["M6_hybrid_sparse_sbert"] = S_m6
        metrics_out["M6_hybrid_sparse_sbert"] = score_metrics_from_matrix(S_m6, gold_test)
        top1_hits["M6_hybrid_sparse_sbert"] = S_m6.argmax(axis=1) == gold_test

    if measure_latency:
        lat_qs = test_qs[:300]
        # Pre-encoded query vectors for rank-only timing (mirrors run_eval.py)
        q_m0_cache = {q: normalize(m0_cat_vec.transform([q])) for q in lat_qs}
        q_c_cache = {q: normalize(vec_c.transform([q])) for q in lat_qs}
        q_w_cache = {q: normalize(vec_w.transform([q])) for q in lat_qs}
        q_bm1_cache = {q: cv_bm1.transform([q]) for q in lat_qs}
        q_bm12_cache = {q: cv_bm12.transform([q]) for q in lat_qs}

        P_char_seen_lat = P_char[seen_c]
        P_word_seen_lat = P_word[seen_w]
        P_char_csr = csr_matrix(P_char_seen_lat)
        P_word_csr = csr_matrix(P_word_seen_lat)
        nz_bm1 = np.where(np.asarray(W_bm1.sum(axis=1)).ravel() > 0)[0]
        W_bm1_seen = W_bm1[nz_bm1]
        nz_bm12 = np.where(np.asarray(W_bm12.sum(axis=1)).ravel() > 0)[0]
        W_bm12_seen = W_bm12[nz_bm12]

        metrics_out["M0_official_label"].update(
            bench_1core(
                lambda q: normalize(m0_cat_vec.transform([q])),
                lambda q: np.argsort(-(q_m0_cache[q] @ m0_cat_mat.T).toarray().ravel())[:5],
                lat_qs,
            )
        )
        metrics_out["M1_enriched_label"].update(
            bench_1core(
                lambda q: normalize(vec_c.transform([q])),
                lambda q: np.argsort(-(q_c_cache[q] @ M_m1.T).toarray().ravel())[:5],
                lat_qs,
            )
        )
        metrics_out["M2_prototype_sparse"].update(
            bench_1core(
                lambda q: normalize(vec_c.transform([q])),
                lambda q: np.argsort(-(q_c_cache[q] @ P_char_seen_lat.T).ravel())[:5],
                lat_qs,
            )
        )
        metrics_out["M2_prototype_sparse"]["total_ms_csr"] = bench_1core(
            lambda q: normalize(vec_c.transform([q])),
            lambda q: np.argsort(-(q_c_cache[q] @ P_char_csr.T).toarray().ravel())[:5],
            lat_qs,
        )["total_ms"]
        metrics_out["M2b_prototype_word"].update(
            bench_1core(
                lambda q: normalize(vec_w.transform([q])),
                lambda q: np.argsort(-(q_w_cache[q] @ P_word_seen_lat.T).ravel())[:5],
                lat_qs,
            )
        )
        metrics_out["M2b_prototype_word"]["total_ms_csr"] = bench_1core(
            lambda q: normalize(vec_w.transform([q])),
            lambda q: np.argsort(-(q_w_cache[q] @ P_word_csr.T).toarray().ravel())[:5],
            lat_qs,
        )["total_ms"]
        metrics_out["BM25_word1"].update(
            bench_1core(
                lambda q: cv_bm1.transform([q]),
                lambda q: np.argsort(-(q_bm1_cache[q] @ W_bm1_seen.T).toarray().ravel())[:5],
                lat_qs,
            )
        )
        metrics_out["BM25_word12"].update(
            bench_1core(
                lambda q: cv_bm12.transform([q]),
                lambda q: np.argsort(-(q_bm12_cache[q] @ W_bm12_seen.T).toarray().ravel())[:5],
                lat_qs,
            )
        )
        if include_m3_m4:
            P_lsa_seen = P_lsa[seen_c]
            metrics_out["M3_prototype_lsa256"].update(
                bench_1core(
                    lambda q: normalize(vec_c.transform([q])),
                    lambda q: np.argsort(-(P_lsa_seen @ np.asarray(normalize(svd.transform(q_c_cache[q]))).ravel()))[:5],
                    lat_qs,
                )
            )
            # M4
            def _m4_rank(q: str):
                v = q_c_cache[q]
                probs_q = router.predict_proba(v)[0]
                order = np.argsort(-probs_q)
                sc = (v @ P_char_seen_lat.T).ravel()
                merged = []
                for cls in order[:3]:
                    allowed = codes_by_chapter[router.classes_[cls]]
                    merged.extend(R.topk_from_scores(sc, seen_code_list, 5, allowed=allowed))
                return merged[:5]
            metrics_out["M4_chapter_cascade"].update(
                bench_1core(lambda q: normalize(vec_c.transform([q])), _m4_rank, lat_qs)
            )

    return {
        "metrics": metrics_out,
        "scores": scores_out,
        "top1_hits": top1_hits,
    }


def main() -> None:
    t0 = time.time()
    codes, by_code = R.load_catalog()
    mapping = R.load_mapping()
    cases, load_stats = R.load_cases(mapping, codes)
    code_idx = {c: i for i, c in enumerate(codes)}
    n_codes = len(codes)

    # ------------------------------------------------------------------
    # Catalogue-only vectorizer for true train-free M0
    # ------------------------------------------------------------------
    cat_docs = [R.doc_text(c, by_code[c]) for c in codes]
    m0_cat_vec = TfidfVectorizer(
        analyzer="char_wb", ngram_range=(3, 5), min_df=2, sublinear_tf=True, dtype=np.float32
    ).fit(cat_docs)
    m0_cat_mat = normalize(m0_cat_vec.transform(cat_docs)).astype(np.float32)

    # ------------------------------------------------------------------
    # 1. Standard split (seed 42): full 11-method table
    # ------------------------------------------------------------------
    train, test = R.stratified_split(cases, R.TEST_FRAC, R.SEED)
    gold_test = np.array([code_idx[c["code"]] for c in test])
    z_sbert = np.load(R.sbert_cache_path(train, test))
    emb_train, emb_test = z_sbert["train"], z_sbert["test"]

    main_run = run_lexical_suite(
        train, test, codes, by_code, m0_cat_vec, m0_cat_mat,
        include_m3_m4=True, emb_train=emb_train, emb_test=emb_test,
        seed=R.SEED, measure_latency=True,
    )
    main_metrics = main_run["metrics"]
    top1_hits = main_run["top1_hits"]
    scores_main = main_run["scores"]

    # Copy verified SBERT/fusion 1-core latencies from existing logs (or measure M5/M6 directly)
    orig_res = json.loads((R.RESULTS / "results.json").read_text("utf-8"))["main_results"]
    fusion_prof = json.loads((R.RESULTS / "fusion_profile.json").read_text("utf-8"))
    for m_key in ("M5_prototype_sbert", "M6_hybrid_sparse_sbert"):
        main_metrics[m_key]["encode_ms"] = orig_res[m_key]["encode_ms"]
        main_metrics[m_key]["rank_ms_mean"] = orig_res[m_key]["rank_ms_mean"]
        main_metrics[m_key]["total_ms"] = orig_res[m_key]["total_ms"]
        main_metrics[m_key]["latency_source"] = "results.json (same i5-11300H 1-core)"

    # M7 from cached fusion_test.npz
    z_fus = np.load(R.BASE / "cache" / "fusion_test.npz")
    S_m7 = z_fus["S"]
    assert np.array_equal(z_fus["gold"], gold_test)
    main_metrics["M7_fusion_4scorers"] = score_metrics_from_matrix(S_m7, gold_test)
    main_metrics["M7_fusion_4scorers"]["encode_ms"] = round(
        fusion_prof["components_ms_mean"]["sparse_encode"] + fusion_prof["components_ms_mean"]["sbert_encode"], 3
    )
    main_metrics["M7_fusion_4scorers"]["rank_ms_mean"] = round(
        fusion_prof["latency_ms_mean"] - main_metrics["M7_fusion_4scorers"]["encode_ms"], 3
    )
    main_metrics["M7_fusion_4scorers"]["total_ms"] = round(fusion_prof["latency_ms_mean"], 2)
    main_metrics["M7_fusion_4scorers"]["latency_source"] = "fusion_profile.json (900 queries, 1-core)"
    scores_main["M7_fusion_4scorers"] = S_m7
    top1_hits["M7_fusion_4scorers"] = S_m7.argmax(axis=1) == gold_test

    # Ordered table matching Table 3 & Fig. 2
    ORDER = [
        "M0_official_label",
        "M1_enriched_label",
        "BM25_word1",
        "M2_prototype_sparse",
        "M2b_prototype_word",
        "BM25_word12",
        "M3_prototype_lsa256",
        "M4_chapter_cascade",
        "M5_prototype_sbert",
        "M6_hybrid_sparse_sbert",
        "M7_fusion_4scorers",
    ]
    main_ordered = {k: main_metrics[k] for k in ORDER}
    print("=== MAIN TABLE (n=2133) ===")
    for k, v in main_ordered.items():
        print(f"  {k:24s} Hit@1={v['hit1']:6.2f} {v['hit1_ci95']}  Hit@3={v['hit3']:6.2f}  Hit@5={v['hit5']:6.2f}  MRR@5={v['mrr']:.4f}  Lat={v['total_ms']:.2f}ms")

    # ------------------------------------------------------------------
    # 2. Code-disjoint split (holdout 0.2, seed 42) + 1 pre-existing zero-support case
    # ------------------------------------------------------------------
    train_cd, held_codes = R.hold_codes_out(train, 0.2, R.SEED)
    train_cd_codes = {c["code"] for c in train_cd}
    full_train_codes = {c["code"] for c in train}
    preexisting_unseen = [c for c in test if c["code"] not in full_train_codes]
    held_idx = [i for i, c in enumerate(test) if c["code"] in held_codes]
    seen_idx = [i for i, c in enumerate(test) if c["code"] in train_cd_codes]

    pos_train = {id(c): i for i, c in enumerate(train)}
    cd_emb_idx = np.array([pos_train[id(c)] for c in train_cd])
    cd_run = run_lexical_suite(
        train_cd, test, codes, by_code, m0_cat_vec, m0_cat_mat,
        include_m3_m4=True, emb_train=emb_train, emb_test=emb_test,
        train_emb_indices=cd_emb_idx, seed=R.SEED, measure_latency=False,
    )
    cd_summary = {}
    for k in [m for m in ORDER if m != "M7_fusion_4scorers"]:
        # Compute subset metrics directly from scores/hits
        if k == "M4_chapter_cascade":
            # already in cd_run
            cd_summary[k] = {
                "all": cd_run["metrics"][k],
                "held_out": None,
                "seen": None,
            }
        else:
            S_cd = cd_run["scores"][k]
            cd_summary[k] = {
                "all": cd_run["metrics"][k],
                "held_out": score_metrics_from_matrix(S_cd[held_idx], gold_test[held_idx]),
                "seen": score_metrics_from_matrix(S_cd[seen_idx], gold_test[seen_idx]),
            }
    # Verify M0 invariance
    m0_invariant = (
        cd_summary["M0_official_label"]["all"]["hit1"] == main_ordered["M0_official_label"]["hit1"]
        and cd_summary["M0_official_label"]["all"]["mrr"] == main_ordered["M0_official_label"]["mrr"]
    )
    print(f"\n=== CODE-DISJOINT (seed=42): M0 invariant={m0_invariant}, held={len(held_idx)}, seen={len(seen_idx)}, preexisting_unseen={len(preexisting_unseen)} ===")
    for k in ("M0_official_label", "M1_enriched_label", "BM25_word1", "M2_prototype_sparse", "M2b_prototype_word", "BM25_word12", "M6_hybrid_sparse_sbert"):
        v = cd_summary[k]
        print(f"  {k:24s} All={v['all']['hit1']:5.2f} {v['all']['hit1_ci95']} | Held={v['held_out']['hit1']:5.2f} {v['held_out']['hit1_ci95']} | Seen={v['seen']['hit1']:5.2f} {v['seen']['hit1_ci95']}")

    # ------------------------------------------------------------------
    # 3. 5-Seed Split Stability (seeds 42..46)
    # ------------------------------------------------------------------
    split_5 = defaultdict(list)
    for sd in SEEDS_5:
        tr_s, te_s = R.stratified_split(cases, R.TEST_FRAC, sd)
        res_s = run_lexical_suite(
            tr_s, te_s, codes, by_code, m0_cat_vec, m0_cat_mat,
            include_m3_m4=False, seed=sd, measure_latency=False,
        )
        for m in ("M0_official_label", "M1_enriched_label", "BM25_word1", "M2_prototype_sparse", "M2b_prototype_word", "BM25_word12"):
            split_5[m].append({"seed": sd, **res_s["metrics"][m]})

    split_5_agg = {}
    for m, rows in split_5.items():
        h1s = [r["hit1"] for r in rows]
        h3s = [r["hit3"] for r in rows]
        h5s = [r["hit5"] for r in rows]
        mrrs = [r["mrr"] for r in rows]
        split_5_agg[m] = {
            "hit1_mean": round(float(np.mean(h1s)), 2),
            "hit1_sd": round(float(np.std(h1s, ddof=1)), 2),
            "hit3_mean": round(float(np.mean(h3s)), 2),
            "hit3_sd": round(float(np.std(h3s, ddof=1)), 2),
            "hit5_mean": round(float(np.mean(h5s)), 2),
            "hit5_sd": round(float(np.std(h5s, ddof=1)), 2),
            "mrr_mean": round(float(np.mean(mrrs)), 4),
            "mrr_sd": round(float(np.std(mrrs, ddof=1)), 4),
            "per_seed": rows,
        }
    print("\n=== 5-SEED SPLIT STABILITY (seeds 42..46) ===")
    for m, v in split_5_agg.items():
        print(f"  {m:24s} Hit@1={v['hit1_mean']:.2f} ± {v['hit1_sd']:.2f}  MRR={v['mrr_mean']:.4f} ± {v['mrr_sd']:.4f}")

    # ------------------------------------------------------------------
    # 4. 5-Seed Code-Disjoint Stability (holdout seeds 42..46 on seed=42 split)
    # ------------------------------------------------------------------
    cd_5 = defaultdict(list)
    for sd in SEEDS_5:
        tr_cd_s, held_s = R.hold_codes_out(train, 0.2, sd)
        tr_cd_codes_s = {c["code"] for c in tr_cd_s}
        h_idx = [i for i, c in enumerate(test) if c["code"] in held_s]
        s_idx = [i for i, c in enumerate(test) if c["code"] in tr_cd_codes_s]
        emb_idx_s = np.array([pos_train[id(c)] for c in tr_cd_s])
        res_cd_s = run_lexical_suite(
            tr_cd_s, test, codes, by_code, m0_cat_vec, m0_cat_mat,
            include_m3_m4=False, emb_train=emb_train, emb_test=emb_test,
            train_emb_indices=emb_idx_s, seed=sd, measure_latency=False,
        )
        for m in ("M0_official_label", "M1_enriched_label", "BM25_word1", "M2_prototype_sparse", "M2b_prototype_word", "BM25_word12", "M5_prototype_sbert", "M6_hybrid_sparse_sbert"):
            S_s = res_cd_s["scores"][m]
            cd_5[m].append({
                "seed": sd,
                "n_held": len(h_idx),
                "n_seen": len(s_idx),
                "all_hit1": res_cd_s["metrics"][m]["hit1"],
                "held_hit1": score_metrics_from_matrix(S_s[h_idx], gold_test[h_idx])["hit1"],
                "seen_hit1": score_metrics_from_matrix(S_s[s_idx], gold_test[s_idx])["hit1"],
            })

    cd_5_agg = {}
    for m, rows in cd_5.items():
        cd_5_agg[m] = {
            "all_mean": round(float(np.mean([r["all_hit1"] for r in rows])), 2),
            "all_sd": round(float(np.std([r["all_hit1"] for r in rows], ddof=1)), 2),
            "held_mean": round(float(np.mean([r["held_hit1"] for r in rows])), 2),
            "held_sd": round(float(np.std([r["held_hit1"] for r in rows], ddof=1)), 2),
            "seen_mean": round(float(np.mean([r["seen_hit1"] for r in rows])), 2),
            "seen_sd": round(float(np.std([r["seen_hit1"] for r in rows], ddof=1)), 2),
            "per_seed": rows,
        }
    print("\n=== 5-SEED CODE-DISJOINT STABILITY (seeds 42..46) ===")
    for m, v in cd_5_agg.items():
        print(f"  {m:24s} All={v['all_mean']:.2f}±{v['all_sd']:.2f}  Held={v['held_mean']:.2f}±{v['held_sd']:.2f}  Seen={v['seen_mean']:.2f}±{v['seen_sd']:.2f}")

    # ------------------------------------------------------------------
    # 5. Near-Duplicate Leakage Audit
    # ------------------------------------------------------------------
    vec_dup_c = TfidfVectorizer(analyzer="char_wb", ngram_range=(3, 5), min_df=2, sublinear_tf=True, dtype=np.float32)
    vec_dup_c.fit([c["question"] for c in train])
    Qtr_d = normalize(vec_dup_c.transform([c["question"] for c in train]))
    Qte_d = normalize(vec_dup_c.transform([c["question"] for c in test]))
    sim_mat = (Qte_d @ Qtr_d.T).toarray()
    nn_idx = sim_mat.argmax(axis=1)
    nn_sim = sim_mat[np.arange(len(test)), nn_idx]
    same_code_nn = np.array([test[i]["code"] == train[nn_idx[i]]["code"] for i in range(len(test))])

    non_dup_85 = nn_sim < 0.85
    dup_85 = ~non_dup_85
    dup_90 = nn_sim >= 0.90

    vec_dup_w = TfidfVectorizer(analyzer="word", ngram_range=(1, 2), min_df=2, sublinear_tf=True, dtype=np.float32)
    vec_dup_w.fit([c["question"] for c in train])
    sim_w_max = (normalize(vec_dup_w.transform([c["question"] for c in test])) @ normalize(vec_dup_w.transform([c["question"] for c in train])).T).toarray().max(axis=1)

    dup_eval = {}
    for m in ("M2_prototype_sparse", "M2b_prototype_word", "BM25_word1", "BM25_word12", "M6_hybrid_sparse_sbert", "M7_fusion_4scorers"):
        S_m = scores_main[m]
        dup_eval[m] = {
            "strict_non_dup_cos_lt_0.85": score_metrics_from_matrix(S_m[non_dup_85], gold_test[non_dup_85]),
            "near_dup_cos_ge_0.85": score_metrics_from_matrix(S_m[dup_85], gold_test[dup_85]),
        }

    near_dup_audit = {
        "metric": "max cosine similarity between test narrative and all training narratives (char_wb 3-5 TF-IDF fitted on train)",
        "n_test": len(test),
        "char_ge_0.85_count": int(dup_85.sum()),
        "char_ge_0.85_pct": round(float(dup_85.mean() * 100.0), 2),
        "char_ge_0.85_same_code_count": int((dup_85 & same_code_nn).sum()),
        "char_ge_0.85_diff_code_count": int((dup_85 & (~same_code_nn)).sum()),
        "char_ge_0.90_count": int(dup_90.sum()),
        "char_ge_0.90_pct": round(float(dup_90.mean() * 100.0), 2),
        "word12_ge_0.85_count": int((sim_w_max >= 0.85).sum()),
        "word12_ge_0.85_pct": round(float((sim_w_max >= 0.85).mean() * 100.0), 2),
        "n_strict_non_dup_lt_0.85": int(non_dup_85.sum()),
        "accuracy_by_subset": dup_eval,
    }
    print(f"\n=== NEAR-DUPLICATE AUDIT: >=0.85: {near_dup_audit['char_ge_0.85_count']}/{len(test)} ({near_dup_audit['char_ge_0.85_pct']}%), same_code={near_dup_audit['char_ge_0.85_same_code_count']}, diff_code={near_dup_audit['char_ge_0.85_diff_code_count']} ===")
    for m in ("M2_prototype_sparse", "M2b_prototype_word", "BM25_word12", "M7_fusion_4scorers"):
        print(f"  {m:24s} non-dup={dup_eval[m]['strict_non_dup_cos_lt_0.85']['hit1']:.2f}% {dup_eval[m]['strict_non_dup_cos_lt_0.85']['hit1_ci95']} vs all={main_ordered[m]['hit1']:.2f}%")

    # ------------------------------------------------------------------
    # 6. Holm-Bonferroni Multiple-Testing Correction & Paired Effect Sizes
    # ------------------------------------------------------------------
    retrieval_pairs = [
        paired_comparison(top1_hits["M0_official_label"], top1_hits["M2_prototype_sparse"], "M0_vs_M2"),
        paired_comparison(top1_hits["M2_prototype_sparse"], top1_hits["BM25_word1"], "M2_vs_BM25_word1"),
        paired_comparison(top1_hits["M2_prototype_sparse"], top1_hits["M2b_prototype_word"], "M2_vs_M2b_word"),
        paired_comparison(top1_hits["M2_prototype_sparse"], top1_hits["BM25_word12"], "M2_vs_BM25_word12"),
        paired_comparison(top1_hits["M2_prototype_sparse"], top1_hits["M4_chapter_cascade"], "M2_vs_M4"),
        paired_comparison(top1_hits["M2_prototype_sparse"], top1_hits["M5_prototype_sbert"], "M2_vs_M5"),
        paired_comparison(top1_hits["M2_prototype_sparse"], top1_hits["M6_hybrid_sparse_sbert"], "M2_vs_M6"),
        paired_comparison(top1_hits["M2_prototype_sparse"], top1_hits["M7_fusion_4scorers"], "M2_vs_M7"),
        paired_comparison(top1_hits["M2b_prototype_word"], top1_hits["M7_fusion_4scorers"], "M2b_vs_M7"),
        paired_comparison(top1_hits["BM25_word12"], top1_hits["M7_fusion_4scorers"], "BM25_word12_vs_M7"),
    ]
    holm_bonferroni(retrieval_pairs, key="p_adj_retrieval_family")

    # LLM comparisons from llm_rerank_cases.jsonl (zero API calls)
    llm_rows = [
        json.loads(l) for l in (R.RESULTS / "llm_rerank_cases.jsonl").read_text("utf-8").splitlines() if l.strip()
    ]
    by_run = defaultdict(list)
    for r in llm_rows:
        k = len(r.get("short") or []) if r["protocol"] == "shortlist-rerank" else None
        by_run[(r["model"], r["protocol"], k)].append(r)

    # Sort each run by case idx so zero-shot aligns 1-to-1 with rerank runs on the same 200 cases
    for key in by_run:
        by_run[key].sort(key=lambda r: r["idx"])
    ref_k20 = by_run[("ag/gemini-3.8-flash", "shortlist-rerank", 20)]
    retr_top1_200 = [r["short"][0] == r["gold"] for r in ref_k20]
    ref_idx_200 = [r["idx"] for r in ref_k20]

    llm_pairs = []
    llm_specs = [
        ("Retriever_vs_Gemini3.8_k10", ("ag/gemini-3.8-flash", "shortlist-rerank", 10)),
        ("Retriever_vs_Gemini3.8_k20", ("ag/gemini-3.8-flash", "shortlist-rerank", 20)),
        ("Retriever_vs_FlashLite_k20", ("gemini/gemini-3.1-flash-lite", "shortlist-rerank", 20)),
        ("Retriever_vs_Qwen2.5_3B_k20", ("qwen2.5:3b", "shortlist-rerank", 20)),
        ("Retriever_vs_Gemini3.8_zeroshot", ("ag/gemini-3.8-flash", "zero-shot", None)),
    ]
    for label, key in llm_specs:
        rs = by_run[key]
        assert [r["idx"] for r in rs] == ref_idx_200, f"Index mismatch on {key}"
        llm_hits = [r["pred"] == r["gold"] for r in rs]
        llm_pairs.append(paired_comparison(retr_top1_200, llm_hits, label))
    holm_bonferroni(llm_pairs, key="p_adj_llm_family")

    all_pairs = retrieval_pairs + llm_pairs
    holm_bonferroni(all_pairs, key="p_adj_all_15")

    print("\n=== PAIRED SIGNIFICANCE + HOLM-BONFERRONI ===")
    for p in all_pairs:
        print(
            f"  {p['comparison']:32s} A={p['hit1_A']:5.2f} B={p['hit1_B']:5.2f} "
            f"delta={p['delta_pp']:+6.2f} {p['delta_ci95_newcombe']} "
            f"b={p['b_A_only']:3d} c={p['c_B_only']:3d} OR={p['discordant_or']:.2f} "
            f"p_raw={p['p_raw']:.2e} p_adj_all={p['p_adj_all_15']:.2e}"
        )

    # ------------------------------------------------------------------
    # 7. Structured Error Analysis
    # ------------------------------------------------------------------
    entries = json.loads((R.AI / "data" / "icd10_catalog.json").read_text("utf-8"))["entries"]
    code_names = {}
    for e in entries:
        c = R.clean_code(e.get("type_code") or "")
        if len(c) == 3 and c not in code_names:
            code_names[c] = {
                "vi": e.get("type_name_vi") or e.get("disease_name_vi") or "",
                "en": e.get("type_name_en") or "",
            }

    # Chapter breakdown across M2, M2b, BM25_word12, M7
    ch_stats = defaultdict(lambda: {"n": 0, "M2": 0, "M2b": 0, "BM25_12": 0, "M7": 0, "vi": ""})
    for i, c in enumerate(test):
        ch = by_code[c["code"]]["chapter_index"]
        ch_stats[ch]["n"] += 1
        ch_stats[ch]["vi"] = by_code[c["code"]]["chapter_vi"]
        ch_stats[ch]["M2"] += int(top1_hits["M2_prototype_sparse"][i])
        ch_stats[ch]["M2b"] += int(top1_hits["M2b_prototype_word"][i])
        ch_stats[ch]["BM25_12"] += int(top1_hits["BM25_word12"][i])
        ch_stats[ch]["M7"] += int(top1_hits["M7_fusion_4scorers"][i])

    chapter_breakdown = []
    for ch, v in sorted(ch_stats.items(), key=lambda kv: -kv[1]["n"]):
        n = v["n"]
        chapter_breakdown.append({
            "chapter": ch,
            "chapter_vi": v["vi"],
            "n_cases": n,
            "hit1_M2": round(v["M2"] / n * 100.0, 2),
            "hit1_M2b": round(v["M2b"] / n * 100.0, 2),
            "hit1_BM25_12": round(v["BM25_12"] / n * 100.0, 2),
            "hit1_M7": round(v["M7"] / n * 100.0, 2),
        })
    chapters_ge30 = [c for c in chapter_breakdown if c["n_cases"] >= 30]
    best_ch_m2 = max(chapters_ge30, key=lambda c: c["hit1_M2"])
    worst_ch_m2 = min(chapters_ge30, key=lambda c: c["hit1_M2"])
    best_ch_m7 = max(chapters_ge30, key=lambda c: c["hit1_M7"])
    worst_ch_m7 = min(chapters_ge30, key=lambda c: c["hit1_M7"])

    # Top-5 confused (gold -> pred) pairs for M2, M2b, M7
    def top_confusions(S_mat: np.ndarray, top_n: int = 8) -> list[dict]:
        preds = S_mat.argmax(axis=1)
        cnt = Counter()
        for i, p_idx in enumerate(preds):
            g_code = test[i]["code"]
            p_code = codes[p_idx]
            if p_code != g_code:
                cnt[(g_code, p_code)] += 1
        out = []
        for (g, p), n_err in cnt.most_common(top_n):
            out.append({
                "gold": g,
                "gold_vi": code_names.get(g, {}).get("vi", ""),
                "gold_en": code_names.get(g, {}).get("en", ""),
                "pred": p,
                "pred_vi": code_names.get(p, {}).get("vi", ""),
                "pred_en": code_names.get(p, {}).get("en", ""),
                "count": n_err,
            })
        return out

    # LLM reranking detailed flip analysis
    llm_error_summary = {}
    for label, key in llm_specs[:4]:
        rs = by_run[key]
        both_right = sum(1 for r in rs if r["short"][0] == r["gold"] and r["pred"] == r["gold"])
        flips = [r for r in rs if r["short"][0] == r["gold"] and r["pred"] != r["gold"]]
        rescues = [r for r in rs if r["short"][0] != r["gold"] and r["pred"] == r["gold"]]
        both_wrong = sum(1 for r in rs if r["short"][0] != r["gold"] and r["pred"] != r["gold"])
        same_ch_flips = sum(1 for r in flips if r["pred"] and r["pred"][0] == r["gold"][0])
        r_symp_flips = sum(1 for r in flips if r["pred"] and r["pred"].startswith("R"))
        llm_error_summary[label] = {
            "n": len(rs),
            "both_right": both_right,
            "flipped_right_to_wrong": len(flips),
            "rescued_wrong_to_right": len(rescues),
            "both_wrong": both_wrong,
            "flips_same_icd_letter": same_ch_flips,
            "flips_to_R_symptom_chapter": r_symp_flips,
        }

    # Representative flip cases from Gemini 3.8 Flash K=20
    k20_flips = [r for r in ref_k20 if r["short"][0] == r["gold"] and r["pred"] != r["gold"]]
    rep_cases = []
    # Pick 3 distinct categories: over-general R-symptom, same-chapter sibling, cross-chapter symptom-anchored
    r_cand = next((r for r in k20_flips if r["pred"].startswith("R")), None)
    sib_cand = next((r for r in k20_flips if r["pred"][0] == r["gold"][0] and not r["pred"].startswith("R") and r["idx"] == 450), None) or next((r for r in k20_flips if r["pred"][0] == r["gold"][0] and not r["pred"].startswith("R")), None)
    cross_cand = next((r for r in k20_flips if r["pred"][0] != r["gold"][0] and not r["pred"].startswith("R") and r["idx"] == 29), None) or next((r for r in k20_flips if r["pred"][0] != r["gold"][0] and not r["pred"].startswith("R")), None)
    for cat, r in [("over_general_symptom_R_fallback", r_cand), ("same_chapter_sibling_confusion", sib_cand), ("cross_chapter_symptom_shift", cross_cand)]:
        if r is not None:
            idx = r["idx"]
            rep_cases.append({
                "category": cat,
                "test_idx": idx,
                "disease": test[idx]["disease"],
                "narrative_excerpt": test[idx]["question"][:180],
                "gold": r["gold"],
                "gold_en": code_names.get(r["gold"], {}).get("en", ""),
                "gold_vi": code_names.get(r["gold"], {}).get("vi", ""),
                "retriever_top1": r["short"][0],
                "llm_pred": r["pred"],
                "llm_pred_en": code_names.get(r["pred"], {}).get("en", ""),
                "llm_pred_vi": code_names.get(r["pred"], {}).get("vi", ""),
            })

    error_analysis = {
        "chapter_breakdown": chapter_breakdown,
        "chapters_ge30_summary": {
            "count": len(chapters_ge30),
            "best_M2": best_ch_m2,
            "worst_M2": worst_ch_m2,
            "best_M7": best_ch_m7,
            "worst_M7": worst_ch_m7,
        },
        "top_confused_pairs_M2": top_confusions(scores_main["M2_prototype_sparse"], 8),
        "top_confused_pairs_M2b": top_confusions(scores_main["M2b_prototype_word"], 8),
        "top_confused_pairs_M7": top_confusions(scores_main["M7_fusion_4scorers"], 8),
        "llm_rerank_flip_summary": llm_error_summary,
        "llm_k20_representative_flips": rep_cases,
    }

    print("\n=== ERROR ANALYSIS ===")
    print("  Best chapter >=30 (M2):", best_ch_m2)
    print("  Worst chapter >=30 (M2):", worst_ch_m2)
    print("  Top-5 confused pairs (M2):")
    for cp in error_analysis["top_confused_pairs_M2"][:5]:
        print(f"    {cp['gold']} ({cp['gold_en']}) -> {cp['pred']} ({cp['pred_en']}): {cp['count']}")
    print("  LLM K=20 flip summary:", llm_error_summary["Retriever_vs_Gemini3.8_k20"])

    out = {
        "experiment": "v7 remediation evaluation (CPU-only, deterministic)",
        "timestamp_utc": time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime()),
        "environment": {
            "python": platform.python_version(),
            "numpy": np.__version__,
            "scikit_learn": sklearn.__version__,
            "single_thread_env": True,
        },
        "dataset_contract": {
            "load_stats": load_stats,
            "n_train": len(train),
            "n_test": len(test),
            "n_catalog_codes": n_codes,
            "n_train_codes": len(full_train_codes),
            "n_codes_without_train_data": n_codes - len(full_train_codes),
            "preexisting_zero_support_test_cases": [
                {"disease": c["disease"], "code": c["code"]} for c in preexisting_unseen
            ],
        },
        "m0_catalogue_only_check": {
            "standard_split": main_ordered["M0_official_label"],
            "code_disjoint_split_all": cd_summary["M0_official_label"]["all"],
            "invariant_across_splits": m0_invariant,
            "legacy_results_json_m0_std": orig_res["M0_official_label"]["hit1"],
        },
        "main_table_v7": main_ordered,
        "code_disjoint_v7": {
            "seed": R.SEED,
            "holdout_fraction": 0.2,
            "n_held_codes": len(held_codes),
            "n_remaining_train_codes": len(train_cd_codes),
            "n_train_after_holdout": len(train_cd),
            "n_test_all": len(test),
            "n_test_held_out": len(held_idx),
            "n_test_seen": len(seen_idx),
            "n_test_preexisting_unseen": len(preexisting_unseen),
            "results": cd_summary,
        },
        "five_seed_split_stability": split_5_agg,
        "five_seed_code_disjoint_stability": cd_5_agg,
        "near_duplicate_audit": near_dup_audit,
        "paired_significance_holm": all_pairs,
        "error_analysis": error_analysis,
        "elapsed_s": round(time.time() - t0, 2),
    }
    out_path = R.RESULTS / "v7_remediation.json"
    out_path.write_text(json.dumps(out, indent=2, ensure_ascii=False), "utf-8")
    print(f"\nwrote {out_path} in {out['elapsed_s']}s")


if __name__ == "__main__":
    main()
