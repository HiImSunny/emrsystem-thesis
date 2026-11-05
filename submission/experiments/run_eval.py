"""Reproducible ICD-10 retrieval evaluation for the EMR/RAG paper.

Everything here is fitted on the training split only (leakage-free) and every
number written to results/results.json can be regenerated with:

    python experiments/run_eval.py

Data:
  * experiments/data/ViMedical_Disease.csv  (PB3002/ViMedical_Disease, 12,060
    Vietnamese symptom narratives over 603 diseases)
  * src/EMRSystem.AI/research/icd_corpus_poc/disease_to_icd_dictionary.json
    (project disease -> ICD-10 code mapping, 553/603 diseases mapped)
  * src/EMRSystem.AI/data/icd10_catalog.json (2,050 distinct 3-character
    ICD-10 codes from Decision 4469/QD-BYT 2020)

Task: closed-vocabulary, open-catalogue retrieval. A patient narrative must be
mapped to the correct 3-character ICD-10 code out of the 2,050 codes in the
official catalogue. The *labels* seen in training are a fixed set of 327 codes
(closed vocabulary); the *candidate space* scored at query time is the whole
catalogue (open catalogue). With --holdout-codes the vocabulary is opened as
well, by removing a fraction of codes from training entirely.
"""

from __future__ import annotations

import argparse
import csv
import hashlib
import json
import platform
import random
import re
import time
from collections import Counter, defaultdict
from math import comb
from pathlib import Path

import numpy as np
import sklearn
from sklearn.decomposition import TruncatedSVD
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression
from sklearn.preprocessing import normalize

BASE = Path(__file__).resolve().parent
REPO = BASE.parent
AI = REPO / "src" / "EMRSystem.AI"
RESULTS = BASE / "results"
RESULTS.mkdir(exist_ok=True)

SEED = 42
TEST_FRAC = 0.20
NORMALIZE_CODE = re.compile(r"[^A-Z0-9]")


# --------------------------------------------------------------------------
# metrics
# --------------------------------------------------------------------------
def clean_code(code: str) -> str:
    """'A39.1†' -> 'A39' (3-character ICD-10 level)."""
    return NORMALIZE_CODE.sub("", code.upper())[:3]


def wilson_ci(k: int, n: int, z: float = 1.959963985) -> tuple[float, float]:
    if n == 0:
        return (0.0, 0.0)
    p = k / n
    denom = 1 + z * z / n
    centre = (p + z * z / (2 * n)) / denom
    half = z * np.sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / denom
    return (max(0.0, (centre - half) * 100), min(100.0, (centre + half) * 100))


def hit_metrics(ranked_codes: list[list[str]], truths: list[str]) -> dict:
    n = len(truths)
    hits = {1: 0, 3: 0, 5: 0}
    rr = []
    for cands, gt in zip(ranked_codes, truths):
        top5 = cands[:5]
        for k in (1, 3, 5):
            if gt in top5[:k]:
                hits[k] += 1
        rr.append(1.0 / (top5.index(gt) + 1) if gt in top5 else 0.0)
    out = {
        "n_test": n,
        "hit1": round(hits[1] / n * 100, 2),
        "hit3": round(hits[3] / n * 100, 2),
        "hit5": round(hits[5] / n * 100, 2),
        "mrr": round(float(np.mean(rr)), 4),
        "hit1_count": hits[1],
        "hit3_count": hits[3],
        "hit5_count": hits[5],
        "hit1_ci95": [round(v, 1) for v in wilson_ci(hits[1], n)],
        "hit3_ci95": [round(v, 1) for v in wilson_ci(hits[3], n)],
    }
    return out


def mcnemar_exact(a: list[bool], b: list[bool]) -> dict:
    """Two-sided exact McNemar test on paired binary outcomes."""
    b01 = sum(1 for x, y in zip(a, b) if x and not y)   # a right, b wrong
    b10 = sum(1 for x, y in zip(a, b) if y and not x)   # b right, a wrong
    n = b01 + b10
    if n == 0:
        return {"b_only": b01, "c_only": b10, "p_value": 1.0}
    k = max(b01, b10)
    p = min(1.0, 2 * sum(comb(n, i) for i in range(k, n + 1)) / 2 ** n)
    return {"b_only": b01, "c_only": b10, "p_value": round(p, 4)}


# --------------------------------------------------------------------------
# data
# --------------------------------------------------------------------------
def load_catalog() -> tuple[list[str], dict[str, dict]]:
    entries = json.loads((AI / "data" / "icd10_catalog.json").read_text("utf-8"))["entries"]
    by_code: dict[str, dict] = {}
    for e in entries:
        code = clean_code(e.get("type_code") or "")
        if len(code) != 3:
            continue
        d = by_code.setdefault(code, {"names": set(), "chapter_index": e.get("chapter_index"),
                                      "chapter_vi": e.get("chapter_name_vi", ""),
                                      "chapter_code": e.get("chapter_code", "")})
        for key in ("chapter_name_vi", "chapter_name_en", "main_group_name_vi",
                    "main_group_name_en", "sub_group_1_name_vi", "sub_group_2_name_vi",
                    "type_name_vi", "type_name_en", "disease_name_vi"):
            v = e.get(key)
            if v:
                d["names"].add(str(v).strip())
    codes = sorted(by_code)
    return codes, by_code


def load_mapping() -> dict[str, str]:
    raw = json.loads(
        (AI / "research" / "icd_corpus_poc" / "disease_to_icd_dictionary.json").read_text("utf-8")
    )["disease_to_icd"]
    return {k.strip(): clean_code(v) for k, v in raw.items()}


def dedupe_exact(cases: list[dict]) -> tuple[list[dict], dict]:
    """Drop narratives whose *exact* (whitespace-normalised) text repeats.

    Applied before the split, so a narrative can never appear in both halves.
    The first occurrence in corpus order is kept; the code of any dropped
    duplicate is recorded so that label conflicts are visible in the stats.
    """
    seen: dict[str, str] = {}
    unique: list[dict] = []
    dropped = conflicting = 0
    for c in cases:
        kept_code = seen.get(c["question"])
        if kept_code is not None:
            dropped += 1
            conflicting += int(kept_code != c["code"])
            continue
        seen[c["question"]] = c["code"]
        unique.append(c)
    return unique, {"rows_removed": dropped,
                    "dropped_duplicates_with_different_code": conflicting,
                    "narratives_after_dedupe": len(unique)}


def hold_codes_out(train: list[dict], frac: float, seed: int) -> tuple[list[dict], set[str]]:
    """Remove every training narrative of a random `frac` share of the codes.

    Those codes keep their catalogue entry (they remain rankable) but lose all
    training signal, which turns the closed-vocabulary setting into an open one.
    """
    rng = random.Random(seed)
    codes = sorted({c["code"] for c in train})
    n_hold = max(1, int(round(len(codes) * frac)))
    held = set(rng.sample(codes, n_hold))
    kept = [c for c in train if c["code"] not in held]
    return kept, held


def sbert_cache_path(train: list[dict], test: list[dict]) -> Path:
    """Cache key covers the exact text lists, so a stale split cannot be reused."""
    digest = hashlib.sha256(
        "\n".join(c["question"] for c in train + test).encode("utf-8")
    ).hexdigest()[:12]
    return BASE / "cache" / f"sbert_{SEED}_{int(TEST_FRAC * 100)}_{digest}.npz"


def load_cases(mapping: dict[str, str], codes: list[str]) -> tuple[list[dict], dict]:
    code_set = set(codes)
    rows = list(csv.DictReader((BASE / "data" / "ViMedical_Disease.csv").open(encoding="utf-8")))
    cases, dropped_unmapped, dropped_bad_code = [], 0, 0
    for r in rows:
        disease = (r.get("Disease") or "").strip()
        question = (r.get("Question") or "").strip()
        if not disease or not question:
            continue
        code = mapping.get(disease)
        if code is None:
            dropped_unmapped += 1
            continue
        if code not in code_set:
            dropped_bad_code += 1
            continue
        cases.append({"disease": disease, "question": " ".join(question.split()), "code": code})
    cases, dedupe = dedupe_exact(cases)
    stats = {
        "rows_in_csv": len(rows),
        "cases_kept": len(cases),
        "dropped_disease_not_mapped": dropped_unmapped,
        "dropped_code_not_in_catalog": dropped_bad_code,
        "distinct_diseases_kept": len({c["disease"] for c in cases}),
        "distinct_codes_kept": len({c["code"] for c in cases}),
        "dedupe": dedupe,
    }
    return cases, stats


def stratified_split(cases: list[dict], frac: float, seed: int) -> tuple[list[dict], list[dict]]:
    rng = random.Random(seed)
    by_disease = defaultdict(list)
    for c in cases:
        by_disease[c["disease"]].append(c)
    train, test = [], []
    for disease in sorted(by_disease):
        group = by_disease[disease]
        rng.shuffle(group)
        n_test = max(1, int(round(len(group) * frac)))
        test.extend(group[:n_test])
        train.extend(group[n_test:])
    train.sort(key=lambda c: (c["code"], c["disease"], c["question"]))
    test.sort(key=lambda c: (c["code"], c["disease"], c["question"]))
    return train, test


# --------------------------------------------------------------------------
# retrievers
# --------------------------------------------------------------------------
def doc_text(code: str, meta: dict) -> str:
    return f"{code} " + " ; ".join(sorted(meta["names"]))


def topk_from_scores(scores: np.ndarray, codes: list[str], k: int,
                     allowed: set[str] | None = None) -> list[str]:
    idx = np.argsort(-scores)
    out: list[str] = []
    for i in idx:
        c = codes[i]
        if allowed is not None and c not in allowed:
            continue
        out.append(c)
        if len(out) == k:
            break
    return out


def evaluate_ranker(name: str, rank_fn, test: list[dict], k_max: int = 5) -> tuple[dict, list[list[str]]]:
    """Metrics only; latency is benchmarked separately on a warm cache."""
    truths = [c["code"] for c in test]
    ranked = [rank_fn(c["question"])[:k_max] for c in test]
    metrics = hit_metrics(ranked, truths)
    metrics["method"] = name
    return metrics, ranked


def bench_latency(rank_fn, test: list[dict], n: int = 300, repeats: int = 3) -> dict:
    queries = [c["question"] for c in test[:n]]
    rank_fn(queries[0])  # warm
    lat = []
    for _ in range(repeats):
        for q in queries:
            t0 = time.perf_counter()
            rank_fn(q)
            lat.append((time.perf_counter() - t0) * 1000)
    lat_arr = np.asarray(lat)
    return {"rank_ms_mean": round(float(lat_arr.mean()), 3),
            "rank_ms_p50": round(float(np.percentile(lat_arr, 50)), 3),
            "rank_ms_p95": round(float(np.percentile(lat_arr, 95)), 3),
            "n_queries": len(lat)}


def main() -> None:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--holdout-codes", type=float, default=0.0,
                    help="fraction of ICD-10 codes removed entirely from training")
    ap.add_argument("--out", default="results.json", help="results file name")
    ap.add_argument("--prefix", default="", help="prefix for per-case csv files")
    args = ap.parse_args()

    codes, by_code = load_catalog()
    mapping = load_mapping()
    cases, load_stats = load_cases(mapping, codes)
    train, test = stratified_split(cases, TEST_FRAC, SEED)

    held_out: set[str] = set()
    if args.holdout_codes > 0:
        train, held_out = hold_codes_out(train, args.holdout_codes, SEED)

    train_codes = {c["code"] for c in train}
    test_seen = [c for c in test if c["code"] in train_codes]
    print(f"train={len(train)} test={len(test)} codes_in_catalog={len(codes)} "
          f"test_with_train_prototype={len(test_seen)} held_out_codes={len(held_out)}")
    print(f"dedupe: {load_stats['dedupe']}")

    # ---- vector space: fitted on catalogue documents + training questions only
    vocab_corpus = [doc_text(c, by_code[c]) for c in codes] + [c["question"] for c in train]
    vectorizer = TfidfVectorizer(analyzer="char_wb", ngram_range=(3, 5),
                                 min_df=2, sublinear_tf=True, dtype=np.float32)
    vectorizer.fit(vocab_corpus)

    # M0: official label index (no training data)
    doc_matrix = normalize(vectorizer.transform([doc_text(c, by_code[c]) for c in codes]))
    # M1: label index enriched with training disease names mapped to each code
    names_by_code = defaultdict(set)
    for c in train:
        names_by_code[c["code"]].add(c["disease"])
    enriched = [doc_text(c, by_code[c]) + " ; " + " ; ".join(sorted(names_by_code.get(c, set())))
                for c in codes]
    enriched_matrix = normalize(vectorizer.transform(enriched))
    # M2: prototype centroids over training questions (train-only)
    train_by_code = defaultdict(list)
    for c in train:
        train_by_code[c["code"]].append(c["question"])
    protos = np.zeros((len(codes), doc_matrix.shape[1]), dtype=np.float32)
    proto_rows = []
    for i, code in enumerate(codes):
        rows = train_by_code.get(code, [])
        if not rows:
            continue
        v = normalize(vectorizer.transform(rows)).mean(axis=0)
        protos[i] = np.asarray(v).ravel()
        proto_rows.append(i)
    protos = normalize(protos)
    proto_codes = [codes[i] for i in proto_rows]
    proto_matrix = protos[proto_rows]

    # M3: dense LSA space (256-d) over the enriched documents + prototypes
    svd = TruncatedSVD(n_components=256, random_state=SEED)
    svd.fit(enriched_matrix)
    dense_docs = normalize(svd.transform(enriched_matrix))
    proto_dense = np.zeros_like(dense_docs)
    for i, code in enumerate(codes):
        rows = train_by_code.get(code, [])
        if not rows:
            continue
        proto_dense[i] = np.asarray(normalize(svd.transform(vectorizer.transform(rows))).mean(axis=0)).ravel()
    proto_dense = normalize(proto_dense[proto_rows])

    # M5/M6: dense semantic prototypes (Vietnamese Sentence-BERT), optional
    dense_zoo: dict[str, object] = {}
    try:
        import os

        os.environ.setdefault("TOKENIZERS_PARALLELISM", "false")
        from sentence_transformers import SentenceTransformer

        cache_dir = BASE / "cache"
        cache_dir.mkdir(exist_ok=True)
        cache_file = sbert_cache_path(train, test)
        model_name = "keepitreal/vietnamese-sbert"
        if cache_file.exists():
            z = np.load(cache_file)
            if z["train_dim"] == 768:
                train_emb, test_emb = z["train"], z["test"]
            else:
                raise ValueError("stale cache")
        else:
            enc = SentenceTransformer(model_name, device="cpu")
            enc.max_seq_length = 128
            train_emb = enc.encode([c["question"] for c in train], batch_size=32,
                                   normalize_embeddings=True, show_progress_bar=False)
            test_emb = enc.encode([c["question"] for c in test], batch_size=32,
                                  normalize_embeddings=True, show_progress_bar=False)
            np.savez(cache_file, train=train_emb, test=test_emb,
                     train_dim=np.array(train_emb.shape[1]))
        dense_zoo[model_name] = (train_emb, test_emb)
        print(f"dense embeddings ready: {train_emb.shape} / {test_emb.shape}")
    except Exception as exc:  # pragma: no cover - optional dependency
        print("dense encoder unavailable:", type(exc).__name__, str(exc)[:160])

    dense_train = dense_test = None
    if dense_zoo:
        dense_train, dense_test = dense_zoo["keepitreal/vietnamese-sbert"]
    emb_by_code = defaultdict(list)
    if dense_train is not None:
        for c, e in zip(train, dense_train):
            emb_by_code[c["code"]].append(e)
    dense_proto = np.zeros((len(proto_rows), 768), dtype=np.float32)
    for j, i in enumerate(proto_rows):
        code = codes[i]
        v = np.asarray(emb_by_code.get(code, []))
        if v.size:
            v = v.mean(axis=0)
            dense_proto[j] = v / (np.linalg.norm(v) + 1e-9)

    test_emb_map = {}
    if dense_test is not None:
        test_emb_map = {c["question"]: e for c, e in zip(test, dense_test)}

    def dense_scores(q: str) -> np.ndarray | None:
        e = test_emb_map.get(q)
        if e is None:
            return None
        return dense_proto @ e

    def rank_dense_proto(q: str) -> list[str]:
        d = dense_scores(q)
        if d is None:
            return []
        return topk_from_scores(d, proto_codes, 5)

    def rank_hybrid(q: str) -> list[str]:
        sp = scores(q, proto_matrix)
        sp = sp / (np.linalg.norm(sp) + 1e-9)
        dn = dense_scores(q)
        if dn is None:
            return []
        dn = dn / (np.linalg.norm(dn) + 1e-9)
        return topk_from_scores(0.5 * sp + 0.5 * dn, proto_codes, 5)

    # M4: chapter routing cascade (supervised router -> prototype retrieval inside chapter)
    chapters = sorted({by_code[c]["chapter_index"] for c in codes if by_code[c].get("chapter_index")})
    codes_by_chapter = defaultdict(set)
    for c in codes:
        codes_by_chapter[by_code[c]["chapter_index"]].add(c)
    router = LogisticRegression(max_iter=2000, C=4.0, random_state=SEED)
    Xtr = vectorizer.transform([c["question"] for c in train])
    ytr = [by_code[c["code"]]["chapter_index"] for c in train]
    router.fit(Xtr, ytr)

    def scores(q: str, matrix) -> np.ndarray:
        s = qvec(q) @ matrix.T
        return s.toarray().ravel() if hasattr(s, "toarray") else np.asarray(s).ravel()

    cache: dict[str, np.ndarray] = {}

    def qvec(q: str) -> np.ndarray:
        v = cache.get(q)
        if v is None:
            v = normalize(vectorizer.transform([q]))
            cache[q] = v
        return v

    def rank_label(q: str) -> list[str]:
        return topk_from_scores(scores(q, doc_matrix), codes, 5)

    def rank_enriched(q: str) -> list[str]:
        return topk_from_scores(scores(q, enriched_matrix), codes, 5)

    def rank_proto(q: str) -> list[str]:
        return topk_from_scores(scores(q, proto_matrix), proto_codes, 5)

    def rank_dense(q: str) -> list[str]:
        d = svd.transform(qvec(q))
        d = np.asarray(normalize(d)).ravel()
        return topk_from_scores(proto_dense @ d, proto_codes, 5)

    def rank_cascade(q: str) -> list[str]:
        probs = router.predict_proba(qvec(q))[0]
        order = np.argsort(-probs)
        sc = scores(q, proto_matrix)
        merged: list[str] = []
        for cls in order[:3]:  # top-3 chapters, best first
            chapter = router.classes_[cls]
            allowed = codes_by_chapter[chapter]
            merged.extend(topk_from_scores(sc, proto_codes, 5, allowed=allowed))
        dedup, seen = [], set()
        for c in merged:
            if c not in seen:
                seen.add(c)
                dedup.append(c)
        return dedup

    methods = {"M0_official_label": rank_label, "M1_enriched_label": rank_enriched,
               "M2_prototype_sparse": rank_proto, "M3_prototype_lsa256": rank_dense,
               "M4_chapter_cascade": rank_cascade}
    if dense_zoo:
        methods["M5_prototype_sbert"] = rank_dense_proto
        methods["M6_hybrid_sparse_sbert"] = rank_hybrid

    all_metrics, ranked_by_method, per_case_bools = {}, {}, {}
    for name, fn in methods.items():
        m, ranked = evaluate_ranker(name, fn, test)
        all_metrics[name] = m
        ranked_by_method[name] = ranked
        per_case_bools[name] = [test[i]["code"] in ranked[i][:1] for i in range(len(test))]
        print(f"{name:<24} Hit@1={m['hit1']:>6.2f}%  Hit@3={m['hit3']:>6.2f}%  "
              f"Hit@5={m['hit5']:>6.2f}%  MRR={m['mrr']:.4f}  CI={m['hit1_ci95']}")

    # ---- latency: (a) query encoding, measured on held-out queries
    enc_queries = [c["question"] for c in test[:200]]
    t0 = time.perf_counter()
    for q in enc_queries:
        vectorizer.transform([q])
    tfidf_encode_ms = round((time.perf_counter() - t0) / len(enc_queries) * 1000, 3)
    sbert_encode_ms = None
    if dense_test is not None:
        from sentence_transformers import SentenceTransformer
        enc = SentenceTransformer("keepitreal/vietnamese-sbert", device="cpu")
        t0 = time.perf_counter()
        enc.encode(enc_queries, batch_size=1, normalize_embeddings=True, show_progress_bar=False)
        sbert_encode_ms = round((time.perf_counter() - t0) / len(enc_queries) * 1000, 3)
        del enc
    # ---- latency: (b) ranking given a precomputed query representation
    for name, fn in methods.items():
        all_metrics[name].update(bench_latency(fn, test))
        all_metrics[name]["encode_ms"] = (sbert_encode_ms
                                          if name in ("M5_prototype_sbert", "M6_hybrid_sparse_sbert")
                                          else tfidf_encode_ms)
        all_metrics[name]["total_ms"] = round(
            all_metrics[name]["rank_ms_mean"] + all_metrics[name]["encode_ms"], 3)
        print(f"{name:<24} rank={all_metrics[name]['rank_ms_mean']:.2f}ms "
              f"+ encode={all_metrics[name]['encode_ms']:.2f}ms "
              f"= {all_metrics[name]['total_ms']:.2f}ms")

    # ---- router quality on the test split
    Xte = vectorizer.transform([c["question"] for c in test])
    yte = [by_code[c["code"]]["chapter_index"] for c in test]
    pred = router.predict(Xte)
    router_acc = float(np.mean([p == t for p, t in zip(pred, yte)])) * 100
    chapter_sizes = Counter(by_code[c["code"]]["chapter_index"] for c in test)

    # ---- paired significance tests on Hit@1 (real per-case outcomes M2 vs M4)
    def _sig(a: str, b: str) -> dict:
        return mcnemar_exact(per_case_bools[a], per_case_bools[b])

    sig = {"M0_vs_M2": _sig("M0_official_label", "M2_prototype_sparse"),
           "M2_vs_M4": _sig("M2_prototype_sparse", "M4_chapter_cascade")}
    if "M6_hybrid_sparse_sbert" in per_case_bools:
        sig["M2_vs_M6"] = _sig("M2_prototype_sparse", "M6_hybrid_sparse_sbert")
        sig["M2_vs_M5"] = _sig("M2_prototype_sparse", "M5_prototype_sbert")

    # ---- per-chapter Hit@1 (where does open-set retrieval hold up?)
    per_chapter = defaultdict(lambda: {"n_cases": 0, "hit1_M2": 0, "hit1_M4": 0})
    for i, c in enumerate(test):
        ch = by_code[c["code"]]["chapter_index"]
        per_chapter[ch]["n_cases"] += 1
        per_chapter[ch]["hit1_M2"] += int(per_case_bools["M2_prototype_sparse"][i])
        per_chapter[ch]["hit1_M4"] += int(per_case_bools["M4_chapter_cascade"][i])
    chapter_out = {
        ch: {
            "chapter_name_vi": next((by_code[c]["chapter_vi"] for c in codes
                                     if by_code[c]["chapter_index"] == ch), ""),
            "n_cases": v["n_cases"],
            "hit1_M2": round(v["hit1_M2"] / v["n_cases"] * 100, 2),
            "hit1_M4": round(v["hit1_M4"] / v["n_cases"] * 100, 2),
        }
        for ch, v in sorted(per_chapter.items(), key=lambda kv: -kv[1]["n_cases"])
    }

    # ---- subset where the ground-truth code was seen during training
    seen_idx = [i for i, c in enumerate(test) if c["code"] in train_codes]
    subset = {}
    for name in methods:
        ranked = [ranked_by_method[name][i] for i in seen_idx]
        subset[name] = hit_metrics(ranked, [test[i]["code"] for i in seen_idx])

    # ---- subset whose code was removed from training entirely (code-disjoint)
    hold_idx = [i for i, c in enumerate(test) if c["code"] in held_out]
    hold_subset = {}
    if hold_idx:
        for name in methods:
            ranked = [ranked_by_method[name][i] for i in hold_idx]
            hold_subset[name] = hit_metrics(ranked, [test[i]["code"] for i in hold_idx])
        print("== code-disjoint != ", len(hold_idx), "cases;",
              {k: v["hit1"] for k, v in hold_subset.items()})

    # ---- write artefacts
    for name, ranked in ranked_by_method.items():
        with (RESULTS / f"{args.prefix}per_case_{name}.csv").open("w", newline="", encoding="utf-8") as f:
            w = csv.writer(f)
            w.writerow(["case_id", "disease", "ground_truth_code", "pred_top1", "pred_top3",
                        "pred_top5", "hit1", "hit3", "hit5"])
            for i, c in enumerate(test):
                r = ranked[i]
                w.writerow([i, c["disease"], c["code"], r[0] if r else "",
                            "|".join(r[:3]), "|".join(r[:5]),
                            int(c["code"] in r[:1]), int(c["code"] in r[:3]),
                            int(c["code"] in r[:5])])

    split_hash = hashlib.sha256(
        json.dumps([[c["question"], c["code"]] for c in test], ensure_ascii=False).encode()
    ).hexdigest()[:16]

    results = {
        "experiment": "ICD-10 closed-vocabulary, open-catalogue retrieval from Vietnamese symptom narratives",
        "timestamp_utc": time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime()),
        "environment": {"python": platform.python_version(), "numpy": np.__version__,
                        "scikit_learn": sklearn.__version__},
        "seed": SEED,
        "test_fraction": TEST_FRAC,
        "catalog": {"entries": len(json.loads((AI / 'data' / 'icd10_catalog.json').read_text('utf-8'))['entries']),
                    "distinct_3char_codes": len(codes),
                    "source": "Quyet dinh 4469/QD-BYT 2020"},
        "dataset": {"name": "PB3002/ViMedical_Disease", "load_stats": load_stats,
                    "n_train": len(train), "n_test": len(test),
                    "n_test_with_train_prototype": len(test_seen),
                    "split_sha256_16": split_hash},
        "code_disjoint": {
            "holdout_fraction": args.holdout_codes,
            "codes_held_out": len(held_out),
            "train_codes_after_holdout": len(train_codes),
            "test_cases_with_held_out_code": len(hold_idx),
            "share_test_cases_with_held_out_code": round(len(hold_idx) / len(test) * 100, 2),
            "results_on_held_out_subset": hold_subset,
        },
        "chapter_router": {"model": "TF-IDF char_wb(3,5) + LogisticRegression(C=4)",
                           "accuracy_pct": round(router_acc, 2),
                           "n_chapters": len(chapters),
                           "test_chapter_support": dict(sorted(chapter_sizes.items()))},
        "main_results": all_metrics,
        "results_on_seen_code_subset": subset,
        "significance": sig,
        "hit1_by_icd_chapter": chapter_out,
    }
    (RESULTS / args.out).write_text(json.dumps(results, indent=2, ensure_ascii=False), "utf-8")
    (RESULTS / "dataset_split_stats.json").write_text(
        json.dumps({"load": load_stats, "n_train": len(train), "n_test": len(test)}, indent=2), "utf-8")
    if not args.prefix:
        with (BASE / "data" / "eval_cases_train.jsonl").open("w", encoding="utf-8") as f:
            for c in train:
                f.write(json.dumps(c, ensure_ascii=False) + "\n")
        with (BASE / "data" / "eval_cases_test.jsonl").open("w", encoding="utf-8") as f:
            for c in test:
                f.write(json.dumps(c, ensure_ascii=False) + "\n")

    print("\n== router ==", round(router_acc, 2), "% over", len(chapters), "chapters")
    print("== chapters ==", {k: (v["n_cases"], v["hit1_M2"]) for k, v in list(chapter_out.items())[:6]})
    print("== significance ==", json.dumps({k: {kk: (vv if not isinstance(vv, float) else round(vv, 4)) for kk, vv in v.items()} for k, v in sig.items()}, default=str))
    print("== seen-subset Hit@1 ==", {k: v["hit1"] for k, v in subset.items()})
    print(f"\nwrote {RESULTS/args.out}")


if __name__ == "__main__":
    main()
