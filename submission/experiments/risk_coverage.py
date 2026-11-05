"""Risk--coverage of the ICD-10 grounding layer (roadmap item 9).

Selective prediction view: a clinic can route a suggested code straight into the
record only when the retriever is confident enough, and fall back to manual coding
otherwise.  For a confidence score s we sweep a threshold tau, accept the cases with
s >= tau (coverage) and report Hit@1 on the accepted subset (precision).  A second
variant tunes one threshold per ICD-10 chapter on the development slice, targeting a
fixed precision, which is what a per-chapter acceptance policy would do.

Everything is fitted on the training split only; thresholds are tuned on the 15%
development slice carved out of training, never on test.

Outputs experiments/results/risk_coverage.json and results/fig_risk_coverage.pdf
"""

from __future__ import annotations

import json
from collections import defaultdict
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.preprocessing import normalize

import run_eval as R
import improve as I

BASE = Path(__file__).resolve().parent
RESULTS = BASE / "results"

plt.rcParams.update({
    "font.family": "serif",
    "font.size": 8,
    "axes.spines.top": False,
    "axes.spines.right": False,
})

CHAPTER_OF_CODE = None  # filled from the catalogue metadata


def build_scores():
    codes, by_code = R.load_catalog()
    chapter = np.array([by_code[c]["chapter_code"] for c in codes])
    mapping = R.load_mapping()
    cases, _ = R.load_cases(mapping, codes)
    train, test = R.stratified_split(cases, R.TEST_FRAC, R.SEED)
    tr, dev = R.stratified_split(train, 0.15, 101)

    vocab = [R.doc_text(c, by_code[c]) for c in codes] + [c["question"] for c in train]
    vec = TfidfVectorizer(analyzer="char_wb", ngram_range=(3, 5), min_df=2,
                          sublinear_tf=True, dtype=np.float32).fit(vocab)
    code_idx = {c: i for i, c in enumerate(codes)}
    n_codes = len(codes)

    def prototypes(source):
        per = defaultdict(list)
        for c in source:
            per[c["code"]].append(c["question"])
        P = np.zeros((n_codes, len(vec.vocabulary_)), dtype=np.float32)
        for code, qs in per.items():
            P[code_idx[code]] = np.asarray(normalize(vec.transform(qs)).mean(axis=0)).ravel()
        return normalize(P)

    def score_matrix(rows, P):
        Q = normalize(vec.transform([c["question"] for c in rows]))
        return np.asarray(Q @ P.T, dtype=np.float32)

    P_dev = prototypes(tr)     # dev scored against prototypes of tr, not of train
    P_test = prototypes(train)  # test scored against prototypes of the whole split
    out = {}
    for name, rows, P in (("dev", dev, P_dev), ("test", test, P_test)):
        S = score_matrix(rows, P)
        out[name] = {
            "S": S,
            "gold": np.array([code_idx[c["code"]] for c in rows]),
            "chapter": chapter[np.array([code_idx[c["code"]] for c in rows])],
        }
    # fused scores are already cached by improve.py for exactly this test split
    npz = np.load(BASE / "cache" / "fusion_test.npz")
    fuse_codes = [str(c) for c in npz["codes"]]
    assert fuse_codes == codes, "fusion cache code order differs from the catalogue"
    out["test_fused"] = {"S": npz["S"], "gold": npz["gold"],
                         "chapter": chapter[npz["gold"]]}
    return out, chapter


def confidence_variants(S: np.ndarray) -> dict:
    """Three scalars a deployment could threshold on, all computed per query."""
    maxs = S.max(axis=1)
    ordered = np.sort(S, axis=1)
    margin = ordered[:, -1] - ordered[:, -2]
    mean, std = S.mean(axis=1), S.std(axis=1) + 1e-9
    return {"max": maxs, "margin": margin, "z": (maxs - mean) / std}


def curve(conf: np.ndarray, hit: np.ndarray, points: int = 400) -> dict:
    order = np.argsort(-conf)
    hits = hit[order]
    n = len(hits)
    cov, prec = [], []
    for frac in np.linspace(0.01, 1.0, points):
        k = max(1, int(round(frac * n)))
        cov.append(frac)
        prec.append(float(hits[:k].mean()))
    return {"coverage": [round(c, 4) for c in cov], "precision": [round(p, 4) for p in prec]}


def threshold_for_precision(conf: np.ndarray, hit: np.ndarray, target: float) -> float:
    """Lowest threshold whose accepted subset still reaches `target` precision."""
    order = np.argsort(-conf)
    hits, confs = hit[order], conf[order]
    cum = np.cumsum(hits) / np.arange(1, len(hits) + 1)
    ok = np.where(cum >= target)[0]
    if len(ok) == 0:
        return float(conf.max()) + 1.0
    k = ok[-1]  # largest accepted set that still meets the target
    return float(confs[k])


def main() -> None:
    data, chapter_of = build_scores()
    res: dict = {"target_precisions": [0.5, 0.7, 0.9], "variants": {}}

    for name in ("test", "test_fused"):
        S, gold, chap = data[name]["S"], data[name]["gold"], data[name]["chapter"]
        rank = I.rank_of_gold(S, gold)
        hit = (rank == 1).astype(float)
        base = float(hit.mean())
        entry = {"baseline_hit1": round(base * 100, 2), "curves": {}}
        for vname, conf in confidence_variants(S).items():
            c = curve(conf, hit)
            entry["curves"][vname] = {
                "precision_at_coverage": {
                    str(p): round(c["precision"][int(round(p * len(c["coverage"]))) - 1], 4)
                    for p in (0.1, 0.25, 0.5, 0.75, 0.9, 1.0)
                },
                "coverage_at_precision": {},
            }
            for target in res["target_precisions"]:
                prec = np.asarray(c["precision"])
                cov = np.asarray(c["coverage"])
                ok = np.where(prec >= target)[0]
                entry["curves"][vname]["coverage_at_precision"][str(target)] = (
                    round(float(cov[ok[-1]]), 4) if len(ok) else 0.0)
            entry["curve_points"] = c if vname == "margin" else None
        if entry["curves"]["margin"].get("curve_points") is None:
            entry["curves"]["margin"]["curve_points"] = curve(confidence_variants(S)["margin"], hit)
        res["variants"][name] = entry

    # ---- per-chapter thresholds tuned on dev, applied to test (M2 only)
    Sd, gd, cd = data["dev"]["S"], data["dev"]["gold"], data["dev"]["chapter"]
    rd = I.rank_of_gold(Sd, gd)
    hitd = (rd == 1).astype(float)
    confd = confidence_variants(Sd)["margin"]
    St, gt, ct = data["test"]["S"], data["test"]["gold"], data["test"]["chapter"]
    rt = I.rank_of_gold(St, gt)
    hitt = (rt == 1).astype(float)
    conft = confidence_variants(St)["margin"]

    # one global threshold tuned on dev for each target, applied to test: this is the
    # honest counterpart of the per-chapter policy (no threshold sees test data)
    global_dev = {}
    for target in res["target_precisions"]:
        tau = threshold_for_precision(confd, hitd, target)
        acc = conft >= tau
        global_dev[str(target)] = {
            "tau": round(float(tau), 4),
            "coverage": round(float(acc.mean()), 4),
            "precision": round(float(hitt[acc].mean()) if acc.any() else 0.0, 4),
            "n_accepted": int(acc.sum()),
        }
    res["global_threshold_M2_dev_tuned"] = global_dev

    per_chapter = {}
    for target in res["target_precisions"]:
        accepted = np.zeros(len(hitt), dtype=bool)
        for ch in np.unique(ct):
            m_d, m_t = cd == ch, ct == ch
            tau = threshold_for_precision(confd[m_d], hitd[m_d], target) if m_d.any() else np.inf
            accepted[m_t] = conft[m_t] >= tau
            per_chapter.setdefault(str(target), {})[str(ch)] = {
                "tau": round(float(tau), 4),
                "n_test": int(m_t.sum()),
                "accepted": int((conft[m_t] >= tau).sum()),
            }
        cov = float(accepted.mean())
        prec = float(hitt[accepted].mean()) if accepted.any() else 0.0
        per_chapter[str(target)]["_overall"] = {
            "coverage": round(cov, 4),
            "precision": round(prec, 4),
            "n_accepted": int(accepted.sum()),
        }
    res["per_chapter_thresholds_M2"] = per_chapter

    # ---- figure: (a) risk--coverage for M2 and the fusion, margin confidence
    #              (b) coverage at a target precision, global vs per-chapter policy
    fig, axes = plt.subplots(1, 2, figsize=(4.2, 1.32))
    ax = axes[0]
    for name, style in (("test", dict(color="black", lw=1.1)),
                        ("test_fused", dict(color="0.45", lw=1.1, ls="--"))):
        c = res["variants"][name]["curves"]["margin"]["curve_points"]
        ax.plot([x * 100 for x in c["coverage"]], [y * 100 for y in c["precision"]],
                label="M2 deployed" if name == "test" else "M7 fusion", **style)
    ax.axhline(res["variants"]["test"]["baseline_hit1"], color="0.7", lw=0.6, ls=":")
    ax.set_xlabel("coverage (%)")
    ax.set_ylabel("precision (%)")
    ax.legend(frameon=False, fontsize=5.5, loc="lower left")
    ax.set_xlim(0, 100)
    ax.set_ylim(0, 100)
    ax.set_title("(a) margin confidence", fontsize=7)

    ax = axes[1]
    targets = res["target_precisions"]
    xs = np.arange(len(targets))
    glob = [res["variants"]["test"]["curves"]["margin"]["coverage_at_precision"][str(t)] * 100
            for t in targets]
    perch = [per_chapter[str(t)]["_overall"]["coverage"] * 100 for t in targets]
    ax.bar(xs - 0.18, glob, width=0.34, color="0.25", label="one global threshold")
    ax.bar(xs + 0.18, perch, width=0.34, color="0.7", label="per-chapter thresholds")
    for x, v in zip(xs - 0.18, glob):
        ax.text(x, v + 1.5, f"{v:.0f}", ha="center", fontsize=5.5)
    for x, v in zip(xs + 0.18, perch):
        ax.text(x, v + 1.5, f"{v:.0f}", ha="center", fontsize=5.5)
    ax.set_xticks(xs)
    ax.set_xticklabels([f"{int(t * 100)}" for t in targets])
    ax.set_xlabel("target precision (%)")
    ax.set_ylabel("coverage (%)")
    ax.set_ylim(0, max(glob + perch) * 1.35)
    ax.legend(frameon=False, fontsize=5.5, loc="upper right")
    ax.set_title("(b) coverage at target precision", fontsize=7)
    fig.tight_layout(pad=0.15)
    fig.savefig(RESULTS / "fig_risk_coverage.pdf", bbox_inches="tight")
    fig.savefig(RESULTS / "fig_risk_coverage.png", dpi=300, bbox_inches="tight")

    # compact single-panel version of (a), for the page-limited submission
    fig1, ax1 = plt.subplots(figsize=(3.3, 1.30))
    for name, style in (("test", dict(color="black", lw=1.1, label="M2 deployed")),
                        ("test_fused", dict(color="0.45", lw=1.1, ls="--", label="M7 fusion"))):
        c = res["variants"][name]["curves"]["margin"]["curve_points"]
        ax1.plot([x * 100 for x in c["coverage"]], [y * 100 for y in c["precision"]], **style)
    ax1.axhline(res["variants"]["test"]["baseline_hit1"], color="0.7", lw=0.6, ls=":")
    ax1.set_xlabel("coverage (%)", fontsize=8)
    ax1.set_ylabel("precision (%)", fontsize=8)
    ax1.tick_params(labelsize=7)
    ax1.legend(frameon=False, fontsize=6.5, loc="lower left")
    ax1.set_xlim(0, 100)
    ax1.set_ylim(0, 100)
    fig1.tight_layout(pad=0.15)
    fig1.savefig(RESULTS / "fig_risk_coverage_single.pdf", bbox_inches="tight")

    (RESULTS / "risk_coverage.json").write_text(json.dumps(res, indent=2), "utf-8")
    summary = {
        name: {v: res["variants"][name]["curves"]["max"]["coverage_at_precision"] for v in ("",)}
        for name in res["variants"]
    }
    print(json.dumps({
        "baseline": {k: res["variants"][k]["baseline_hit1"] for k in res["variants"]},
        "M2 coverage_at_precision": res["variants"]["test"]["curves"]["max"]["coverage_at_precision"],
        "M2 precision_at_coverage": res["variants"]["test"]["curves"]["max"]["precision_at_coverage"],
        "fusion coverage_at_precision": res["variants"]["test_fused"]["curves"]["max"]["coverage_at_precision"],
        "per_chapter": {t: per_chapter[t]["_overall"] for t in per_chapter},
    }, indent=2))


if __name__ == "__main__":
    main()
