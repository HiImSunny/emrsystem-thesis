"""Build clinical routing group mapping for ViMedical diseases.

Taxonomy (12 groups + 1 "Khác" catch-all):
1. Nhiễm trùng và Ký sinh trùng (Infectious)
2. Ung bướu (Neoplasms/Oncology)
3. Nội tiết và Chuyển hóa (Endocrine/Metabolic)
4. Tâm thần (Mental Health)
5. Thần kinh (Nervous System)
6. Mắt và Tai (Eye/Ear/ENT)
7. Tim mạch (Cardiovascular)
8. Hô hấp (Respiratory)
9. Tiêu hóa (Digestive)
10. Da liễu và Mô mềm (Dermatology)
11. Cơ xương khớp (Musculoskeletal)
12. Tiết niệu và Sinh dục (Genitourinary)
13. Sản phụ và Chu sinh (Pregnancy/Perinatal)
14. Triệu chứng và Dấu hiệu (Symptoms/Signs)
15. Khác (Catch-all)
"""
import json, sys
from collections import Counter, defaultdict

sys.stdout.reconfigure(encoding="utf-8")

# ── 1. Define groups ────────────────────────────────────────────────────────
GROUPS = {
    "Nhiễm trùng": "Nhiễm trùng và Ký sinh trùng",
    "Ung bướu": "Ung bướu",
    "Nội tiết": "Nội tiết và Chuyển hóa",
    "Tâm thần": "Tâm thần",
    "Thần kinh": "Thần kinh",
    "Mắt Tai": "Mắt, Tai và Hô hấp trên",
    "Tim mạch": "Tim mạch",
    "Hô hấp": "Hô hấp",
    "Tiêu hóa": "Tiêu hóa",
    "Da liễu": "Da liễu và Mô mềm",
    "Cơ xương khớp": "Cơ xương khớp",
    "Tiết niệu Sinh dục": "Tiết niệu và Sinh dục",
    "Sản phụ": "Sản phụ và Chu sinh",
    "Triệu chứng": "Triệu chứng và Dấu hiệu",
    "Khác": "Khác",
}

# ── 2. Build keyword-based mapping ──────────────────────────────────────────
# For each disease, check these keywords and assign to the most specific group
# Order matters: more specific first

INFECTIOUS_KEYWORDS = [
    "viêm gan", "lao", "hiv", "sốt xuất huyết", "sốt rét", "cúm",
    "thủy đậu", "quai bị", "rubella", "sởi", "bạch hầu", "ho gà",
    "uốn ván", "dại", "giang mai", "lậu", "chlamydia", "herpes",
    "hpv", "sùi mào gà", "nấm", "ký sinh trùng", "giun", "sán",
    "ấu trùng", "nhiễm trùng", "nhiễm khuẩn", "bệnh truyền nhiễm",
    "tay chân miệng", "whitmore", "salmonella", "metapneumovirus",
    "phế cầu khuẩn", "meningococcus", "liên cầu", "staphylococcus",
    "botulinum", "ngộ độc thực phẩm", "lỵ",
]

ONCOLOGY_KEYWORDS = [
    "ung thư", "ung bướu", "u ác", "u não", "u phổi", "u gan",
    "u dạ dày", "u đại tràng", "u trực tràng", "u vú", "u buồng trứng",
    "u cổ tử cung", "u tiền liệt", "u tinh hoàn", "u xương",
    "u máu", "u nang", "u mỡ", "u xơ", "polyp", "bướu",
    "nốt ruồi", "sẹo lồi", "mô vú dày đặc",
]

ENDOCRINE_KEYWORDS = [
    "tiểu đường", "đái tháo đường", "cường giáp", "basedow",
    "suy giáp", "bướu giáp", "tuyến giáp", "nội tiết",
    "gout", "acid uric", "lipid máu", "mỡ máu", "béo phì",
    "chuyển hóa", "còi xương", "loãng xương", "insulinoma",
    "testosterone", "estrogen", "nội tiết tố", "tiền tiểu đường",
    "hạ đường huyết", "toan ceton",
]

MENTAL_KEYWORDS = [
    "trầm cảm", "lo âu", "rối loạn lưỡng cực", "tâm thần",
    "mất ngủ", "ngủ", "sa sút trí tuệ", "alzheimer",
    "stress", "rối loạn giấc ngủ", "phân ly",
]

NEURO_KEYWORDS = [
    "parkinson", "động kinh", "migraine", "đau nửa đầu",
    "thần kinh", "liệt", "đột quỵ", "tai biến",
    "moyamoya", "brugada", "nhược cơ",
    "đau dây thần kinh", "bệnh thần kinh", "rung nhĩ", # rung nhĩ is cardiac, not neuro
    "hội chứng ống cổ tay", "sudeck",
]

EYE_EAR_KEYWORDS = [
    "mắt", "mù màu", "cận thị", "viễn thị", "loạn thị",
    "glaucoma", "cườm nước", "đục thủy tinh thể",
    "mộng mắt", "lẹo mắt", "dị ứng mắt",
    "viêm kết mạc", "viêm mống mắt", "viêm bờ mi",
    "võng mạc", "tắc tĩnh mạch võng mạc", "thị lực",
    "tai", "nghe kém", "viêm tai", "viêm xoang",
    "viêm họng", "viêm amidan", "viêm thanh quản",
    "viêm mũi", "viêm phế quản", "polyp mũi", "họng",
    "khàn tiếng", "mũi", "xoang",
]

CARDIO_KEYWORDS = [
    "tim", "huyết áp", "tăng huyết áp", "mạch vành",
    "nhồi máu cơ tim", "suy tim", "loạn nhịp", "rung nhĩ",
    "van tim", "hở van", "hẹp van", "thông liên",
    "còn ống động mạch", "fallot", "brugada",
    "túi phình mạch máu não",
    "mạch máu", "động mạch", "tĩnh mạch", "trĩ",
    "giãn tĩnh mạch", "xơ vữa động mạch",
]

RESPIRATORY_KEYWORDS = [
    "hen suyễn", "hen phế quản", "copd", "phổi tắc nghẽn",
    "viêm phổi", "lao phổi", "phế quản", "giãn phế quản",
    "khí phế thũng", "bụi phổi", "xơ phổi", "suy hô hấp",
    "ngưng thở", "thở",
]

DIGESTIVE_KEYWORDS = [
    "dạ dày", "tá tràng", "viêm loét dạ dày", "trào ngược",
    "gan", "viêm gan", "xơ gan", "sỏi mật", "túi mật",
    "viêm tụy", "tụy", "ruột", "đại tràng", "trực tràng",
    "crohn", "viêm ruột", "hội chứng ruột kích thích",
    "viêm dạ dày", "tiêu chảy", "táo bón", "chướng bụng",
    "nóng gan", "men gan", "gan nhiễm mỡ",
]

DERM_KEYWORDS = [
    "da", "chàm", "mụn", "mề đay", "nấm da", "vảy nến",
    "sẹo", "bỏng", "zona", "herpes da", "nám da",
    "phát ban", "sùi", "mụn cóc", "u nhú",
]

MUSCULO_KEYWORDS = [
    "khớp", "xương", "cột sống", "gai", "loãng xương",
    "thoái hóa", "viêm khớp", "lupus", "cơ",
    "gout", "tophi", "gân", "bao hoạt dịch",
]

GU_KEYWORDS = [
    "tiết niệu", "bàng quang", "thận", "sỏi thận", "sỏi niệu",
    "niệu đạo", "tiểu", "viêm thận", "cầu thận",
    "sinh dục", "tinh hoàn", "buồng trứng", "tử cung",
    "âm đạo", "dương vật", "tiền liệt", "bao quy đầu",
    "vô sinh", "hiếm muộn", "tinh trùng", "kinh nguyệt",
    "rong kinh", "chậm kinh", "mãn kinh",
]

OBGYN_KEYWORDS = [
    "thai", "mang thai", "sản", "sinh", "nhau",
    "chuyển dạ", "ối", "sản giật", "tiền sản giật",
    "băng huyết", "phôi", "tử cung khi mang thai",
]

SYMPTOM_KEYWORDS = [
    "đau đầu", "chóng mặt", "ho", "sốt", "mệt", "phù",
    "khó thở", "tê bì", "đau bụng", "đau ngực",
    "đau lưng", "đau khớp", "đau họng", "đau mắt",
    "rối loạn tiền đình", "protein niệu", "đạm niệu",
    "ra mồ hôi", "rụng tóc",
]

# ── 3. Mapping function ─────────────────────────────────────────────────────
def map_disease_to_group(disease: str) -> str:
    dl = disease.lower()
    
    # Check each group's keywords
    if any(kw in dl for kw in INFECTIOUS_KEYWORDS):
        # Exclude cancer-related terms that also match
        if any(kw in dl for kw in ["viêm gan"]):
            # Check if it's specifically liver cancer
            if "ung thư" in dl:
                return "Ung bướu"
        return "Nhiễm trùng"
    
    if any(kw in dl for kw in ONCOLOGY_KEYWORDS):
        return "Ung bướu"
    
    if any(kw in dl for kw in ENDOCRINE_KEYWORDS):
        return "Nội tiết"
    
    if any(kw in dl for kw in MENTAL_KEYWORDS):
        return "Tâm thần"
    
    if any(kw in dl for kw in NEURO_KEYWORDS):
        return "Thần kinh"
    
    if any(kw in dl for kw in EYE_EAR_KEYWORDS):
        return "Mắt Tai"
    
    if any(kw in dl for kw in CARDIO_KEYWORDS):
        return "Tim mạch"
    
    if any(kw in dl for kw in RESPIRATORY_KEYWORDS):
        return "Hô hấp"
    
    if any(kw in dl for kw in DIGESTIVE_KEYWORDS):
        # Some digestive terms like "viêm gan" are also in infectious
        # Check if it's about hepatitis (infectious)
        if "viêm gan" in dl:
            return "Nhiễm trùng"
        return "Tiêu hóa"
    
    if any(kw in dl for kw in DERM_KEYWORDS):
        return "Da liễu"
    
    if any(kw in dl for kw in MUSCULO_KEYWORDS):
        return "Cơ xương khớp"
    
    if any(kw in dl for kw in GU_KEYWORDS):
        return "Tiết niệu Sinh dục"
    
    if any(kw in dl for kw in OBGYN_KEYWORDS):
        return "Sản phụ"
    
    if any(kw in dl for kw in SYMPTOM_KEYWORDS):
        return "Triệu chứng"
    
    return "Khác"

# ── 4. Special overrides ────────────────────────────────────────────────────
# Manual overrides for known difficult cases
OVERRIDES = {
    "Loãng Xương": "Cơ xương khớp",  # was in endocrine likely
    "Bệnh Gout": "Cơ xương khớp",
    "Bệnh Gout Cấp Tính": "Cơ xương khớp",
    "Hạt Tophi": "Cơ xương khớp",
    "Tăng Acid Uric Máu": "Cơ xương khớp",
    "Bệnh Basedow": "Nội tiết",
    "Cường Giáp": "Nội tiết",
    "Suy Tim": "Tim mạch",
    "Suy Tim Giai Đoạn Cuối": "Tim mạch",
    "Suy Tim Mãn Tính": "Tim mạch",
    "Suy Tim Mất Bù": "Tim mạch",
    "Suy Tim Phải": "Tim mạch",
    "Suy Tim Sung Huyết": "Tim mạch",
    "Suy Tim Trái": "Tim mạch",
    "Bệnh Trĩ": "Tiêu hóa",
    "Bệnh Trĩ Huyết Khối": "Tiêu hóa",
    "Bệnh Trĩ Ngoại": "Tiêu hóa",
    "Bệnh Trĩ Nội": "Tiêu hóa",
    "Bệnh Trĩ Sau Sinh": "Sản phụ",
    "Rung Nhĩ": "Tim mạch",
    "Viêm Gan A": "Nhiễm trùng",
    "Viêm Gan B": "Nhiễm trùng",
    "Viêm Gan C": "Nhiễm trùng",
    "Viêm Gan Mạn Tính": "Nhiễm trùng",
    "Viêm Gan Tự Miễn": "Nhiễm trùng",
    "Bệnh Crohn": "Tiêu hóa",
    "Hen Suyễn": "Hô hấp",
    "Ho": "Hô hấp",  # was symptom but respiratory makes more sense for routing
    "Khó Thở": "Hô hấp",
    "Viêm Phế Quản Mạn Tính": "Hô hấp",
    "Viêm Phế Quản Phổi": "Hô hấp",
    "Viêm Tai": "Mắt Tai",
    "Viêm Tai Giữa": "Mắt Tai",
    "Viêm Tai Ngoài": "Mắt Tai",
    "Viêm Tai Xương Chũm": "Mắt Tai",
    "Viêm Mũi": "Mắt Tai",
    "Viêm Mũi Dị Ứng": "Mắt Tai",
    "Viêm Xoang": "Mắt Tai",
    "Viêm Họng": "Mắt Tai",
    "Viêm Amidan": "Mắt Tai",
    "Viêm Thanh Quản": "Mắt Tai",
    "Bệnh Polyp Mũi": "Mắt Tai",
    "Polyp Dây Thanh Quản": "Mắt Tai",
    "Viêm Kết Mạc": "Mắt Tai",
    "Viêm Mống Mắt": "Mắt Tai",
    "Viêm Màng Bồ Đào": "Mắt Tai",
    "Viêm Loét Giác Mạc": "Mắt Tai",
    "Chàm Đồng Tiền": "Da liễu",
    "Bệnh Chàm": "Da liễu",
    "Mề Đay": "Da liễu",
    "Mụn Trứng Cá": "Da liễu",
    "Mụn Bọc": "Da liễu",
    "Mụn Cám": "Da liễu",
    "Mụn Ẩn": "Da liễu",
    "Nám Da": "Da liễu",
    "Nám Nội Tiết": "Da liễu",
    "Nấm Ống Tai Ngoài": "Da liễu",
    "Sẹo Lồi": "Da liễu",
    "Sẹo Rỗ": "Da liễu",
    "Bệnh Chlamydia": "Tiết niệu Sinh dục",
    "Bệnh Lậu": "Tiết niệu Sinh dục",
    "Herpes Sinh Dục": "Tiết niệu Sinh dục",
    "Viêm Âm Đạo": "Tiết niệu Sinh dục",
    "Viêm Tuyến Tiền Liệt": "Tiết niệu Sinh dục",
    "Bệnh Thoát Vị Bẹn": "Tiêu hóa",
    "Xẹp Đốt Sống": "Cơ xương khớp",
    "Vôi Hóa Xương": "Cơ xương khớp",
    "Viêm Da Cơ Địa": "Da liễu",
    "Viêm Da Dị Ứng": "Da liễu",
    "Viêm Da Xoang": "Da liễu",
    "Đau Đầu Migraine": "Thần kinh",
    "Bệnh Parkinson": "Thần kinh",
    "Bệnh Alzheimer": "Thần kinh",
    "Tai Biến Mạch Máu Não": "Thần kinh",
    "Đột Quỵ": "Thần kinh",
    "Sa Sút Trí Tuệ": "Tâm thần",
    "Bệnh Thần Kinh": "Thần kinh",
    "Bệnh Tự Miễn": "Cơ xương khớp",
    "Hội Chứng Thận Hư": "Tiết niệu Sinh dục",
    "Bệnh Túi Thừa Đại Tràng": "Tiêu hóa",
    "Sỏi Mật": "Tiêu hóa",
    "Nhiễm Khuẩn H": "Nhiễm trùng",
    "Thiếu Men G6PD": "Nội tiết",
    "Xơ Phổi": "Hô hấp",
    "Trĩ": "Tiêu hóa",
    "Đau Thắt Ngực": "Tim mạch",
    "Bệnh Mạch Vành": "Tim mạch",
    "Buồng Trứng Đa Nang": "Tiết niệu Sinh dục",
    "Cơn Gò Chuyển Dạ Giả": "Sản phụ",
    "Bệnh Đậu Mùa": "Nhiễm trùng",
    "Bệnh Đậu Mùa Khỉ": "Nhiễm trùng",
    "Bệnh Giác Mạc Hình Chóp": "Mắt Tai",
    "Bệnh Rận Mu": "Nhiễm trùng",
    "Bệnh Lý Ống Phúc Tinh Mạc": "Tiết niệu Sinh dục",
    "Ngưng Thở Khi Ngủ": "Hô hấp",
    "Mất Ngủ Sau Sinh": "Tâm thần",
    "U Nang Buồng Trứng": "Tiết niệu Sinh dục",
    "Sỏi Thận": "Tiết niệu Sinh dục",
    "Sỏi Bàng Quang": "Tiết niệu Sinh dục",
    "Viêm Mào Tinh Hoàn": "Tiết niệu Sinh dục",
    "Xoắn Tinh Hoàn": "Tiết niệu Sinh dục",
}

# ── 5. Process all diseases ────────────────────────────────────────────────
with open("data/vimedical.jsonl", encoding="utf-8") as f:
    vimedical_all = [json.loads(l) for l in f]
all_diseases = sorted(set(d["disease"] for d in vimedical_all))

mapping = {}
group_counts = defaultdict(int)
unmapped = []

for disease in all_diseases:
    if disease in OVERRIDES:
        mapping[disease] = OVERRIDES[disease]
    else:
        g = map_disease_to_group(disease)
        mapping[disease] = g
    group_counts[mapping[disease]] += 1

full_names = {}
for short, full in GROUPS.items():
    for d, g in mapping.items():
        if g == short:
            full_names[d] = full

total = len(all_diseases)
mapped = len(mapping)

print("=" * 60)
print("CLINICAL ROUTING GROUP MAPPING AUDIT")
print("=" * 60)
print(f"Total ViMedical diseases: {total}")
print(f"Mapped: {mapped}")
print(f"Unmapped: {total - mapped}")

print("\nGroup distribution (diseases):")
for g in sorted(GROUPS.keys(), key=lambda x: -group_counts.get(x, 0)):
    count = group_counts.get(g, 0)
    pct = count / total * 100
    label = GROUPS[g]
    print(f"  {label:<40} {count:>3} diseases ({pct:>4.1f}%)")

print("\nGroup distribution (samples):")
sample_counts = defaultdict(int)
for d in vimedical_all:
    g = mapping.get(d["disease"], "Khác")
    sample_counts[g] += 1
for g in sorted(GROUPS.keys(), key=lambda x: -sample_counts.get(x, 0)):
    count = sample_counts.get(g, 0)
    pct = count / len(vimedical_all) * 100
    label = GROUPS[g]
    print(f"  {label:<40} {count:>4} samples ({pct:>5.1f}%)")

# Show examples per group
print("\nExample diseases per group:")
for g in sorted(GROUPS.keys()):
    label = GROUPS[g]
    examples = [d for d in all_diseases if mapping.get(d) == g][:5]
    print(f"\n  {label} ({len(examples)} examples):")
    for e in examples:
        print(f"    - {e}")

# Check imbalance
counts = [sample_counts.get(g, 0) for g in GROUPS.keys()]
if counts:
    max_count = max(counts)
    min_count = min(c for c in counts if c > 0)
    print(f"\nClass imbalance ratio (max/min): {max_count/min_count:.1f}x")

# ── 6. Save ────────────────────────────────────────────────────────────────
import os
save_dir = os.path.join(os.path.dirname(os.path.abspath(__file__)), "research", "icd_corpus_poc")
os.makedirs(save_dir, exist_ok=True)

output = {
    "taxonomy": GROUPS,
    "disease_to_group": mapping,
    "group_statistics": {
        "by_disease_count": {GROUPS[k]: group_counts.get(k, 0) for k in sorted(GROUPS.keys(), key=lambda x: -group_counts.get(x, 0))},
        "by_sample_count": {GROUPS[k]: sample_counts.get(k, 0) for k in sorted(GROUPS.keys(), key=lambda x: -sample_counts.get(x, 0))},
    },
    "total_diseases": total,
    "mapped_diseases": mapped,
    "overrides_applied": len(OVERRIDES),
}

with open(os.path.join(save_dir, "clinical_routing_groups.json"), "w", encoding="utf-8") as f:
    json.dump(output, f, ensure_ascii=False, indent=2)
print(f"\nSaved to {save_dir}/clinical_routing_groups.json")
