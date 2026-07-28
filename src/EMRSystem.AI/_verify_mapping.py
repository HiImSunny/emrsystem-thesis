"""Verify ICD-10 mapping from test set against catalog."""
import json, re, sys
sys.stdout.reconfigure(encoding='utf-8')

with open(r'data/icd10_catalog.json', 'r', encoding='utf-8') as f:
    catalog = json.load(f)

entries = catalog['entries']
catalog_lookup = {}
for e in entries:
    code = e.get('icd10_code', '').strip().upper()
    vi = e.get('disease_name_vi', '') or ''
    en = e.get('disease_name_en', '') or ''
    catalog_lookup[code] = {'vi': vi, 'en': en}

# Check test file
with open(r'data/vimedical_icd10_test.json', 'r', encoding='utf-8') as f:
    data = json.load(f)

cases = data['cases']
print(f"Test cases: {len(cases)}")

# Group by icd10_code + disease_name
from collections import Counter
code_disease = Counter()
code_only = Counter()
for c in cases:
    code = c.get('icd10_code', '').strip().upper()
    disease = c.get('disease_name', '')
    code_disease[f"{code} <- {disease}"] += 1
    code_only[code] += 1

print(f"\nUnique ICD-10 codes: {len(code_only)}")
print(f"\n=== Top 20 code <- disease combos ===")
for combo, cnt in code_disease.most_common(20):
    print(f"  [{cnt}] {combo[:70]}")

# Check: do codes exist in catalog?
missing = []
for code in code_only:
    if code not in catalog_lookup:
        prefix = code[:3]
        matches = [k for k in catalog_lookup if k.startswith(prefix)]
        if matches:
            missing.append((code, 'PREFIX', matches[0], catalog_lookup[matches[0]]['vi'][:60]))
        else:
            missing.append((code, 'NOT_FOUND', '', ''))
    
print(f"\n=== Missing/Wrong codes ===")
for code, status, match, desc in missing[:30]:
    if status == 'PREFIX':
        print(f"  {code:10s} → PREFIX:{match:10s} '{desc}'")
    else:
        print(f"  {code:10s} → NOT FOUND in catalog")

# Spot check: does the disease mapping make sense?
print(f"\n=== Spot-check: first 10 case diseases vs codes ===")
unique_pairs = {}
for c in cases:
    key = f"{c['disease_name']} -> {c['icd10_code']}"
    if key not in unique_pairs:
        unique_pairs[key] = True

for pair in sorted(unique_pairs)[:15]:
    disease, code = pair.split(' -> ')
    cat_info = catalog_lookup.get(code, {})
    cat_vi = cat_info.get('vi', 'NOT IN CATALOG')
    print(f"  {disease:40s} → {code:10s} catalog='{cat_vi[:50]}'")
