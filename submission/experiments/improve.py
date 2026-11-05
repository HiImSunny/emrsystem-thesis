"""Can the closed-vocabulary, open-catalogue Hit@1 be pushed up, and by how much?

Every component is fitted on the training split only; the fusion weights are
tuned on a held-out development slice carved out of the training split (never on
the test split).  The development slice is scored with components refitted on
the 85% of training data that excludes it; the test slice is scored with
components refitted on the whole training split, so the single-component
numbers here coincide with Table 1 of the paper.

Reported configurations:

  P_char  char n-gram TF-IDF prototype centroid          (the M2 of Table 1)
  P_word  word 1-2 gram TF-IDF prototype centroid
  K_char  nearest training narrative (kNN max) in char space
  K_sbert nearest training narrative (kNN max) in Vietnamese SBERT space
  P_sbert SBERT prototype centroid
  CH      chapter posterior bonus

Outputs experiments/results/improvement.json
"""

from __future__ import annotations

import json
from collections import defaultdict

import numpy as np
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.preprocessing import normalize

import run_eval as R

RNG = np.random.default_rng(11)


# --------------------------------------------------------------------------
# helpers
# --------------------------------------------------------------------------
def rank_of_gold(S: np.ndarray, gold: np.ndarray) -> np.ndarray:
    g = S[np.arange(S.shape[0]), gold][:, None]
    return 1 + (S > g).sum(axis=1)


def hits(S, gold, ks=(1, 3, 5)) -> dict:
    r = rank_of_gold(S, gold)
    return {f"hit{k}": round(float((r <= k).mean() * 100), 2) for k in ks}


def hits_with_ci(S, gold) -> dict:
    r = rank_of_gold(S, gold)
    n = len(gold)
    out = hits(S, gold)
    out["n"] = int(n)
    out["hit1_ci95"] = [round(v, 1) for v in R.wilson_ci(int((r == 1).sum()), n)]
    return out


def max_per_code(sims: np.ndarray, code_of_col: np.ndarray, n_codes: int) -> np.ndarray:
    order = np.argsort(code_of_col, kind="stable")
    codes_sorted = code_of_col[order]
    sims_sorted = sims[:, order]
    # start index of each code in the sorted columns
    starts = np.searchsorted(codes_sorted, np.arange(n_codes), side="left")
    out = np.zeros((sims.shape[0], n_codes), dtype=np.float32)
    present = np.searchsorted(codes_sorted, np.arange(n_codes), side="left") < np.searchsorted(
        codes_sorted, np.arange(n_codes), side="right")
    idx = np.where(present)[0]
    st = starts[idx]
    out[:, idx] = np.maximum.reduceat(sims_sorted, st, axis=1)[:, : len(idx)]
    return out


def zscore_rows(S: np.ndarray) -> np.ndarray:
    mu = S.mean(axis=1, keepdims=True)
    sd = S.std(axis=1, keepdims=True) + 1e-6
    return (S - mu) / sd


def build_features():
    codes, by_code = R.load_catalog()
    mapping = R.load_mapping()
    cases, _ = R.load_cases(mapping, codes)
    train, test = R.stratified_split(cases, R.TEST_FRAC, R.SEED)
    tr, dev = R.stratified_split(train, 0.15, 101)

    # vectorisers are fitted on the catalogue plus the whole training split; the
    # development slice is a subset of the training split, so nothing from the
    # test split reaches the vocabulary.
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
            P[code_idx[code]] = np.asarray(
                normalize(vec.transform(qs)).mean(axis=0)).ravel()
        return normalize(P)

    def knn_features(vec, query_texts, source):
        Qt = normalize(vec.transform([c["question"] for c in source]))
        Qq = normalize(vec.transform(query_texts))
        sims = (Qq @ Qt.T).toarray().astype(np.float32)
        return max_per_code(sims, np.array([code_idx[c["code"]] for c in source]), n_codes)

    # dev is scored against prototypes of tr only (so the tuner cannot see the
    # cases it is scored on); test against prototypes of the whole train split.
    feats = {}
    for split_name, rows, source in (("dev", dev, tr), ("test", test, train)):
        P_char = prototypes(vec_c, source)
        P_word = prototypes(vec_w, source)
        feats[split_name] = {
            "P_char": np.asarray(normalize(vec_c.transform([c["question"] for c in rows])) @ P_char.T, dtype=np.float32),
            "P_word": np.asarray(normalize(vec_w.transform([c["question"] for c in rows])) @ P_word.T, dtype=np.float32),
            "K_char": knn_features(vec_c, [c["question"] for c in rows], source),
        }

    # ---------------- SBERT space from the cache written by run_eval.py
    cache = R.sbert_cache_path(train, test)
    if cache.exists():
        z = np.load(cache)
        emb_train, emb_test = z["train"], z["test"]
        pos = {id(c): i for i, c in enumerate(train)}
        tr_rows = np.array([pos[id(c)] for c in tr])
        dv_rows = np.array([pos[id(c)] for c in dev])
        for split_name, rows, source_rows in (("dev", dev, tr_rows),
                                             ("test", test, np.arange(len(train)))):
            codes_src = np.array([code_idx[train[i]["code"]] for i in source_rows])
            P_sbert = np.zeros((n_codes, emb_train.shape[1]), dtype=np.float32)
            counts = np.zeros(n_codes, dtype=np.float32)
            np.add.at(P_sbert, codes_src, emb_train[source_rows])
            np.add.at(counts, codes_src, 1)
            P_sbert = normalize(P_sbert / np.maximum(counts, 1)[:, None])
            emb = emb_train[dv_rows] if split_name == "dev" else emb_test
            feats[split_name]["P_sbert"] = np.asarray(emb @ P_sbert.T, dtype=np.float32)
            nb = np.asarray(emb @ emb_train[source_rows].T, dtype=np.float32)
            feats[split_name]["K_sbert"] = max_per_code(nb, codes_src, n_codes)
    else:
        print("SBERT cache missing — skipping dense components")

    # ---------------- chapter posterior bonus from the char prototype scores
    chapters = sorted({c[0] for c in codes})
    ch_pos = {ch: i for i, ch in enumerate(chapters)}
    code_chapter = np.array([ch_pos[c[0]] for c in codes])
    ind = np.zeros((n_codes, len(chapters)), dtype=np.float32)
    ind[np.arange(n_codes), code_chapter] = 1.0

    for split_name, source in (("dev", tr), ("test", train)):
        f = feats[split_name]
        ch_score = f["P_char"] @ ind   # sum of member scores per chapter
        ch_score -= ch_score.max(axis=1, keepdims=True)
        ch_prob = np.exp(ch_score)
        ch_prob /= ch_prob.sum(axis=1, keepdims=True)
        f["CH"] = np.log(ch_prob[:, code_chapter] + 1e-9)
        freq = defaultdict(int)
        for c in source:
            freq[c["code"]] += 1
        f["prior"] = np.log(np.array([freq.get(c, 0) + 1 for c in codes], dtype=np.float32))

    gold = {}
    for split_name, rows in (("dev", dev), ("test", test)):
        gold[split_name] = np.array([code_idx[c["code"]] for c in rows])
    train_freq = defaultdict(int)
    for c in train:
        train_freq[c["code"]] += 1
    counts = np.array([train_freq.get(c, 0) for c in codes], dtype=np.float32)
    return feats, gold, codes, counts


# --------------------------------------------------------------------------
# fusion tuning on dev
# --------------------------------------------------------------------------
NAMES = ["P_char", "P_word", "K_char", "K_sbert", "P_sbert", "CH"]


def fuse(f, weights: dict) -> np.ndarray:
    S = None
    for k, w in weights.items():
        if w == 0 or k not in f:
            continue
        Z = zscore_rows(f[k])
        S = w * Z if S is None else S + w * Z
    return S


def tune(feats, gold) -> dict:
    avail = [n for n in NAMES if n in feats["dev"]]
    weights = {n: 0.0 for n in avail}
    best_base = max(("P_char", "P_word", "K_char"), key=lambda n: hits(feats["dev"][n], gold["dev"])["hit1"])
    weights[best_base] = 1.0
    best = hits(fuse(feats["dev"], weights), gold["dev"])["hit1"]
    grid = [0.0, 0.15, 0.3, 0.5, 0.8, 1.2, 2.0]
    for _ in range(3):
        for n in avail:
            cur = weights[n]
            for v in grid:
                weights[n] = v
                if sum(weights.values()) == 0:
                    continue
                score = hits(fuse(feats["dev"], weights), gold["dev"])["hit1"]
                if score > best + 1e-9:
                    best, cur = score, v
            weights[n] = cur
    return {"weights": {k: v for k, v in weights.items() if v}, "dev_hit1": best}


def shortlist(S, gold, ks=(5, 10, 20, 50, 100, 200), repeats=200, reachable=None):
    """Closed set of K codes drawn from the codes that have a prototype.

    Drawing from all 2,050 codes would be misleading: 1,723 of them have no
    prototype and score exactly 0, so a "100-code" draw would really contain
    only ~16 live candidates.  The gold code is always inside the drawn list
    (a closed set), and the mean and standard deviation over `repeats` random
    draws are both reported.
    """
    n = S.shape[0]
    universe = np.arange(S.shape[1]) if reachable is None else np.flatnonzero(reachable)
    ks = [k for k in ks if k <= len(universe)]
    out = {}
    base_rank = rank_of_gold(S, gold)
    for K in ks:
        vals = []
        for _ in range(repeats):
            pool = universe[RNG.integers(0, len(universe), size=(n, K))]
            pool[:, 0] = gold
            rows = np.arange(n)[:, None]
            d = S[rows, pool]
            g = S[np.arange(n), gold][:, None]
            vals.append(float((1 + (d > g).sum(axis=1) == 1).mean() * 100))
        out[str(K)] = round(float(np.mean(vals)), 2)
        out[f"{K}_sd"] = round(float(np.std(vals)), 2)
    out["full"] = round(float((base_rank == 1).mean() * 100), 2)
    out["repeats"] = repeats
    return out


def frequent_shortlist(S, gold, counts, ks=(50, 100, 200)):
    """A real deployment shortlist is the most frequent codes, not a random draw.

    Here the shortlist is fixed a priori (top-K codes by training frequency);
    a case whose gold code is outside the shortlist counts as a miss.
    """
    order = np.argsort(-counts)
    out = {}
    for K in ks:
        allowed = order[:K]
        sub = np.zeros_like(S)
        sub[:, allowed] = S[:, allowed]
        rank = rank_of_gold(sub, gold)
        # codes outside the shortlist get score 0; guard against them winning
        outside = ~np.isin(gold, allowed)
        r = rank.copy()
        r[outside] = 10 ** 6
        out[str(K)] = round(float((r == 1).mean() * 100), 2)
        out[f"{K}_coverage"] = round(float((~outside).mean() * 100), 2)
    return out


def main():
    feats, gold, codes, counts = build_features()
    res = {"n_dev": int(len(gold["dev"])), "n_test": int(len(gold["test"])),
           "n_codes": len(codes),
           "single_components": {n: {s: hits_with_ci(feats[s][n], gold[s])
                                     for s in ("dev", "test") if n in feats[s]}
                                 for n in NAMES if n in feats["test"]}}
    tuned = tune(feats, gold)
    res["tuned"] = tuned
    S_test = fuse(feats["test"], tuned["weights"])
    res["fusion_test"] = hits_with_ci(S_test, gold["test"])
    res["fusion_dev"] = hits(fuse(feats["dev"], tuned["weights"]), gold["dev"])
    res["tuned_on"] = (f"a 15% development slice carved out of the training split "
                       f"(n={len(gold['dev'])}); the test split is never used for tuning")
    res["shortlist_after_improvement"] = shortlist(S_test, gold["test"],
                                                  reachable=counts > 0)
    res["shortlist_baseline_M2"] = shortlist(feats["test"]["P_char"], gold["test"],
                                             reachable=counts > 0)

    # ---- paired test of the deployed configuration against the fusion
    m2_hit = rank_of_gold(feats["test"]["P_char"], gold["test"]) == 1
    fus_hit = rank_of_gold(S_test, gold["test"]) == 1
    mcn = R.mcnemar_exact(m2_hit.tolist(), fus_hit.tolist())
    res["significance"] = {
        "M2_vs_fusion": {
            **mcn,
            "n": int(len(gold["test"])),
            "hit1_M2": round(float(m2_hit.mean() * 100), 2),
            "hit1_fusion": round(float(fus_hit.mean() * 100), 2),
            "ci95_M2": [round(v, 1) for v in R.wilson_ci(int(m2_hit.sum()), len(m2_hit))],
            "ci95_fusion": [round(v, 1) for v in R.wilson_ci(int(fus_hit.sum()), len(fus_hit))],
        }
    }
    res["shortlist_recall"] = {str(K): round(float((rank_of_gold(S_test, gold["test"]) <= K).mean() * 100), 2)
                               for K in (10, 20, 50)}

    np.savez(R.BASE / "cache" / "fusion_test.npz", S=S_test, gold=gold["test"],
             codes=np.array(codes), counts=counts)
    res["frequent_shortlist_after_improvement"] = frequent_shortlist(
        S_test, gold["test"], counts)

    # support statistics: how much training data each code actually has
    train_freq = defaultdict(int)
    _codes, _by = R.load_catalog()
    _cases, _ = R.load_cases(R.load_mapping(), _codes)
    _train, _test = R.stratified_split(_cases, R.TEST_FRAC, R.SEED)
    for c in _train:
        train_freq[c["code"]] += 1
    per_code = np.array(sorted(train_freq.values()))
    res["support"] = {
        "codes_with_training_data": int(len(per_code)),
        "codes_without_training_data": int(len(codes) - len(per_code)),
        "narratives_per_code_median": float(np.median(per_code)),
        "narratives_per_code_min": int(per_code.min()),
        "narratives_per_code_max": int(per_code.max()),
        "share_codes_with_less_than_10": round(float((per_code < 10).mean() * 100), 1),
    }
    (R.RESULTS / "improvement.json").write_text(json.dumps(res, indent=2), "utf-8")
    print(json.dumps(res, indent=2))


if __name__ == "__main__":
    main()
