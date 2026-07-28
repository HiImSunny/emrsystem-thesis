import json, re, sys
sys.stdout.reconfigure(encoding='utf-8')

# Load results
with open(r'data/evaluation_codiesp_vi.json', 'r', encoding='utf-8') as f:
    data = json.load(f)

# Show first 5 misses with GT vs predicted
misses = [r for r in data['results'] if not r['hit_1']]
hits = [r for r in data['results'] if r['hit_1']]

print(f"Hits: {len(hits)}, Misses: {len(misses)}")

print("\n=== First 5 HITS ===")
for r in hits[:5]:
    print(f"GT: {r['gt_codes'][:3]}")
    print(f"Pred: {r['predicted_codes'][:3]}")
    print(f"Suggested: {r['suggested_diagnosis'][:100]}")
    print()

print("=== First 5 MISSES (check why) ===")
for r in misses[:5]:
    print(f"GT codes: {r['gt_codes'][:5]}")
    print(f"Pred codes: {r['predicted_codes'][:3]}")
    print(f"Suggested: {r['suggested_diagnosis'][:200]}")
    print()

# Check: do GT codes have dots? 
print("=== GT code format check ===")
import collections
prefixes = collections.Counter()
for r in data['results']:
    for c in r['gt_codes']:
        prefixes[c[:3]] += 1
print(f"Top 10 GT 3-char prefixes: {prefixes.most_common(10)}")

# Check predicted code format
pred_prefixes = collections.Counter()
for r in data['results']:
    for c in r['predicted_codes']:
        code = re.search(r'\b([A-Z]\d{2,3}(?:\.\d)?)\b', c.upper())
        if code:
            pred_prefixes[code.group(1)[:3]] += 1
print(f"Top 10 Predicted 3-char codes: {pred_prefixes.most_common(10)}")

# Check if there's ANY overlap between predicted and GT 3-char codes
all_gt_3 = set()
for r in data['results']:
    for c in r['gt_codes']:
        code = re.search(r'\b([A-Z]\d{2,3}(?:\.\d)?)\b', c.upper())
        if code:
            all_gt_3.add(code.group(1)[:3])

all_pred_3 = set()
for r in data['results']:
    for c in r['predicted_codes']:
        code = re.search(r'\b([A-Z]\d{2,3}(?:\.\d)?)\b', c.upper())
        if code:
            all_pred_3.add(code.group(1)[:3])

overlap = all_gt_3 & all_pred_3
print(f"\nTotal GT 3-char codes: {len(all_gt_3)}")
print(f"Total Pred 3-char codes: {len(all_pred_3)}")
print(f"Overlap: {len(overlap)}")
print(f"Overlap examples: {sorted(overlap)[:20]}")
