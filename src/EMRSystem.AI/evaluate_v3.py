"""Benchmark V3 pipeline: Retriever-only, Top-1 filter, Top-3 union."""

import json
from pathlib import Path

import numpy as np

BASE_DIR = Path(__file__).resolve().parent
HIERARCHICAL_DIR = BASE_DIR / 'models' / 'hierarchical'
DATA_DIR = BASE_DIR / 'data'


def load_test_data():
    """Load ViMedical test split."""
    test_path = DATA_DIR / "vimedical_test.jsonl"
    if not test_path.exists():
        print("Test file not found:", test_path)
        return []
    samples = []
    with open(test_path, "r", encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line: continue
            try:
                item = json.loads(line)
                t = item.get("text","")
                d = item.get("disease","")
                g = item.get("group","")
                if t and d:
                    samples.append({"text": t, "disease": d, "group": g})
            except json.JSONDecodeError: continue
    return samples


def load_disease_to_group():
    p = HIERARCHICAL_DIR / "level1_group" / "disease_to_group.json"
    if p.exists(): return json.loads(p.read_text(encoding='utf-8'))
    p = DATA_DIR / "icd10_group_mapping.json"
    if p.exists(): return json.loads(p.read_text(encoding='utf-8'))
    return {}
def evaluate_retriever_only(pipeline, samples, top_k_list=(1, 3, 5)):
    print("=" * 60)
    print("E1: Retriever-Only (12,219 ICD-10)")
    print("=" * 60)
    hits = {k: 0 for k in top_k_list}
    rrs = []
    total = 0
    for i, samp in enumerate(samples):
        text = samp["text"]
        gt = samp["disease"]
        res = pipeline.predict(text, mode="retriever_only", top_k=max(top_k_list))
        descs = [c["description"] for c in res["icd10_codes"]]
        hit = False
        for rank, d in enumerate(descs, start=1):
            if d == gt or gt in d or d in gt:
                for k in top_k_list:
                    if rank <= k: hits[k] += 1
                rrs.append(1.0 / rank)
                hit = True
                break
        if not hit: rrs.append(0.0)
        total += 1
        if total % 200 == 0: print(f"  Progress: {total}/{len(samples)}")
    print(f"  Total: {total}")
    for k in top_k_list: print(f"  Top-{k}: {hits[k]}/{total} = {hits[k]/total*100:.1f}%")
    mrr = float(np.mean(rrs))
    print(f"  MRR: {mrr:.4f}")
    return {f"top{k}": hits[k]/total for k in top_k_list}, mrr


def evaluate_filtered(pipeline, samples, top_k_grp, label, top_k_list=(1, 3, 5)):
    print("=" * 60)
    print(f"{label}: Level 1 Top-{top_k_grp} + Retriever")
    print("=" * 60)
    hits = {k: 0 for k in top_k_list}
    rrs = []
    total = 0
    mode = "top1_filter" if top_k_grp == 1 else "top3_union"
    for i, samp in enumerate(samples):
        text = samp["text"]
        gt = samp["disease"]
        res = pipeline.predict(text, mode=mode, top_k=max(top_k_list))
        descs = [c["description"] for c in res["icd10_codes"]]
        hit = False
        for rank, d in enumerate(descs, start=1):
            if d == gt or gt in d or d in gt:
                for k in top_k_list:
                    if rank <= k: hits[k] += 1
                rrs.append(1.0 / rank)
                hit = True
                break
        if not hit: rrs.append(0.0)
        total += 1
        if total % 200 == 0: print(f"  Progress: {total}/{len(samples)}")
    print(f"  Total: {total}")
    for k in top_k_list: print(f"  Top-{k}: {hits[k]}/{total} = {hits[k]/total*100:.1f}%")
    mrr = float(np.mean(rrs))
    print(f"  MRR: {mrr:.4f}")
    return {f"top{k}": hits[k]/total for k in top_k_list}, mrr


def main():
    samples = load_test_data()
    if not samples:
        print("No test data found. Exiting.")
        return
    print(f"Loaded {len(samples)} test samples")
    print("Initializing V3 Pipeline...")
    from services.icd10_retriever import ICD10Retriever
    from services.pipeline_v3 import V3Pipeline
    emb_p = DATA_DIR / "icd10_embeddings.npy"
    idx_p = DATA_DIR / "icd10_index.json"
    retriever = ICD10Retriever.load(str(emb_p), str(idx_p))
    pipeline = V3Pipeline(str(HIERARCHICAL_DIR), retriever)
    print("Pipeline loaded.")
    print()
    r1, m1 = evaluate_retriever_only(pipeline, samples)
    print()
    r2, m2 = evaluate_filtered(pipeline, samples, 1, "E2")
    print()
    r3, m3 = evaluate_filtered(pipeline, samples, 3, "E3")
    print()
    print("=" * 60)
    print("FINAL SUMMARY")
    print("=" * 60)
    hdr = "{:<35} {:>8} {:>8} {:>8} {:>8}".format("Experiment","Top-1","Top-3","Top-5","MRR")
    print(hdr)
    print("-" * 70)
    print("{:<35} {:>7.1f}% {:>7.1f}% {:>7.1f}% {:>8.4f}".format("E1: Retriever-only",r1.get("top1",0)*100,r1.get("top3",0)*100,r1.get("top5",0)*100,m1))
    print("{:<35} {:>7.1f}% {:>7.1f}% {:>7.1f}% {:>8.4f}".format("E2: L1 Top-1 + Retriever",r2.get("top1",0)*100,r2.get("top3",0)*100,r2.get("top5",0)*100,m2))
    print("{:<35} {:>7.1f}% {:>7.1f}% {:>7.1f}% {:>8.4f}".format("E3: L1 Top-3 + Retriever",r3.get("top1",0)*100,r3.get("top3",0)*100,r3.get("top5",0)*100,m3))
    print()
    print("Random baseline (603 diseases): Top-1=0.17%, Top-5=0.83%")
    print("Random baseline (10 groups): Top-1=10.0%")
    print("Level 1 accuracy: 68.7%")

if __name__ == "__main__":
    main()
