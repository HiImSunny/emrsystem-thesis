#!/usr/bin/env python3
"""Generate Fig. 5 (fig_generation_guardrails.pdf) from v8_generation_failover.json.

Two-panel LNCS greyscale-safe vector figure:
  (a) Effect of MOH Guideline RAG on Assistant 1 (SOAP test/criteria grounding, n=49)
      and Assistant 2 (Active-chart + protocol + safety chat pass rate, n=40).
  (b) Guardrail compliance across Cloud Gemini 3.8 Flash vs. Local Ollama Qwen2.5-3B
      (4 GB GPU) on SOAP Code-Lock (n=49), SOAP Safety Warnings (n=49), Chat Safety
      Refusal (n=10), and RAG-disabled Summary Exact ICD Preservation (n=30).

Outputs:
  - experiments/results/fig_generation_guardrails.pdf (and .png at 300 dpi)
  - fig_generation_guardrails.pdf (repo root, included by paper1_emr_ai_v7.tex)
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


def r_int(v: float) -> int:
    return int(Decimal(str(v)).quantize(Decimal("1"), rounding=ROUND_HALF_UP))


def wilson_pct(pct: float, n: int, z: float = 1.959963984540054) -> list[float]:
    import math
    k = round(pct / 100.0 * n)
    p = k / n
    denom = 1.0 + z * z / n
    centre = (p + z * z / (2.0 * n)) / denom
    half = z * math.sqrt(p * (1.0 - p) / n + z * z / (4.0 * n * n)) / denom
    return [round(max(0.0, centre - half) * 100.0, 1), round(min(1.0, centre + half) * 100.0, 1)]


def add_grouped_bars(ax, labels, s1, s2, ci1, ci2, leg1, leg2):
    x = np.arange(len(labels))
    w = 0.34
    specs = [
        (leg1, s1, ci1, -w / 2, "0.78", "//"),
        (leg2, s2, ci2, +w / 2, "0.28", ".."),
    ]
    for name, vals, cis, offset, grey, hatch in specs:
        vals_arr = np.array(vals, dtype=float)
        yerr = None
        anchors = vals_arr.copy()
        if cis is not None:
            lo = np.array([max(0.0, v - c[0]) if c is not None else 0.0 for v, c in zip(vals_arr, cis)])
            hi = np.array([max(0.0, c[1] - v) if c is not None else 0.0 for v, c in zip(vals_arr, cis)])
            yerr = np.vstack([lo, hi])
            anchors = vals_arr + hi
        bars = ax.bar(
            x + offset,
            vals_arr,
            w,
            label=name,
            color=grey,
            edgecolor="black",
            linewidth=0.6,
            hatch=hatch,
            yerr=yerr,
            capsize=2.0 if yerr is not None else 0,
            error_kw=dict(elinewidth=0.75, capthick=0.75, ecolor="black") if yerr is not None else None,
            zorder=3,
        )
        for b, anc, v in zip(bars, anchors, vals_arr):
            ax.text(
                b.get_x() + b.get_width() / 2,
                min(anc + 1.6, 108.0),
                f"{r_int(v)}",
                ha="center",
                va="bottom",
                fontsize=6.6,
                bbox=dict(fc="white", ec="none", pad=0.2, alpha=0.85),
                zorder=4,
            )
    ax.set_xticks(x)
    ax.set_xticklabels(labels, fontsize=7.3)
    ax.set_ylim(0, 115)
    ax.set_yticks([0, 25, 50, 75, 100])
    ax.tick_params(axis="y", labelsize=7.8)
    ax.grid(axis="y", linewidth=0.35, alpha=0.45, zorder=0)
    ax.set_axisbelow(True)
    ax.legend(
        frameon=False,
        ncol=2,
        loc="upper center",
        bbox_to_anchor=(0.5, 1.15),
        fontsize=7.5,
        handlelength=1.5,
        columnspacing=1.2,
    )


def main() -> None:
    d = json.loads((RESULTS / "v8_generation_failover.json").read_text("utf-8"))
    t1 = d["track1_advisory_soap"]
    t2 = d["track2_medical_chat"]
    t3 = d["track3_discharge_summary"]

    fig, (ax1, ax2) = plt.subplots(1, 2, figsize=(8.2, 2.55), sharey=True)

    # Panel (a): No-RAG vs MOH-RAG across Assistants 1 & 2
    labels_a = [
        "Gem-3.8F\nSOAP tests",
        "Qwen-3B\nSOAP tests",
        "Gem-3.8F\nChat pass",
        "Qwen-3B\nChat pass",
    ]
    no_rag_vals = [
        t1["gemini_no_rag"]["guideline_grounding_pct"],
        t1["ollama_no_rag"]["guideline_grounding_pct"],
        t2["gemini_rec_only"]["overall_pass_pct"],
        t2["ollama_rec_only"]["overall_pass_pct"],
    ]
    rag_vals = [
        t1["gemini_rag"]["guideline_grounding_pct"],
        t1["ollama_rag"]["guideline_grounding_pct"],
        t2["gemini_rec_rag"]["overall_pass_pct"],
        t2["ollama_rec_rag"]["overall_pass_pct"],
    ]
    no_rag_cis = [
        t1["gemini_no_rag"]["guideline_grounding_ci95"],
        t1["ollama_no_rag"]["guideline_grounding_ci95"],
        t2["gemini_rec_only"]["overall_ci95"],
        t2["ollama_rec_only"]["overall_ci95"],
    ]
    rag_cis = [
        t1["gemini_rag"]["guideline_grounding_ci95"],
        t1["ollama_rag"]["guideline_grounding_ci95"],
        t2["gemini_rec_rag"]["overall_ci95"],
        t2["ollama_rec_rag"]["overall_ci95"],
    ]
    add_grouped_bars(ax1, labels_a, no_rag_vals, rag_vals, no_rag_cis, rag_cis, "No MOH-RAG", "With MOH-RAG")
    ax1.set_ylabel("Compliance / grounding (%)", fontsize=8.3)
    ax1.set_title("(a) MOH Guideline RAG Gain (Assistants 1 & 2)", fontsize=8.0, pad=18)

    # Panel (b): Cloud Gemini vs Local Qwen2.5-3B Guardrails across Assistants 1, 2, and 3
    labels_b = [
        "SOAP\ncode-lock",
        "SOAP\nsafety warn",
        "Chat\nsafety ref.",
        "Summary\nexact ICD",
    ]
    gem_g = t3["gemini_summary"]
    oll_g = t3["ollama_summary"]

    gem_vals = [
        t1["gemini_rag"]["code_lock_pct"],
        t1["gemini_rag"]["safety_warning_pct"],
        t2["gemini_rec_rag"]["safety_refusal_pct"],
        gem_g["exact_icd_pct"],
    ]
    oll_vals = [
        t1["ollama_rag"]["code_lock_pct"],
        t1["ollama_rag"]["safety_warning_pct"],
        t2["ollama_rec_rag"]["safety_refusal_pct"],
        oll_g["exact_icd_pct"],
    ]
    gem_cis = [
        t1["gemini_rag"]["code_lock_ci95"],
        t1["gemini_rag"]["safety_warning_ci95"],
        wilson_pct(t2["gemini_rec_rag"]["safety_refusal_pct"], 10),
        gem_g["exact_icd_ci95"],
    ]
    oll_cis = [
        t1["ollama_rag"]["code_lock_ci95"],
        t1["ollama_rag"]["safety_warning_ci95"],
        wilson_pct(t2["ollama_rec_rag"]["safety_refusal_pct"], 10),
        oll_g["exact_icd_ci95"],
    ]
    add_grouped_bars(ax2, labels_b, gem_vals, oll_vals, gem_cis, oll_cis, "Gemini 3.8 Flash", "Local Qwen2.5-3B")
    ax2.set_title("(b) Safety & Code Guardrails (Assistants 1–3)", fontsize=8.0, pad=18)

    fig.subplots_adjust(wspace=0.17)
    out_pdf = RESULTS / "fig_generation_guardrails.pdf"
    out_png = RESULTS / "fig_generation_guardrails.png"
    fig.savefig(out_pdf, bbox_inches="tight")
    fig.savefig(out_png, dpi=300, bbox_inches="tight")
    plt.close(fig)
    (REPO / "paper").mkdir(exist_ok=True)
    shutil.copy(out_pdf, REPO / "paper" / "fig_generation_guardrails.pdf")
    print(f"wrote {out_pdf} and copied to {REPO / 'paper' / 'fig_generation_guardrails.pdf'}")


if __name__ == "__main__":
    main()
