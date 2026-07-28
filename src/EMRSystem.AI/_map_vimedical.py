"""Map ViMedical disease names to ICD-10 codes using fuzzy matching."""
import json, re, sys, os
sys.stdout.reconfigure(encoding='utf-8')

base = os.path.dirname(os.path.abspath(__file__))

# Load ICD-10 catalog
with open(os.path.join(base, 'data', 'icd10_catalog.json'), 'r', encoding='utf-8') as f:
    catalog = json.load(f)

entries = catalog['entries']
print(f"Catalog entries: {len(entries)}")

g97_entries = [e for e in entries if e.get('icd10_code', '').startswith('G97')]
print(f"G97* entries: {len(g97_entries)}")

# Build code map from catalog entries + known mapping
code_map = {}
for entry in entries:
    code = entry.get('icd10_code', '') or ''
    vi = entry.get('disease_name_vi', '') or ''
    en = entry.get('disease_name_en', '') or ''
    for name in [vi, en]:
        if name and name.strip():
            clean = re.sub(r'\(.*?\)', '', name).strip().lower()
            code_map[clean] = code
    
    # Also add the short name (parenthetical prefix)
    if ' - ' in vi:
        short = vi.split(' - ')[0].strip().lower()
        if short not in code_map:
            code_map[short] = code

# Hardcoded mapping from earlier analysis
hardcoded = {
    "alzheimer": "G30.9",
    "buồng trứng đa nang": "E28.2",
    "bàn chân đái tháo đường": "E11.62",
    "bàng quang tăng hoạt": "N32.8",
    "béo phì": "E66.9",
    "béo phì độ 1": "E66.0",
    "băng huyết sau sinh": "O72.1",
    "bướu cổ lành tính": "E04.0",
    "bướu cổ ác tính": "C73",
    "bướu giáp keo": "E04.1",
    "bướu giáp lan tỏa": "E04.0",
    "bướu giáp nhân thùy phải": "E04.1",
    "bướu giáp đa nhân 2 thùy": "E04.2",
    "bướu tuyến giáp đa nhân": "E04.2",
    "bế sản dịch": "O72.2",
    "bệnh basedow": "E05.0",
    "bệnh bạch hầu": "A36.9",
    "bệnh chlamydia": "A56.0",
    "bệnh chàm": "L20.9",
    "bệnh crohn": "K50.9",
    "bệnh dạ dày": "K31.9",
    "bệnh đau đầu": "R51",
    "bệnh đau thắt lưng": "M54.5",
    "bệnh đau vai gáy": "M54.2",
    "bệnh đái tháo đường": "E11.9",
    "bệnh đỏ da": "L53.9",
    "bệnh gout": "M10.0",
    "bệnh hen suyễn": "J45.9",
    "bệnh ho gà": "A37.9",
    "bệnh huyết áp cao": "I10",
    "bệnh huyết áp thấp": "I95.9",
    "bệnh lao": "A15.9",
    "bệnh lậu": "A54.9",
    "bệnh mất ngủ": "G47.0",
    "bệnh mề đay": "L50.9",
    "bệnh não": "G93.9",
    "bệnh nhược cơ": "G70.0",
    "bệnh parkinson": "G20",
    "bệnh phổi": "J98.4",
    "bệnh phổi tắc nghẽn mãn tính": "J44.9",
    "bệnh phong": "A30.9",
    "bệnh rubella": "B06.9",
    "bệnh sởi": "B05.9",
    "bệnh sốt rét": "B50.9",
    "bệnh sốt xuất huyết": "A90",
    "bệnh suy giáp": "E03.9",
    "bệnh suy thận mãn": "N18.9",
    "bệnh sùi mào gà": "A63.0",
    "bệnh sạm da": "L81.4",
    "bệnh thiếu máu": "D64.9",
    "bệnh thoái hóa cột sống": "M48.9",
    "bệnh thủy đậu": "B01.9",
    "bệnh tiểu đường": "E11.9",
    "bệnh tim": "I51.9",
    "bệnh tăng huyết áp": "I10",
    "bệnh ung thư": "C80.1",
    "bệnh vảy nến": "L40.9",
    "bệnh viêm gan": "K75.9",
    "bệnh viêm gan b": "B18.1",
    "bệnh viêm gan c": "B18.2",
    "bệnh viêm khớp": "M13.9",
    "bệnh viêm mũi dị ứng": "J30.4",
    "bệnh viêm phổi": "J15.9",
    "bệnh viêm xoang": "J32.9",
    "bệnh zona": "B02.9",
    "bệnh đậu mùa": "B03",
    "bệnh động mạch vành": "I25.1",
    "bệnh ưu năng giáp": "E05.9",
    "bệnh ứ mật": "K83.1",
    "co thắt tâm vị": "K22.0",
    "cúm": "J11.1",
    "cường giáp": "E05.9",
    "dị ứng": "T78.4",
    "dị ứng thuốc": "T88.7",
    "dị tật bẩm sinh": "Q89.9",
    "gan nhiễm mỡ": "K76.0",
    "giang mai": "A53.9",
    "hội chứng brugada": "I49.8",
    "hội chứng colon kích thích": "K58.9",
    "hội chứng cổ vai cánh tay": "M54.2",
    "hội chứng cushing": "E24.9",
    "hội chứng down": "Q90.9",
    "hội chứng edwards": "Q91.3",
    "hội chứng klinefelter": "Q98.4",
    "hội chứng marfan": "Q87.4",
    "hội chứng sjogren": "M35.0",
    "hội chứng suy giảm miễn dịch": "D84.9",
    "hội chứng swyer": "Q56.4",
    "hội chứng turner": "Q96.9",
    "hội chứng vành cấp": "I24.9",
    "hội chứng ống cổ tay": "G56.0",
    "ho gà": "A37.9",
    "lao": "A15.9",
    "loét dạ dày": "K25.9",
    "loãng xương": "M81.9",
    "lupus ban đỏ": "M32.9",
    "mày đay": "L50.9",
    "mụn rộp sinh dục": "A60.0",
    "mề đay": "L50.9",
    "mất nước": "E86",
    "mất ngủ": "G47.0",
    "nhịp nhanh nhĩ": "I47.1",
    "nhiễm khuẩn huyết": "A41.9",
    "nhiễm trùng đường tiểu": "N39.0",
    "nhiễm trùng huyết": "A41.9",
    "phù phổi": "J81",
    "polyp hậu môn": "K62.1",
    "rối loạn lipid máu": "E78.5",
    "rối loạn nhịp tim": "I49.9",
    "rối loạn thần kinh thực vật": "G90.9",
    "rối loạn tiền đình": "H81.9",
    "suy giáp": "E03.9",
    "suy thận": "N18.9",
    "suy thận cấp": "N17.9",
    "suy tim": "I50.9",
    "sỏi mật": "K80.2",
    "sỏi thận": "N20.0",
    "tai biến mạch máu não": "I64",
    "tăng huyết áp": "I10",
    "tắc ruột": "K56.7",
    "tắc tia sữa sau sinh": "O92.7",
    "thoái hóa cột sống": "M48.9",
    "thoái hóa khớp": "M17.9",
    "thoát vị bẹn": "K40.9",
    "thừa estrogen": "E28.0",
    "thừa cân": "E66.9",
    "trào ngược dạ dày": "K21.9",
    "trầm cảm": "F32.9",
    "ung thư": "C80.1",
    "ung thư bàng quang": "C67.9",
    "ung thư cổ tử cung": "C53.9",
    "ung thư dạ dày": "C16.9",
    "ung thư da": "C44.9",
    "ung thư gan": "C22.9",
    "ung thư phổi": "C34.9",
    "ung thư thực quản": "C15.9",
    "ung thư trực tràng": "C20",
    "ung thư tuyến giáp": "C73",
    "ung thư tuyến tiền liệt": "C61",
    "ung thư vú": "C50.9",
    "vàng da": "R17",
    "viêm bể thận": "N10",
    "viêm cầu thận": "N05.9",
    "viêm da": "L30.9",
    "viêm da cơ địa": "L20.9",
    "viêm đường tiết niệu khi mang thai": "O23.4",
    "viêm gan": "K75.9",
    "viêm gan a": "B15.9",
    "viêm gan b": "B18.1",
    "viêm gan b mạn": "B18.1",
    "viêm gan c": "B18.2",
    "viêm họng": "J02.9",
    "viêm khớp": "M13.9",
    "viêm khớp dạng thấp": "M05.9",
    "viêm khớp liên cầu": "M00.2",
    "viêm kết mạc": "H10.9",
    "viêm loét dạ dày tá tràng": "K27.9",
    "viêm màng não": "G03.9",
    "viêm mũi dị ứng": "J30.4",
    "viêm não": "G04.9",
    "viêm nội tâm mạc": "I33.0",
    "viêm phế quản": "J20.9",
    "viêm phổi": "J15.9",
    "viêm ruột thừa": "K35.9",
    "viêm tai giữa": "H66.9",
    "viêm thanh quản": "J04.0",
    "viêm tụy": "K85.9",
    "viêm xoang": "J32.9",
    "viêm đại tràng": "K51.9",
    "viêm đa cơ": "M60.9",
    "viêm đa khớp": "M13.0",
    "viêm đường mật": "K83.0",
}

for k, v in hardcoded.items():
    code_map[k.strip().lower()] = v

print(f"Code map size: {len(code_map)}")

# Load ViMedical diseases
vimedical_diseases = set()
with open(os.path.join(base, 'data', 'vimedical.jsonl'), 'r', encoding='utf-8') as f:
    for line in f:
        d = json.loads(line.strip())
        vimedical_diseases.add(d['disease'].strip())

print(f"ViMedical unique diseases: {len(vimedical_diseases)}")

def normalize(s):
    s = s.lower().strip().replace('-', ' ')
    s = re.sub(r'[^a-z0-9\sàáảãạâầấẩẫậăằắẳẵặèéẻẽẹêềếểễệđìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ]', ' ', s)
    s = re.sub(r'\s+', ' ', s).strip()
    return s

matched = {}
unmatched = []

for disease in sorted(vimedical_diseases):
    nd = normalize(disease)
    # Remove leading "bệnh " prefix
    nd_no_prefix = re.sub(r'^bệnh\s+', '', nd)
    
    found = False
    # 1. Exact match
    for name in [nd, nd_no_prefix, disease.strip().lower()]:
        if name in code_map:
            matched[disease] = (code_map[name], 'exact')
            found = True
            break
    if found:
        continue
    
    # 2. Substring
    best = None
    for key, code in code_map.items():
        if nd in key or key in nd or (nd_no_prefix and (nd_no_prefix in key or key in nd_no_prefix)):
            if best is None or len(key) > len(best[0]):
                best = (key, code)
    if best:
        matched[disease] = (best[1], f'substr({best[0]})')
        continue
    
    # 3. Token overlap
    tokens_nd = set(nd.split()) or set(nd_no_prefix.split())
    best_score, best_code, best_key = 0, None, None
    for key, code in code_map.items():
        tokens_key = set(key.split())
        if not tokens_nd or not tokens_key:
            continue
        overlap = len(tokens_nd & tokens_key)
        total = len(tokens_nd | tokens_key)
        score = overlap / total if total > 0 else 0
        if score > best_score:
            best_score = score
            best_code = code
            best_key = key
    
    if best_score >= 0.3:
        matched[disease] = (best_code, f"token({best_score:.2f}):{best_key}")
    else:
        unmatched.append((disease, best_score, best_code))

print(f"\nMatched: {len(matched)}/{len(vimedical_diseases)} ({len(matched)/len(vimedical_diseases)*100:.1f}%)")
print(f"Unmatched: {len(unmatched)}")

print("\n=== First 20 matched ===")
for d in sorted(matched)[:20]:
    code, method = matched[d]
    print(f"  {d:40s} → {code:8s} ({method[:40]})")

print("\n=== Unmatched ===")
for d, score, code in unmatched[:20]:
    print(f"  {d:40s} | best_score={score:.2f}")

# Build test set: exclude train, sample 500 from test
with open(os.path.join(base, 'data', 'vimedical_train.jsonl'), 'r', encoding='utf-8') as f:
    train_questions = set(json.loads(l.strip())['question'].strip() for l in f)

all_data = []
with open(os.path.join(base, 'data', 'vimedical.jsonl'), 'r', encoding='utf-8') as f:
    for line in f:
        all_data.append(json.loads(line.strip()))

test_data = [d for d in all_data if d['question'].strip() not in train_questions and d['disease'].strip() in matched]
print(f"\nTest cases with ICD-10 mapping: {len(test_data)}")

# Save a clean test set
test_cases = []
for i, d in enumerate(test_data[:2000]):  # cap at 2000
    disease = d['disease'].strip()
    code = matched[disease][0]
    test_cases.append({
        "case_id": i + 1,
        "icd10_code": code,
        "disease_name": disease,
        "question": d['question'].strip(),
        "group": d.get('group', ''),
    })

out = os.path.join(base, 'data', 'vimedical_icd10_test.json')
with open(out, 'w', encoding='utf-8') as f:
    json.dump({"n_cases": len(test_cases), "cases": test_cases}, f, ensure_ascii=False, indent=2)
print(f"Test set saved to {out}")

# Stats
from collections import Counter
codes = Counter(c['icd10_code'] for c in test_cases)
print(f"Unique ICD-10 codes: {len(codes)}")
print(f"Top 10 codes:")
for code, cnt in codes.most_common(10):
    print(f"  [{cnt}] {code}")
