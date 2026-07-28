import json, sys
sys.stdout.reconfigure(encoding='utf-8')
with open(r'data/icd10_catalog.json', 'r', encoding='utf-8') as f:
    data = json.load(f)
print(f"Type: {type(data)}")
if isinstance(data, list):
    print(f"Len: {len(data)}")
    keys = list(data[0].keys())
    print(f"Keys: {keys}")
    print(f"Sample: {data[0]['icd10_code']} - {data[0]['disease_name_vi']}")
elif isinstance(data, dict):
    print(f"Len: {len(data)}")
    k = list(data.keys())[0]
    print(f"Sample key: {k}")
    print(f"Value type: {type(data[k])}")
    if isinstance(data[k], dict):
        print(f"Value keys: {list(data[k].keys())}")
