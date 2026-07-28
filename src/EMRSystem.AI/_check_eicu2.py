import gzip, csv, sys, json
sys.stdout.reconfigure(encoding='utf-8')

# Check physicalExam - might have clinical findings
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/physicalExam.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    print('=== physicalExam ===')
    print('Columns:', reader.fieldnames)
    rows = [next(reader) for _ in range(3)]
    for r in rows:
        d = {k: (v[:200] if isinstance(v, str) and len(v) > 200 else v) for k, v in r.items()}
        print(json.dumps(d, ensure_ascii=False, indent=2)[:400])
    f.seek(0); next(f)
    print(f'Total rows: {sum(1 for _ in f)}')

# Check nurseCharting - might have symptoms
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/nurseCharting.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    print('\n=== nurseCharting ===')
    print('Columns:', reader.fieldnames)
    rows = [next(reader) for _ in range(3)]
    for r in rows:
        d = {k: (v[:200] if isinstance(v, str) and len(v) > 200 else v) for k, v in r.items()}
        print(json.dumps(d, ensure_ascii=False, indent=2)[:300])
    f.seek(0); next(f)
    print(f'Total rows: {sum(1 for _ in f)}')

# Check nurseAssessment
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/nurseAssessment.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    print('\n=== nurseAssessment ===')
    print('Columns:', reader.fieldnames)
    rows = [next(reader) for _ in range(3)]
    for r in rows:
        d = {k: (v[:200] if isinstance(v, str) and len(v) > 200 else v) for k, v in r.items()}
        print(json.dumps(d, ensure_ascii=False, indent=2)[:300])
    f.seek(0); next(f)
    print(f'Total rows: {sum(1 for _ in f)}')

# Check pastHistory
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/pastHistory.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    print('\n=== pastHistory ===')
    print('Columns:', reader.fieldnames)
    rows = [next(reader) for _ in range(3)]
    for r in rows:
        d = {k: (v[:200] if isinstance(v, str) and len(v) > 200 else v) for k, v in r.items()}
        print(json.dumps(d, ensure_ascii=False, indent=2)[:300])
    f.seek(0); next(f)
    print(f'Total rows: {sum(1 for _ in f)}')

# Check vitalPeriodic - structured vitals
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/vitalPeriodic.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    print('\n=== vitalPeriodic ===')
    print('Columns:', reader.fieldnames)
    rows = [next(reader) for _ in range(2)]
    for r in rows:
        print(json.dumps(r, ensure_ascii=False, indent=2)[:400])
    f.seek(0); next(f)
    print(f'Total rows: {sum(1 for _ in f)}')

# Count unique ICD-9 codes that have ICD-10 equivalents
dx_codes = {}
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/diagnosis.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    for r in reader:
        code = r['icd9code']
        if code and code.strip():
            parts = [c.strip() for c in code.split(',')]
            has_icd10 = any(c[0].isalpha() for c in parts)
            has_icd9 = any(c[0].isdigit() for c in parts)
            dx_codes[code] = {'has_icd10': has_icd10, 'has_icd9': has_icd9}
icd10_count = sum(1 for v in dx_codes.values() if v['has_icd10'])
icd9_only = sum(1 for v in dx_codes.values() if not v['has_icd10'])
print(f'\nUnique ICD code entries: {len(dx_codes)}')
print(f'  With ICD-10 (e.g., I10, F20.9): {icd10_count}')
print(f'  ICD-9 only: {icd9_only}')
