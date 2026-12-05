"""Is the retrieval confidence a usable probability?  (calibration analysis)

The selective-prediction view in risk_coverage.py thresholds the margin between
the top-1 and top-2 scores.  A margin is a ranking signal, not a probability: this
script asks how far it is from P(Hit@1), and whether a Platt sigmoid fitted on the
development slice turns it into one.

Everything is fitted on the training split only.  The Platt map is fitted on the
15% development slice carved out of training (same split calls as improve.py and
risk_coverage.py); the test split is only ever scored.

Reported per model (M2 prototype sparse, M6 hybrid sparse+SBERT, M7 fused 4 scorers):
  * ECE, MCE and Brier score with 10 equal-width bins, plus the reliability table
  * the same statistics after Platt scaling, and whether the risk--coverage
    conclusion of the paper changes

Outputs experiments/results/calibration.json and results/fig_calibration.pdf
"""

from __future__ import annotations

import json

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
from sklearn.linear_model import LogisticRegression

import improve as I
import risk_coverage as RC

BINS = 10
TARGET_PRECISIONS = (0.5, 0.7, 0.9)

MODELS = {
    "M2_prototype_sparse": "M2 prototype",
    "M6_hybrid_sparse_sbert": "M6 hybrid",
    "M7_fusion": "M7 fusion",
}


def unit_scale(raw_dev: np.ndarray, raw_test: np.ndarray,
               lo: float | None = None, hi: float | None = None
               ) -> tuple[np.ndarray, np.ndarray]:
    """Affine map to [0, 1] using the dev range only (both slices get the same map).

    Margins of the z-scored fusion are not bounded by 1, so the raw confidence has
    to be put on a probability-like scale before it can be binned.  This is a
    monotone rescaling fitted on dev, not a calibration: it is the "before" state
    the Platt sigmoid is compared against.  The binning of the "before" curve
    depends on this placement; a robust (p5-p95) placement is reported alongside.
    """
    if lo is None:
        lo, hi = float(raw_dev.min()), float(raw_dev.max())
    span = max(float(hi) - float(lo), 1e-9)
    return (np.clip((raw_dev - float(lo)) / span, 0.0, 1.0),
            np.clip((raw_test - float(lo)) / span, 0.0, 1.0))


def reliability(conf: np.ndarray, correct: np.ndarray, bins: int = BINS) -> dict:
    """Equal-width reliability table over [0, 1] plus ECE, MCE and Brier."""
    edges = np.linspace(0.0, 1.0, bins + 1)
    idx = np.clip(np.digitize(conf, edges[1:-1]), 0, bins - 1)
    n = len(conf)
    rows, ece, mce = [], 0.0, 0.0
    for b in range(bins):
        m = idx == b
        if not m.any():
            rows.append({"bin": f"{edges[b]:.1f}-{edges[b + 1]:.1f}", "n": 0,
                         "mean_confidence": None, "accuracy": None})
            continue
        c, a = float(conf[m].mean()), float(correct[m].mean())
        gap = abs(a - c)
        ece += float(m.sum()) / n * gap
        mce = max(mce, gap)
        rows.append({"bin": f"{edges[b]:.1f}-{edges[b + 1]:.1f}", "n": int(m.sum()),
                     "mean_confidence": round(c, 4), "accuracy": round(a, 4)})
    return {"ece": round(ece, 4), "mce": round(mce, 4),
            "brier": round(float(np.mean((conf - correct) ** 2)), 4), "bins": rows}


def coverage_at_precision(conf: np.ndarray, hit: np.ndarray, targets=TARGET_PRECISIONS) -> dict:
    """Same grid and same rule as risk_coverage.main()."""
    c = RC.curve(conf, hit)
    prec, cov = np.asarray(c["precision"]), np.asarray(c["coverage"])
    out = {}
    for target in targets:
        ok = np.where(prec >= target)[0]
        out[str(target)] = round(float(cov[ok[-1]]), 4) if len(ok) else 0.0
    return out


def acceptance(conf: np.ndarray, hit: np.ndarray, tau: float) -> dict:
    acc = conf >= tau
    return {"tau": tau, "coverage": round(float(acc.mean()), 4),
            "precision": round(float(hit[acc].mean()) if acc.any() else 0.0, 4),
            "n_accepted": int(acc.sum())}


def main() -> None:
    feats, gold, _codes, counts = I.build_features()
    if "P_sbert" not in feats["test"]:
        raise SystemExit("SBERT cache missing: M6 and M7 cannot be scored")
    proto = np.flatnonzero(counts > 0)
    weights = I.tune(feats, gold)["weights"]
    print(f"fusion weights tuned on dev: {weights}")

    def score_matrices(split: str) -> dict:
        f = feats[split]
        sp = f["P_char"][:, proto].astype(np.float64)
        dn = f["P_sbert"][:, proto].astype(np.float64)
        sp /= np.linalg.norm(sp, axis=1, keepdims=True) + 1e-9
        dn /= np.linalg.norm(dn, axis=1, keepdims=True) + 1e-9
        m6 = np.zeros_like(f["P_char"])
        m6[:, proto] = 0.5 * sp + 0.5 * dn
        return {"M2_prototype_sparse": f["P_char"], "M6_hybrid_sparse_sbert": m6,
                "M7_fusion": I.fuse(f, weights)}

    S_dev, S_test = score_matrices("dev"), score_matrices("test")
    hit_dev = {k: (I.rank_of_gold(v, gold["dev"]) == 1).astype(float)
               for k, v in S_dev.items()}
    hit_test = {k: (I.rank_of_gold(v, gold["test"]) == 1).astype(float)
                for k, v in S_test.items()}

    res: dict = {
        "confidence": "margin between the top-1 and top-2 scores "
                      "(same scalar risk_coverage.py thresholds)",
        "bins": BINS,
        "n_dev": int(len(gold["dev"])),
        "n_test": int(len(gold["test"])),
        "fusion_weights_dev_tuned": weights,
        "fitting": "Platt sigmoid fitted on the 15% development slice of the training "
                   "split; the test split is only scored. The 'before' confidence is "
                   "the same margin affinely rescaled to [0,1] with the dev range.",
        "models": {},
    }
    print(f"\n{'model':22s} {'n':>5s} {'hit@1':>6s} {'ECE':>7s} {'MCE':>7s} {'Brier':>7s}"
          f" {'ECE_platt':>10s} {'MCE_platt':>10s} {'Brier_platt':>12s}")
    for name, label in MODELS.items():
        raw_dev = RC.confidence_variants(S_dev[name])["margin"]
        raw_test = RC.confidence_variants(S_test[name])["margin"]
        conf_dev, conf_test = unit_scale(raw_dev, raw_test)
        lo5, hi95 = (float(v) for v in np.quantile(raw_dev, [0.05, 0.95]))
        _, conf_test_robust = unit_scale(raw_dev, raw_test, lo5, hi95)
        y_dev, y_test = hit_dev[name], hit_test[name]

        platt = LogisticRegression(C=1e6, solver="lbfgs", max_iter=1000)
        platt.fit(raw_dev[:, None], y_dev)
        a, b = float(platt.coef_[0][0]), float(platt.intercept_[0])
        post_dev = platt.predict_proba(raw_dev[:, None])[:, 1]
        post_test = platt.predict_proba(raw_test[:, None])[:, 1]

        before = reliability(conf_test, y_test)
        after = reliability(post_test, y_test)
        # sanity: the sigmoid is conditional on the training data, so dev reliability
        # should improve too (reported, not tuned on further)
        before_dev = reliability(conf_dev, y_dev)
        after_dev = reliability(post_dev, y_dev)

        rc_before = coverage_at_precision(raw_test, y_test)
        rc_after = coverage_at_precision(post_test, y_test)
        res["models"][name] = {
            "label": label,
            "hit1": round(float(y_test.mean()) * 100, 2),
            "platt": {"a": round(a, 4), "b": round(b, 4)},
            "before": {"test": before, "dev": before_dev,
                       "ece_if_robust_scale": reliability(conf_test_robust, y_test)["ece"]},
            "after": {"test": after, "dev": after_dev},
            "risk_coverage": {
                "coverage_at_precision_before": rc_before,
                "coverage_at_precision_after": rc_after,
                "identical_ranking": bool(np.array_equal(
                    np.argsort(-raw_test, kind="stable"), np.argsort(-post_test, kind="stable"))),
                "accept_if_prob_ge_0.9": acceptance(post_test, y_test, 0.9),
                "accept_if_raw_margin_ge_0.9": acceptance(conf_test, y_test, 0.9),
            },
        }
        print(f"{label:22s} {len(y_test):5d} {y_test.mean() * 100:6.2f} "
              f"{before['ece']:7.4f} {before['mce']:7.4f} {before['brier']:7.4f} "
              f"{after['ece']:10.4f} {after['mce']:10.4f} {after['brier']:12.4f}")

    # ---- figure: one reliability panel per model, before vs after Platt
    fig, axes = plt.subplots(1, len(MODELS), figsize=(6.3, 1.75))
    for ax, (name, label) in zip(axes, MODELS.items()):
        entry = res["models"][name]
        ax.plot([0, 1], [0, 1], color="0.85", lw=0.6, zorder=0)
        for key, style in (("before", dict(color="0.55", ls="--", marker="o", ms=2.2,
                                           mfc="white", label="raw margin")),
                           ("after", dict(color="black", marker="s", ms=2.0,
                                          label="Platt scaling"))):
            rows = [r for r in entry[key]["test"]["bins"] if r["n"]]
            ax.plot([r["mean_confidence"] for r in rows], [r["accuracy"] for r in rows],
                    lw=0.9, **style)
        ax.set_xlim(0, 1)
        ax.set_ylim(0, 1)
        ax.set_xlabel("confidence", fontsize=8)
        ax.tick_params(labelsize=7)
        ax.set_title(f"{label}  (Hit@1 {entry['hit1']:.1f}%)", fontsize=7)
        ax.text(0.97, 0.04,
                f"ECE {entry['before']['test']['ece']:.3f} $\\rightarrow$ "
                f"{entry['after']['test']['ece']:.3f}",
                ha="right", va="bottom", fontsize=5.5, transform=ax.transAxes)
        ax.legend(frameon=False, fontsize=5.2, loc="upper left", handlelength=1.2)
    axes[0].set_ylabel("accuracy", fontsize=8)
    fig.tight_layout(pad=0.15)
    fig.savefig(RC.RESULTS / "fig_calibration.pdf", bbox_inches="tight")

    res["conclusion"] = (
        "Platt scaling is a monotone map of the same margin, so the risk--coverage "
        "curve is unchanged (identical coverage_at_precision before/after); it changes "
        "what a probability threshold means, not the ordering of cases.")
    (RC.RESULTS / "calibration.json").write_text(json.dumps(res, indent=2), "utf-8")

    print("\nreliability table (test, Platt-scaled):")
    for name, label in MODELS.items():
        print(f"  {label}: " + " ".join(
            f"{r['bin']}:{r['mean_confidence']:.2f}/{r['accuracy']:.2f}({r['n']})"
            for r in res["models"][name]["after"]["test"]["bins"] if r["n"]))
    print("\nplatt coefficients:", {k: v["platt"] for k, v in res["models"].items()})
    print("raw-confidence ECE depends on the [0,1] placement; with a robust p5-p95 dev "
          "range instead of min-max:", {k: v["before"]["ece_if_robust_scale"]
                                       for k, v in res["models"].items()})
    print("risk-coverage conclusion:", res["conclusion"])
    print("wrote", RC.RESULTS / "calibration.json", "and", RC.RESULTS / "fig_calibration.pdf")


if __name__ == "__main__":
    main()
