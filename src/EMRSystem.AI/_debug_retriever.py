import json, sys, re
sys.stdout.reconfigure(encoding='utf-8')

# Load ICD-10 catalog
with open(r'data/icd10_catalog.json', 'r', encoding='utf-8') as f:
    catalog = json.load(f)

print(f"ICD-10 catalog entries: {len(catalog)}")
sample = list(catalog.items())[:10]
for code, desc in sample:
    print(f"  {code}: {desc}")

# 3-char prefixes in catalog
prefixes = set()
for code in catalog:
    m = re.search(r'\b([A-Z]\d{2})', code.upper())
    if m:
        prefixes.add(m.group(1))
print(f"\nUnique 3-char prefixes in catalog: {len(prefixes)}")
print(f"Samples: {sorted(prefixes)[:30]}")

# CodiEsp GT codes
with open(r'data/codiesp_test_vi.json', 'r', encoding='utf-8') as f:
    data = json.load(f)

codiesp_3char = set()
for c in data['cases']:
    for code in c['icd10_codes']:
        m = re.search(r'\b([A-Z]\d{2})', code.strip().upper())
        if m:
            codiesp_3char.add(m.group(1))

print(f"\nCodiEsp 3-char prefixes: {len(codiesp_3char)}")
print(f"Overlap with catalog: {len(codiesp_3char & prefixes)}")
missing = codiesp_3char - prefixes
print(f"Missing from catalog: {len(missing)}")
print(f"Samples: {sorted(missing)[:20]}")
