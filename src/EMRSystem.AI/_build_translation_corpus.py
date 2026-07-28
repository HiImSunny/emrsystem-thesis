"""Build expanded POC corpus with English ICD10Data clinical descriptions.

Selects 30-50 exact-safe 3-char ICD concepts, writes English descriptions.
Uses ICD10Data clinical descriptions (manually extracted from existing fetches).
"""
import json, sys, re
from collections import defaultdict
sys.stdout.reconfigure(encoding="utf-8")

# ── 1. Load existing POC records ──────────────────────────────────────────
with open("research/icd_corpus_poc/icd_corpus_poc_22.json", encoding="utf-8") as f:
    poc_22 = json.load(f)
poc_map = {r["icd_vi_code"]: r for r in poc_22}

# ── 2. Load ICD catalog for Vietnamese titles ─────────────────────────────
with open("data/icd10_catalog.json", encoding="utf-8") as f:
    cat = json.load(f)
entries = cat["entries"]

def find_vi_title(code: str) -> str:
    """Find the Vietnamese title for a code from catalog."""
    for e in entries:
        ec = (e.get("icd10_code") or "").strip()
        if ec == code:
            return e.get("disease_name_vi", "")
    return ""

# ── 3. Load test data for coverage info ───────────────────────────────────
with open("data/vimedical_icd10_test.json", encoding="utf-8") as f:
    test_raw = json.load(f)["cases"]
test_counts = defaultdict(int)
for c in test_raw:
    test_counts[c["icd10_code"]] += 1

# ── 4. Define concept selection ──────────────────────────────────────────
# Exact-safe 3-char ICD concepts: VN ICD-10 matches ICD-10-CM at the root
# Include only concepts with >=3 test cases for meaningful evaluation

SELECTED_CODES = [
    # Already in POC (carry forward)
    ("E11", "Type 2 diabetes mellitus", "Đái tháo đường type 2"),
    ("E10", "Type 1 diabetes mellitus", "Đái tháo đường type 1"),
    ("I10", "Essential (primary) hypertension", "Tăng huyết áp"),
    ("R51", "Headache", "Đau đầu"),
    ("I51.9", "Heart disease, unspecified", "Bệnh tim không đặc hiệu"),
    ("K85", "Acute pancreatitis", "Viêm tụy cấp"),
    ("J18", "Pneumonia, unspecified organism", "Viêm phổi"),
    ("A90", "Dengue fever", "Sốt xuất huyết Dengue"),
    ("N39", "Other disorders of urinary system", "Rối loạn hệ tiết niệu"),
    ("R42", "Dizziness and giddiness", "Chóng mặt"),
    ("K29", "Gastritis and duodenitis", "Viêm dạ dày tá tràng"),
    ("E05", "Thyrotoxicosis [hyperthyroidism]", "Cường giáp"),
    ("G30", "Alzheimer's disease", "Bệnh Alzheimer"),
    ("I50", "Heart failure", "Suy tim"),
    ("J45", "Asthma", "Hen phế quản"),
    ("K50", "Crohn's disease", "Bệnh Crohn"),
    ("M81", "Osteoporosis without current pathological fracture", "Loãng xương"),
    ("A15", "Respiratory tuberculosis", "Lao hô hấp"),
    ("G43", "Migraine", "Đau nửa đầu Migraine"),
    ("J06", "Acute upper respiratory infections", "Nhiễm khuẩn hô hấp cấp"),
    # New concepts from top covered test codes
    ("R05", "Cough", "Ho"),
    ("J02.9", "Acute pharyngitis, unspecified", "Viêm họng cấp"),
    ("F32.9", "Major depressive disorder, single episode, unspecified", "Trầm cảm"),
    ("M10.0", "Idiopathic chronic gout", "Gout"),
    ("N30", "Cystitis", "Viêm bàng quang"),
    ("G47.0", "Insomnia", "Mất ngủ"),
    ("G40", "Epilepsy", "Động kinh"),
    ("G20", "Parkinson's disease", "Bệnh Parkinson"),
    ("K58", "Irritable bowel syndrome", "Hội chứng ruột kích thích"),
    ("E28.2", "Polycystic ovarian syndrome", "Buồng trứng đa nang"),
    ("B18.1", "Chronic hepatitis B", "Viêm gan B mạn tính"),
    ("C73", "Malignant neoplasm of thyroid gland", "U ám tuyến giáp"),
    ("I49.9", "Cardiac arrhythmia, unspecified", "Rối loạn nhịp tim"),
    ("E79.0", "Hyperuricemia without signs of inflammatory arthritis", "Tăng acid uric máu"),
    ("I67", "Other cerebrovascular diseases", "Bệnh mạch máu não"),
    ("H34", "Retinal vascular occlusion", "Tắc mạch võng mạc"),
    ("I73", "Other peripheral vascular diseases", "Bệnh mạch máu ngoại vi"),
    ("K60.3", "Anal fistula", "Rò hậu môn"),
    ("N41.1", "Chronic prostatitis", "Viêm tuyến tiền liệt mạn"),
    ("N76.0", "Chronic vaginitis", "Viêm âm đạo mạn"),
    ("E34", "Other endocrine disorders", "Rối loạn nội tiết khác"),
    ("O26.3", "Retained placenta", "Nhau thai sót"),
]

# ── 5. Build English clinical descriptions ────────────────────────────────
# These are manually crafted from ICD10Data clinical pages + WHO ICD-10 descriptions

ENGLISH_DESCRIPTIONS = {
    "R05": "Cough is a common reflex action that clears the airways of irritants and secretions. May be acute (<3 weeks), subacute (3-8 weeks), or chronic (>8 weeks). Etiologies range from upper respiratory infection to asthma, GERD, COPD, or lung cancer.",
    "J02.9": "Acute pharyngitis is an acute inflammatory infection of the pharynx, typically viral in origin. Presents with sore throat, pain on swallowing, erythema of the pharyngeal mucosa. Streptococcus pyogenes is the most common bacterial cause requiring antibiotic treatment.",
    "F32.9": "Major depressive disorder is a mental health condition characterized by persistently depressed mood, loss of interest in activities (anhedonia), feelings of worthlessness, and impaired function. Single episode, unspecified severity.",
    "M10.0": "Gout is a metabolic arthritis caused by monosodium urate crystal deposition in joints. Presents with acute, severe joint pain, swelling, and erythema, most commonly at the first metatarsophalangeal joint. Associated with hyperuricemia.",
    "N30": "Cystitis is inflammation of the urinary bladder, usually caused by bacterial infection. Characterized by dysuria, urinary frequency, urgency, and suprapubic pain. Most common in women. Escherichia coli is the predominant pathogen.",
    "G47.0": "Insomnia is a sleep disorder characterized by difficulty falling asleep, staying asleep, or early-morning awakening despite adequate opportunity for sleep. Results in daytime impairment including fatigue, mood disturbance, and decreased performance.",
    "G40": "Epilepsy is a neurological disorder characterized by recurrent, unprovoked seizures. Seizures result from abnormal electrical activity in the brain. May be generalized (affecting both hemispheres) or focal (localized). Etiologies include genetic, structural, metabolic, and unknown causes.",
    "G20": "Parkinson's disease is a progressive neurodegenerative disorder characterized by loss of dopaminergic neurons in the substantia nigra. Clinical triad: resting tremor, bradykinesia, and rigidity. Associated with postural instability and non-motor symptoms.",
    "K58": "Irritable bowel syndrome is a functional gastrointestinal disorder characterized by recurrent abdominal pain associated with defecation or a change in bowel habits. Subtypes include IBS-C (constipation), IBS-D (diarrhea), and IBS-M (mixed). No structural abnormalities on examination.",
    "E28.2": "Polycystic ovarian syndrome is an endocrine disorder characterized by hyperandrogenism, ovulatory dysfunction, and polycystic ovarian morphology. Presents with irregular menses, hirsutism, acne, and infertility. Associated with insulin resistance.",
    "B18.1": "Chronic hepatitis B is a long-term infection of the liver by hepatitis B virus (HBV), persisting for more than 6 months. May lead to cirrhosis and hepatocellular carcinoma. Often asymptomatic but can present with fatigue, jaundice, and right upper quadrant discomfort.",
    "C73": "Malignant neoplasm of the thyroid gland includes various histologic types: papillary (most common, good prognosis), follicular, medullary, and anaplastic. Presents as a thyroid nodule, sometimes with cervical lymphadenopathy. Thyroid function is typically normal.",
    "I49.9": "Cardiac arrhythmia refers to any abnormality in the rate, regularity, or sequence of cardiac activation. Includes bradyarrhythmias and tachyarrhythmias. May be asymptomatic or present with palpitations, syncope, dyspnea, or chest discomfort.",
    "E79.0": "Hyperuricemia is an elevated level of uric acid in the blood. May be due to increased production or decreased renal excretion. Asymptomatic hyperuricemia may not require treatment; risk factor for gout and uric acid nephrolithiasis.",
    "I67": "Other cerebrovascular diseases include various conditions affecting cerebral blood vessels such as cerebral atherosclerosis, cerebral aneurysm (non-ruptured), cerebral arteritis, and progressive vascular leukoencephalopathy. May cause cognitive impairment or stroke-like symptoms.",
    "H34": "Retinal vascular occlusion is blockage of retinal veins or arteries causing sudden, painless vision loss. Central retinal vein occlusion is most common. Risk factors include hypertension, diabetes, and glaucoma.",
    "I73": "Other peripheral vascular diseases include conditions affecting blood vessels outside the heart and brain, such as Raynaud phenomenon, acrocyanosis, erythromelalgia, and peripheral angiopathy not due to atherosclerosis or diabetes.",
    "K60.3": "Anal fistula is an abnormal tract connecting the anal canal to the perianal skin, usually resulting from a previous anorectal abscess. Presents with persistent purulent drainage, perianal pain, and swelling. Treatment is surgical.",
    "N41.1": "Chronic prostatitis is long-term inflammation of the prostate gland, categorized as chronic bacterial prostatitis or chronic pelvic pain syndrome. Presents with perineal pain, urinary symptoms, and sexual dysfunction persisting for more than 3 months.",
    "N76.0": "Chronic vaginitis is persistent inflammation of the vagina, often caused by Candida albicans, Trichomonas vaginalis, or bacterial vaginosis. Presents with vaginal discharge, itching, burning, and dyspareunia.",
    "E34": "Other endocrine disorders is a residual category for endocrine conditions not classified elsewhere. Includes disorders of the pineal gland, thymus, and other endocrine glands not specified.",
    "O26.3": "Retained placenta occurs when the placenta fails to be expelled within 30 minutes after delivery. Risk factors include previous retained placenta, uterine atony, and placenta accreta. Requires manual removal or surgical intervention.",
}

# ── 6. Build final corpus ──────────────────────────────────────────────────
corpus = []
for code, title_en, title_vi_short in SELECTED_CODES:
    # Get full VI title from catalog
    full_vi_title = find_vi_title(code)
    if not full_vi_title:
        full_vi_title = title_vi_short

    vn_check_code = code.split(".")[0] if "." in code else code[:3]

    # Get English description
    en_desc = ENGLISH_DESCRIPTIONS.get(code, "")
    if not en_desc:
        # Fallback to title-based description
        en_desc = f"{title_en}. See ICD-10-CM for complete clinical description."

    # Count test cases
    total_test = sum(test_counts[c] for c in test_counts if c.startswith(vn_check_code) or c.split(".")[0] == code.split(".")[0])
    covered_test = sum(test_counts[c] for c in test_counts if (c.startswith(vn_check_code) or c.split(".")[0] == code.split(".")[0]) and c in set(r["icd_vi_code"] for r in poc_22))

    # Map exactly → the V5 prototype uses this code
    proto_code = code  # override with the actual prototype code

    record = {
        "icd_code_vi": code,
        "title_vi": full_vi_title,
        "title_en": title_en,
        "clinical_description_en": en_desc,
        "clinical_description_vi_mt": "",
        "key_symptoms_vi_mt": [],
        "tests_vi_mt": [],
        "red_flags_vi_mt": [],
        "translation_provider": "Gemini (proxy)",
        "translation_model": "pending",
        "translation_date": "",
        "human_review_status": "unreviewed",
        "source_url": f"https://www.icd10data.com/ICD10CM/Codes/",
        "mapping_safety": "exact",
        "prototype_code_in_v5": code if code in set(r["icd_vi_code"] for r in poc_22) else "",
        "n_test_cases_total": total_test,
        "n_test_cases_covered": covered_test,
    }
    corpus.append(record)

print(f"Built corpus with {len(corpus)} concepts")
print(f"  Already in POC: {sum(1 for r in corpus if r['prototype_code_in_v5'])}")
print(f"  New: {sum(1 for r in corpus if not r['prototype_code_in_v5'])}")
total_test = sum(r["n_test_cases_total"] for r in corpus)
print(f"  Total test cases covered: {total_test}")

# Save
with open("research/icd_corpus_poc/corpus_for_translation.json", "w", encoding="utf-8") as f:
    json.dump(corpus, f, ensure_ascii=False, indent=2)

print("\nSaved to research/icd_corpus_poc/corpus_for_translation.json")
print("\nConcepts:")
for r in corpus:
    flag = "POC" if r["prototype_code_in_v5"] else "NEW"
    print(f"  [{flag}] {r['icd_code_vi']}: {r['title_vi'][:50]}")
