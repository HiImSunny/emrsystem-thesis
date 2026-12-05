"""Generate publication-grade vector Fig. 1 (System Architecture) matching Section 3 100%.

Outputs:
  - experiments/results/fig1_architecture.pdf (and .png for visual inspection)
  - fig1_architecture.pdf (root, included by paper1_emr_ai_v7.tex)
"""

from __future__ import annotations

import shutil
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.patches as patches
import matplotlib.pyplot as plt

BASE = Path(__file__).resolve().parent
RESULTS = BASE / "results"
REPO = BASE.parent

plt.rcParams.update({
    "font.family": "sans-serif",
    "font.sans-serif": ["DejaVu Sans", "Liberation Sans", "Arial"],
    "font.size": 8,
})


def box(ax, x, y, w, h, title, body="", fc="#FFFFFF", ec="#334155", lw=1.0, ls="-",
        title_size=7.8, body_size=6.7, title_color="#0F172A", body_color="#334155",
        pad_top=0.11, gap=0.22):
    rect = patches.FancyBboxPatch(
        (x, y), w, h,
        boxstyle="round,pad=0.03,rounding_size=0.07",
        facecolor=fc, edgecolor=ec, linewidth=lw, linestyle=ls, zorder=2,
    )
    ax.add_patch(rect)
    if body:
        ax.text(
            x + w / 2, y + h - pad_top, title,
            ha="center", va="top", fontsize=title_size, fontweight="bold",
            color=title_color, zorder=3,
        )
        ax.text(
            x + w / 2, y + h - pad_top - gap, body,
            ha="center", va="top", fontsize=body_size, color=body_color,
            linespacing=1.26, zorder=3,
        )
    else:
        ax.text(
            x + w / 2, y + h / 2, title,
            ha="center", va="center", fontsize=title_size, fontweight="bold",
            color=title_color, linespacing=1.25, zorder=3,
        )
    return rect


def arrow(ax, x1, y1, x2, y2, label="", lx=None, ly=None, ls="-", color="#334155",
          lw=1.1, rad=0.0, ha="center", va="center", fontsize=6.6, arrowstyle="-|>"):
    conn = f"arc3,rad={rad}"
    ax.annotate(
        "", xy=(x2, y2), xytext=(x1, y1),
        arrowprops=dict(
            arrowstyle=arrowstyle, color=color, lw=lw, linestyle=ls,
            connectionstyle=conn, shrinkA=1.5, shrinkB=1.5,
        ),
        zorder=4,
    )
    if label:
        mx = lx if lx is not None else (x1 + x2) / 2
        my = ly if ly is not None else (y1 + y2) / 2
        ax.text(
            mx, my, label, ha=ha, va="center" if va == "center" else va, fontsize=fontsize, color=color,
            bbox=dict(boxstyle="round,pad=0.13", fc="white", ec="none", alpha=0.92),
            zorder=5,
        )


def main() -> None:
    fig, ax = plt.subplots(figsize=(9.6, 5.18))
    ax.set_xlim(0, 10.52)
    ax.set_ylim(0, 5.48)
    ax.axis("off")

    # Outer containers with generous central corridor (4.12 to 5.02)
    emr_container = patches.FancyBboxPatch(
        (0.14, 0.20), 3.98, 5.10,
        boxstyle="round,pad=0.04,rounding_size=0.10",
        facecolor="#F1F5F9", edgecolor="#475569", linewidth=1.2, zorder=1,
    )
    ax.add_patch(emr_container)
    ax.text(
        2.13, 5.20, "EMR Core Application (Three-Tier .NET Stack)",
        ha="center", va="top", fontsize=8.6, fontweight="bold", color="#0F172A", zorder=3,
    )

    ai_container = patches.FancyBboxPatch(
        (5.02, 0.20), 5.36, 5.10,
        boxstyle="round,pad=0.04,rounding_size=0.10",
        facecolor="#F8FAFC", edgecolor="#334155", linewidth=1.2, zorder=1,
    )
    ax.add_patch(ai_container)
    ax.text(
        7.70, 5.20, "Decoupled Python Flask AI Microservice",
        ha="center", va="top", fontsize=8.6, fontweight="bold", color="#0F172A", zorder=3,
    )

    # ---- Left: EMR Core ----
    box(
        ax, 0.28, 3.96, 3.70, 0.90,
        "Browser / Razor Views + Bootstrap 5.3",
        "Three roles: Admin  |  Physician  |  Receptionist\n"
        "Clinician review gate before committing any AI code",
        fc="#FFFFFF", ec="#475569", lw=1.0, title_size=7.8, body_size=6.8, pad_top=0.11, gap=0.23,
    )

    box(
        ax, 0.28, 2.52, 3.70, 1.06,
        "ASP.NET Core MVC + Stateless Auth Proxy",
        "Keeps API credentials server-side (off client browser)\n"
        "Authenticates & forwards records; 10 s service-timeout guard\n"
        "Validates advisory JSON schema before display",
        fc="#E2E8F0", ec="#334155", lw=1.1, title_size=7.8, body_size=6.7, pad_top=0.10, gap=0.22,
    )

    # SQL Server 2019 container
    db_outer = patches.FancyBboxPatch(
        (0.28, 0.36), 3.70, 1.80,
        boxstyle="round,pad=0.03,rounding_size=0.07",
        facecolor="#FFFFFF", edgecolor="#334155", linewidth=1.0, zorder=2,
    )
    ax.add_patch(db_outer)
    ax.text(
        2.13, 2.08, "SQL Server 2019 (EF Core 8)",
        ha="center", va="top", fontsize=7.8, fontweight="bold", color="#0F172A", zorder=3,
    )
    box(
        ax, 0.40, 0.96, 1.68, 0.86,
        "MedicalRecords",
        "Clinical narrative, HPI,\nvitals, exam, Rx\n(Never AI-written)",
        fc="#F1F5F9", ec="#475569", lw=0.9, title_size=7.5, body_size=6.6, pad_top=0.08, gap=0.21,
    )
    box(
        ax, 2.18, 0.96, 1.68, 0.86,
        "AISuggestions",
        "Isolated AI output,\ncandidate audit blob,\nmodel ver. & state",
        fc="#E2E8F0", ec="#0F172A", lw=1.0, ls="--", title_size=7.5, body_size=6.6, pad_top=0.08, gap=0.21,
    )
    ax.text(
        2.13, 0.61,
        "Security & Audit Controls:\nAES-256 field encryption + tamper-evident Audit Trail",
        ha="center", va="center", fontsize=6.5, style="italic", color="#1E293B", linespacing=1.25, zorder=3,
    )

    arrow(ax, 2.13, 3.96, 2.13, 3.58, arrowstyle="<|-|>")
    arrow(ax, 0.74, 2.52, 0.74, 1.82, label="R/W", lx=0.52, ly=2.26, arrowstyle="<|-|>")
    arrow(ax, 3.52, 2.52, 3.52, 1.82, label="Isolated", lx=3.77, ly=2.26, arrowstyle="<|-|>")

    # ---- Right: Flask AI Microservice ----
    ax.text(
        7.70, 4.90, "Three Decoupled Clinical Assistants",
        ha="center", va="top", fontsize=7.9, fontweight="bold", color="#1E293B", zorder=3,
    )
    box(
        ax, 5.18, 3.82, 1.58, 0.86,
        "1. Diagnosis",
        "HPI + exam + vitals\n→ JSON SOAP payload",
        fc="#FFFFFF", ec="#334155", lw=1.0, title_size=7.5, body_size=6.6, pad_top=0.09, gap=0.22,
    )
    box(
        ax, 6.89, 3.82, 1.58, 0.86,
        "2. Guideline Chat",
        "Multi-turn Q&A over\nactive record + MOH",
        fc="#FFFFFF", ec="#334155", lw=1.0, title_size=7.5, body_size=6.6, pad_top=0.09, gap=0.22,
    )
    box(
        ax, 8.60, 3.82, 1.62, 0.86,
        "3. Summary Gen.",
        "20+ EMR fields → letter\n(RAG disabled)",
        fc="#F1F5F9", ec="#64748B", lw=0.9, ls=":", title_size=7.5, body_size=6.6, pad_top=0.09, gap=0.22,
    )

    # Grounding layer
    gr_outer = patches.FancyBboxPatch(
        (5.18, 2.28), 3.30, 1.24,
        boxstyle="round,pad=0.03,rounding_size=0.07",
        facecolor="#E2E8F0", edgecolor="#1E293B", linewidth=1.0, zorder=2,
    )
    ax.add_patch(gr_outer)
    ax.text(
        6.83, 3.45, "Two-Stage RAG Grounding Layer",
        ha="center", va="top", fontsize=7.8, fontweight="bold", color="#0F172A", zorder=3,
    )
    box(
        ax, 5.27, 2.36, 1.52, 0.84,
        "ICD-10 Search",
        "2,050 codes / 12,219\nentries (QD 4469)\nLexical / dense index",
        fc="#FFFFFF", ec="#334155", lw=0.9, title_size=7.4, body_size=6.5, pad_top=0.07, gap=0.20,
    )
    box(
        ax, 6.87, 2.36, 1.52, 0.84,
        "MOH Guidelines",
        "10 docs: 5 protocols\n+ 5 summaries\n(keyword match)",
        fc="#FFFFFF", ec="#334155", lw=0.9, title_size=7.4, body_size=6.5, pad_top=0.07, gap=0.20,
    )

    # Four-Mode LLMRouter
    box(
        ax, 5.18, 1.28, 5.04, 0.74,
        "Four-Mode LLMRouter (30 s cloud timeout failover)",
        "Modes: gemini_first (default)  |  ollama_first  |  gemini_only  |  ollama_only\n"
        "Injects top-k ICD-10 candidates + matched guideline criteria into system prompt",
        fc="#CBD5E1", ec="#0F172A", lw=1.1, title_size=7.8, body_size=6.6, pad_top=0.08, gap=0.21,
    )

    # Inference Backends: Ollama on LEFT (clean corridor access for 10s failover), Gemini on RIGHT
    box(
        ax, 5.18, 0.36, 2.42, 0.62,
        "Local: Ollama (4 GB GPU)",
        "Qwen2.5-3B (on-prem)",
        fc="#FFFFFF", ec="#0F172A", lw=1.1, title_size=7.5, body_size=6.6, pad_top=0.08, gap=0.22,
    )
    box(
        ax, 7.80, 0.36, 2.42, 0.62,
        "Cloud: Google Gemini API",
        "gemini-3.8-flash / 3.1-flash-lite",
        fc="#FFFFFF", ec="#334155", lw=1.0, title_size=7.5, body_size=6.6, pad_top=0.08, gap=0.22,
    )

    # Internal microservice arrows
    arrow(ax, 5.97, 3.82, 5.97, 3.52, arrowstyle="<|-|>")
    arrow(ax, 7.68, 3.82, 7.68, 3.52, arrowstyle="<|-|>")
    arrow(ax, 6.83, 2.28, 6.83, 2.02, label="Context", lx=6.46, ly=2.15)
    arrow(ax, 9.41, 3.82, 9.41, 2.02, label="Record only\n(no RAG)", lx=9.80, ly=2.90, ls=":")
    arrow(ax, 9.01, 1.28, 9.01, 0.98, label="Primary", lx=8.58, ly=1.13)
    arrow(ax, 6.39, 1.28, 6.39, 0.98, label="30 s failover", lx=6.98, ly=1.13, ls="--")

    # Cross-boundary arrows routed cleanly through the central corridor (x=4.12..5.02)
    arrow(
        ax, 3.98, 3.22, 5.18, 4.20,
        label="REST +\nrecord", lx=4.54, ly=3.90, rad=-0.08, arrowstyle="<|-|>",
    )
    # Orthogonal corridor failover line: ASP.NET Proxy -> corridor -> Local Ollama (zero box overlap!)
    ax.plot([3.98, 4.56, 4.56], [2.72, 2.72, 0.67], color="#0F172A", lw=1.15, ls="--", zorder=4)
    arrow(ax, 4.56, 0.67, 5.18, 0.67, ls="--", color="#0F172A", lw=1.15)
    ax.text(
        4.56, 1.62, "10 s\nFlask-down\ndirect\nfailover",
        ha="center", va="center", fontsize=6.5, color="#0F172A",
        bbox=dict(boxstyle="round,pad=0.13", fc="white", ec="none", alpha=0.95),
        zorder=5,
    )

    fig.tight_layout(pad=0.14)
    out_pdf = RESULTS / "fig1_architecture.pdf"
    out_png = RESULTS / "fig1_architecture.png"
    fig.savefig(out_pdf, bbox_inches="tight")
    fig.savefig(out_png, dpi=300, bbox_inches="tight")
    plt.close(fig)
    (REPO / "paper").mkdir(exist_ok=True)
    shutil.copy(out_pdf, REPO / "paper" / "fig1_architecture.pdf")
    print(f"wrote {out_pdf} and copied to {REPO / 'paper' / 'fig1_architecture.pdf'}")


if __name__ == "__main__":
    main()
