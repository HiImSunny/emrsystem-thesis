import json, sys
sys.stdout.reconfigure(encoding='utf-8')

# Load full dataset
with open(r'data/vimedical.jsonl', 'r', encoding='utf-8') as f:
    all_data = [json.loads(line.strip()) for line in f]

with open(r'data/vimedical_train.jsonl', 'r', encoding='utf-8') as f:
    train_data = [json.loads(line.strip()) for line in f]

# Build train key set (question+group as unique key since train has no disease)
# Actually train has: question + group; full has: disease + question
# So we need to match by question text
train_questions = set(d['question'].strip() for d in train_data)

test_data = [d for d in all_data if d['question'].strip() not in train_questions]
print(f'Total: {len(all_data)}')
print(f'Train: {len(train_data)}')
print(f'Test (by question dedup): {len(test_data)}')

# Check test disease coverage
from collections import Counter
test_diseases = Counter(d['disease'] for d in test_data)
print(f'Unique diseases in test: {len(test_diseases)}')
print(f'Avg cases per disease: {sum(test_diseases.values())/len(test_diseases):.1f}')
print(f'\nSample diseases with counts:')
for d, c in test_diseases.most_common(10):
    print(f'  [{c}] {d}')

# Also check: are ALL diseases in test also in train?
train_diseases = set(d['disease'] for d in all_data if d['question'].strip() in train_questions)
test_disease_set = set(d['disease'] for d in test_data)
overlap = train_diseases & test_disease_set
only_test = test_disease_set - train_diseases
print(f'\nDiseases in both train and test: {len(overlap)}')
print(f'Diseases only in test: {len(only_test)}')
if only_test:
    print(f'  Examples: {sorted(only_test)[:5]}')
