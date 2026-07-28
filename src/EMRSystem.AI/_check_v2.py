import json, sys, collections
sys.stdout.reconfigure(encoding='utf-8')

with open(r'data/test_cases_v2.json', 'r', encoding='utf-8') as f:
    cases = json.load(f)

print(f"Total: {len(cases)} cases")
print()

# Show first case of each disease for diversity check
seen = set()
for c in cases:
    d = c['disease_name']
    if d not in seen:
        seen.add(d)
        print(f"=== {d} (ICD-10: {c['icd10_code']}) ===")
        print(f"  Complaint: {c['chief_complaint']}")
        print(f"  History: {c['history_of_present_illness'][:200]}...")
        print(f"  Exam: {c['physical_examination'][:150]}...")
        print(f"  Vitals: T={c['vitals']['temperature']} HR={c['vitals']['heart_rate']} BP={c['vitals']['blood_pressure']}")
        print(f"  Tests: {c['expected_tests']}")
        print()

# Diversity check: count unique values per field
print("=== Diversity Stats ===")
for field in ['chief_complaint', 'history_of_present_illness', 'physical_examination']:
    vals = set()
    for c in cases:
        vals.add(c.get(field, '').strip())
    print(f"  Unique {field}: {len(vals)}/{len(cases)}")

# Check duplicates
histories = [c['history_of_present_illness'] for c in cases]
dupes = len(histories) - len(set(histories))
print(f"\n  Exact duplicate histories: {dupes}")

# Average chars
avg_char = sum(len(c['history_of_present_illness']) for c in cases) / len(cases)
print(f"  Avg chars/case: {avg_char:.0f}")

# Check age/sex diversity
ages = []
for c in cases:
    hpi = c['history_of_present_illness'].lower()
    import re
    ages.extend(re.findall(r'(\d+)\s*tuổi', hpi))
age_set = set(int(a) for a in ages if int(a) < 120)
print(f"  Unique ages: {len(age_set)} (range: {min(age_set)}-{max(age_set)})")

# Symptom diversity
symptoms_set = set()
for c in cases:
    for s in c.get('symptoms', []):
        symptoms_set.add(s.strip().lower())
print(f"  Unique symptom descriptions: {len(symptoms_set)}")
