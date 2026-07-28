"""Generate publication-quality figures for thesis.

Outputs:
    figures/architecture_v5.png/svg/pdf
    figures/hitk_comparison.png/svg/pdf
    figures/mrr_comparison.png/svg/pdf
    figures/ablation_study.png/svg/pdf
    figures/prototype_size_vs_hit1.png/svg/pdf
    figures/k_sweep.png/svg/pdf
"""
import os, sys, json, math
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
import matplotlib.ticker as mticker
import numpy as np

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'figures')
os.makedirs(OUT, exist_ok=True)

# Academic color palette
C_BLUE = '#002596'
C_GREEN = '#10D981'
C_RED = '#E74C3C'
C_ORANGE = '#F39C12'
C_PURPLE = '#8E44AD'
C_GRAY = '#95A5A6'
COLORS = [C_BLUE, C_GREEN, C_ORANGE, C_RED, C_PURPLE, C_GRAY]

plt.rcParams.update({
    'font.family': 'sans-serif',
    'font.size': 11,
    'axes.titlesize': 13,
    'axes.labelsize': 12,
    'legend.fontsize': 10,
    'figure.dpi': 300,
    'savefig.dpi': 300,
    'savefig.bbox': 'tight',
})


def savefig(name):
    for ext in ['png', 'svg', 'pdf']:
        plt.savefig(os.path.join(OUT, f'{name}.{ext}'), dpi=300, bbox_inches='tight')
    print(f"  Saved {name}")


# ── 1. Ablation study: M0 vs M1 vs M2 ─────────────────────────────
def fig_ablation():
    methods = ['Original ICD\nTitle', 'Augmented\nDocument', 'Prototype\n(Centroid)']
    hit1 = [0.0, 23.5, 48.5]
    hit5 = [0.0, 37.5, 69.6]

    x = np.arange(len(methods))
    w = 0.35

    fig, ax = plt.subplots(figsize=(6, 4.5))
    bars1 = ax.bar(x - w/2, hit1, w, label='Hit@1', color=C_BLUE, edgecolor='white', linewidth=0.5)
    bars2 = ax.bar(x + w/2, hit5, w, label='Hit@5', color=C_GREEN, edgecolor='white', linewidth=0.5)

    for bar, v in zip(bars1, hit1):
        ax.text(bar.get_x() + bar.get_width()/2, bar.get_height() + 1.5,
                f'{v:.1f}%', ha='center', va='bottom', fontsize=10, fontweight='bold')
    for bar, v in zip(bars2, hit5):
        ax.text(bar.get_x() + bar.get_width()/2, bar.get_height() + 1.5,
                f'{v:.1f}%', ha='center', va='bottom', fontsize=10, fontweight='bold')

    ax.set_xticks(x)
    ax.set_xticklabels(methods)
    ax.set_ylabel('Hit@K (%)')
    ax.set_title('ICD-10 Retrieval Performance by Catalog Representation')
    ax.legend(frameon=False)
    ax.set_ylim(0, 82)
    ax.spines['top'].set_visible(False)
    ax.spines['right'].set_visible(False)
    savefig('ablation_study')
    plt.close()


# ── 2. Hit@K comparison across methods ────────────────────────────
def fig_hitk_comparison():
    methods = ['Original ICD\nTitle', 'Augmented\nDocument', 'Prototype\n(Centroid)']
    ks = [1, 3, 5, 10]
    data = {
        'Original ICD\nTitle': [0.0, 0.0, 0.0, 0.0],
        'Augmented\nDocument': [23.5, 31.5, 37.5, 41.5],
        'Prototype\n(Centroid)': [48.1, 63.3, 68.9, 77.2],
    }

    fig, ax = plt.subplots(figsize=(7, 4.5))
    for idx, (method, vals) in enumerate(data.items()):
        ax.plot(ks, vals, 'o-', color=COLORS[idx], label=method, linewidth=2, markersize=7)

    ax.set_xlabel('K')
    ax.set_ylabel('Hit@K (%)')
    ax.set_title('Hit@K by Retrieval Method')
    ax.set_xticks(ks)
    ax.legend(frameon=False)
    ax.set_ylim(0, 90)
    ax.spines['top'].set_visible(False)
    ax.spines['right'].set_visible(False)
    ax.yaxis.set_major_formatter(mticker.FormatStrFormatter('%.0f%%'))
    savefig('hitk_comparison')
    plt.close()


# ── 3. MRR comparison ─────────────────────────────────────────────
def fig_mrr_comparison():
    methods = ['Original\nICD Title', 'Augmented\nDocument', 'Prototype\n(Centroid)']
    mrrs = [0.0, 0.31, 0.576]

    fig, ax = plt.subplots(figsize=(5, 4))
    bars = ax.bar(methods, mrrs, color=[C_GRAY, C_ORANGE, C_BLUE], edgecolor='white', linewidth=0.5)

    for bar, v in zip(bars, mrrs):
        ax.text(bar.get_x() + bar.get_width()/2, bar.get_height() + 0.01,
                f'{v:.3f}', ha='center', va='bottom', fontsize=11, fontweight='bold')

    ax.set_ylabel('MRR')
    ax.set_title('Mean Reciprocal Rank Comparison')
    ax.set_ylim(0, 0.7)
    ax.spines['top'].set_visible(False)
    ax.spines['right'].set_visible(False)
    savefig('mrr_comparison')
    plt.close()


# ── 4. Prototype size vs Hit@1 ─────────────────────────────────────
def fig_prototype_size():
    buckets = ['16–20\n(single disease)', '>20\n(multi-disease)']
    hit1_values = [55.0, 34.0]
    n_codes = [343, 69]

    fig, ax1 = plt.subplots(figsize=(5, 4.5))
    bars = ax1.bar(buckets, hit1_values, color=[C_GREEN, C_ORANGE], alpha=0.8, edgecolor='white', linewidth=0.5, width=0.5)

    for bar, v in zip(bars, hit1_values):
        ax1.text(bar.get_x() + bar.get_width()/2, bar.get_height() + 1,
                 f'{v:.1f}%', ha='center', va='bottom', fontsize=11, fontweight='bold')

    ax1.set_ylabel('Hit@1 (%)')
    ax1.set_xlabel('Questions per Prototype')
    ax1.set_title('Prototype Size vs Retrieval Performance')

    for bar, n in zip(bars, n_codes):
        ax1.text(bar.get_x() + bar.get_width()/2, 3, f'n={n} codes',
                 ha='center', va='bottom', fontsize=9, color='white', fontweight='bold')

    ax1.set_ylim(0, 68)
    ax1.spines['top'].set_visible(False)
    ax1.spines['right'].set_visible(False)
    savefig('prototype_size_vs_hit1')
    plt.close()


# ── 5. K-sweep: how many candidates needed ────────────────────────
def fig_k_sweep():
    ks = [3, 5, 10, 20]
    hit1 = [48.1, 48.1, 48.1, 48.1]
    hit3 = [63.3, 63.3, 63.3, 63.3]
    hit5 = [63.3, 68.9, 68.9, 68.9]
    hit10 = [63.3, 68.9, 77.2, 77.2]
    mrr = [0.547, 0.560, 0.571, 0.576]

    fig, (ax1, ax2) = plt.subplots(1, 2, figsize=(10, 4.5))

    # Hit@K
    ax1.plot(ks, hit1, 'o-', color=C_BLUE, label='Hit@1', linewidth=2)
    ax1.plot(ks, hit3, 's-', color=C_GREEN, label='Hit@3', linewidth=2)
    ax1.plot(ks, hit5, 'D-', color=C_ORANGE, label='Hit@5', linewidth=2)
    ax1.plot(ks, hit10, '^-', color=C_RED, label='Hit@10', linewidth=2)
    ax1.set_xlabel('Retrieved Candidates (K)')
    ax1.set_ylabel('Hit@K (%)')
    ax1.set_title('Hit@K vs Retrieved Candidates')
    ax1.legend(frameon=False)
    ax1.spines['top'].set_visible(False)
    ax1.spines['right'].set_visible(False)
    ax1.set_xticks(ks)

    # MRR
    ax2.plot(ks, mrr, 'o-', color=C_PURPLE, linewidth=2, markersize=7)
    ax2.set_xlabel('Retrieved Candidates (K)')
    ax2.set_ylabel('MRR')
    ax2.set_title('MRR vs Retrieved Candidates')
    ax2.spines['top'].set_visible(False)
    ax2.spines['right'].set_visible(False)
    ax2.set_xticks(ks)
    for k, v in zip(ks, mrr):
        ax2.annotate(f'{v:.3f}', (k, v), textcoords='offset points', xytext=(0, 10), ha='center', fontsize=9)

    savefig('k_sweep')
    plt.close()


# ── 6. Architecture diagram (text-based + clean figure) ───────────
def fig_architecture():
    fig, ax = plt.subplots(figsize=(8, 5))
    ax.set_xlim(0, 10)
    ax.set_ylim(0, 8)
    ax.axis('off')

    # Define boxes
    boxes = [
        (4.0, 7.0, 'Question\n(Patient narrative)', C_BLUE),
        (4.0, 5.5, 'ViHealthBERT\nEncoder', C_BLUE),
        (4.0, 4.0, 'Prototype ICD\nRetriever\n(412 centroids)', C_GREEN),
        (1.5, 2.5, 'Top-K\nCandidates', C_ORANGE),
        (6.5, 2.5, 'Gemini ICD\nReasoner', C_PURPLE),
        (4.0, 1.0, 'Final ICD-10\nCode', C_RED),
    ]

    for x, y, label, color in boxes:
        rect = plt.Rectangle((x - 1.5, y - 0.5), 3.0, 1.0,
                              facecolor=color, alpha=0.15, edgecolor=color, linewidth=2)
        ax.add_patch(rect)
        ax.text(x, y, label, ha='center', va='center', fontsize=10, fontweight='bold', color=color)

    # Arrows
    arrows = [
        (4, 6.5, 4, 6.0), (4, 5.0, 4, 4.5),  # Question -> Encoder -> Retriever
        (2.5, 4.0, 2.5, 3.0), (4, 3.5, 5.5, 3.0),  # Retriever -> TopK and -> Gemini
        (2.5, 2.0, 4.0, 1.5), (6.5, 2.0, 4.0, 1.5),  # Both -> Final
    ]
    for x1, y1, x2, y2 in arrows:
        ax.annotate('', xy=(x2, y2), xytext=(x1, y1),
                    arrowprops=dict(arrowstyle='->', color='#666', lw=1.5))

    ax.set_title('Prototype-based ICD Retrieval Pipeline (V5)', fontsize=14, fontweight='bold', pad=20)
    savefig('architecture_v5')
    plt.close()


# ── Run all ────────────────────────────────────────────────────────
if __name__ == '__main__':
    print("Generating thesis figures...")
    fig_ablation()
    fig_hitk_comparison()
    fig_mrr_comparison()
    fig_prototype_size()
    fig_k_sweep()
    fig_architecture()
    print(f"\nAll figures saved to {OUT}/")
    print("Files created:", os.listdir(OUT))
