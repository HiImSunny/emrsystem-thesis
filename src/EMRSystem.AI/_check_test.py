import json, sys
sys.stdout.reconfigure(encoding='utf-8')

train_ids = set()
with open(r'data/vimedical_train.jsonl', 'r', encoding='utf-8') as f:
    for line in f:
        d = json.loads(line.strip())
        train_ids.add(d['disease'] + '|' + d['question'])
print(f'Train entries: {len(train_ids)}')

test_lines = []
with open(r'data/vimedical.jsonl', 'r', encoding='utf-8') as f:
    for line in f:
        d = json.loads(line.strip())
        key = d['disease'] + '|' + d['question']
        if key not in train_ids:
            test_lines.append(d)
print(f'Test entries (vimedical.jsonl minus train): {len(test_lines)}')

# Check vimedical_test.jsonl
test2 = []
with open(r'data/vimedical_test.jsonl', 'r', encoding='utf-8') as f:
    for line in f:
        test2.append(json.loads(line.strip()))
print(f'vimedical_test.jsonl entries: {len(test2)}')
print(f'Unique diseases: {len(set(d["disease"] for d in test2))}')

# Sample first few
for i, d in enumerate(test2[:3]):
    print(f'  {i+1}: disease={d["disease"]}, q={d["question"][:80]}')
