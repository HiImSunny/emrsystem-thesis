"""Analyze test coverage and select concepts for translation experiment."""
import json, sys
from collections import Counter

sys.stdout.reconfigure(encoding="utf-8")

with open("data/vimedical_icd10_test.json", encoding="utf-8") as f:
    test_raw = json.load(f)["cases"]

with open("data/prototype_index_train.json", encoding="utf-8") as f:
    proto = json.load(f)

covered = set(proto["icd_codes"])

# Count per code
codes = [c["icd10_code"] for c in test_raw if c["icd10_code"] in covered]
freq = Counter(codes)

# Build disease name lookup
disease_map = {}
for c in test_raw:
    if c["icd10_code"] not in disease_map:
        disease_map[c["icd10_code"]] = c["disease_name"]

print("Top 50 test ICD codes (covered):")
print("=" * 70)
for code, count in freq.most_common(50):
    name = disease_map.get(code, "?")
    print(f"{code:>10}: {count:>3} cases | {name[:55]}")

# Also show codes with 0 coverage
uncovered = [c for c in test_raw if c["icd10_code"] not in covered]
print(f"\nUncovered test cases: {len(uncovered)}/{len(test_raw)}")
uncovered_freq = Counter(c["icd10_code"] for c in uncovered)
print("Top 20 uncovered codes:")
for code, count in uncovered_freq.most_common(20):
    name = disease_map.get(code, "?")
    print(f"{code:>10}: {count:>3} cases | {name[:55]}")
