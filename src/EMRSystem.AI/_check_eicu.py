import gzip, csv, sys, json
sys.stdout.reconfigure(encoding='utf-8')

# note.csv - check for long clinical narratives
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/note.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    note_types = {}
    long_notes = 0
    for i, r in enumerate(reader):
        t = r['notetype']
        note_types[t] = note_types.get(t, 0) + 1
        txt = r.get('notetext', '')
        if len(txt) > 200:
            long_notes += 1
        if i == 0:
            print('=== First note text (500 chars) ===')
            print(txt[:500])
    
    print(f'\nTotal note types: {len(note_types)}')
    for t, c in sorted(note_types.items(), key=lambda x: -x[1])[:20]:
        print(f'  [{c}] {t}')
    print(f'\nNotes with text >200 chars: {long_notes}')

# Show one long note
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/note.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    for r in reader:
        txt = r.get('notetext', '')
        if len(txt) > 500:
            print('\n=== Sample long note ===')
            ntype = r['notetype']
            npath = r['notepath']
            print(f'Type: {ntype}')
            print(f'Path: {npath}')
            print(f'Text ({len(txt)} chars):')
            print(txt[:1000])
            break

# Check patient diagnosis linkage
print('\n=== Linking patient + diagnosis ===')
patients = {}
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/patient.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    for r in reader:
        pid = r['patientunitstayid']
        patients[pid] = {
            'age': r['age'],
            'gender': r['gender'],
            'apacheadmissiondx': r['apacheadmissiondx'],
            'unitdischargestatus': r['unitdischargestatus']
        }

dx_by_patient = {}
with gzip.open(r'data/eicu-collaborative-research-database-demo-2.0.1/diagnosis.csv.gz', 'rt', encoding='utf-8') as f:
    reader = csv.DictReader(f)
    for r in reader:
        pid = r['patientunitstayid']
        if pid not in dx_by_patient:
            dx_by_patient[pid] = []
        dx_by_patient[pid].append({
            'icd9code': r['icd9code'],
            'diagnosisstring': r['diagnosisstring'],
            'diagnosispriority': r['diagnosispriority']
        })

print(f'Total patients: {len(patients)}')
print(f'Patients with diagnoses: {len(dx_by_patient)}')

# Show one complete example
sample_pid = list(dx_by_patient.keys())[0]
print(f'\n=== Sample patient {sample_pid} ===')
print(f'  Age: {patients[sample_pid]["age"]}, Gender: {patients[sample_pid]["gender"]}')
print(f'  APACHE Dx: {patients[sample_pid]["apacheadmissiondx"]}')
print(f'  Outcome: {patients[sample_pid]["unitdischargestatus"]}')
print(f'  Diagnoses ({len(dx_by_patient[sample_pid])}):')
for dx in dx_by_patient[sample_pid][:5]:
    print(f'    ICD-9: {dx["icd9code"]:20s} | {dx["diagnosisstring"]}')
