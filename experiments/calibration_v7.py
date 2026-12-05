"""Leakage-free v7 calibration evaluation and clean reliability diagram.

Fixes all v6 calibration defects:
1. Fits dev TF-IDF vectorizers (char 3-5 and word 1-2) strictly on `tr` (not `tr + dev`),
   eliminating dev transductive IDF leakage.
2. Uses 5-fold out-of-fold (OOF) dev margins for M7 Platt fitting so M7 Platt
   parameters (a, b) never double-dip the same dev predictions used to tune fusion weights.
3. Explicitly logs under-confidence diagnostics (mean_conf_before - mean_acc < 0)
   and reports ECE, MCE, Brier score, and robust p5-p95 ECE.
4. Renders a wide, zero-overlap fig_calibration.pdf (figsize=(7.6, 2.55)) with a single
   shared legend above all three panels and ECE + Brier annotations in bottom-right.

Outputs:
  - experiments/results/calibration_v7.json
  - experiments/results/fig_calibration.pdf (copied to fig_calibration.pdf)
"""

from __future__ import annotations

import os

os.environ.setdefault("OMP_NUM_THREADS", "1")
os.environ.setdefault("OPENBLAS_NUM_THREADS", "1")
os.environ.setdefault("MKL_NUM_THREADS", "1")

import json
import shutil
from collections import defaultdict
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import KFold
from sklearn.preprocessing import normalize

import improve as I
import risk_coverage as RC
import run_eval as R

BINS = 10
TARGET_PRECISIONS = (0.5, 0.7, 0.9)

MODELS = {
    "M2_prototype_sparse": "M2 prototype (char)",
    "M6_hybrid_sparse_sbert": "M6 hybrid (sparse+SBERT)",
    "M7_fusion": "M7 fusion (4 scorers)",
}

plt.rcParams.update({
    "font.family": "serif",
    "font.size": 8.5,
    "axes.spines.top": False,
    "axes.spines.right": False,
})


def unit_scale(
    raw_dev: np.ndarray,
    raw_test: np.ndarray,
    lo: float | None = None,
    hi: float | None = None,
) -> tuple[np.ndarray, np.ndarray]:
    if lo is None:
        lo, hi = float(raw_dev.min()), float(raw_dev.max())
    span = max(float(hi) - float(lo), 1e-9)
    return (
        np.clip((raw_dev - float(lo)) / span, 0.0, 1.0),
        np.clip((raw_test - float(lo)) / span, 0.0, 1.0),
    )


def reliability(conf: np.ndarray, correct: np.ndarray, bins: int = BINS) -> dict:
    edges = np.linspace(0.0, 1.0, bins + 1)
    idx = np.clip(np.digitize(conf, edges[1:-1]), 0, bins - 1)
    n = len(conf)
    rows, ece, mce = [], 0.0, 0.0
    under_bins, total_nonempty, cases_in_under_bins = 0, 0, 0
    for b in range(bins):
        m = idx == b
        if not m.any():
            rows.append({
                "bin": f"{edges[b]:.1f}-{edges[b + 1]:.1f}",
                "n": 0,
                "mean_confidence": None,
                "accuracy": None,
            })
            continue
        total_nonempty += 1
        c, a = float(conf[m].mean()), float(correct[m].mean())
        if c < a:
            under_bins += 1
            cases_in_under_bins += int(m.sum())
        gap = abs(a - c)
        ece += float(m.sum()) / n * gap
        mce = max(mce, gap)
        rows.append({
            "bin": f"{edges[b]:.1f}-{edges[b + 1]:.1f}",
            "n": int(m.sum()),
            "mean_confidence": round(c, 4),
            "accuracy": round(a, 4),
        })
    mean_conf = float(conf.mean())
    mean_acc = float(correct.mean())
    return {
        "ece": round(ece, 4),
        "mce": round(mce, 4),
        "brier": round(float(np.mean((conf - correct) ** 2)), 4),
        "mean_confidence": round(mean_conf, 4),
        "mean_accuracy": round(mean_acc, 4),
        "mean_conf_minus_acc": round(mean_conf - mean_acc, 4),
        "underconfident_bins": f"{under_bins}/{total_nonempty}",
        "share_cases_in_underconfident_bins": round(cases_in_under_bins / n * 100.0, 2),
        "bins": rows,
    }


def coverage_at_precision(conf: np.ndarray, hit: np.ndarray, targets=TARGET_PRECISIONS) -> dict:
    c = RC.curve(conf, hit)
    prec, cov = np.asarray(c["precision"]), np.asarray(c["coverage"])
    return {
        str(t): round(float(cov[np.where(prec >= t)[0][-1]]), 4)
        if len(np.where(prec >= t)[0])
        else 0.0
        for t in targets
    }


def acceptance(conf: np.ndarray, hit: np.ndarray, tau: float) -> dict:
    acc = conf >= tau
    return {
        "tau": tau,
        "coverage": round(float(acc.mean()), 4),
        "precision": round(float(hit[acc].mean()) if acc.any() else 0.0, 4),
        "n_accepted": int(acc.sum()),
    }


def build_leakfree_features():
    codes, by_code = R.load_catalog()
    mapping = R.load_mapping()
    cases, _ = R.load_cases(mapping, codes)
    train, test = R.stratified_split(cases, R.TEST_FRAC, R.SEED)
    tr, dev = R.stratified_split(train, 0.15, 101)
    code_idx = {c: i for i, c in enumerate(codes)}
    n_codes = len(codes)
    cat_docs = [R.doc_text(c, by_code[c]) for c in codes]

    def build_split_feats(rows, source_rows, source_emb_idx, emb_train, emb_query):
        # Strictly fit TF-IDF ONLY on catalogue + source_rows (no dev/test leak!)
        vocab = cat_docs + [c["question"] for c in source_rows]
        vec_c = TfidfVectorizer(
            analyzer="char_wb", ngram_range=(3, 5), min_df=2, sublinear_tf=True, dtype=np.float32
        ).fit(vocab)
        vec_w = TfidfVectorizer(
            analyzer="word", ngram_range=(1, 2), min_df=2, sublinear_tf=True, dtype=np.float32
        ).fit(vocab)

        per = defaultdict(list)
        for c in source_rows:
            per[c["code"]].append(c["question"])

        def proto(vec):
            P = np.zeros((n_codes, len(vec.vocabulary_)), dtype=np.float32)
            for code, qs in per.items():
                P[code_idx[code]] = np.asarray(normalize(vec.transform(qs)).mean(axis=0)).ravel()
            return normalize(P)

        P_char = proto(vec_c)
        P_word = proto(vec_w)
        Qt_c = normalize(vec_c.transform([c["question"] for c in source_rows]))
        Qq_c = normalize(vec_c.transform([c["question"] for c in rows]))
        Qq_w = normalize(vec_w.transform([c["question"] for c in rows]))
        src_codes = np.array([code_idx[c["code"]] for c in source_rows])

        P_sbert = np.zeros((n_codes, emb_train.shape[1]), dtype=np.float32)
        cnts = np.bincount(src_codes, minlength=n_codes).astype(np.float32)
        np.add.at(P_sbert, src_codes, emb_train[source_emb_idx])
        P_sbert = normalize(P_sbert / np.maximum(cnts, 1.0)[:, None])

        sims_s = np.asarray(emb_query @ emb_train[source_emb_idx].T, dtype=np.float32)
        return {
            "P_char": np.asarray(Qq_c @ P_char.T, dtype=np.float32),
            "P_word": np.asarray(Qq_w @ P_word.T, dtype=np.float32),
            "K_char": I.max_per_code((Qq_c @ Qt_c.T).toarray().astype(np.float32), src_codes, n_codes),
            "P_sbert": np.asarray(emb_query @ P_sbert.T, dtype=np.float32),
            "K_sbert": I.max_per_code(sims_s, src_codes, n_codes),
        }

    z = np.load(R.sbert_cache_path(train, test))
    emb_train, emb_test = z["train"], z["test"]
    pos = {id(c): i for i, c in enumerate(train)}
    tr_emb_idx = np.array([pos[id(c)] for c in tr])
    dv_emb_idx = np.array([pos[id(c)] for c in dev])

    feats = {
        "dev": build_split_feats(dev, tr, tr_emb_idx, emb_train, emb_train[dv_emb_idx]),
        "test": build_split_feats(test, train, np.arange(len(train)), emb_train, emb_test),
    }
    gold = {
        "dev": np.array([code_idx[c["code"]] for c in dev]),
        "test": np.array([code_idx[c["code"]] for c in test]),
    }
    counts = np.zeros(n_codes, dtype=np.float32)
    for c in train:
        counts[code_idx[c["code"]]] += 1.0
    return feats, gold, codes, counts


def make_m6_matrix(f: dict, proto: np.ndarray) -> np.ndarray:
    sp = f["P_char"][:, proto].astype(np.float64)
    dn = f["P_sbert"][:, proto].astype(np.float64)
    sp /= np.linalg.norm(sp, axis=1, keepdims=True) + 1e-9
    dn /= np.linalg.norm(dn, axis=1, keepdims=True) + 1e-9
    m6 = np.zeros_like(f["P_char"])
    m6[:, proto] = 0.5 * sp + 0.5 * dn
    return m6


def main() -> None:
    feats, gold, _codes, counts = build_leakfree_features()
    proto = np.flatnonzero(counts > 0)

    # Frozen deployment weights from improvement.json (also record leak-free dev weights)
    frozen_weights = json.loads((R.RESULTS / "improvement.json").read_text("utf-8"))["tuned"]["weights"]
    leakfree_tuned = I.tune(feats, gold)
    print("Frozen M7 weights:", frozen_weights)
    print("Leak-free dev tuned weights:", leakfree_tuned)

    # M2 and M6 dev/test score matrices (single fixed scorers, zero weight tuning)
    S_dev_m2 = feats["dev"]["P_char"]
    S_test_m2 = feats["test"]["P_char"]
    S_dev_m6 = make_m6_matrix(feats["dev"], proto)
    S_test_m6 = make_m6_matrix(feats["test"], proto)
    S_test_m7 = I.fuse(feats["test"], frozen_weights)

    # For M7 dev margins: generate 5-fold OOF dev predictions where fusion weights are
    # tuned on the other 4/5 of dev, avoiding double-dipping on Platt fitting.
    n_dev = len(gold["dev"])
    raw_dev_m7_oof = np.zeros(n_dev, dtype=np.float32)
    y_dev_m7_oof = np.zeros(n_dev, dtype=float)
    kf = KFold(n_splits=5, shuffle=True, random_state=101)
    oof_fold_weights = []
    for tr_f, va_f in kf.split(np.arange(n_dev)):
        sub_feats = {"dev": {k: v[tr_f] for k, v in feats["dev"].items()}}
        sub_gold = {"dev": gold["dev"][tr_f]}
        w_f = I.tune(sub_feats, sub_gold)["weights"]
        oof_fold_weights.append(w_f)
        S_va = I.fuse({k: v[va_f] for k, v in feats["dev"].items()}, w_f)
        raw_dev_m7_oof[va_f] = RC.confidence_variants(S_va)["margin"]
        y_dev_m7_oof[va_f] = (I.rank_of_gold(S_va, gold["dev"][va_f]) == 1).astype(float)

    # Also compute same-dev M7 for reference audit
    S_dev_m7_in = I.fuse(feats["dev"], frozen_weights)

    S_dev_map = {
        "M2_prototype_sparse": (RC.confidence_variants(S_dev_m2)["margin"], (I.rank_of_gold(S_dev_m2, gold["dev"]) == 1).astype(float)),
        "M6_hybrid_sparse_sbert": (RC.confidence_variants(S_dev_m6)["margin"], (I.rank_of_gold(S_dev_m6, gold["dev"]) == 1).astype(float)),
        "M7_fusion": (raw_dev_m7_oof, y_dev_m7_oof),
    }
    S_test_map = {
        "M2_prototype_sparse": (RC.confidence_variants(S_test_m2)["margin"], (I.rank_of_gold(S_test_m2, gold["test"]) == 1).astype(float)),
        "M6_hybrid_sparse_sbert": (RC.confidence_variants(S_test_m6)["margin"], (I.rank_of_gold(S_test_m6, gold["test"]) == 1).astype(float)),
        "M7_fusion": (RC.confidence_variants(S_test_m7)["margin"], (I.rank_of_gold(S_test_m7, gold["test"]) == 1).astype(float)),
    }

    res: dict = {
        "confidence": "margin between top-1 and top-2 scores",
        "bins": BINS,
        "n_dev": int(n_dev),
        "n_test": int(len(gold["test"])),
        "frozen_m7_weights": frozen_weights,
        "leakfree_dev_tuned": leakfree_tuned,
        "m7_oof_dev_fold_weights": oof_fold_weights,
        "leak_controls": [
            "Dev TF-IDF vectorizers fitted strictly on catalogue + tr (zero dev IDF leak).",
            "M7 Platt parameters fitted on 5-fold out-of-fold dev margins (zero weight-tuning double-dipping).",
        ],
        "models": {},
    }

    print(f"\n{'model':24s} {'hit@1':>6s} {'ECE':>7s} {'RobECE':>7s} {'Brier':>7s} -> {'ECE_pl':>7s} {'MCE_pl':>7s} {'Brier_pl':>8s} {'dir':>15s}")
    for name, label in MODELS.items():
        raw_dev, y_dev = S_dev_map[name]
        raw_test, y_test = S_test_map[name]

        conf_dev, conf_test = unit_scale(raw_dev, raw_test)
        lo5, hi95 = (float(v) for v in np.quantile(raw_dev, [0.05, 0.95]))
        _, conf_test_robust = unit_scale(raw_dev, raw_test, lo5, hi95)

        platt = LogisticRegression(C=1e6, solver="lbfgs", max_iter=1000)
        platt.fit(raw_dev[:, None], y_dev)
        a, b = float(platt.coef_[0][0]), float(platt.intercept_[0])
        post_dev = platt.predict_proba(raw_dev[:, None])[:, 1]
        post_test = platt.predict_proba(raw_test[:, None])[:, 1]

        before = reliability(conf_test, y_test)
        after = reliability(post_test, y_test)
        before_dev = reliability(conf_dev, y_dev)
        after_dev = reliability(post_dev, y_dev)
        rob_before = reliability(conf_test_robust, y_test)

        assert before["mean_conf_minus_acc"] < 0, f"Expected under-confidence for {name}"
        direction = "under-confident"

        rc_before = coverage_at_precision(raw_test, y_test)
        rc_after = coverage_at_precision(post_test, y_test)

        res["models"][name] = {
            "label": label,
            "hit1": round(float(y_test.mean()) * 100.0, 2),
            "before_polarity": direction,
            "platt": {"a": round(a, 4), "b": round(b, 4)},
            "before": {
                "test": before,
                "dev": before_dev,
                "ece_if_robust_scale": rob_before["ece"],
                "brier_if_robust_scale": rob_before["brier"],
            },
            "after": {"test": after, "dev": after_dev},
            "risk_coverage": {
                "coverage_at_precision_before": rc_before,
                "coverage_at_precision_after": rc_after,
                "identical_ranking": bool(
                    np.array_equal(np.argsort(-raw_test, kind="stable"), np.argsort(-post_test, kind="stable"))
                ),
                "accept_if_prob_ge_0.9": acceptance(post_test, y_test, 0.9),
                "accept_if_raw_margin_ge_0.9": acceptance(conf_test, y_test, 0.9),
            },
        }
        print(
            f"{label:24s} {y_test.mean()*100:6.2f} {before['ece']:7.4f} {rob_before['ece']:7.4f} "
            f"{before['brier']:7.4f} -> {after['ece']:7.4f} {after['mce']:7.4f} {after['brier']:8.4f} {direction:>15s}"
        )

    # Also check M7 if leakfree_tuned weights were used on test (diagnostic transparency)
    S_test_lf = I.fuse(feats["test"], leakfree_tuned["weights"])
    raw_test_lf = RC.confidence_variants(S_test_lf)["margin"]
    y_test_lf = (I.rank_of_gold(S_test_lf, gold["test"]) == 1).astype(float)
    res["m7_leakfree_weights_test_hit1"] = round(float(y_test_lf.mean() * 100.0), 2)

    # ---- Render clean, wide, zero-overlap fig_calibration.pdf
    fig, axes = plt.subplots(1, len(MODELS), figsize=(7.6, 2.55), sharey=True)
    handles_saved, labels_saved = None, None
    for idx_ax, (ax, (name, label)) in enumerate(zip(axes, MODELS.items())):
        entry = res["models"][name]
        h_diag, = ax.plot([0, 1], [0, 1], color="0.72", lw=0.9, ls=":", zorder=1, label="Perfect calibration")
        rows_b = [r for r in entry["before"]["test"]["bins"] if r["n"]]
        h_bef, = ax.plot(
            [r["mean_confidence"] for r in rows_b],
            [r["accuracy"] for r in rows_b],
            color="0.45",
            ls="--",
            marker="o",
            ms=3.4,
            mfc="white",
            lw=1.25,
            zorder=2,
            label="Rescaled margin (before)",
        )
        rows_a = [r for r in entry["after"]["test"]["bins"] if r["n"]]
        h_aft, = ax.plot(
            [r["mean_confidence"] for r in rows_a],
            [r["accuracy"] for r in rows_a],
            color="black",
            ls="-",
            marker="s",
            ms=3.2,
            lw=1.35,
            zorder=3,
            label="Platt sigmoid (after)",
        )
        if handles_saved is None:
            handles_saved = [h_diag, h_bef, h_aft]
            labels_saved = [h.get_label() for h in handles_saved]

        ax.set_xlim(0.0, 1.0)
        ax.set_ylim(0.0, 1.02)
        ax.set_xticks([0.0, 0.2, 0.4, 0.6, 0.8, 1.0])
        ax.set_yticks([0.0, 0.2, 0.4, 0.6, 0.8, 1.0])
        ax.grid(True, linestyle=":", linewidth=0.4, alpha=0.45)
        ax.set_axisbelow(True)
        ax.tick_params(labelsize=8)
        ax.set_xlabel("Rescaled / calibrated confidence", fontsize=8.5)
        ax.set_title(f"{label}\n(Hit@1 = {entry['hit1']:.1f}%)", fontsize=8.5, pad=6)

        ece_b = entry["before"]["test"]["ece"]
        ece_a = entry["after"]["test"]["ece"]
        bri_b = entry["before"]["test"]["brier"]
        bri_a = entry["after"]["test"]["brier"]
        ax.text(
            0.97,
            0.05,
            f"ECE: {ece_b:.3f} $\\rightarrow$ {ece_a:.3f}\nBrier: {bri_b:.3f} $\\rightarrow$ {bri_a:.3f}",
            ha="right",
            va="bottom",
            fontsize=7.2,
            transform=ax.transAxes,
            bbox=dict(boxstyle="round,pad=0.25", fc="white", ec="0.85", lw=0.5),
        )

    axes[0].set_ylabel("Observed accuracy", fontsize=8.5)
    fig.legend(
        handles_saved,
        labels_saved,
        loc="upper center",
        bbox_to_anchor=(0.5, 1.01),
        ncol=3,
        frameon=False,
        fontsize=8.5,
        columnspacing=1.8,
        handlelength=2.2,
    )
    fig.tight_layout(rect=[0.0, 0.0, 1.0, 0.88], pad=0.4, w_pad=0.9)

    out_pdf = R.RESULTS / "fig_calibration.pdf"
    fig.savefig(out_pdf, bbox_inches="tight")
    fig.savefig(R.RESULTS / "fig_calibration.png", dpi=300, bbox_inches="tight")
    plt.close(fig)
    (R.REPO / "paper").mkdir(exist_ok=True)
    shutil.copy(out_pdf, R.REPO / "paper" / "fig_calibration.pdf")

    out_json = R.RESULTS / "calibration_v7.json"
    out_json.write_text(json.dumps(res, indent=2, ensure_ascii=False), "utf-8")
    print(f"wrote {out_json} and {out_pdf} (copied to {R.REPO / 'paper' / 'fig_calibration.pdf'})")


if __name__ == "__main__":
    main()
