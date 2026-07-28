"""Generate thesis outputs from official clinical routing metrics only."""
import json, sys, os, csv
from pathlib import Path

sys.stdout.reconfigure(encoding="utf-8")
BASE = Path(__file__).resolve().parent.parent

OUTPUTS_DIR = BASE / "research" / "icd_corpus_poc" / "thesis_outputs"
OUTPUTS_DIR.mkdir(parents=True, exist_ok=True)

# ── Load official metrics ──────────────────────────────────
with open(BASE / "results" / "clinical_routing_official_metrics.json", encoding="utf-8") as f:
    official = json.load(f)

b0 = official["baselines"]["B0_TFIDF_LR"]
b1 = official["baselines"]["B1_Frozen_ViHealthBERT"]
b2_metrics = official["metrics"]
b2_base = official["baselines"]["B2_FineTuned_ViHealthBERT"]
per_class = official["per_class"]
calibration = official["confidence_calibration"]

# ── Metrics JSON ────────────────────────────────────────────
with open(OUTPUTS_DIR / "clinical_routing_metrics.json", "w", encoding="utf-8") as f:
    json.dump(official, f, ensure_ascii=False, indent=2)
print("Saved metrics JSON")

# ── Per-class CSV ───────────────────────────────────────────
with open(OUTPUTS_DIR / "clinical_routing_per_class.csv", "w", newline="", encoding="utf-8") as f:
    w = csv.writer(f)
    w.writerow(["Group", "F1", "Support"])
    for cls, m in sorted(per_class.items()):
        w.writerow([cls, m.get("F1", 0), m.get("support", 0)])
print("Saved per-class CSV")

# ── Confidence CSV ─────────────────────────────────────────
with open(OUTPUTS_DIR / "clinical_routing_confidence_coverage.csv", "w", newline="", encoding="utf-8") as f:
    w = csv.writer(f)
    w.writerow(["Threshold", "Coverage", "Accuracy", "N_Selected"])
    for thresh, vals in sorted(calibration.items()):
        w.writerow([thresh, vals.get("coverage", 0), vals.get("accuracy", 0), vals.get("n_selected", 0)])
print("Saved confidence CSV")

# ── Markdown report ─────────────────────────────────────────
def pct(v): return f"{v*100:.1f}%"
report = f"""# Đánh giá Bộ phân loại Phân luồng Lâm sàng

**Nhiệm vụ:** Phân luồng lâm sàng 15 nhóm, không phải chẩn đoán bệnh hoặc ICD.

## Dữ liệu
| Thông tin | Giá trị |
|-----------|---------|
| Nguồn | ViMedical_Disease (PB3002/ViMedical_Disease) |
| Tổng mẫu | {official['dataset']['total_original']} |
| Sau khử trùng lặp | {official['dataset']['after_dedup']} |
| Nhóm | {official['dataset']['n_groups']} |
| Seed | {official['dataset']['random_seed']} |
| Train/Val/Test | {official['dataset']['train_count']}/{official['dataset']['val_count']}/{official['dataset']['test_count']} |
| Rò rỉ | {'Không' if official['dataset']['zero_leakage_verified'] else 'CÓ!'} |

## So sánh Baseline
| Phương pháp | Acc | Prec | Recall | F1 | W-F1 | Lat |
|---|---|---|---|---|---|---|
| B0: TF-IDF+LR | {pct(b0['Accuracy'])} | {pct(b0['Macro_Precision'])} | {pct(b0['Macro_Recall'])} | {pct(b0['Macro_F1'])} | {pct(b0['Weighted_F1'])} | {b0['latency_ms']}ms |
| B1: Frozen BERT | {pct(b1['Accuracy'])} | {pct(b1['Macro_Precision'])} | {pct(b1['Macro_Recall'])} | {pct(b1['Macro_F1'])} | {pct(b1['Weighted_F1'])} | {b1['latency_ms']}ms |
| **B2: Fine-tuned** | {pct(b2_metrics['Accuracy'])} | {pct(b2_metrics['Macro_Precision'])} | {pct(b2_metrics['Macro_Recall'])} | **{pct(b2_metrics['Macro_F1'])}** | {pct(b2_metrics['Weighted_F1'])} | {b2_metrics['mean_latency_ms']}ms |

## F1 theo nhóm
| Nhóm | F1 | Support |
|------|:--:|:-------:|"""
for cls, m in sorted(per_class.items()):
    report += f"\n| {cls} | {pct(m['F1'])} | {m['support']} |"

report += f"""
## Confidence Calibration
| Ngưỡng | Coverage | Accuracy |
|:------:|:--------:|:--------:|"""
for thresh, vals in sorted(calibration.items()):
    report += f"\n| ≥{thresh} | {pct(vals['coverage'])} | {pct(vals['accuracy'])} |"

report += f"""
## Model Artifacts
| File | Size | SHA256 |
|------|------|--------|"""
for fname, info in official["model_artifacts"].items():
    sha = info["sha256"][:16]
    sz = f"{info['size_bytes']/1024:.0f} KB" if info['size_bytes'] < 1e6 else f"{info['size_bytes']/1024/1024:.0f} MB"
    report += f"\n| {fname} | {sz} | {sha}... |"

report += f"""
## Kết luận
- **Official Macro F1: {pct(b2_metrics['Macro_F1'])}**
- Cải thiện +{pct(b2_metrics['Macro_F1'] - b0['Macro_F1'])} so với TF-IDF baseline
- Đã deploy với policy: ≥0.7 hiển thị gợi ý, <0.7 ẩn
"""
with open(OUTPUTS_DIR / "clinical_routing_evaluation.md", "w", encoding="utf-8") as f:
    f.write(report)
print("Saved evaluation report")

# ── Charts ──────────────────────────────────────────────────
try:
    import matplotlib; matplotlib.use("Agg")
    import matplotlib.pyplot as plt
    import numpy as np
    plt.rcParams["font.family"] = ["Inter", "sans-serif"]
    plt.rcParams["axes.unicode_minus"] = False

    # Chart 1: Model comparison
    fig, ax = plt.subplots(figsize=(10, 5))
    methods = ["TF-IDF + LR", "Frozen BERT", "Fine-tuned BERT"]
    x = np.arange(len(methods))
    colors = ["#002596", "#6B7280", "#10D981"]
    for i, metric in enumerate(["Accuracy", "Macro_F1", "Weighted_F1"]):
        vals = [b0[metric]*100, b1[metric]*100, b2_metrics[metric]*100]
        ax.bar(x + i*0.25, vals, 0.25, label=metric, color=colors[i])
    ax.set_xticks(x + 0.25)
    ax.set_xticklabels(methods)
    ax.set_ylabel("Tỷ lệ (%)")
    ax.set_title("So sánh các mô hình phân nhóm lâm sàng")
    ax.legend(); ax.set_ylim(0, 100); ax.grid(axis="y", alpha=0.3)
    plt.tight_layout()
    plt.savefig(str(OUTPUTS_DIR / "model_comparison.png"), dpi=200)
    plt.close()

    # Chart 2: Confidence
    fig, ax1 = plt.subplots(figsize=(8, 5))
    thresh = sorted([float(t) for t in calibration.keys()])
    cov = [calibration[str(t)]["coverage"]*100 for t in thresh]
    acc = [calibration[str(t)]["accuracy"]*100 for t in thresh]
    ax1.plot(thresh, cov, "o-", color="#002596", lw=2, label="Coverage")
    ax1.set_xlabel("Ngưỡng confidence")
    ax1.set_ylabel("Coverage (%)", color="#002596")
    ax2 = ax1.twinx()
    ax2.plot(thresh, acc, "s--", color="#10D981", lw=2, label="Accuracy")
    ax2.set_ylabel("Accuracy (%)", color="#10D981")
    fig.suptitle("Coverage vs Accuracy theo ngưỡng confidence")
    fig.tight_layout()
    plt.savefig(str(OUTPUTS_DIR / "confidence_coverage.png"), dpi=200)
    plt.close()

    # Chart 3: Per-class F1
    fig, ax = plt.subplots(figsize=(12, 5))
    classes = sorted(per_class.keys())
    f1_vals = [per_class[c]["F1"]*100 for c in classes]
    colors_bars = ["#10D981" if v >= 70 else "#002596" for v in f1_vals]
    ax.barh(classes, f1_vals, color=colors_bars)
    ax.set_xlabel("F1 (%)")
    ax.set_title("F1 theo nhóm lâm sàng (B2 Fine-tuned)")
    ax.grid(axis="x", alpha=0.3)
    plt.tight_layout()
    plt.savefig(str(OUTPUTS_DIR / "per_class_f1.png"), dpi=200)
    plt.close()
    print("Saved 3 charts")
except ImportError:
    print("matplotlib not available — charts skipped")

print(f"\nAll outputs in {OUTPUTS_DIR}")
print("Done.")
