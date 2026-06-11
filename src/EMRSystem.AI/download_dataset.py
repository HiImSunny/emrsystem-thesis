"""
Download birgermoell/icd10-clinical-notes from Hugging Face,
filter Vietnamese (vi) and English (en) entries,
save as JSONL to data/icd10-clinical/.
"""

import os
import json
import sys
from datasets import load_dataset

# Output directory
DATA_DIR = os.path.join(os.path.dirname(__file__), "data", "icd10-clinical")
os.makedirs(DATA_DIR, exist_ok=True)

print("=" * 60)
print("Downloading birgermoell/icd10-clinical-notes from Hugging Face...")
print("=" * 60)

# Load dataset
dataset = load_dataset("birgermoell/icd10-clinical-notes", trust_remote_code=True)

print(f"\nDataset splits: {list(dataset.keys())}")

# Explore structure
for split_name in dataset:
    split = dataset[split_name]
    print(f"\n--- Split: {split_name} ---")
    print(f"  Number of rows: {len(split)}")
    print(f"  Features: {split.features}")
    if len(split) > 0:
        sample = split[0]
        print(f"  Sample keys: {list(sample.keys())}")
        for k, v in sample.items():
            if isinstance(v, str) and len(v) > 100:
                print(f"    {k}: {v[:100]}...")
            else:
                print(f"    {k}: {v}")

# Check for language field and unique values
if "language" in dataset["train"].features:
    print("\n\n--- Language Distribution (train split) ---")
    lang_counts = {}
    for i in range(len(dataset["train"])):
        lang = dataset["train"][i]["language"]
        lang_counts[lang] = lang_counts.get(lang, 0) + 1
    for lang, count in sorted(lang_counts.items(), key=lambda x: -x[1]):
        print(f"  {lang}: {count}")

# Filter for Vietnamese (vi) and English (en)
print("\n\n" + "=" * 60)
print("Filtering for Vietnamese (vi) and English (en) entries...")
print("=" * 60)

total_filtered = {"train": 0, "test": 0}

for split_name in dataset:
    split = dataset[split_name]
    filtered = []
    for i in range(len(split)):
        item = split[i]
        lang = item.get("language", "")
        if lang == "vi" or lang == "en":
            filtered.append(item)
    
    total_filtered[split_name] = len(filtered)
    
    # Save as JSONL
    output_path = os.path.join(DATA_DIR, f"{split_name}.jsonl")
    with open(output_path, "w", encoding="utf-8") as f:
        for item in filtered:
            f.write(json.dumps(item, ensure_ascii=False) + "\n")
    
    print(f"\n  Split '{split_name}': {len(filtered)} entries saved to {output_path}")

# Summary
print("\n\n" + "=" * 60)
print("SUMMARY")
print("=" * 60)
print(f"  Train: {total_filtered['train']} entries")
print(f"  Test:  {total_filtered['test']} entries")
print(f"  Total: {total_filtered['train'] + total_filtered['test']} entries")
print(f"  Output directory: {DATA_DIR}")

# Also show language breakdown per split
print("\n\n--- Language Breakdown (filtered) ---")
for split_name in dataset:
    split = dataset[split_name]
    vi_count = 0
    en_count = 0
    for i in range(len(split)):
        lang = split[i].get("language", "")
        if lang == "vi":
            vi_count += 1
        elif lang == "en":
            en_count += 1
    print(f"  {split_name}: vi={vi_count}, en={en_count}")

print("\nDone!")
