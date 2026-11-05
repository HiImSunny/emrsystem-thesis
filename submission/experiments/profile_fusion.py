"""Measure the fused 4-scorer configuration of Table 2: MRR and per-query latency.

Everything is refitted exactly as experiments/improve.py does for the test split
(components on the whole training split, fusion weights from results/improvement.json).
Only measurements are written; nothing is estimated.
"""
from __future__ import annotations

import json
import os
import time
from collections import defaultdict

import numpy as np
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.preprocessing import normalize

import run_eval as R
import improve as I

os.environ.setdefault("TOKENIZERS_PARALLELISM", "false")


def main() -> None:
    codes, by_code = R.load_catalog()
    mapping = R.load_mapping()
    cases, _ = R.load_cases(mapping, codes)
    train, test = R.stratified_split(cases, R.TEST_FRAC, R.SEED)

    vocab = [R.doc_text(c, by_code[c]) for c in codes] + [c["question"] for c in train]
    vec_c = TfidfVectorizer(analyzer="char_wb", ngram_range=(3, 5), min_df=2,
                            sublinear_tf=True, dtype=np.float32).fit(vocab)
    vec_w = TfidfVectorizer(analyzer="word", ngram_range=(1, 2), min_df=2,
                            sublinear_tf=True, dtype=np.float32).fit(vocab)

    code_idx = {c: i for i, c in enumerate(codes)}
    n_codes = len(codes)

    def prototypes(vec, source):
        per = defaultdict(list)
        for c in source:
            per[c["code"]].append(c["question"])
        P = np.zeros((n_codes, len(vec.vocabulary_)), dtype=np.float32)
        for code, qs in per.items():
            P[code_idx[code]] = np.asarray(normalize(vec.transform(qs)).mean(axis=0)).ravel()
        return normalize(P)

    P_char = prototypes(vec_c, train)
    P_word = prototypes(vec_w, train)
    Qc_train = normalize(vec_c.transform([c["question"] for c in train]))
    code_of_col = np.array([code_idx[c["code"]] for c in train])

    z = np.load(R.sbert_cache_path(train, test))
    emb_train = z["train"]
    per_s = defaultdict(list)
    for c, e in zip(train, emb_train):
        per_s[c["code"]].append(e)
    P_sbert = np.zeros((n_codes, emb_train.shape[1]), dtype=np.float32)
    for code, es in per_s.items():
        P_sbert[code_idx[code]] = np.asarray(normalize(np.asarray(es)).mean(axis=0)).ravel()
    P_sbert = normalize(P_sbert)
    emb_train = np.asarray(normalize(emb_train), dtype=np.float32)

    weights = json.loads((R.RESULTS / "improvement.json").read_text("utf-8"))["tuned"]["weights"]

    from sentence_transformers import SentenceTransformer
    enc = SentenceTransformer("keepitreal/vietnamese-sbert", device="cpu")
    enc.max_seq_length = 128

    def fused_scores(q: str, parts: dict | None = None) -> np.ndarray:
        t0 = time.perf_counter()
        qc = normalize(vec_c.transform([q]))
        qw = normalize(vec_w.transform([q]))
        t1 = time.perf_counter()
        s_pchar = np.asarray(qc @ P_char.T, dtype=np.float32)
        s_pword = np.asarray(qw @ P_word.T, dtype=np.float32)
        t2 = time.perf_counter()
        sims = (qc @ Qc_train.T).toarray().astype(np.float32)
        s_kchar = I.max_per_code(sims, code_of_col, n_codes)
        t3 = time.perf_counter()
        e = enc.encode([q], normalize_embeddings=True, batch_size=1,
                       show_progress_bar=False)
        t4 = time.perf_counter()
        s_psbert = np.asarray(e @ P_sbert.T, dtype=np.float32)
        sims_s = np.asarray(e @ emb_train.T, dtype=np.float32)
        s_ksbert = I.max_per_code(sims_s, code_of_col, n_codes)
        t5 = time.perf_counter()
        feats = {"P_word": s_pword[0], "P_char": s_pchar[0], "K_char": s_kchar[0],
                 "K_sbert": s_ksbert[0], "P_sbert": s_psbert[0]}
        S = I.fuse({k: v[None, :] for k, v in feats.items()}, weights)
        t6 = time.perf_counter()
        if parts is not None:
            parts.append({"sparse_encode": t1 - t0, "sparse_rank": t2 - t1,
                          "knn_char": t3 - t2, "sbert_encode": t4 - t3,
                          "dense_rank": t5 - t4, "fuse": t6 - t5})
        return S[0]

    queries = [c["question"] for c in test[:300]]
    fused_scores(queries[0])
    lat, parts = [], []
    for _ in range(3):
        for q in queries:
            t0 = time.perf_counter()
            fused_scores(q, parts)
            lat.append((time.perf_counter() - t0) * 1000)
    lat = np.asarray(lat)
    comp = defaultdict(list)
    for p in parts:
        for k, v in p.items():
            comp[k].append(v * 1000)

    # relevance metrics from the cached fused score matrix (written by improve.py)
    d = np.load(R.BASE / "cache" / "fusion_test.npz")
    S, gold = d["S"], d["gold"]
    ranks = I.rank_of_gold(S, gold)
    res = {
        "n_test": int(S.shape[0]),
        "hit1": round(float((ranks == 1).mean() * 100), 2),
        "hit3": round(float((ranks <= 3).mean() * 100), 2),
        "hit5": round(float((ranks <= 5).mean() * 100), 2),
        "mrr": round(float((1.0 / ranks).mean()), 4),
        "latency_ms_mean": round(float(lat.mean()), 2),
        "latency_ms_p50": round(float(np.percentile(lat, 50)), 2),
        "latency_ms_p95": round(float(np.percentile(lat, 95)), 2),
        "n_queries": int(lat.size),
        "components_ms_mean": {k: round(float(np.mean(v)), 2) for k, v in comp.items()},
        "weights": weights,
    }
    (R.RESULTS / "fusion_profile.json").write_text(json.dumps(res, indent=2), "utf-8")
    print(json.dumps(res, indent=2))


if __name__ == "__main__":
    main()
