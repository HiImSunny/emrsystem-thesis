"""Why was the submitted paper's Hit@1 95%? — closed-set vs open-set effect.

Same retrieval method (M2: char n-gram prototype centroids trained on the
training split), only the size of the candidate list changes.  A closed set of
K candidate diseases is emulated by keeping the gold code and drawing K-1
distractors from the codes that have a prototype in the index.

Outputs experiments/results/closed_set_curve.json
"""

from __future__ import annotations

import json
from collections import defaultdict

import numpy as np
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.preprocessing import normalize

import run_eval as R

RNG = np.random.default_rng(7)
KS = [5, 10, 20, 50, 100, 327, 2050]
REPEATS = 200


def build_m2():
    codes, by_code = R.load_catalog()
    mapping = R.load_mapping()
    cases, _ = R.load_cases(mapping, codes)
    train, test = R.stratified_split(cases, R.TEST_FRAC, R.SEED)

    vocab = [R.doc_text(c, by_code[c]) for c in codes] + [c["question"] for c in train]
    vec = TfidfVectorizer(analyzer="char_wb", ngram_range=(3, 5), min_df=2,
                          sublinear_tf=True, dtype=np.float32)
    vec.fit(vocab)

    by_code_train = defaultdict(list)
    for c in train:
        by_code_train[c["code"]].append(c["question"])
    proto_codes = [c for c in codes if by_code_train.get(c)]
    proto = np.zeros((len(proto_codes), len(vec.vocabulary_)), dtype=np.float32)
    for i, code in enumerate(proto_codes):
        proto[i] = np.asarray(
            normalize(vec.transform(by_code_train[code])).mean(axis=0)).ravel()
    proto = normalize(proto)

    q = normalize(vec.transform([c["question"] for c in test]))
    scores = np.asarray(q @ proto.T, dtype=np.float32)
    return proto_codes, test, scores


def hit1_with_allowed(scores, gold_idx, allowed_idx):
    """rank of the gold code inside a per-case allowed index set (n x K)."""
    rows = np.arange(scores.shape[0])[:, None]
    d = scores[rows, allowed_idx]
    g = scores[np.arange(scores.shape[0]), gold_idx][:, None]
    return (1 + (d > g).sum(axis=1) == 1)


def curve(proto_codes, test, scores, chapter_of):
    n = len(test)
    code_pos = {c: i for i, c in enumerate(proto_codes)}
    # a code with no training prototype gets the sentinel column (always last)
    gold_idx = np.array([code_pos.get(c["code"], len(proto_codes)) for c in test])
    out = {}

    for K in KS:
        if K >= len(proto_codes):
            out[str(K)] = {"hit1": round(float((1 + (scores > scores[np.arange(n), gold_idx][:, None]).sum(axis=1) == 1).mean() * 100), 2),
                           "n": n, "kind": "full"}
            continue
        hits, hits_ch = [], []
        for _ in range(REPEATS):
            pool = RNG.integers(0, len(proto_codes), size=(n, K))
            # gold is a candidate in a closed set: force it into the list
            pool[:, 0] = gold_idx
            hits.append(hit1_with_allowed(scores, gold_idx, pool).mean())
            # harder variant: distractors share the ICD-10 chapter of the gold code
            ch = np.array([chapter_of[c["code"]] for c in test])
            same = {c: np.array([i for i, p in enumerate(proto_codes)
                                 if chapter_of[p] == c]) for c in set(ch)}
            pool_ch = np.empty_like(pool)
            for i in range(n):
                cand = same[ch[i]]
                idx = cand[RNG.integers(0, len(cand), size=K - 1)]
                pool_ch[i, 1:] = idx
                pool_ch[i, 0] = gold_idx[i]
            hits_ch.append(hit1_with_allowed(scores, gold_idx, pool_ch).mean())
        out[str(K)] = {"hit1": round(float(np.mean(hits)) * 100, 2),
                       "hit1_same_chapter": round(float(np.mean(hits_ch)) * 100, 2),
                       "n": n, "kind": "closed", "repeats": REPEATS}
    return out


def paper_ten(proto_codes, test, scores):
    """Restrict the candidate list to the ten diseases of the submitted paper."""
    ten = ["A90", "I10", "E11", "J06", "G43", "K29", "N39", "M54", "J18", "F32"]
    pos = {c: i for i, c in enumerate(proto_codes)}
    present = [c for c in ten if c in pos]
    subset = [pos[c] for c in present]
    rows = [i for i, c in enumerate(test) if c["code"] in present]
    if not rows:
        return {"codes_present": present, "n": 0}
    gold = np.array([pos[test[i]["code"]] for i in rows])
    allowed = np.tile(np.array(subset), (len(rows), 1))
    s = scores[np.ix_(rows, subset)]
    g = scores[rows, gold][:, None]
    hit = (1 + (s > g).sum(axis=1) == 1).mean() * 100
    return {"codes_present": present, "n": len(rows), "hit1": round(float(hit), 2)}


def main():
    proto_codes, test, scores = build_m2()
    # sentinel column of -1e9 for test codes that have no training prototype
    scores = np.hstack([scores, np.full((scores.shape[0], 1), -1e9, dtype=np.float32)])
    _, by_code = R.load_catalog()
    chapter_of = {c: c[0] for c in proto_codes}
    for c in test:
        chapter_of.setdefault(c["code"], c["code"][0])
    res = {
        "method": "M2 char n-gram prototype centroids (train-only), same index as Table 4",
        "n_test": len(test),
        "n_candidate_codes": len(proto_codes),
        "curve": curve(proto_codes, test, scores, chapter_of),
        "paper_ten_diseases": paper_ten(proto_codes, test, scores),
    }
    (R.RESULTS / "closed_set_curve.json").write_text(
        json.dumps(res, indent=2, ensure_ascii=False), "utf-8")
    print(json.dumps(res, indent=2, ensure_ascii=False))


if __name__ == "__main__":
    main()
