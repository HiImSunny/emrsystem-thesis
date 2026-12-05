"""Figures + LaTeX table for the ICD-10 retrieval evaluation.

Run after run_eval.py:

    python experiments/make_figures.py
"""

from __future__ import annotations

import json
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np

BASE = Path(__file__).resolve().parent
RESULTS = BASE / "results"
DATA = json.loads((RESULTS / "results.json").read_text("utf-8"))

plt.rcParams.update({
    "font.family": "serif",
    "font.size": 8,
    "axes.spines.top": False,
    "axes.spines.right": False,
    "hatch.linewidth": 0.6,
})

LABELS = {
    "M0_official_label": "M0 label match (no grounding)",
    "M1_enriched_label": "M1 label + disease names",
    "M2_prototype_sparse": "M2 prototype (deployed)",
    "M3_prototype_lsa256": "M3 prototype + LSA-256",
    "M4_chapter_cascade": "M4 chapter cascade",
    "M5_prototype_sbert": "M5 prototype + SBERT",
    "M6_hybrid_sparse_sbert": "M6 hybrid sparse+SBERT",
}
ORDER = ["M0_official_label", "M1_enriched_label", "M2_prototype_sparse",
         "M3_prototype_lsa256", "M5_prototype_sbert", "M6_hybrid_sparse_sbert",
         "M4_chapter_cascade"]
SHORT = {
    "M0_official_label": "M0\nlabel",
    "M1_enriched_label": "M1\n+names",
    "M2_prototype_sparse": "M2\nprototype",
    "M3_prototype_lsa256": "M3\nLSA-256",
    "M5_prototype_sbert": "M5\nSBERT",
    "M6_hybrid_sparse_sbert": "M6\nhybrid",
    "M4_chapter_cascade": "M4\ncascade",
}


def fig_hitk() -> None:
    res = DATA["main_results"]
    methods = [m for m in ORDER if m in res]
    x = np.arange(len(methods))
    w = 0.26
    fig, ax = plt.subplots(figsize=(4.5, 1.95))
    style = [("Hit@1", "hit1", 0.75, "//"), ("Hit@3", "hit3", 0.45, "\\\\"),
             ("Hit@5", "hit5", 0.15, "..")]
    for i, (name, key, grey, hatch) in enumerate(style):
        vals = [res[m][key] for m in methods]
        bars = ax.bar(x + (i - 1) * w, vals, w, label=name, color=str(grey),
                      edgecolor="black", linewidth=0.5, hatch=hatch)
        for b, v in zip(bars, vals):
            ax.text(b.get_x() + b.get_width() / 2, v + 1.2, f"{v:.0f}", ha="center",
                    va="bottom", fontsize=5.6,
                    bbox=dict(fc="white", ec="none", pad=0.4))
    ax.set_xticks(x)
    ax.set_xticklabels([SHORT[m] for m in methods], fontsize=6.4)
    ax.set_ylabel("Retrieval accuracy (%)")
    ax.set_ylim(0, 75)
    ax.legend(frameon=False, ncol=3, loc="upper center", bbox_to_anchor=(0.5, 1.18),
              fontsize=6.6, handlelength=1.2, columnspacing=1.0)
    ax.grid(axis="y", linewidth=0.3, alpha=0.4)
    ax.set_axisbelow(True)
    fig.tight_layout()
    for ext in ("pdf", "png"):
        fig.savefig(RESULTS / f"fig_hitk.{ext}", dpi=300)
    plt.close(fig)


def fig_chapter() -> None:
    chapters = DATA["hit1_by_icd_chapter"]
    items = sorted(chapters.items(), key=lambda kv: -kv[1]["n_cases"])[:12]
    names = [k for k, _ in items]
    vals = [v["hit1_M2"] for _, v in items]
    ns = [v["n_cases"] for _, v in items]
    fig, ax = plt.subplots(figsize=(6.4, 2.45))
    x = np.arange(len(items))
    bars = ax.bar(x, vals, 0.62, color="0.55", edgecolor="black", linewidth=0.5, hatch="//")
    for b, v in zip(bars, vals):
        ax.text(b.get_x() + b.get_width() / 2, v + 1.0, f"{v:.0f}", ha="center",
                va="bottom", fontsize=6.5, bbox=dict(fc="white", ec="none", pad=0.4))
    ax.axhline(DATA["main_results"]["M2_prototype_sparse"]["hit1"], color="black",
               linewidth=0.8, linestyle="--")
    ax.set_xticks(x)
    ax.set_xticklabels([f"{c}\nn={n}" for c, n in zip(names, ns)], fontsize=6.8)
    hit1 = DATA["main_results"]["M2_prototype_sparse"]["hit1"]
    ax.set_xlabel(f"ICD-10 chapter (12 largest in the test split; dashed line = overall Hit@1 {hit1:.1f}%)",
                  fontsize=6.8)
    ax.set_ylabel("Hit@1 (%)")
    ax.set_ylim(0, 65)
    ax.grid(axis="y", linewidth=0.3, alpha=0.4)
    ax.set_axisbelow(True)
    fig.tight_layout()
    for ext in ("pdf", "png"):
        fig.savefig(RESULTS / f"fig_chapter.{ext}", dpi=300)
    plt.close(fig)


def table_tex() -> None:
    res = DATA["main_results"]
    sig = DATA["significance"]
    rows = []
    for m in ORDER:
        if m not in res:
            continue
        r = res[m]
        label = LABELS[m]
        if m == "M2_prototype_sparse":
            label = "\\textbf{M2 prototype (recommended)}"
        rows.append(
            f"{label} & {r['hit1']:.2f} [{r['hit1_ci95'][0]:.1f}, {r['hit1_ci95'][1]:.1f}] & "
            f"{r['hit3']:.2f} & {r['hit5']:.2f} & {r['mrr']:.3f} & {r['total_ms']:.1f} \\\\")
    body = "\n".join(rows)
    ds = DATA["dataset"]
    caption = (
        "Open-set ICD-10 retrieval on the held-out split "
        f"($n={ds['n_test']}$ narratives, {DATA['catalog']['distinct_3char_codes']} candidate "
        "3-character codes). Hit@$k$: correct code within the top $k$; MRR: mean reciprocal "
        "rank; latency is the mean per-query cost (query encoding + full-catalogue ranking) "
        "on one CPU thread."
    )
    tex = f"""\\begin{{table}}[htbp]
\\centering
\\caption{{{caption}}}
\\label{{tab:retrieval}}
\\footnotesize
\\renewcommand{{\\arraystretch}}{{1.1}}
\\begin{{tabular}}{{lrrrrr}}
\\toprule
Method & Hit@1 [95\\% CI] & Hit@3 & Hit@5 & MRR & Lat. (ms) \\\\
\\midrule
{body}
\\bottomrule
\\end{{tabular}}
\\end{{table}}
"""
    (RESULTS / "table_retrieval.tex").write_text(tex, "utf-8")


def report() -> None:
    res = DATA["main_results"]
    sig = DATA["significance"]
    lines = [f"n_test = {DATA['dataset']['n_test']}, codes = {DATA['catalog']['distinct_3char_codes']}",
             "", "method,Hit@1,Hit@3,Hit@5,MRR,total_ms"]
    for m in ORDER:
        if m in res:
            r = res[m]
            lines.append(f"{m},{r['hit1']},{r['hit3']},{r['hit5']},{r['mrr']},{r['total_ms']}")
    lines += ["", "significance:"] + [f"  {k}: b={v['b_only']} c={v['c_only']} p={v['p_value']}"
                                      for k, v in sig.items()]
    (RESULTS / "summary.txt").write_text("\n".join(lines) + "\n", "utf-8")


def publish_figures() -> None:
    """Copy the generated PDFs next to the paper, which includes them by filename."""
    import shutil
    for name in ("fig_hitk.pdf", "fig_chapter.pdf"):
        shutil.copy(RESULTS / name, BASE.parent / ("fig_retrieval_" + name.split("_")[1]))


if __name__ == "__main__":
    fig_hitk()
    fig_chapter()
    table_tex()
    report()
    publish_figures()
    print("wrote figures, table_retrieval.tex, summary.txt")
    print((RESULTS / "table_retrieval.tex").read_text("utf-8"))
