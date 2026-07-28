"""Generate comparison charts from chatbot test results for thesis report.

Output: results/chatbot_chart_response_time.png, results/chatbot_chart_length.png
"""

import json
import os
import sys
from pathlib import Path

if sys.platform == "win32":
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import matplotlib.ticker as ticker
import numpy as np

RESULTS_DIR = Path(__file__).resolve().parent.parent / "results"
OUTPUT_DIR = RESULTS_DIR

# Clinical Clarity color palette
PRIMARY = "#002596"
SECONDARY = "#E8FAFC"
ACCENT = "#10D981"
TEXT_DARK = "#1F2937"
TEXT_MUTED = "#6B7280"
COLORS = {
    "rag_llm": "#2563EB",          # Blue for standard
    "rag_vihealthbert_llm": "#10D981",  # Green for ViHealthBERT
}


def load_latest_results() -> tuple[dict, list]:
    """Load the most recent comparison JSON file."""
    # Find both chatbot_comparison and emini_test_comparison files
    paths = list(RESULTS_DIR.glob("chatbot_comparison_2*.json")) + list(RESULTS_DIR.glob("emini_test_comparison_2*.json"))
    if not paths:
        raise FileNotFoundError("No comparison JSON found in results/")

    # Sort by modification time (most recent first)
    jsons = sorted(paths, key=lambda p: p.stat().st_mtime, reverse=True)
    path = jsons[0]
    print(f"Loading: {path.name}")

    with open(path, "r", encoding="utf-8") as f:
        data = json.load(f)

    # Standardize stem to match chatbot_comparison prefix for output naming consistency
    stem_name = path.stem
    if stem_name.startswith("emini_test_"):
        stem_name = stem_name.replace("emini_test_", "chatbot_")

    return {"path": path.name, "stem": stem_name}, data


def plot_response_times(data: list, meta: dict):
    """Box plot + scatter comparing response times between pipelines."""
    rag_times = [r["rag_llm_time_ms"] for r in data if r["rag_llm_time_ms"] > 0]
    vhb_times = [r["vihealthbert_time_ms"] for r in data if r["vihealthbert_time_ms"] > 0]

    fig, ax = plt.subplots(figsize=(10, 6))
    fig.patch.set_facecolor("white")
    ax.set_facecolor("#F9FAFB")

    # Limit Y-axis to focus on main distribution and avoid squishing by outliers
    # We cap at 12000 ms for visualization, but keep stats accurate
    ax.set_ylim(5000, 12000)

    # Box plot showing means as green diamonds, styling boxes
    bp = ax.boxplot(
        [rag_times, vhb_times],
        patch_artist=True,
        widths=0.4,
        showmeans=True,
        meanline=True,
        meanprops={"color": "#EF4444", "linestyle": "--", "linewidth": 1.5},
        medianprops={"color": TEXT_DARK, "linewidth": 2},
        flierprops={"marker": "o", "markersize": 5, "markerfacecolor": TEXT_MUTED},
    )

    bp["boxes"][0].set_facecolor(COLORS["rag_llm"])
    bp["boxes"][0].set_alpha(0.65)
    bp["boxes"][1].set_facecolor(COLORS["rag_vihealthbert_llm"])
    bp["boxes"][1].set_alpha(0.65)

    # Scatter individual points (jittered), filtered to fit within visual Y-limit
    for i, (times, color) in enumerate(
        [(rag_times, COLORS["rag_llm"]), (vhb_times, COLORS["rag_vihealthbert_llm"])]
    ):
        visible_times = [t for t in times if t <= 12000]
        jitter = np.random.normal(i + 1, 0.04, size=len(visible_times))
        ax.scatter(jitter, visible_times, alpha=0.5, s=30, color=color, edgecolors="white", linewidth=0.5, zorder=3)

    # Add text annotations next to the boxes representing Mean and Median
    for i, times in enumerate([rag_times, vhb_times]):
        mean = np.mean(times)
        median = np.median(times)
        
        # Display stats text inside the plot next to each box plot
        ax.text(
            i + 1.25, median, 
            f"Trung vị: {median:.0f} ms\nTrung bình: {mean:.0f} ms", 
            fontsize=9.5, fontweight="bold",
            color=COLORS["rag_vihealthbert_llm"] if i == 1 else COLORS["rag_llm"],
            va="center"
        )

    ax.set_ylabel("Thời gian phản hồi (ms)", fontsize=12, color=TEXT_DARK)
    ax.set_title("So sánh thời gian phản hồi Chatbot AI (n=30)\nGemini (gemini-3.1-flash-lite)", fontsize=14, fontweight="bold", color=TEXT_DARK, pad=15)
    ax.tick_params(axis="both", colors=TEXT_DARK)
    ax.grid(axis="y", alpha=0.3, linestyle="--")

    # Stats text box
    stats_text = (
        f"RAG+LLM:    TB={np.mean(rag_times):.0f}ms, Min={min(rag_times):.0f}ms, Max={max(rag_times):.0f}ms\n"
        f"ViHealthBERT: TB={np.mean(vhb_times):.0f}ms, Min={min(vhb_times):.0f}ms, Max={max(vhb_times):.0f}ms"
    )
    ax.text(
        0.98, 0.97, stats_text, transform=ax.transAxes, fontsize=9,
        verticalalignment="top", horizontalalignment="right",
        bbox=dict(boxstyle="round,pad=0.4", facecolor="#F3F4F6", edgecolor="#E5E7EB", alpha=0.9),
        color=TEXT_DARK, family="monospace",
    )

    # Add footnote about outliers
    ax.text(
        0.01, -0.1, 
        "(*) Đường nét đứt màu đỏ biểu thị giá trị Trung bình (Mean). \n"
        "(*) Hai điểm dị biệt của RAG+LLM tại 20.8s và 21.0s được ẩn đi để tối ưu hóa tỷ lệ hiển thị.",
        transform=ax.transAxes, fontsize=8.5, color=TEXT_MUTED, style="italic", va="top"
    )

    plt.tight_layout()
    path = OUTPUT_DIR / f"{meta['stem']}_chart_response_time.png"
    plt.savefig(path, dpi=200, bbox_inches="tight", facecolor="white")
    plt.close()
    print(f"Saved: {path}")


def plot_response_length(data: list, meta: dict):
    """Bar chart comparing average response length."""
    rag_lens = [r.get("rag_llm_len", 0) for r in data if r.get("rag_llm_len", 0) > 0]
    vhb_lens = [r.get("vihealthbert_len", 0) for r in data if r.get("vihealthbert_len", 0) > 0]

    fig, (ax1, ax2) = plt.subplots(1, 2, figsize=(12, 5))
    fig.patch.set_facecolor("white")

    # --- Bar chart: Average length ---
    labels = ["RAG + LLM", "RAG +\nViHealthBERT + LLM"]
    averages = [np.mean(rag_lens), np.mean(vhb_lens)]
    bar_colors = [COLORS["rag_llm"], COLORS["rag_vihealthbert_llm"]]

    bars = ax1.bar(labels, averages, color=bar_colors, alpha=0.85, width=0.5, edgecolor="white", linewidth=1.5)
    ax1.set_facecolor("#F9FAFB")

    for bar, avg in zip(bars, averages):
        ax1.text(bar.get_x() + bar.get_width() / 2, bar.get_height() + 20, f"{avg:.0f} ký tự", ha="center", fontsize=11, fontweight="bold", color=TEXT_DARK)

    ax1.set_ylabel("Độ dài trung bình (ký tự)", fontsize=11, color=TEXT_DARK)
    ax1.set_title("Độ dài phản hồi trung bình", fontsize=13, fontweight="bold", color=TEXT_DARK)
    ax1.tick_params(axis="both", colors=TEXT_DARK)
    ax1.grid(axis="y", alpha=0.3, linestyle="--")
    ax1.set_ylim(0, max(averages) * 1.2)

    # --- Scatter: per-question length comparison ---
    ax2.set_facecolor("#F9FAFB")
    for i, r in enumerate(data):
        ra = r.get("rag_llm_len", 0)
        rb = r.get("vihealthbert_len", 0)
        ax2.plot(["RAG+LLM", "VHB+LLM"], [ra, rb], "o-", color=TEXT_MUTED, alpha=0.3, linewidth=0.8, markersize=4)
        ax2.scatter(["RAG+LLM"], [ra], color=COLORS["rag_llm"], alpha=0.6, s=25, zorder=3)
        ax2.scatter(["VHB+LLM"], [rb], color=COLORS["rag_vihealthbert_llm"], alpha=0.6, s=25, zorder=3)

    ax2.set_title("Độ dài từng câu hỏi (n=30)", fontsize=13, fontweight="bold", color=TEXT_DARK)
    ax2.tick_params(axis="both", colors=TEXT_DARK)
    ax2.grid(axis="y", alpha=0.3, linestyle="--")

    fig.suptitle("So sánh độ dài phản hồi — Chatbot AI (Gemini)", fontsize=14, fontweight="bold", color=TEXT_DARK, y=1.02)
    plt.tight_layout()
    path = OUTPUT_DIR / f"{meta['stem']}_chart_response_length.png"
    plt.savefig(path, dpi=200, bbox_inches="tight", facecolor="white")
    plt.close()
    print(f"Saved: {path}")


def plot_analysis_breakdown(data: list, meta: dict):
    """Pie chart: ViHealthBERT analysis time vs LLM time."""
    analysis_times = [r.get("vihealthbert_analysis_ms", 0) for r in data if r.get("vihealthbert_analysis_ms")]
    total_times = [r["vihealthbert_time_ms"] for r in data if r.get("vihealthbert_time_ms") and r.get("vihealthbert_analysis_ms")]

    if not analysis_times or not total_times:
        print("Skipping analysis breakdown chart — no analysis timing data")
        return

    avg_analysis = np.mean(analysis_times)
    avg_total = np.mean(total_times)
    avg_llm = avg_total - avg_analysis

    fig, ax = plt.subplots(figsize=(7, 7))
    fig.patch.set_facecolor("white")

    sizes = [avg_analysis, avg_llm]
    labels = [f"ViHealthBERT Analysis\n{avg_analysis:.0f}ms ({avg_analysis/avg_total*100:.1f}%)",
              f"LLM Text Tuning\n{avg_llm:.0f}ms ({avg_llm/avg_total*100:.1f}%)"]
    colors_pie = [ACCENT, PRIMARY]
    explode = (0.05, 0)

    wedges, texts, autotexts = ax.pie(
        sizes, explode=explode, labels=labels, colors=colors_pie,
        autopct="", startangle=140, textprops={"fontsize": 11, "color": TEXT_DARK},
    )

    ax.set_title(
        f"Phân bổ thời gian Pipeline ViHealthBERT + LLM\nTổng TB: {avg_total:.0f}ms",
        fontsize=14, fontweight="bold", color=TEXT_DARK, pad=20,
    )

    plt.tight_layout()
    path = OUTPUT_DIR / f"{meta['stem']}_chart_analysis_breakdown.png"
    plt.savefig(path, dpi=200, bbox_inches="tight", facecolor="white")
    plt.close()
    print(f"Saved: {path}")


def main():
    meta, data = load_latest_results()
    print(f"Loaded {len(data)} questions for charting\n")

    plot_response_times(data, meta)
    plot_response_length(data, meta)
    plot_analysis_breakdown(data, meta)

    print(f"\nDone! Charts saved to: {OUTPUT_DIR}/")


if __name__ == "__main__":
    main()
