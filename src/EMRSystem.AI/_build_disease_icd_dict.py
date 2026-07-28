"""Build auditable disease→ICD dictionary for all ViMedical diseases.

Outputs:
  research/icd_corpus_poc/disease_to_icd_dictionary.json  — fixed auditable mapping
  research/icd_corpus_poc/disease_icd_audit_report.json — coverage, ambiguity, dilution
"""
import json, sys, re
from collections import defaultdict, Counter

sys.stdout.reconfigure(encoding="utf-8")
sys.path.insert(0, ".")

from build_prototype_index import build_code_map, disease_to_icd, normalize, HARDCODED_ICD
from services.icd10_retriever import ICD10Retriever

BASE = __file__[:__file__.rfind("\\")] if "\\" in __file__ else "."

# ── 1. Load data ────────────────────────────────────────────────────────────
print("Loading data...")

# ViMedical all (for disease names)
with open("data/vimedical.jsonl", encoding="utf-8") as f:
    vimedical_all = [json.loads(l) for l in f]
all_diseases = sorted(set(d["disease"] for d in vimedical_all))
print(f"  Unique ViMedical disease labels: {len(all_diseases)}")

# ICD code map
icd_ret = ICD10Retriever.load("data/icd10_embeddings.npy", "data/icd10_index.json")
code_map = build_code_map(icd_ret)
print(f"  Code map entries: {len(code_map)}")

# Load prototype index to know covered codes
with open("data/prototype_index_train.json", encoding="utf-8") as f:
    proto_data = json.load(f)
covered_icds = set(proto_data["icd_codes"])

# Load catalog for official titles
with open("data/icd10_catalog.json", encoding="utf-8") as f:
    cat = json.load(f)
entries = cat["entries"]
def find_icd_title(code):
    for e in entries:
        ec = (e.get("icd10_code") or "").strip()
        if ec == code:
            return e.get("disease_name_vi", ""), e.get("disease_name_en", "")
    return "", ""

# ── 2. Map each disease → ICD ──────────────────────────────────────────────
print("\nMapping diseases to ICD codes...")

disease_to_icd_map = {}
unmapped = []
ambiguous = []  # diseases matching multiple ICD codes
mapped_icds = defaultdict(list)  # ICD → list of diseases

for disease in all_diseases:
    icd = disease_to_icd(disease, code_map)
    if icd:
        disease_to_icd_map[disease] = icd
        mapped_icds[icd].append(disease)
    else:
        unmapped.append(disease)

print(f"  Mapped: {len(disease_to_icd_map)}/{len(all_diseases)}")
print(f"  Unmapped: {len(unmapped)}")

# ── 3. Analyze many-to-one dilution ────────────────────────────────────────
print("\nAnalyzing ICD prototype dilution (many diseases → one ICD)...")

dilution_report = {}
for icd, diseases in sorted(mapped_icds.items(), key=lambda x: -len(x[1])):
    vi_title, en_title = find_icd_title(icd)
    is_covered = icd in covered_icds
    dilution_report[icd] = {
        "n_diseases": len(diseases),
        "diseases": sorted(diseases),
        "vi_title": vi_title,
        "en_title": en_title,
        "in_v5_prototype": is_covered,
    }

# Top dilution
print("  Top 20 most diluted ICD codes:")
for icd, info in list(dilution_report.items())[:20]:
    print(f"    {icd}: {info['n_diseases']} diseases → {info['vi_title'][:40]}")
    for d in info["diseases"][:3]:
        print(f"      - {d}")
    if len(info["diseases"]) > 3:
        print(f"      ... and {len(info['diseases'])-3} more")

# ── 4. Coverage stats ──────────────────────────────────────────────────────
icd_count = len(set(disease_to_icd_map.values()))
single_disease_icds = sum(1 for v in mapped_icds.values() if len(v) == 1)
multi_disease_icds = sum(1 for v in mapped_icds.values() if len(v) > 1)
max_dilution = max(len(v) for v in mapped_icds.values())
avg_dilution = sum(len(v) for v in mapped_icds.values()) / len(mapped_icds)

print(f"\nCoverage summary:")
print(f"  Unique ICD codes: {icd_count}")
print(f"  Single-disease ICDs: {single_disease_icds}")
print(f"  Multi-disease ICDs: {multi_disease_icds}")
print(f"  Max diseases per ICD: {max_dilution}")
print(f"  Avg diseases per ICD: {avg_dilution:.1f}")
print(f"  In V5 prototype index: {sum(1 for c in dilution_report.values() if c['in_v5_prototype'])}/{icd_count}")

# ── 5. Manually inspect key mappings ──────────────────────────────────────
print("\n" + "=" * 60)
print("MANUAL INSPECTION — Key disease mappings")
print("=" * 60)

key_diseases = [
    "Tiểu Đường Tuýp 2", "Đái Tháo Đường", "Đái Tháo Đường Thai Kỳ",
    "Bệnh Viêm Tụy Cấp", "Viêm Tụy", "Viêm Tụy Mạn Tính",
    "Bệnh Viêm Họng", "Viêm Họng Hạt", "Viêm Họng Xuất Huyết",
    "Sốt Xuất Huyết", "Sốt Siêu Vi",
    "Tăng Huyết Áp", "Tăng Huyết Áp Vô Căn", "Tăng Huyết Áp Thai Kỳ",
    "Viêm Phổi", "Viêm Phế Quản Phổi",
    "Đau Đầu", "Đau Nửa Đầu", "Migraine",
    "Chóng Mặt", "Chóng Mặt Khi Nằm Xuống Giường",
    "Bệnh Parkinson", "Bệnh Alzheimer",
    "Viêm Bàng Quang", "Viêm Bàng Quang Mạn Tính",
    "Trầm Cảm", "Trầm Cảm Sau Sinh",
    "Mất Ngủ", "Mất Ngủ Kéo Dài",
    "Hen Suyễn",
    "Bệnh Crohn",
    "Viêm Dạ Dày", "Viêm Dạ Dày Tá Tràng",
    "Loãng Xương", "Bệnh Gout", "Bệnh Gout Cấp Tính",
    "Bệnh Basedow", "Cường Giáp",
    "Suy Tim", "Suy Tim Giai Đoạn Cuối",
    "Bệnh Lao Phổi",
    "Viêm Bàng Quang Xuất Huyết",
    "Ho", "Bệnh Ho",
]

inspections = []
for disease in key_diseases:
    icd = disease_to_icd_map.get(disease, "UNMAPPED")
    vi_title, en_title = find_icd_title(icd) if icd != "UNMAPPED" else ("", "")
    n_diseases = len(mapped_icds.get(icd, [])) if icd != "UNMAPPED" else 0
    inspection = {
        "disease": disease,
        "icd_code": icd,
        "icd_vi_title": vi_title,
        "icd_en_title": en_title,
        "other_diseases_under_same_icd": [d for d in mapped_icds.get(icd, []) if d != disease][:5] if icd != "UNMAPPED" else [],
        "n_total_diseases_under_icd": n_diseases,
    }
    inspections.append(inspection)
    flag = "✓" if icd != "UNMAPPED" else "✗"
    print(f"  [{flag}] {disease[:30]:<30} → {icd:<10} ({vi_title[:30]}) [{n_diseases:>2} diseases]")

# ── 6. Compute per-disease test case counts ──────────────────────────────
with open("data/vimedical_icd10_test.json", encoding="utf-8") as f:
    test_raw = json.load(f)["cases"]
test_icd_counts = Counter(c["icd10_code"] for c in test_raw)

# Also compute per-disease ground truth from test
disease_test_counts = Counter()
for c in test_raw:
    d = c.get("disease_name", "")
    if d:
        disease_test_counts[d] += 1

print("\nTest coverage by ICD frequency (covered only):")
covered_test = [c for c in test_raw if c["icd10_code"] in covered_icds]
freq = Counter(c["icd10_code"] for c in covered_test)
for bucket_name, threshold in [("1-5", 5), ("6-10", 10), ("11-20", 20), ("21-50", 50), ("51+", 999)]:
    count = sum(1 for v in freq.values() if (threshold == 5 and v <= 5) or 
                (threshold == 10 and 6 <= v <= 10) or
                (threshold == 20 and 11 <= v <= 20) or
                (threshold == 50 and 21 <= v <= 50) or
                (threshold == 999 and v > 50))
    print(f"  {bucket_name} cases: {count} ICD codes")

# ── 7. Save ────────────────────────────────────────────────────────────────
import os
output_dir = os.path.join(BASE, "research", "icd_corpus_poc")
os.makedirs(output_dir, exist_ok=True)

dictionary = {
    "disease_to_icd": disease_to_icd_map,
    "unmapped_diseases": unmapped,
    "n_total_diseases": len(all_diseases),
    "n_mapped": len(disease_to_icd_map),
    "n_unmapped": len(unmapped),
    "n_unique_icd_codes": icd_count,
}

with open(os.path.join(output_dir, "disease_to_icd_dictionary.json"), "w", encoding="utf-8") as f:
    json.dump(dictionary, f, ensure_ascii=False, indent=2)
print(f"\nDictionary saved: {output_dir}/disease_to_icd_dictionary.json")

audit = {
    "dilution_report": dilution_report,
    "key_inspections": inspections,
    "coverage_summary": {
        "single_disease_icds": single_disease_icds,
        "multi_disease_icds": multi_disease_icds,
        "max_dilution": max_dilution,
        "avg_dilution": round(avg_dilution, 1),
    }
}
with open(os.path.join(output_dir, "disease_icd_audit_report.json"), "w", encoding="utf-8") as f:
    json.dump(audit, f, ensure_ascii=False, indent=2)
print(f"Audit saved: {output_dir}/disease_icd_audit_report.json")

# Print unmapped diseases
print(f"\nUnmapped diseases ({len(unmapped)}):")
for d in unmapped[:30]:
    print(f"  - {d}")
if len(unmapped) > 30:
    print(f"  ... and {len(unmapped)-30} more")
