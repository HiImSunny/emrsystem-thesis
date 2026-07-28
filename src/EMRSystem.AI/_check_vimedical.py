import json, sys
sys.stdout.reconfigure(encoding='utf-8')

with open(r'data/vimedical.jsonl', 'r', encoding='utf-8') as f:
    lines = f.readlines()
print(f'Total: {len(lines)} lines')

for i, line in enumerate(lines[:3]):
    data = json.loads(line.strip())
    keys = list(data.keys())
    d = data.get('disease', '?') if 'disease' in data else 'N/A'
    has_icd = 'icd10' in data or 'icd10_code' in data
    print(f'Case {i+1}: keys={keys}, disease={d[:60]}, has_icd={has_icd}')

diseases = {}
for line in lines:
    data = json.loads(line.strip())
    d = data.get('disease', '?')
    diseases[d] = diseases.get(d, 0) + 1
print(f'\nUnique diseases: {len(diseases)}')
top = sorted(diseases.items(), key=lambda x: -x[1])[:20]
for d, c in top:
    print(f'  [{c}] {d[:60]}')

# Check if any case has icd10
has_icd = 0
for line in lines:
    data = json.loads(line.strip())
    if 'icd10' in data or 'icd10_code' in data or 'disease_code' in data:
        has_icd += 1
print(f'\nCases with ICD-10 field: {has_icd}')
