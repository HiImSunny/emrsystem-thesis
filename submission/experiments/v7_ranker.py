"""v7: Fixed 10-feature gradient-boosted ranker over OOF candidate lists.

Fixes both defects in v5_ranker.py:
1. Indexing bug (v5_ranker.py:259,273): stores global training indices `held_idx[keep]`
   directly as `qid` so the 80/20 code-grouped split genuinely partitions by gold code.
2. Feature parity: includes `K_sbert` and `P_sbert` alongside `P_char`, `P_word`,
   `K_char`, `NB_char`, `NB_word`, `CH`, `prior`, `rank` (10 features total) for a
   fair comparison against the 4-scorer M7 fusion.
3. Leak-free OOF vectorizers: fits `vec_c` and `vec_w` on `catalogue + src` inside
   each OOF fold, and on `catalogue + train` for final test scoring.
4. Clearly labels the validation partition as a 20% code-grouped holdout and runs
   exact paired McNemar + Newcombe delta CI against M7 fusion on test.

Outputs: experiments/results/v7_ranker.json
"""

from __future__ import annotations

import os

os.environ.setdefault("OMP_NUM_THREADS", "1")
os.environ.setdefault("OPENBLAS_NUM_THREADS", "1")
os.environ.setdefault("MKL_NUM_THREADS", "1")

import json
import time
from collections import defaultdict
from pathlib import Path

import numpy as np
from sklearn.ensemble import HistGradientBoostingClassifier
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.model_selection import StratifiedKFold
from sklearn.naive_bayes import ComplementNB
from sklearn.preprocessing import normalize

import improve as I
import run_eval as R
from v7_remediation_eval import paired_comparison, score_metrics_from_matrix

SEED_FOLDS = 7
SEED_SPLIT = 13
N_FOLDS = 5
N_CAND = 100
WEIGHTS = json.loads((Path(__file__).resolve().parent / "results" / "improvement.json").read_text("utf-8"))["tuned"]["weights"]
FEATS = ["P_char", "P_word", "K_char", "K_sbert", "P_sbert", "NB_char", "NB_word", "CH", "prior", "rank"]


def fuse(f: dict) -> np.ndarray:
    S = None
    for name, w in WEIGHTS.items():
        if name not in f:
            continue
        S = w * I.zscore_rows(f[name]) if S is None else S + w * I.zscore_rows(f[name])
    return S


def build_models(source_cases, codes, code_idx, vec_c, vec_w, emb=None, src_rows=None):
    n_codes = len(codes)
    per = defaultdict(list)
    for c in source_cases:
        per[c["code"]].append(c["question"])

    P = {}
    for name, vec in (("char", vec_c), ("word", vec_w)):
        M = np.zeros((n_codes, len(vec.vocabulary_)), dtype=np.float32)
        for code, qs in per.items():
            M[code_idx[code]] = np.asarray(normalize(vec.transform(qs)).mean(axis=0)).ravel()
        P[name] = normalize(M)

    src_text = [c["question"] for c in source_cases]
    src_codes = np.array([code_idx[c["code"]] for c in source_cases])
    nb = {}
    for name, vec in (("char", vec_c), ("word", vec_w)):
        nb[name] = ComplementNB(alpha=1.0).fit(vec.transform(src_text), src_codes)

    if emb is not None:
        E = emb[src_rows]
        M = np.zeros((n_codes, E.shape[1]), dtype=np.float32)
        np.add.at(M, src_codes, E)
        P["sbert"] = normalize(M / np.maximum(np.bincount(src_codes, minlength=n_codes), 1)[:, None])

    return {
        "P": P,
        "emb": emb,
        "src_rows": src_rows,
        "src_text": src_text,
        "src_codes": src_codes,
        "nb": nb,
        "src_vec": {
            "char": normalize(vec_c.transform(src_text)),
            "word": normalize(vec_w.transform(src_text)),
        },
        "freq": np.array([len(per.get(c, [])) for c in codes], dtype=np.float32),
    }


def features_for(rows, models, codes, code_idx, vec_c, vec_w, emb_rows=None):
    q_c = normalize(vec_c.transform([c["question"] for c in rows]))
    q_w = normalize(vec_w.transform([c["question"] for c in rows]))
    f = {
        "P_char": np.asarray(q_c @ models["P"]["char"].T, dtype=np.float32),
        "P_word": np.asarray(q_w @ models["P"]["word"].T, dtype=np.float32),
        "K_char": I.max_per_code(
            (q_c @ models["src_vec"]["char"].T).toarray().astype(np.float32),
            models["src_codes"],
            len(codes),
        ),
    }
    for name, q in (("char", q_c), ("word", q_w)):
        m = models["nb"][name]
        jl = np.asarray(m._joint_log_likelihood(q), dtype=np.float32)
        full = np.full((jl.shape[0], len(codes)), -1e9, dtype=np.float32)
        full[:, np.asarray(m.classes_)] = jl
        f[f"NB_{name}"] = full

    chapters = sorted({c[0] for c in codes})
    ch_pos = {ch: i for i, ch in enumerate(chapters)}
    code_chapter = np.array([ch_pos[c[0]] for c in codes])
    ind = np.zeros((len(codes), len(chapters)), dtype=np.float32)
    ind[np.arange(len(codes)), code_chapter] = 1.0
    ch_score = f["P_char"] @ ind
    ch_score -= ch_score.max(axis=1, keepdims=True)
    ch_prob = np.exp(ch_score)
    ch_prob /= ch_prob.sum(axis=1, keepdims=True)
    f["CH"] = np.log(ch_prob[:, code_chapter] + 1e-9)
    f["prior"] = np.tile(np.log(models["freq"] + 1.0), (len(rows), 1))

    if "sbert" in models["P"] and emb_rows is not None:
        emb = models["emb"]
        f["P_sbert"] = np.asarray(emb_rows @ models["P"]["sbert"].T, dtype=np.float32)
        sims = np.asarray(emb_rows @ emb[models["src_rows"]].T, dtype=np.float32)
        f["K_sbert"] = I.max_per_code(sims, models["src_codes"], len(codes))
    return f


def stack_features(F, cand, feat_names):
    n, k = cand.shape
    cols = []
    for name in feat_names:
        if name == "rank":
            cols.append(np.tile(np.arange(k, dtype=np.float32), (n, 1)))
        elif F[name].ndim == 1:
            cols.append(np.repeat(F[name][:, None], k, axis=1))
        else:
            cols.append(np.take_along_axis(F[name], cand, axis=1))
    return np.stack(cols, axis=2).reshape(n * k, len(feat_names))


def top_k(S, k):
    return np.argsort(-S, axis=1)[:, :k]


def rerank(F, S, cand, model):
    prob = model.predict_proba(stack_features(F, cand, FEATS))[:, 1].reshape(cand.shape)
    order = np.argsort(-prob, axis=1)
    ranked = np.take_along_axis(cand, order, axis=1)
    n, _ = cand.shape
    mask = np.zeros(S.shape, dtype=bool)
    np.put_along_axis(mask, cand, True, axis=1)
    tail = np.argsort(-(S + 1e4 * mask), axis=1)
    out = np.concatenate([ranked, tail], axis=1)
    uniq = []
    for i in range(n):
        seen = set()
        row = []
        for c in out[i]:
            ci = int(c)
            if ci in seen:
                continue
            seen.add(ci)
            row.append(ci)
            if len(row) == S.shape[1]:
                break
        uniq.append(row)
    return np.array(uniq)


def main() -> None:
    t0 = time.time()
    codes, by_code = R.load_catalog()
    mapping = R.load_mapping()
    cases, _ = R.load_cases(mapping, codes)
    train, test = R.stratified_split(cases, R.TEST_FRAC, R.SEED)
    code_idx = {c: i for i, c in enumerate(codes)}
    cat_docs = [R.doc_text(c, by_code[c]) for c in codes]

    cache = R.sbert_cache_path(train, test)
    if not cache.exists():
        raise SystemExit("SBERT cache missing")
    z = np.load(cache)
    emb_train, emb_test = z["train"], z["test"]

    gold_train = np.array([code_idx[c["code"]] for c in train])
    gold_test = np.array([code_idx[c["code"]] for c in test])

    # ---------------- OOF candidates over training split (global query IDs)
    Xs, ys, qid = [], [], []
    qlist, flist = [], []
    n_gold_missing = 0
    folds = list(
        StratifiedKFold(n_splits=N_FOLDS, shuffle=True, random_state=SEED_FOLDS).split(train, gold_train)
    )
    for fi, (src_idx, held_idx) in enumerate(folds):
        src = [train[i] for i in src_idx]
        rows = [train[i] for i in held_idx]
        vocab_fold = cat_docs + [c["question"] for c in src]
        vec_c = TfidfVectorizer(
            analyzer="char_wb", ngram_range=(3, 5), min_df=2, sublinear_tf=True, dtype=np.float32
        ).fit(vocab_fold)
        vec_w = TfidfVectorizer(
            analyzer="word", ngram_range=(1, 2), min_df=2, sublinear_tf=True, dtype=np.float32
        ).fit(vocab_fold)

        models = build_models(src, codes, code_idx, vec_c, vec_w, emb=emb_train, src_rows=np.asarray(src_idx))
        F = features_for(rows, models, codes, code_idx, vec_c, vec_w, emb_rows=emb_train[np.asarray(held_idx)])
        F["fusion"] = fuse(F)
        cand = top_k(F["fusion"], N_CAND)
        g = gold_train[held_idx]
        in_list = (cand == g[:, None]).any(axis=1)
        n_gold_missing += int((~in_list).sum())
        keep = in_list
        Fk = {name: v[keep] for name, v in F.items()}
        X_f = stack_features(Fk, cand[keep], FEATS)
        y_f = (cand[keep] == g[keep, None]).reshape(-1)
        global_q = np.asarray(held_idx)[keep]  # GLOBAL indices into `train` (fix for v5_ranker bug)
        frank = np.argmax(cand[keep] == g[keep, None], axis=1)

        Xs.append(X_f)
        ys.append(y_f)
        qlist.append(global_q)
        flist.append(frank)
        qid.append(np.repeat(global_q, N_CAND))
        print(f"fold {fi}: src={len(src)} held={len(rows)} in-list={in_list.mean()*100:.1f}% rows={len(y_f)}")

    X = np.concatenate(Xs)
    y = np.concatenate(ys)
    qid = np.concatenate(qid)

    # ---------------- True 80/20 code-grouped holdout over OOF queries
    rng = np.random.default_rng(SEED_SPLIT)
    unique_codes = np.unique(gold_train)
    perm = rng.permutation(unique_codes)
    n_a = int(0.8 * len(perm))
    codes_A = set(perm[:n_a].tolist())
    codes_B = set(perm[n_a:].tolist())
    assert codes_A.isdisjoint(codes_B)

    in_A = np.isin(gold_train[qid], list(codes_A))
    in_B = np.isin(gold_train[qid], list(codes_B))
    assert np.array_equal(in_A, ~in_B)

    tr_rows, va_rows = in_A, in_B
    frank_of = dict(zip(np.concatenate(qlist).tolist(), np.concatenate(flist).tolist()))
    q_va_uniq = np.unique(qid[va_rows])
    assert all(int(gold_train[q]) in codes_B for q in q_va_uniq)
    print(f"Code-grouped 80/20 split: codes_A={len(codes_A)} ({int(tr_rows.sum()//N_CAND)} queries), codes_B={len(codes_B)} ({len(q_va_uniq)} queries)")

    best = None
    variant_grid = []
    for depth, leaves in ((2, 15), (3, 31), (None, 31)):
        m = HistGradientBoostingClassifier(
            max_iter=300,
            learning_rate=0.08,
            max_leaf_nodes=leaves,
            max_depth=depth,
            min_samples_leaf=40,
            l2_regularization=1.0,
            early_stopping=False,
            random_state=0,
        ).fit(X[tr_rows], y[tr_rows])
        prob = m.predict_proba(X[va_rows])[:, 1]
        q = qid[va_rows]
        order = np.argsort(q, kind="stable")
        qs, ps, y_ord = q[order], prob[order], y[va_rows][order]
        _, starts = np.unique(qs, return_index=True)
        ends = list(starts[1:]) + [len(qs)]
        fmt = {k: 0 for k in (1, 3, 5)}
        for s, e in zip(starts, ends):
            seg, segy = ps[s:e], y_ord[s:e]
            top = np.argsort(-seg)[:5]
            fmt[1] += int(segy[top[0]] == 1)
            fmt[3] += int(segy[top[:3]].any())
            fmt[5] += int(segy[top[:5]].any())
        n_q = len(starts)
        scores = {f"hit{k}": round(v / n_q * 100.0, 2) for k, v in fmt.items()}
        variant_grid.append({"depth": depth, "leaves": leaves, **scores})
        print(f"  depth={depth} leaves={leaves}: holdout20_hit1={scores['hit1']} hit3={scores['hit3']}")
        if best is None or scores["hit1"] > best[0]["hit1"]:
            best = (scores, {"depth": depth, "leaves": leaves})

    fr = np.array([frank_of[int(q)] for q in q_va_uniq])
    fusion_holdout = {
        "hit1": round(float((fr == 0).mean() * 100.0), 2),
        "hit3": round(float((fr < 3).mean() * 100.0), 2),
        "hit5": round(float((fr < 5).mean() * 100.0), 2),
        "n_queries": int(len(fr)),
    }
    print(f"  20% code-grouped holdout fusion baseline: {fusion_holdout}")

    # ---------------- Full OOF refit -> Test split (models fitted on full train)
    vocab_full = cat_docs + [c["question"] for c in train]
    vec_c_full = TfidfVectorizer(
        analyzer="char_wb", ngram_range=(3, 5), min_df=2, sublinear_tf=True, dtype=np.float32
    ).fit(vocab_full)
    vec_w_full = TfidfVectorizer(
        analyzer="word", ngram_range=(1, 2), min_df=2, sublinear_tf=True, dtype=np.float32
    ).fit(vocab_full)
    models_full = build_models(train, codes, code_idx, vec_c_full, vec_w_full, emb=emb_train, src_rows=np.arange(len(train)))
    F_test = features_for(test, models_full, codes, code_idx, vec_c_full, vec_w_full, emb_rows=emb_test)
    F_test["fusion"] = fuse(F_test)
    cand_test = top_k(F_test["fusion"], N_CAND)

    cfg = best[1]
    final_model = HistGradientBoostingClassifier(
        max_iter=300,
        learning_rate=0.08,
        max_leaf_nodes=cfg["leaves"],
        max_depth=cfg["depth"],
        min_samples_leaf=40,
        l2_regularization=1.0,
        early_stopping=False,
        random_state=0,
    ).fit(X, y)

    out_rank = rerank(F_test, F_test["fusion"], cand_test, final_model)
    S_rank = np.zeros_like(F_test["fusion"])
    np.put_along_axis(S_rank, out_rank, np.arange(out_rank.shape[1], 0, -1)[None, :].astype(np.float32), axis=1)

    m_fus = score_metrics_from_matrix(F_test["fusion"], gold_test)
    m_rnk = score_metrics_from_matrix(S_rank, gold_test)
    fus_hits = F_test["fusion"].argmax(axis=1) == gold_test
    rnk_hits = S_rank.argmax(axis=1) == gold_test
    mcn = paired_comparison(fus_hits, rnk_hits, "M7_fusion_vs_GBM_ranker_10feat")

    res = {
        "protocol": {
            "oof_folds": N_FOLDS,
            "oof_seed": SEED_FOLDS,
            "code_group_split_seed": SEED_SPLIT,
            "candidates": N_CAND,
            "features": FEATS,
            "n_features": len(FEATS),
            "weights": WEIGHTS,
            "selected_ranker": {
                "hist_gradient_boosting": True,
                "max_iter": 300,
                "learning_rate": 0.08,
                "max_leaf_nodes": cfg["leaves"],
                "max_depth": cfg["depth"],
                "min_samples_leaf": 40,
                "l2_regularization": 1.0,
            },
            "indexing_bug_fixed": True,
            "note": "Global training query indices used as qid; 80/20 partition grouped strictly by gold code (20% code-grouped holdout); leak-free per-fold TF-IDF vectorizers.",
        },
        "oof_stats": {
            "n_train": len(train),
            "n_test": len(test),
            "oof_rows": int(X.shape[0]),
            "oof_positives": int(y.sum()),
            "oof_queries_with_gold_in_top100": int(len(np.unique(qid))),
            "gold_missing_in_top100_oof": n_gold_missing,
        },
        "code_grouped_20pct_holdout": {
            "n_codes_train_A": len(codes_A),
            "n_codes_holdout_B": len(codes_B),
            "n_queries_train_A": int(tr_rows.sum() // N_CAND),
            "n_queries_holdout_B": int(len(q_va_uniq)),
            "grid": variant_grid,
            "best_ranker": best[0],
            "fusion_same_lists": fusion_holdout,
        },
        "test_results": {
            "M7_fusion": m_fus,
            "GBM_ranker_10feat": m_rnk,
            "mcnemar_fusion_vs_ranker": mcn,
        },
        "elapsed_s": round(time.time() - t0, 2),
    }
    out_path = Path(R.RESULTS) / "v7_ranker.json"
    out_path.write_text(json.dumps(res, indent=2, ensure_ascii=False), "utf-8")
    print("Test M7 fusion:", m_fus)
    print("Test GBM ranker:", m_rnk)
    print("McNemar:", mcn)
    print(f"wrote {out_path} in {res['elapsed_s']}s")


if __name__ == "__main__":
    main()
