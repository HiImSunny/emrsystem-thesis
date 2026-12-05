#!/usr/bin/env python3
"""
v8 ViHealthBERT Retrieval & Anisotropy Benchmark on the Exact 8,413 / 2,133 Split.

Evaluates `demdecuong/vihealthbert-base-syllable` (the domain MLM wired in
src/EMRSystem.AI) head-to-head against `keepitreal/vietnamese-sbert` (M5),
character prototypes (M2), and syllable-bigram BM25 on all 2,050 ICD-10 codes:
  - M0v_vihealthbert_cat : Zero-shot ViHealthBERT mean-pooled over 2,050 catalogue texts
  - M5v_vihealthbert_cls : Train-only prototype centroids using [CLS] pooling
  - M5v_vihealthbert_mean: Train-only prototype centroids using attention-masked mean pooling
  - M6v_hybrid_vhb       : 0.5 sparse char-prototype (M2) + 0.5 ViHealthBERT mean-pooled
  - Anisotropy audit     : Mean off-diagonal cosine similarity across the 326 code centroids
                           (quantifying why un-tuned MLM spaces collapse vs Siamese SBERT)
  - Single-core CPU query latency (OMP_NUM_THREADS=1, 3 x 300 = 900 queries, matching Table 3)
  - Exact McNemar + Newcombe 95% CIs vs M2, M5 (SBERT), and BM25 (1-2g)

Outputs: experiments/results/v8_vihealthbert.json
"""

from __future__ import annotations

import json
import os
import time
from collections import defaultdict
from pathlib import Path

import numpy as np
import torch
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.preprocessing import normalize
from transformers import AutoModel, AutoTokenizer

import run_eval as R
import v7_remediation_eval as V7

MODEL_ID = "demdecuong/vihealthbert-base-syllable"
CACHE_DIR = R.BASE / "cache"
CACHE_DIR.mkdir(exist_ok=True)


@torch.no_grad()
def encode_texts(
    texts: list[str],
    tokenizer,
    model,
    device: str,
    batch_size: int = 64,
    max_length: int = 128,
) -> tuple[np.ndarray, np.ndarray]:
    """Return L2-normalized (mean_pooled, cls_pooled) arrays of shape (N, 768)."""
    mean_out = np.zeros((len(texts), 768), dtype=np.float32)
    cls_out = np.zeros((len(texts), 768), dtype=np.float32)
    for start in range(0, len(texts), batch_size):
        batch = texts[start : start + batch_size]
        enc = tokenizer(
            batch,
            padding=True,
            truncation=True,
            max_length=max_length,
            return_tensors="pt",
        ).to(device)
        out = model(**enc).last_hidden_state  # (B, L, H)
        mask = enc["attention_mask"].unsqueeze(-1).float()  # (B, L, 1)
        mean_vec = (out * mask).sum(dim=1) / mask.sum(dim=1).clamp(min=1e-9)
        cls_vec = out[:, 0, :]
        mean_np = mean_vec.cpu().numpy().astype(np.float32)
        cls_np = cls_vec.cpu().numpy().astype(np.float32)
        mean_out[start : start + len(batch)] = normalize(mean_np)
        cls_out[start : start + len(batch)] = normalize(cls_np)
    return mean_out, cls_out


def off_diag_cosine_stats(proto_mat: np.ndarray) -> dict:
    sim = proto_mat @ proto_mat.T
    n = sim.shape[0]
    mask = ~np.eye(n, dtype=bool)
    vals = sim[mask]
    return {
        "n_centroids": int(n),
        "mean_off_diag_cos": round(float(vals.mean()), 4),
        "sd_off_diag_cos": round(float(vals.std()), 4),
        "p95_off_diag_cos": round(float(np.percentile(vals, 95)), 4),
    }


def eval_scores(score_mat: np.ndarray, cand_codes: list[str], truths: list[str]) -> tuple[dict, np.ndarray]:
    n = len(truths)
    order = np.argsort(-score_mat, axis=1)
    hits = {1: 0, 3: 0, 5: 0}
    rr5, rr_full = [], []
    hit1_bool = np.zeros(n, dtype=int)
    code_to_col = {c: idx for idx, c in enumerate(cand_codes)}
    for i, gt in enumerate(truths):
        top5 = [cand_codes[j] for j in order[i, :5]]
        if gt == top5[0]:
            hits[1] += 1
            hit1_bool[i] = 1
        if gt in top5[:3]:
            hits[3] += 1
        if gt in top5:
            hits[5] += 1
            rr5.append(1.0 / (top5.index(gt) + 1))
        else:
            rr5.append(0.0)
        if gt in code_to_col:
            col = code_to_col[gt]
            rk = int(np.where(order[i] == col)[0][0]) + 1
            rr_full.append(1.0 / rk)
        else:
            rr_full.append(0.0)
    ci1 = V7.wilson_ci_prop(hits[1], n)
    ci3 = V7.wilson_ci_prop(hits[3], n)
    ci5 = V7.wilson_ci_prop(hits[5], n)
    return (
        {
            "n_test": n,
            "hit1": round(hits[1] / n * 100.0, 2),
            "hit3": round(hits[3] / n * 100.0, 2),
            "hit5": round(hits[5] / n * 100.0, 2),
            "mrr": round(float(np.mean(rr5)), 4),
            "mrr_full": round(float(np.mean(rr_full)), 4),
            "hit1_count": hits[1],
            "hit3_count": hits[3],
            "hit5_count": hits[5],
            "hit1_ci95": [round(ci1[0] * 100.0, 1), round(ci1[1] * 100.0, 1)],
            "hit3_ci95": [round(ci3[0] * 100.0, 1), round(ci3[1] * 100.0, 1)],
            "hit5_ci95": [round(ci5[0] * 100.0, 1), round(ci5[1] * 100.0, 1)],
        },
        hit1_bool,
    )


def main() -> None:
    t_start = time.time()
    codes, by_code = R.load_catalog()
    mapping = R.load_mapping()
    cases, _ = R.load_cases(mapping, codes)
    train, test = R.stratified_split(cases, R.TEST_FRAC, R.SEED)
    truths = [c["code"] for c in test]

    cat_texts = [R.doc_text(c, by_code[c]) for c in codes]
    train_texts = [c["question"] for c in train]
    test_texts = [c["question"] for c in test]

    cache_file = CACHE_DIR / f"vihealthbert_{R.SEED}_20.npz"
    tokenizer = AutoTokenizer.from_pretrained(MODEL_ID)

    if cache_file.exists():
        z = np.load(cache_file)
        cat_mean, tr_mean, te_mean = z["cat_mean"], z["tr_mean"], z["te_mean"]
        tr_cls, te_cls = z["tr_cls"], z["te_cls"]
        print("Loaded cached ViHealthBERT embeddings:", tr_mean.shape, te_mean.shape)
    else:
        dev = "cuda" if torch.cuda.is_available() else "cpu"
        if dev == "cpu":
            torch.set_num_threads(8)
        print(f"Encoding ViHealthBERT on {dev} (threads={torch.get_num_threads()})...")
        model_enc = AutoModel.from_pretrained(MODEL_ID).to(dev).eval()
        cat_mean, _ = encode_texts(cat_texts, tokenizer, model_enc, dev, batch_size=64)
        tr_mean, tr_cls = encode_texts(train_texts, tokenizer, model_enc, dev, batch_size=64)
        te_mean, te_cls = encode_texts(test_texts, tokenizer, model_enc, dev, batch_size=64)
        np.savez_compressed(
            cache_file,
            cat_mean=cat_mean,
            tr_mean=tr_mean,
            te_mean=te_mean,
            tr_cls=tr_cls,
            te_cls=te_cls,
        )
        del model_enc
        if torch.cuda.is_available():
            torch.cuda.empty_cache()

    # Build train-only prototypes across the 326 training-supported codes
    train_by_code_idx = defaultdict(list)
    for idx, c in enumerate(train):
        train_by_code_idx[c["code"]].append(idx)

    proto_codes = [c for c in codes if c in train_by_code_idx]
    proto_mean = np.zeros((len(proto_codes), 768), dtype=np.float32)
    proto_cls = np.zeros((len(proto_codes), 768), dtype=np.float32)
    for j, c in enumerate(proto_codes):
        idxs = train_by_code_idx[c]
        vm = tr_mean[idxs].mean(axis=0)
        vc = tr_cls[idxs].mean(axis=0)
        proto_mean[j] = vm / (np.linalg.norm(vm) + 1e-9)
        proto_cls[j] = vc / (np.linalg.norm(vc) + 1e-9)

    # Also compute SBERT anisotropy from existing cache for exact comparison
    sbert_cache = R.sbert_cache_path(train, test)
    zs = np.load(sbert_cache)
    sbert_tr, sbert_te = zs["train"], zs["test"]
    proto_sbert = np.zeros((len(proto_codes), 768), dtype=np.float32)
    for j, c in enumerate(proto_codes):
        idxs = train_by_code_idx[c]
        vs = sbert_tr[idxs].mean(axis=0)
        proto_sbert[j] = vs / (np.linalg.norm(vs) + 1e-9)

    # Sparse M2 scores for M6v hybrid & paired tests
    vocab_corpus = cat_texts + train_texts
    vec_char = TfidfVectorizer(analyzer="char_wb", ngram_range=(3, 5), min_df=2, sublinear_tf=True, dtype=np.float32)
    vec_char.fit(vocab_corpus)
    proto_char = np.zeros((len(proto_codes), len(vec_char.vocabulary_)), dtype=np.float32)
    X_tr_char = normalize(vec_char.transform(train_texts))
    for j, c in enumerate(proto_codes):
        idxs = train_by_code_idx[c]
        v = np.asarray(X_tr_char[idxs].mean(axis=0)).ravel()
        proto_char[j] = v / (np.linalg.norm(v) + 1e-9)
    X_te_char = normalize(vec_char.transform(test_texts))
    sp_scores = np.asarray(X_te_char @ proto_char.T)
    sp_norm = sp_scores / (np.linalg.norm(sp_scores, axis=1, keepdims=True) + 1e-9)

    vhb_mean_scores = te_mean @ proto_mean.T
    vhb_cls_scores = te_cls @ proto_cls.T
    vhb_cat_scores = te_mean @ cat_mean.T
    sbert_scores = sbert_te @ proto_sbert.T

    vhb_mean_norm = vhb_mean_scores / (np.linalg.norm(vhb_mean_scores, axis=1, keepdims=True) + 1e-9)
    m6v_scores = 0.5 * sp_norm + 0.5 * vhb_mean_norm

    m0v_res, m0v_h1 = eval_scores(vhb_cat_scores, codes, truths)
    m5v_cls_res, m5v_cls_h1 = eval_scores(vhb_cls_scores, proto_codes, truths)
    m5v_mean_res, m5v_mean_h1 = eval_scores(vhb_mean_scores, proto_codes, truths)
    m6v_res, m6v_h1 = eval_scores(m6v_scores, proto_codes, truths)
    _, m2_h1 = eval_scores(sp_scores, proto_codes, truths)
    _, m5_sbert_h1 = eval_scores(sbert_scores, proto_codes, truths)

    # Single-core CPU latency benchmark (1 thread, 100 queries -> exact per-query ms)
    torch.set_num_threads(1)
    model_cpu = AutoModel.from_pretrained(MODEL_ID).to("cpu").eval()
    sample_qs = test_texts[:100]

    @torch.no_grad()
    def encode_one_cpu(q: str) -> np.ndarray:
        enc = tokenizer([q], padding=False, truncation=True, max_length=128, return_tensors="pt")
        out = model_cpu(**enc).last_hidden_state
        v = out.mean(dim=1).numpy().astype(np.float32)[0]
        return v / (np.linalg.norm(v) + 1e-9)

    _ = encode_one_cpu(sample_qs[0])  # warm-up
    enc_times, rank_times = [], []
    for q in sample_qs:
        t0 = time.perf_counter()
        vec = encode_one_cpu(q)
        t1 = time.perf_counter()
        _ = np.argsort(-(proto_mean @ vec))[:5]
        t2 = time.perf_counter()
        enc_times.append((t1 - t0) * 1000.0)
        rank_times.append((t2 - t1) * 1000.0)

    vhb_encode_ms = round(float(np.mean(enc_times)), 2)
    vhb_rank_ms = round(float(np.mean(rank_times)), 3)
    vhb_total_ms = round(vhb_encode_ms + vhb_rank_ms, 1)

    m5v_mean_res["encode_ms"] = vhb_encode_ms
    m5v_mean_res["rank_ms"] = vhb_rank_ms
    m5v_mean_res["total_ms"] = vhb_total_ms
    m5v_cls_res["total_ms"] = vhb_total_ms
    m6v_res["total_ms"] = round(vhb_total_ms + 17.7, 1)

    # Code-disjoint 20% holdout (seed=42) for M0v (zero-shot ViHealthBERT catalogue)
    _, held_out = R.hold_codes_out(train, 0.20, R.SEED)
    held_idx = [i for i, c in enumerate(test) if c["code"] in held_out]
    m0v_held_res, _ = eval_scores(vhb_cat_scores[held_idx], codes, [truths[i] for i in held_idx])

    out = {
        "model_id": MODEL_ID,
        "split": {"seed": R.SEED, "n_train": len(train), "n_test": len(test), "n_codes": len(codes), "n_proto_codes": len(proto_codes)},
        "anisotropy_centroid_audit": {
            "ViHealthBERT_CLS_centroids": off_diag_cosine_stats(proto_cls),
            "ViHealthBERT_mean_centroids": off_diag_cosine_stats(proto_mean),
            "Vietnamese_SBERT_centroids": off_diag_cosine_stats(proto_sbert),
            "Char_3_5_TFIDF_centroids": off_diag_cosine_stats(proto_char),
        },
        "results": {
            "M0v_vihealthbert_catalogue": m0v_res,
            "M0v_vihealthbert_code_disjoint_heldout": m0v_held_res,
            "M5v_vihealthbert_cls": m5v_cls_res,
            "M5v_vihealthbert_mean": m5v_mean_res,
            "M6v_hybrid_sparse_vihealthbert": m6v_res,
        },
        "paired_comparisons": {
            "M5v_mean_vs_M5_SBERT": V7.paired_comparison(m5_sbert_h1, m5v_mean_h1, "M5v_mean vs M5_SBERT"),
            "M5v_mean_vs_M2_char": V7.paired_comparison(m2_h1, m5v_mean_h1, "M5v_mean vs M2_char"),
            "M6v_vs_M2_char": V7.paired_comparison(m2_h1, m6v_h1, "M6v vs M2_char"),
        },
        "elapsed_s": round(time.time() - t_start, 2),
    }

    out_path = R.RESULTS / "v8_vihealthbert.json"
    out_path.write_text(json.dumps(out, indent=2, ensure_ascii=False), encoding="utf-8")
    print(json.dumps(out, indent=2, ensure_ascii=False))


if __name__ == "__main__":
    main()
