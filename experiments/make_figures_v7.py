"""Generate updated v7 Fig. 2 (fig_retrieval_hitk.pdf) from v7_remediation.json.

Fixes all v6 Fig. 2 defects:
1. Exact Table order: M0 -> M1 -> BM25 (1g) -> M2 (char) -> M2b (word) ->
   BM25 (1-2g) -> M3 -> M4 -> M5 -> M6 -> M7.
2. Includes BM25 (1g and 1-2g), M2b (word), and M7 (50.4% Hit@1).
3. Uses standard half-up integer rounding (Decimal ROUND_HALF_UP) on bar labels.
4. Draws 95% Wilson CI error bars on Hit@1 bars without label collisions.

Outputs:
  - experiments/results/fig_hitk.pdf (and .png for visual inspection)
  - fig_retrieval_hitk.pdf (root, included by paper1_emr_ai_v7.tex)
"""

from __future__ import annotations

import json
import shutil
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np

BASE = Path(__file__).resolve().parent
RESULTS = BASE / "results"
REPO = BASE.parent

plt.rcParams.update({
    "font.family": "serif",
    "font.size": 8.0,
    "axes.spines.top": False,
    "axes.spines.right": False,
    "hatch.linewidth": 0.55,
})

ORDER = [
    "M0_official_label",
    "M1_enriched_label",
    "BM25_word1",
    "M2_prototype_sparse",
    "M2b_prototype_word",
    "BM25_word12",
    "M3_prototype_lsa256",
    "M4_chapter_cascade",
    "M5_prototype_sbert",
    "M5v_vihealthbert_mean",
    "M6_hybrid_sparse_sbert",
    "M7_fusion_4scorers",
]

SHORT = {
    "M0_official_label": "M0\nlabel",
    "M1_enriched_label": "M1\n+names",
    "BM25_word1": "BM25\n(1g)",
    "M2_prototype_sparse": "M2\nchar",
    "M2b_prototype_word": "M2b\nword",
    "BM25_word12": "BM25\n(1-2g)",
    "M3_prototype_lsa256": "M3\nLSA",
    "M4_chapter_cascade": "M4\ncasc.",
    "M5_prototype_sbert": "M5\nSBERT",
    "M5v_vihealthbert_mean": "M5v\nViHB",
    "M6_hybrid_sparse_sbert": "M6\nhybrid",
    "M7_fusion_4scorers": "M7\nfusion",
}


def round_half_up(v: float) -> int:
    return int(Decimal(str(v)).quantize(Decimal("1"), rounding=ROUND_HALF_UP))


def main() -> None:
    data = json.loads((RESULTS / "v7_remediation.json").read_text("utf-8"))
    res = dict(data["main_table_v7"])
    vhb_path = RESULTS / "v8_vihealthbert.json"
    if vhb_path.exists():
        vhb = json.loads(vhb_path.read_text("utf-8"))
        res["M5v_vihealthbert_mean"] = vhb["results"]["M5v_vihealthbert_mean"]
    methods = [m for m in ORDER if m in res]
    x = np.arange(len(methods))
    w = 0.255

    fig, ax = plt.subplots(figsize=(7.9, 2.55))
    style = [
        ("Hit@1 (95% CI)", "hit1", "0.78", "//"),
        ("Hit@3", "hit3", "0.48", "\\\\"),
        ("Hit@5", "hit5", "0.18", ".."),
    ]
    for i, (name, key, grey, hatch) in enumerate(style):
        vals = np.array([res[m][key] for m in methods], dtype=float)
        xpos = x + (i - 1) * w
        yerr = None
        top_anchor = vals.copy()
        if key == "hit1":
            lo = np.array([max(0.0, res[m][key] - res[m]["hit1_ci95"][0]) for m in methods])
            hi = np.array([max(0.0, res[m]["hit1_ci95"][1] - res[m][key]) for m in methods])
            yerr = np.vstack([lo, hi])
            top_anchor = vals + hi

        bars = ax.bar(
            xpos,
            vals,
            w,
            label=name,
            color=grey,
            edgecolor="black",
            linewidth=0.55,
            hatch=hatch,
            yerr=yerr,
            capsize=2.0 if yerr is not None else 0,
            error_kw=dict(elinewidth=0.8, capthick=0.8, ecolor="black") if yerr is not None else None,
            zorder=3,
        )
        for b, anchor, v in zip(bars, top_anchor, vals):
            lbl = f"{round_half_up(v)}"
            ax.text(
                b.get_x() + b.get_width() / 2,
                anchor + 1.3,
                lbl,
                ha="center",
                va="bottom",
                fontsize=6.2,
                bbox=dict(fc="white", ec="none", pad=0.25, alpha=0.85),
                zorder=4,
            )

    ax.set_xticks(x)
    ax.set_xticklabels([SHORT[m] for m in methods], fontsize=7.4)
    ax.set_ylabel("Retrieval accuracy (%)", fontsize=8.5)
    ax.set_ylim(0, 86)
    ax.set_yticks([0, 20, 40, 60, 80])
    ax.tick_params(axis="y", labelsize=8.0)
    ax.legend(
        frameon=False,
        ncol=3,
        loc="upper center",
        bbox_to_anchor=(0.5, 1.13),
        fontsize=8.0,
        handlelength=1.6,
        columnspacing=1.8,
    )
    ax.grid(axis="y", linewidth=0.35, alpha=0.45, zorder=0)
    ax.set_axisbelow(True)
    fig.tight_layout(pad=0.25)

    out_pdf = RESULTS / "fig_hitk.pdf"
    out_png = RESULTS / "fig_hitk.png"
    fig.savefig(out_pdf, bbox_inches="tight")
    fig.savefig(out_png, dpi=300, bbox_inches="tight")
    plt.close(fig)
    (REPO / "paper").mkdir(exist_ok=True)
    shutil.copy(out_pdf, REPO / "paper" / "fig_retrieval_hitk.pdf")
    print(f"wrote {out_pdf} and copied to {REPO / 'paper' / 'fig_retrieval_hitk.pdf'}")


if __name__ == "__main__":
    main()
