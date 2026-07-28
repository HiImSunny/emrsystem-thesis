import json, sys
sys.stdout.reconfigure(encoding='utf-8')
with open(r'data/codiesp_test_vi.json', 'r', encoding='utf-8') as f:
    d = json.load(f)
for c in d['cases']:
    txt = c['history_of_present_illness']
    codes = c['icd10_codes'][:3]
    print(f'=== Case {c["case_id"]} ({len(txt)} chars, ICD: {codes}) ===')
    print(txt[:500])
    print()
