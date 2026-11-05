"""v5: a learned ranker over the existing score features, plus recall@k of the
candidate generator.

Protocol (no test leakage anywhere):

1. Carve the training split into 5 folds *by query*.  For each fold, rebuild the
   prototype indices, the ComplementNB classifiers and the fusion scores from the
   other 4 folds only, then score that fold's queries.  These are out-of-fold
   (OOF) candidate features: the models that produced them never saw the query.
2. Split the OOF queries into A (80%) and B (20%) *by code group* so a code does
   not straddle the two halves.  Fit the ranker on A, choose the variant (raw vs
   blend with the fusion score) on B.
3. Refit the ranker on all OOF candidates and apply it to the test split, where
   the prototypes/classifiers come from the whole training split.
4. Reports Hit@1/3/5, MRR, nDCG@10 for M2, the frozen fusion and the ranker, and
   recall@k of the generator (how often the gold code is among the top-k
   candidates before reranking).

Run:  python experiments/v5_ranker.py 2>&1 | tee logs/v5_ranker.log
"""

from __future__ import annotations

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

import run_eval as R
from improve import hits, max_per_code, zscore_rows

SEED_FOLDS = 7
SEED_SPLIT = 13
N_FOLDS = 5
N_CAND = 100          # candidate list handed to the ranker
KS = (1, 3, 5, 10)
WEIGHTS = json.loads((Path(__file__).resolve().parent / "results" /
                       "improvement.json").read_text("utf-8"))["tuned"]["weights"]

LOG = Path(R.RESULTS) / "v5_log.txt"
_lines: list[str] = []


def log(msg: str) -> None:
    stamp = time.strftime("%H:%M:%S")
    line = f"[{stamp}] {msg}"
    print(line, flush=True)
    _lines.append(line)
    LOG.write_text("\n".join(_lines) + "\n", "utf-8")


def fuse(f: dict) -> np.ndarray:
    S = None
    for name, w in WEIGHTS.items():
        if name not in f:
            continue
        S = w * zscore_rows(f[name]) if S is None else S + w * zscore_rows(f[name])
    return S


def build_models(source_cases, codes, code_idx, vec_c, vec_w, emb=None, src_rows=None):
    """Prototype / k-NN / NB models fitted on `source_cases` only."""
    n_codes = len(codes)
    per = defaultdict(list)
    for c in source_cases:
        per[c["code"]].append(c["question"])

    P = {}
    for name, vec in (("char", vec_c), ("word", vec_w)):
        M = np.zeros((n_codes, len(vec.vocabulary_)), dtype=np.float32)
        for code, qs in per.items():
            M[code_idx[code]] = np.asarray(
                normalize(vec.transform(qs)).mean(axis=0)).ravel()
        P[name] = normalize(M)

    src_text = [c["question"] for c in source_cases]
    src_codes = np.array([code_idx[c["code"]] for c in source_cases])
    nb = {}
    for name, vec in (("char", vec_c), ("word", vec_w)):
        m = ComplementNB(alpha=1.0).fit(vec.transform(src_text), src_codes)
        nb[name] = m

    if emb is not None:
        E = emb[src_rows]
        M = np.zeros((n_codes, E.shape[1]), dtype=np.float32)
        np.add.at(M, src_codes, E)
        P["sbert"] = normalize(M / np.maximum(np.bincount(src_codes, minlength=n_codes),
                                              1)[:, None])
    return {"P": P, "emb": emb, "src_rows": src_rows,
            "src_text": src_text, "src_codes": src_codes, "nb": nb,
            "src_vec": {"char": vec_c.transform(src_text),
                        "word": vec_w.transform(src_text)},
            "freq": np.array([len(per.get(c, [])) for c in codes], dtype=np.float32)}


def features_for(rows, models, codes, code_idx, vec_c, vec_w, emb_rows=None):
    q_c = normalize(vec_c.transform([c["question"] for c in rows]))
    q_w = normalize(vec_w.transform([c["question"] for c in rows]))
    f = {
        "P_char": np.asarray(q_c @ models["P"]["char"].T, dtype=np.float32),
        "P_word": np.asarray(q_w @ models["P"]["word"].T, dtype=np.float32),
        "K_char": max_per_code(
            (q_c @ models["src_vec"]["char"].T).toarray().astype(np.float32),
            models["src_codes"], len(codes)),
    }
    for name, q in (("char", q_c), ("word", q_w)):
        # joint log-likelihood of every class, unbounded -> fine for a ranker;
        # ComplementNB only knows the codes present in its training source, so map
        # its output back into the full catalogue width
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
    if "sbert" in models["P"]:
        emb = models["emb"]
        f["P_sbert"] = np.asarray(emb_rows @ models["P"]["sbert"].T, dtype=np.float32)
        sims = np.asarray(emb_rows @ emb[models["src_rows"]].T, dtype=np.float32)
        f["K_sbert"] = max_per_code(sims, models["src_codes"], len(codes))
    return f


def stack_features(F, cand, feat_names):
    """Design matrix with per-candidate and per-rank features."""
    n, k = cand.shape
    cols = []
    for name in feat_names:
        if name == "rank":
            cols.append(np.tile(np.arange(k, dtype=np.float32), (n, 1)))
        elif F[name].ndim == 1:      # per-query constant (chapter prior, frequency)
            cols.append(np.repeat(F[name][:, None], k, axis=1))
        else:
            cols.append(np.take_along_axis(F[name], cand, axis=1))
    return np.stack(cols, axis=2).reshape(n * k, len(feat_names))


FEATS = ["P_char", "P_word", "K_char", "NB_char", "NB_word", "CH", "prior", "rank"]


def top_k(S, k):
    return np.argsort(-S, axis=1)[:, :k]


def rerank(F, S, cand, model, blend: float):
    """Rerank the candidate list; the tail keeps the fusion order."""
    prob = model.predict_proba(stack_features(F, cand, FEATS))[:, 1].reshape(cand.shape)
    order = np.argsort(-prob, axis=1)
    ranked = np.take_along_axis(cand, order, axis=1)
    # tail: everything not in the candidate list, in fusion order
    n, k = cand.shape
    mask = np.zeros(S.shape, dtype=bool)
    np.put_along_axis(mask, cand, True, axis=1)
    tail = np.argsort(-(S + 1e4 * mask), axis=1)  # masked entries pushed to the end
    out = np.concatenate([ranked, tail], axis=1)
    # de-duplicate while keeping order
    uniq = []
    for i in range(n):
        seen = set()
        row = []
        for c in out[i]:
            if c in seen:
                continue
            seen.add(c)
            row.append(c)
            if len(row) == S.shape[1]:
                break
        uniq.append(row)
    return np.array(uniq)


def recall_at_k(S, gold, ks=(5, 10, 20, 50, 100)):
    order = np.argsort(-S, axis=1)
    rank = np.empty_like(order)
    rows = np.arange(order.shape[0])[:, None]
    rank[rows, order] = np.arange(order.shape[1])[None, :]
    r = rank[np.arange(len(gold)), gold] + 1
    return {f"recall@{k}": round(float((r <= k).mean() * 100), 2) for k in ks}


def main() -> None:
    t0 = time.time()
    LOG.parent.mkdir(exist_ok=True)
    log(f"numpy {np.__version__} folds={N_FOLDS} candidates={N_CAND} weights={WEIGHTS}")

    codes, by_code = R.load_catalog()
    mapping = R.load_mapping()
    cases, _ = R.load_cases(mapping, codes)
    train, test = R.stratified_split(cases, R.TEST_FRAC, R.SEED)
    log(f"train={len(train)} test={len(test)} codes={len(codes)}")

    code_idx = {c: i for i, c in enumerate(codes)}
    vocab_text = [R.doc_text(c, by_code[c]) for c in codes] + [c["question"] for c in train]
    vec_c = TfidfVectorizer(analyzer="char_wb", ngram_range=(3, 5), min_df=2,
                            sublinear_tf=True, dtype=np.float32).fit(vocab_text)
    vec_w = TfidfVectorizer(analyzer="word", ngram_range=(1, 2), min_df=2,
                            sublinear_tf=True, dtype=np.float32).fit(vocab_text)
    log(f"vocab char={len(vec_c.vocabulary_)} word={len(vec_w.vocabulary_)}")

    cache = R.sbert_cache_path(train, test)
    if not cache.exists():
        raise SystemExit("SBERT cache missing: run experiments/run_eval.py first")
    z = np.load(cache)
    emb_train, emb_test = z["train"], z["test"]
    log(f"SBERT cache {cache.name}: train={emb_train.shape} test={emb_test.shape}")

    gold_train = np.array([code_idx[c["code"]] for c in train])
    gold_test = np.array([code_idx[c["code"]] for c in test])

    # ---------------- out-of-fold candidate features over the training split
    Xs, ys, qid = [], [], []
    qlist, flist = [], []
    n_gold_missing = 0
    folds = list(StratifiedKFold(n_splits=N_FOLDS, shuffle=True,
                                 random_state=SEED_FOLDS).split(train, gold_train))
    for fi, (src_idx, held_idx) in enumerate(folds):
        src = [train[i] for i in src_idx]
        rows = [train[i] for i in held_idx]
        models = build_models(src, codes, code_idx, vec_c, vec_w,
                              emb=emb_train, src_rows=np.asarray(src_idx))
        F = features_for(rows, models, codes, code_idx, vec_c, vec_w,
                         emb_rows=emb_train[np.asarray(held_idx)])
        F["fusion"] = fuse(F)
        cand = top_k(F["fusion"], N_CAND)
        g = gold_train[held_idx]
        in_list = (cand == g[:, None]).any(axis=1)
        n_gold_missing += int((~in_list).sum())
        keep = in_list
        if keep.sum() == 0:
            log(f"fold {fi}: no usable rows")
            continue
        Fk = {name: v[keep] for name, v in F.items()}
        X = stack_features(Fk, cand[keep], FEATS)
        y = (cand[keep] == g[keep, None]).reshape(-1)
        Xs.append(X)
        ys.append(y)
        # rank of the gold inside the fusion candidate list, for the B-half baseline
        frank = np.argmax(cand[keep] == g[keep, None], axis=1)
        qlist.append(np.arange(len(g))[keep] + fi * 10_000)
        flist.append(frank)
        qid.append(np.repeat(np.arange(len(g))[keep] + fi * 10_000, N_CAND))
        log(f"fold {fi}: source={len(src)} held={len(rows)} in-list={in_list.mean()*100:.1f}%"
            f" rows={len(y)} pos={int(y.sum())}")

    X = np.concatenate(Xs)
    y = np.concatenate(ys)
    qid = np.concatenate(qid)
    log(f"OOF rows={X.shape[0]} positives={int(y.sum())} "
        f"queries={len(np.unique(qid))} gold-missing={n_gold_missing}")

    # ---------------- split OOF queries A/B by code group
    rng = np.random.default_rng(SEED_SPLIT)
    perm = rng.permutation(np.unique(gold_train))
    codes_A = set(perm[: int(0.8 * len(perm))].tolist())
    local = qid % 10_000          # index into the training split
    in_A = np.isin(gold_train[local], list(codes_A))   # every row of a query shares its gold
    tr_rows, va_rows = in_A, ~in_A
    frank_of = dict(zip(np.concatenate(qlist).tolist(), np.concatenate(flist).tolist()))
    log(f"ranker-train rows={tr_rows.sum()} ranker-val rows={va_rows.sum()}")

    # simpler and honest: evaluate the raw ranker on the B half by rebuilding the
    # candidate lists from the fold models stored above
    log("evaluating variants on B half")
    best = None
    for depth, leaves in ((2, 15), (3, 31), (None, 31)):
        m = HistGradientBoostingClassifier(
            max_iter=300, learning_rate=0.08, max_leaf_nodes=leaves,
            max_depth=depth, min_samples_leaf=40, l2_regularization=1.0,
            early_stopping=False, random_state=0).fit(X[tr_rows], y[tr_rows])
        prob = m.predict_proba(X[va_rows])[:, 1]
        q = qid[va_rows]
        fmt = {}
        order = np.argsort(q, kind="stable")
        qs = q[order]
        ps = prob[order]
        ys = y[va_rows][order]
        uniq, starts = np.unique(qs, return_index=True)
        ends = list(starts[1:]) + [len(qs)]
        fmt = {k: 0 for k in (1, 3, 5)}
        for s, e in zip(starts, ends):
            seg = ps[s:e]
            segy = ys[s:e]
            top = np.argsort(-seg)[:5]
            fmt[1] += segy[top[0]] == 1
            fmt[3] += segy[top[:3]].any()
            fmt[5] += segy[top[:5]].any()
        n = len(starts)
        scores = {k: round(v / n * 100, 2) for k, v in fmt.items()}
        log(f"variant depth={depth} leaves={leaves}: B-hit1={scores[1]} B-hit3={scores[3]}")
        if best is None or scores[1] > best[0][1]:
            best = (scores, {"depth": depth, "leaves": leaves, "model": m})

    # fusion baseline restricted to exactly the queries and candidate lists above
    fr = np.array([frank_of[q] for q in np.unique(qid[va_rows])])
    fusion_B = {1: round(float((fr == 0).mean() * 100), 2),
                3: round(float((fr < 3).mean() * 100), 2),
                5: round(float((fr < 5).mean() * 100), 2)}
    log(f"B-half fusion baseline (same candidate lists): {fusion_B}")
    best = (best[0], {**best[1], "fusion_B": fusion_B})
    scores_B, cfg = best
    log(f"chosen: {cfg['depth']} {cfg['leaves']} B-hit1={scores_B[1]}")

    # ---------------- test split: models from the whole training split
    models = build_models(train, codes, code_idx, vec_c, vec_w,
                          emb=emb_train, src_rows=np.arange(len(train)))
    F = features_for(test, models, codes, code_idx, vec_c, vec_w, emb_rows=emb_test)
    F["fusion"] = fuse(F)
    cand = top_k(F["fusion"], N_CAND)

    model = HistGradientBoostingClassifier(
        max_iter=300, learning_rate=0.08, max_leaf_nodes=cfg["leaves"],
        max_depth=cfg["depth"], min_samples_leaf=40, l2_regularization=1.0,
        early_stopping=False, random_state=0).fit(X, y)
    log("ranker refitted on all OOF rows")

    out = rerank(F, F["fusion"], cand, model, 0.0)
    S_rank = np.zeros_like(F["fusion"])
    np.put_along_axis(S_rank, out, np.arange(out.shape[1], 0, -1)[None, :].astype(np.float32), axis=1)

    res = {
        "protocol": {
            "oof_folds": N_FOLDS, "oof_seed": SEED_FOLDS, "split_seed": SEED_SPLIT,
            "candidates": N_CAND, "features": FEATS, "weights": WEIGHTS,
            "ranker": {"hist_gradient_boosting": True, "max_iter": 300,
                       "learning_rate": 0.08, "max_leaf_nodes": cfg["leaves"],
                       "max_depth": cfg["depth"], "min_samples_leaf": 40,
                       "l2_regularization": 1.0},
            "note": ("ranker trained on out-of-fold candidates over the training "
                     "split; hyper-parameters chosen on a code-grouped 20% half of "
                     "the training split; the test split is scored once"),
        },
        "n_train": len(train), "n_test": len(test),
        "oof_rows": int(X.shape[0]), "oof_positives": int(y.sum()),
        "gold_missing_in_oof": n_gold_missing,
        "M2": hits(F["P_char"], gold_test),
        "fusion": hits(F["fusion"], gold_test),
        "ranker": hits(S_rank, gold_test),
        "generator": {"candidates": N_CAND, **recall_at_k(F["fusion"], gold_test)},
        "generator_M2": recall_at_k(F["P_char"], gold_test),
        "dev_variant_half_B": {"ranker": scores_B, "fusion_same_lists": cfg["fusion_B"]},
        "elapsed_s": round(time.time() - t0, 1),
    }
    (Path(R.RESULTS) / "v5_ranker.json").write_text(
        json.dumps(res, indent=2, ensure_ascii=False), "utf-8")
    log(f"M2={res['M2']}")
    log(f"fusion={res['fusion']}")
    log(f"ranker={res['ranker']}")
    log(f"generator={res['generator']}")
    log(f"done in {res['elapsed_s']}s")
    print(json.dumps(res, indent=2, ensure_ascii=False))


if __name__ == "__main__":
    main()
