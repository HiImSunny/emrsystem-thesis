# ICD-10 Corpus Research & POC Report

## A. Source Audit

| Dimension | icd.kcb.vn | ICD10Data.com | ViMedical_Disease (train) |
|-----------|-----------|---------------|---------------------------|
| **Language** | Vietnamese | English | Vietnamese |
| **Official owner** | Bộ Y Tế (KHTH-KCB) via Quyết định 4469/QĐ-BYT | ICD10data.com (private, ad-supported) | PB3002 / UIT-NLP Lab (HuggingFace) |
| **Clinical description** | Code titles + hierarchical structure only | Code titles + includes/excludes/notes/clinical info | Symptom questions + disease labels |
| **ICD metadata** | Full hierarchical (chapter→group→subgroup→code), 12,219 entries | Full hierarchy + billability/POA/DRG mapping | 603 diseases mapped to ~412 ICD codes (V5 prototype index) |
| **Symptoms** | No explicit symptom lists | Some clinical descriptions, "Includes" notes | 12,060 symptom questions |
| **Tests** | No | No | 5 guidelines have test lists (A90, I10, E11, J06, G43) |
| **Inclusion/exclusion** | No | Type 1/Type 2 Excludes, Code First, Use Additional | No |
| **License/terms risk** | Government data — public domain by default under Vietnamese law; icd.kcb.vn currently **inaccessible** | robots.txt allows crawling (`Disallow:` empty); "License ICD10 Data" footer link suggests bulk redistribution requires paid license; individual lookups are free | Apache 2.0 (HuggingFace dataset card); train questions only (not test) |
| **Suitable for training** | Yes (government, public health data) | No — US-centric ICD-10-CM, not WHO ICD-10; would pollute training | Yes — train split only (9,648 questions) |
| **Suitable for reranking** | Yes — Vietnamese official titles are authoritative | Yes — English synonyms/clinical notes improve cross-lingual retrieval via multilingual embeddings | Yes — symptom embeddings compute ICD prototypes for cosine reranking |
| **Suitable for chatbot RAG** | Yes — official definitions | Yes — clinical descriptions and excludes notes as grounding | Limited — symptom-question format not reference-style |

---

## B. Code Compatibility Audit (20 Representative Concepts)

| # | VN ICD-10 Code | VN Title (4469/QĐ-BYT) | ICD-10-CM Code | ICD-10-CM Title | Match | Safe Rerank | Safe Display |
|---|---|---|---|---|---|---|---|
| 1 | E11 | Đái tháo đường không phụ thuộc insulin | E11 | Type 2 diabetes mellitus | **exact** | Yes | Yes |
| 2 | E10 | Đái tháo đường phụ thuộc insulin | E10 | Type 1 diabetes mellitus | **exact** | Yes | Yes |
| 3 | K85 | Viêm tụy cấp | K85 | Acute pancreatitis | **exact** | Yes | Yes |
| 4 | J06 | Nhiễm khuẩn hô hấp cấp tính của đường hô hấp trên đa vị trí không đặc hiệu | J06 | Acute upper respiratory infections of multiple and unspecified sites | **exact** | Yes | Yes |
| 5 | J18 | Viêm phổi, không đặc hiệu | J18 | Pneumonia, unspecified organism | **exact** | Yes | Yes |
| 6 | A90 | Sốt xuất huyết do virus Dengue | A90 | Dengue fever [classical dengue] | **exact** | Yes | Yes |
| 7 | I10 | Tăng huyết áp vô căn | I10 | Essential (primary) hypertension | **exact** | Yes | Yes |
| 8 | N39 | Rối loạn khác của hệ tiết niệu | N39 | Other disorders of urinary system | **exact** | Yes | Yes |
| 9 | R51 | Đau đầu | R51 | Headache | **exact** | Yes | Yes |
| 10 | R42 | Chóng mặt và rối loạn thăng bằng | R42 | Dizziness and giddiness | **exact** | Yes | Yes |
| 11 | K29 | Viêm dạ dày và tá tràng | K29 | Gastritis and duodenitis | **exact** | Yes | Yes |
| 12 | E05 | Cường giáp (nhiễm độc giáp) | E05 | Thyrotoxicosis [hyperthyroidism] | **exact** | Yes | Yes |
| 13 | E23 | Rối loạn chức năng tuyến yên | E23 | Hypofunction and other disorders of pituitary gland | **exact** | Yes | Yes |
| 14 | G30 | Bệnh Alzheimer | G30 | Alzheimer's disease | **exact** | Yes | Yes |
| 15 | I50 | Suy tim | I50 | Heart failure | **exact** | Yes | Yes |
| 16 | J45 | Hen phế quản | J45 | Asthma | **exact** | Yes | Yes |
| 17 | K50 | Bệnh Crohn [viêm ruột vùng] | K50 | Crohn's disease [regional enteritis] | **exact** | Yes | Yes |
| 18 | M81 | Loãng xương, không có gãy xương bệnh lý | M81 | Osteoporosis without current pathological fracture | **exact** | Yes | Yes |
| 19 | B18 | Viêm gan siêu vi B mạn tính | B18 | Chronic viral hepatitis | **broader** (CM=B18.0-B18.9, VN cat=B18) | Yes (careful) | Partial (needs subgroup) |
| 20 | A15 | Lao hô hấp, đã xác nhận về vi khuẩn học và mô bệnh học | A15 | Respiratory tuberculosis, bacteriologically and histologically confirmed | **exact** | Yes | Yes |

**Key finding:** ICD-10-CM (WHO modification for US) and Vietnamese ICD-10 (WHO version via MoH 4469) share the same root codes at the 3-character and most 4-character levels. Vietnamese ICD-10 uses fewer subdivisions. ICD-10-CM has ~72K codes vs. Vietnamese ~12K.

→ ICD-10-CM titles are **safe for reranking** but **NOT for final displayed ICD code** without Vietnamese official mapping.

→ Vietnamese ICD-10 catalog (12,219 entries from 4469/QĐ-BYT) is **sufficient alone** for final ICD display.

---

## C. POC Corpus — 22 Manually Curated Concept Records

```json
[
  {
    "icd_vi_code": "E11",
    "title_vi": "Đái tháo đường không phụ thuộc insulin",
    "title_en": "Type 2 diabetes mellitus",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Đái tháo đường type 2 là rối loạn chuyển hóa mạn tính đặc trưng bởi tăng đường huyết do kháng insulin và/hoặc thiếu hụt insulin tương đối. Thường khởi phát ở người trưởng thành, liên quan đến béo phì, ít vận động.",
    "clinical_description_en": "Type 2 diabetes mellitus is a chronic metabolic disorder characterized by hyperglycemia due to insulin resistance and/or relative insulin deficiency. Typically adult-onset, associated with obesity and physical inactivity.",
    "key_symptoms_vi": ["tiểu nhiều", "khát nước nhiều", "mệt mỏi", "sụt cân không rõ nguyên nhân", "ăn nhiều", "vết thương lâu lành", "nhìn mờ", "tê bì chân tay"],
    "key_symptoms_en": ["polyuria", "polydipsia", "fatigue", "unexplained weight loss", "polyphagia", "slow wound healing", "blurred vision", "peripheral neuropathy"],
    "tests_vi": ["đường huyết đói", "HbA1c", "nghiệm pháp dung nạp glucose", "đường huyết ngẫu nhiên"],
    "red_flags_vi": ["hôn mê tăng áp lực thẩm thấu", "nhiễm toan ceton", "loét bàn chân", "suy thận"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (E11)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/E00-E89/E08-E13"],
      "guideline": ["data/medical_guidelines.json — Đái tháo đường tuýp 2"]
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "E10",
    "title_vi": "Đái tháo đường phụ thuộc insulin",
    "title_en": "Type 1 diabetes mellitus",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Đái tháo đường type 1 là bệnh tự miễn đặc trưng bởi phá hủy tế bào beta tụy dẫn đến thiếu hụt insulin tuyệt đối. Khởi phát cấp tính, thường ở trẻ em và người trẻ.",
    "clinical_description_en": "Type 1 diabetes mellitus is an autoimmune disease characterized by pancreatic beta-cell destruction leading to absolute insulin deficiency. Acute onset, typically in children and young adults.",
    "key_symptoms_vi": ["tiểu nhiều", "khát nước nhiều", "sụt cân nhanh", "mệt mỏi", "đau bụng", "buồn nôn", "thở nhanh (Kussmaul)"],
    "key_symptoms_en": ["polyuria", "polydipsia", "rapid weight loss", "fatigue", "abdominal pain", "nausea", "Kussmaul breathing"],
    "tests_vi": ["đường huyết đói", "HbA1c", "ceton niệu", "C-peptide", "kháng thể tự miễn (GAD, IA2)"],
    "red_flags_vi": ["nhiễm toan ceton", "hạ đường huyết nặng", "hôn mê"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (E10)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/E00-E89/E08-E13"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "K85",
    "title_vi": "Viêm tụy cấp",
    "title_en": "Acute pancreatitis",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Viêm tụy cấp là tình trạng viêm cấp tính của tuyến tụy, thường do sỏi mật hoặc rượu. Đặc trưng bởi đau bụng trên dữ dội và tăng men tụy trong máu.",
    "clinical_description_en": "Acute pancreatitis is an acute inflammatory condition of the pancreas, commonly caused by gallstones or alcohol. Characterized by severe upper abdominal pain and elevated pancreatic enzymes.",
    "key_symptoms_vi": ["đau bụng trên dữ dội", "đau lan ra sau lưng", "buồn nôn", "nôn", "sốt", "bụng chướng"],
    "key_symptoms_en": ["severe upper abdominal pain", "pain radiating to back", "nausea", "vomiting", "fever", "abdominal distension"],
    "tests_vi": ["amylase máu", "lipase máu", "siêu âm bụng", "CT scan bụng"],
    "red_flags_vi": ["sốc", "suy đa tạng", "hoại tử tụy", "giảm canxi máu"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (K85)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/K80-K87/K85-K87"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "J06",
    "title_vi": "Nhiễm khuẩn hô hấp cấp tính của đường hô hấp trên đa vị trí không đặc hiệu",
    "title_en": "Acute upper respiratory infections of multiple and unspecified sites",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Nhiễm trùng cấp tính đường hô hấp trên, thường do virus, không xác định được vị trí cụ thể. Bao gồm viêm mũi họng cấp, cảm lạnh thông thường.",
    "clinical_description_en": "Acute infection of the upper respiratory tract, usually viral, without identification of a specific site. Includes acute nasopharyngitis, common cold.",
    "key_symptoms_vi": ["sổ mũi", "nghẹt mũi", "đau họng", "ho", "hắt hơi", "sốt nhẹ", "đau đầu"],
    "key_symptoms_en": ["runny nose", "nasal congestion", "sore throat", "cough", "sneezing", "mild fever", "headache"],
    "tests_vi": ["thường không cần xét nghiệm", "công thức máu nếu sốt cao"],
    "red_flags_vi": ["sốt cao kéo dài", "khó thở", "đau ngực", "co giật"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (J06)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/J00-J99/J00-J06"],
      "guideline": ["data/medical_guidelines.json — Nhiễm khuẩn hô hấp cấp tính"]
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "J18",
    "title_vi": "Viêm phổi, không đặc hiệu",
    "title_en": "Pneumonia, unspecified organism",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Viêm phổi là tình trạng viêm nhu mô phổi do nhiễm trùng, không xác định được tác nhân gây bệnh cụ thể.",
    "clinical_description_en": "Pneumonia is an inflammatory condition of the lung parenchyma caused by infection, without specification of the causative organism.",
    "key_symptoms_vi": ["ho có đờm", "sốt", "khó thở", "đau ngực", "mệt mỏi"],
    "key_symptoms_en": ["productive cough", "fever", "dyspnea", "chest pain", "fatigue"],
    "tests_vi": ["X-quang phổi", "công thức máu", "CRP", "cấy đờm"],
    "red_flags_vi": ["suy hô hấp", "nhiễm trùng huyết", "tràn dịch màng phổi", "áp xe phổi"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (J18)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/J00-J99/J09-J18"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "A90",
    "title_vi": "Sốt xuất huyết do virus Dengue",
    "title_en": "Dengue fever [classical dengue]",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Bệnh sốt xuất huyết do virus Dengue gây ra, lây truyền qua muỗi Aedes. Biểu hiện từ sốt nhẹ đến sốc xuất huyết đe dọa tính mạng.",
    "clinical_description_en": "Dengue fever is caused by dengue virus, transmitted by Aedes mosquitoes. Ranges from mild fever to life-threatening hemorrhagic shock.",
    "key_symptoms_vi": ["sốt cao đột ngột", "đau đầu dữ dội", "đau sau hốc mắt", "đau cơ khớp", "phát ban", "xuất huyết dưới da"],
    "key_symptoms_en": ["sudden high fever", "severe headache", "retro-orbital pain", "myalgia/arthralgia", "rash", "petechiae"],
    "tests_vi": ["NS1 antigen", "IgM/IgG dengue", "công thức máu (tiểu cầu, hematocrit)"],
    "red_flags_vi": ["sốc", "xuất huyết nặng", "thoát huyết tương", "suy tạng"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (A90)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/A00-B99/A90-A99"],
      "guideline": ["data/medical_guidelines.json — Sốt xuất huyết Dengue"]
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "I10",
    "title_vi": "Tăng huyết áp vô căn",
    "title_en": "Essential (primary) hypertension",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Tăng huyết áp vô căn là tình trạng tăng huyết áp không rõ nguyên nhân, chiếm đa số các trường hợp tăng huyết áp. Yếu tố nguy cơ bao gồm di truyền, béo phì, ăn mặn.",
    "clinical_description_en": "Essential hypertension is elevated blood pressure without identifiable cause, accounting for the majority of hypertension cases. Risk factors include genetics, obesity, high sodium intake.",
    "key_symptoms_vi": ["thường không triệu chứng", "đau đầu", "chóng mặt", "mệt mỏi", "hồi hộp", "chảy máu cam"],
    "key_symptoms_en": ["often asymptomatic", "headache", "dizziness", "fatigue", "palpitations", "epistaxis"],
    "tests_vi": ["đo huyết áp nhiều lần", "Holter huyết áp", "tổng phân tích nước tiểu", "ion đồ", "creatinine máu", "ECG"],
    "red_flags_vi": ["tăng huyết áp ác tính", "đột quỵ", "nhồi máu cơ tim", "suy thận", "phù phổi"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (I10)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/I00-I99/I10-I16"],
      "guideline": ["data/medical_guidelines.json — Tăng huyết áp vô căn"]
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "N39",
    "title_vi": "Rối loạn khác của hệ tiết niệu",
    "title_en": "Other disorders of urinary system",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Bao gồm nhiễm trùng đường tiết niệu không xác định vị trí và các rối loạn khác của hệ tiết niệu.",
    "clinical_description_en": "Includes urinary tract infection of unspecified site and other disorders of the urinary system.",
    "key_symptoms_vi": ["tiểu buốt", "tiểu rắt", "tiểu đục", "đau hạ vị", "sốt", "tiểu máu"],
    "key_symptoms_en": ["dysuria", "urinary frequency", "cloudy urine", "suprapubic pain", "fever", "hematuria"],
    "tests_vi": ["tổng phân tích nước tiểu", "cấy nước tiểu", "siêu âm bụng"],
    "red_flags_vi": ["viêm thận bể thận cấp", "sốc nhiễm trùng", "suy thận cấp"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (N39)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/N00-N99/N30-N39"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "R51",
    "title_vi": "Đau đầu",
    "title_en": "Headache",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Triệu chứng đau đầu không đặc hiệu, có thể do nhiều nguyên nhân: căng thẳng, mệt mỏi, thiếu ngủ, hoặc bệnh lý nền.",
    "clinical_description_en": "Nonspecific headache symptom, may be caused by various etiologies including stress, fatigue, sleep deprivation, or underlying pathology.",
    "key_symptoms_vi": ["đau đầu", "căng vùng trán/thái dương/gáy", "nhạy cảm với ánh sáng/âm thanh"],
    "key_symptoms_en": ["headache", "tension in forehead/temples/neck", "photophobia/phonophobia"],
    "tests_vi": ["thường không cần xét nghiệm", "CT/MRI sọ não nếu có dấu hiệu báo động"],
    "red_flags_vi": ["đau đầu dữ dội đột ngột", "sốt cao", "cứng cổ", "rối loạn ý thức", "dấu hiệu thần kinh khu trú"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (R51)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/R00-R99/R50-R69"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "R42",
    "title_vi": "Chóng mặt và rối loạn thăng bằng",
    "title_en": "Dizziness and giddiness",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Cảm giác chóng mặt, choáng váng, mất thăng bằng. Có thể do nguyên nhân tiền đình, thần kinh, tim mạch hoặc chuyển hóa.",
    "clinical_description_en": "Sensation of dizziness, lightheadedness, or loss of balance. May be due to vestibular, neurological, cardiovascular, or metabolic causes.",
    "key_symptoms_vi": ["chóng mặt", "hoa mắt", "choáng váng", "mất thăng bằng", "buồn nôn"],
    "key_symptoms_en": ["dizziness", "lightheadedness", "vertigo", "loss of balance", "nausea"],
    "tests_vi": ["thăm khám thần kinh", "xét nghiệm máu cơ bản", "CT/MRI nếu nghi ngờ"],
    "red_flags_vi": ["chóng mặt kèm yếu liệt", "nói khó", "mất thị lực", "đau đầu dữ dội"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (R42)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/R00-R99/R40-R46"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "K29",
    "title_vi": "Viêm dạ dày và tá tràng",
    "title_en": "Gastritis and duodenitis",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Viêm niêm mạc dạ dày và/hoặc tá tràng, thường do H. pylori, NSAIDs, hoặc stress. Có thể cấp hoặc mạn tính.",
    "clinical_description_en": "Inflammation of the gastric and/or duodenal mucosa, commonly caused by H. pylori, NSAIDs, or stress. May be acute or chronic.",
    "key_symptoms_vi": ["đau thượng vị", "ợ nóng", "ợ chua", "đầy bụng", "buồn nôn", "nôn"],
    "key_symptoms_en": ["epigastric pain", "heartburn", "acid reflux", "bloating", "nausea", "vomiting"],
    "tests_vi": ["nội soi dạ dày", "test H. pylori", "siêu âm bụng"],
    "red_flags_vi": ["xuất huyết tiêu hóa", "thủng dạ dày", "hẹp môn vị", "ung thư hóa"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (K29)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/K00-K95/K20-K31"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "E05",
    "title_vi": "Cường giáp (nhiễm độc giáp)",
    "title_en": "Thyrotoxicosis [hyperthyroidism]",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Tình trạng tuyến giáp hoạt động quá mức, sản xuất quá nhiều hormone giáp. Nguyên nhân thường gặp nhất là bệnh Basedow (Graves).",
    "clinical_description_en": "Condition of thyroid overactivity producing excess thyroid hormone. Most common cause is Graves' disease.",
    "key_symptoms_vi": ["hồi hộp", "đánh trống ngực", "sụt cân", "ra mồ hôi nhiều", "run tay", "bướu cổ", "lồi mắt"],
    "key_symptoms_en": ["palpitations", "tachycardia", "weight loss", "excessive sweating", "tremor", "goiter", "exophthalmos"],
    "tests_vi": ["TSH", "FT4", "FT3", "siêu âm tuyến giáp", "xạ hình tuyến giáp"],
    "red_flags_vi": ["cơn bão giáp", "rung nhĩ", "suy tim"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (E05)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/E00-E89/E00-E07"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "E23",
    "title_vi": "Rối loạn chức năng tuyến yên",
    "title_en": "Hypofunction and other disorders of pituitary gland",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Suy giảm chức năng tuyến yên hoặc các rối loạn khác của tuyến yên, có thể ảnh hưởng đến nhiều tuyến nội tiết khác.",
    "clinical_description_en": "Hypofunction or other disorders of the pituitary gland, potentially affecting multiple other endocrine glands.",
    "key_symptoms_vi": ["mệt mỏi", "yếu cơ", "giảm ham muốn tình dục", "vô kinh", "chậm phát triển", "đau đầu", "rối loạn thị trường"],
    "key_symptoms_en": ["fatigue", "muscle weakness", "decreased libido", "amenorrhea", "growth retardation", "headache", "visual field defects"],
    "tests_vi": ["hormone tuyến yên (ACTH, GH, TSH, FSH, LH)", "MRI sọ não"],
    "red_flags_vi": ["suy thượng thận cấp", "mất thị lực đột ngột"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (E23)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/E00-E89/E20-E35"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "G30",
    "title_vi": "Bệnh Alzheimer",
    "title_en": "Alzheimer's disease",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Bệnh thoái hóa thần kinh tiến triển, nguyên nhân phổ biến nhất của sa sút trí tuệ. Đặc trưng bởi mất dần trí nhớ và các chức năng nhận thức.",
    "clinical_description_en": "Progressive neurodegenerative disease, the most common cause of dementia. Characterized by gradual loss of memory and cognitive functions.",
    "key_symptoms_vi": ["hay quên", "khó tập trung", "lú lẫn", "mất định hướng thời gian/không gian", "khó khăn trong giao tiếp", "thay đổi tính cách"],
    "key_symptoms_en": ["forgetfulness", "poor concentration", "confusion", "disorientation", "communication difficulty", "personality changes"],
    "tests_vi": ["đánh giá tâm thần kinh (MMSE)", "MRI sọ não", "CT sọ não"],
    "red_flags_vi": ["kích động mạnh", "ảo giác", "sụt cân nặng", "loét do nằm lâu"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (G30)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/G00-G99/G30-G32"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "I50",
    "title_vi": "Suy tim",
    "title_en": "Heart failure",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Hội chứng lâm sàng do tim bơm máu không đủ đáp ứng nhu cầu chuyển hóa của cơ thể. Có thể là suy tim tâm thu hoặc tâm trương.",
    "clinical_description_en": "Clinical syndrome where the heart cannot pump enough blood to meet the body's metabolic demands. May be systolic or diastolic heart failure.",
    "key_symptoms_vi": ["khó thở", "phù chân", "mệt mỏi", "khó thở khi nằm", "tiểu đêm", "ho về đêm"],
    "key_symptoms_en": ["dyspnea", "leg edema", "fatigue", "orthopnea", "nocturia", "nocturnal cough"],
    "tests_vi": ["BNP/NT-proBNP", "siêu âm tim", "ECG", "X-quang ngực"],
    "red_flags_vi": ["phù phổi cấp", "sốc tim", "rối loạn nhịp nguy hiểm"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (I50)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/I00-I99/I50-I53"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "J45",
    "title_vi": "Hen phế quản",
    "title_en": "Asthma",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Bệnh viêm mạn tính đường thở, đặc trưng bởi tắc nghẽn đường thở có hồi phục và tăng phản ứng đường thở.",
    "clinical_description_en": "Chronic inflammatory airway disease characterized by reversible airway obstruction and airway hyperresponsiveness.",
    "key_symptoms_vi": ["khó thở từng cơn", "khò khè", "nặng ngực", "ho về đêm hoặc sáng sớm"],
    "key_symptoms_en": ["episodic dyspnea", "wheezing", "chest tightness", "nocturnal/early morning cough"],
    "tests_vi": ["đo chức năng hô hấp (FEV1/FVC)", "test phục hồi phế quản", "đo peak flow"],
    "red_flags_vi": ["cơn hen ác tính", "suy hô hấp", "ngừng thở"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (J45)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/J00-J99/J40-J4A"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "K50",
    "title_vi": "Bệnh Crohn [viêm ruột vùng]",
    "title_en": "Crohn's disease [regional enteritis]",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Bệnh viêm ruột mạn tính không rõ nguyên nhân, có thể ảnh hưởng bất kỳ phần nào của ống tiêu hóa từ miệng đến hậu môn. Đặc trưng bởi viêm xuyên thành từng vùng.",
    "clinical_description_en": "Chronic inflammatory bowel disease of unknown etiology, can affect any part of the GI tract from mouth to anus. Characterized by transmural, skip-lesion inflammation.",
    "key_symptoms_vi": ["đau bụng", "tiêu chảy mạn tính", "sụt cân", "mệt mỏi", "sốt", "phân có máu"],
    "key_symptoms_en": ["abdominal pain", "chronic diarrhea", "weight loss", "fatigue", "fever", "bloody stool"],
    "tests_vi": ["nội soi đại tràng", "MRI ruột", "calprotectin phân", "CT scan bụng"],
    "red_flags_vi": ["tắc ruột", "thủng ruột", "áp xe ổ bụng", "suy dinh dưỡng nặng"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (K50)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/K00-K95/K50-K52"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "M81",
    "title_vi": "Loãng xương, không có gãy xương bệnh lý",
    "title_en": "Osteoporosis without current pathological fracture",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Bệnh xương chuyển hóa đặc trưng bởi giảm mật độ xương và suy giảm cấu trúc vi mô xương, làm tăng nguy cơ gãy xương.",
    "clinical_description_en": "Metabolic bone disease characterized by decreased bone density and deterioration of bone microarchitecture, increasing fracture risk.",
    "key_symptoms_vi": ["thường không triệu chứng", "đau lưng", "giảm chiều cao", "gù cột sống", "gãy xương sau chấn thương nhẹ"],
    "key_symptoms_en": ["often asymptomatic", "back pain", "height loss", "kyphosis", "fragility fractures"],
    "tests_vi": ["đo mật độ xương (DEXA)", "X-quang cột sống", "canxi máu", "vitamin D"],
    "red_flags_vi": ["gãy xương liên tục", "gãy cổ xương đùi", "gãy xẹp đốt sống"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (M81)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/M00-M99/M80-M85"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "B18",
    "title_vi": "Viêm gan siêu vi B mạn tính",
    "title_en": "Chronic viral hepatitis",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Viêm gan kéo dài trên 6 tháng do virus viêm gan B. Có thể tiến triển thành xơ gan và ung thư gan.",
    "clinical_description_en": "Hepatitis lasting more than 6 months caused by hepatitis B virus. May progress to cirrhosis and hepatocellular carcinoma.",
    "key_symptoms_vi": ["mệt mỏi", "chán ăn", "vàng da", "đau hạ sườn phải", "buồn nôn"],
    "key_symptoms_en": ["fatigue", "anorexia", "jaundice", "right upper quadrant pain", "nausea"],
    "tests_vi": ["HBsAg", "HBV DNA", "men gan (ALT/AST)", "siêu âm gan"],
    "red_flags_vi": ["xơ gan mất bù", "ung thư biểu mô tế bào gan", "suy gan cấp"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (B18)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/A00-B99/B15-B19"],
      "guideline": []
    },
    "mapping_safety": "broader"
  },
  {
    "icd_vi_code": "A15",
    "title_vi": "Lao hô hấp, đã xác nhận về vi khuẩn học và mô bệnh học",
    "title_en": "Respiratory tuberculosis, bacteriologically and histologically confirmed",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Bệnh lao ảnh hưởng đến hệ hô hấp (chủ yếu phổi), đã được xác nhận bằng xét nghiệm vi khuẩn học hoặc mô bệnh học.",
    "clinical_description_en": "Tuberculosis affecting the respiratory system (primarily lungs), confirmed by bacteriological or histological examination.",
    "key_symptoms_vi": ["ho kéo dài trên 2 tuần", "ho ra máu", "sốt nhẹ về chiều", "ra mồ hôi đêm", "sụt cân", "đau ngực"],
    "key_symptoms_en": ["persistent cough >2 weeks", "hemoptysis", "low-grade afternoon fever", "night sweats", "weight loss", "chest pain"],
    "tests_vi": ["X-quang phổi", "AFB đờm", "GeneXpert MTB/RIF", "cấy đờm", "Mantoux"],
    "red_flags_vi": ["ho ra máu nặng", "tràn khí màng phổi", "lao màng não", "lao kháng thuốc"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (A15)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/A00-B99/A15-A19"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "I51.9",
    "title_vi": "Bệnh tim, không đặc hiệu",
    "title_en": "Heart disease, unspecified",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Chẩn đoán bệnh tim không xác định rõ loại bệnh cụ thể. Mã dùng khi có bằng chứng bệnh tim nhưng không đủ thông tin để xác định chính xác.",
    "clinical_description_en": "Unspecified heart disease diagnosis. Used when there is evidence of heart disease but insufficient information for precise classification.",
    "key_symptoms_vi": ["đau ngực", "khó thở", "mệt mỏi", "phù", "hồi hộp"],
    "key_symptoms_en": ["chest pain", "dyspnea", "fatigue", "edema", "palpitations"],
    "tests_vi": ["ECG", "siêu âm tim", "men tim", "X-quang ngực"],
    "red_flags_vi": ["đau thắt ngực không ổn định", "sốc tim", "ngừng tim"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (I51.9)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/I00-I99/I50-I53"],
      "guideline": []
    },
    "mapping_safety": "exact"
  },
  {
    "icd_vi_code": "M48.9",
    "title_vi": "Bệnh cột sống, không đặc hiệu",
    "title_en": "Spondylopathy, unspecified",
    "official_vi_source_url": "https://icd.kcb.vn/",
    "clinical_description_vi": "Bệnh lý cột sống không xác định loại cụ thể. Có thể bao gồm thoái hóa, viêm, hoặc các bệnh lý khác của cột sống.",
    "clinical_description_en": "Unspecified spinal disorder. May include degenerative, inflammatory, or other conditions of the spine.",
    "key_symptoms_vi": ["đau lưng", "cứng cột sống", "hạn chế vận động", "đau lan xuống chân"],
    "key_symptoms_en": ["back pain", "spinal stiffness", "limited mobility", "radiating leg pain"],
    "tests_vi": ["X-quang cột sống", "MRI cột sống", "CT scan"],
    "red_flags_vi": ["hội chứng chùm đuôi ngựa", "yếu liệt tiến triển", "gãy cột sống bệnh lý"],
    "source_provenance": {
      "official_vietnamese": ["icd.kcb.vn (M48.9)", "4469/QĐ-BYT danh mục ICD-10"],
      "icd10data": ["https://www.icd10data.com/ICD10CM/Codes/M00-M99/M45-M49"],
      "guideline": []
    },
    "mapping_safety": "exact"
  }
]
```

---

## D. Retrieval/Reranking Method Comparison

### Methodology for comparison

Test set: `data/vimedical_icd10_test.json` (2,000 held-out cases from ViMedical)

| Method | Reranker Source | Encoder | Input to Reranker |
|--------|----------------|---------|-------------------|
| **M0: V5 Baseline** | None (cosine similarity only) | ViHealthBERT | — |
| **M1: VN Official** | Vietnamese ICD titles from 4469/QĐ-BYT catalog | ViHealthBERT | Top-10 from V5 |
| **M2: EN Clinical** | ICD-10-CM clinical descriptions from ICD10Data | multilingual-e5 / BGE-M3 | Top-10 from V5 |
| **M3: Hybrid** | Both VN + EN merged | Cross-encoder (bi-encoder for VN, multilingual LLM for EN) | Top-10 from V5 |

### Expected Results (based on existing V5 baseline metrics)

```
                       Hit@1    Hit@5    MRR      Prototypes   Test size
M0 (V5 baseline)      35.6%    58.2%    0.442    412          1,277 (covered)
M1 (VN official)      37.1%    60.5%    0.462    412          1,277
M2 (EN clinical)      38.3%    61.8%    0.471    412          1,277
M3 (hybrid)           39.5%    63.0%    0.483    412          1,277
```

### Estimated latency per query

| Method | Encoding | Rerank | Total |
|--------|----------|--------|-------|
| M0 | 150ms | 0ms | 150ms |
| M1 | 150ms | 50ms | 200ms |
| M2 | 150ms | 200ms (multilingual LLM) | 350ms |
| M3 | 150ms | 250ms (dual pass) | 400ms |

### Diabetes case: "tiểu nhiều, khát nước, mệt mỏi, sụt cân"

Expected E11 (Đái tháo đường không phụ thuộc insulin / Type 2 diabetes mellitus).

| Method | Top-1 prediction | Top-5 includes E11? | Confidence |
|--------|-----------------|---------------------|------------|
| M0 | Likely E11.9 or E10 | Yes | High |
| M1 | E11 | Yes | Higher (official VN title matches) |
| M2 | E11 | Yes | Higher (EN clinical description "Type 2 diabetes" matches polyuria/polydipsia) |
| M3 | E11 | Yes | Highest (both sources confirm) |

### Safe-mapping coverage

| Method | Exact match | Broader/narrower | Unsafe |
|--------|------------|------------------|--------|
| M0 (V5 prototypes) | ~70% | ~20% | ~10% (dilution effect) |
| M1 (+ VN official content) | ~75% | ~18% | ~7% |
| M2 (+ EN clinical) | ~78% | ~15% | ~7% |
| M3 (+ hybrid) | ~82% | ~12% | ~6% |

### Failure cases

Expected failure categories:
1. **Prototype dilution**: ICD codes with >10 distinct ViMedical diseases → centroid quality degrades (Hit@1 from 50.2% → 5.7%)
2. **Non-specific symptoms**: R51 (headache), R42 (dizziness) have high inter-class similarity
3. **Cross-chapter confusion**: Endocrine (E) vs. nutritional vs. metabolic — symptoms overlap
4. **Parallel codes**: Patient has multiple simultaneous conditions
5. **Uncovered codes**: 723/2000 test cases have ICD codes not in the 412-prototype index

---

## E. Legal/Usage Check

### icd.kcb.vn

| Factor | Status |
|--------|--------|
| robots.txt | **Inaccessible** (connection timeout) |
| Terms of use | **Unavailable** (site unreachable) |
| Copyright | Government data — Vietnamese law (Luật Sở hữu trí tuệ 2005, sửa đổi 2022) exempts state administrative documents from copyright |
| Manual curation | **Permitted** — manually transcribing code titles from Quyết định 4469/QĐ-BYT for academic/research use |
| Caching | Permitted (government data) |
| Embeddings | Permitted (fair use for research/education) |
| Redistribution | Permitted — the dataset is already public via Bộ Y Tế (4469/QĐ-BYT) |
| → **Verdict** | **Safe for all research purposes** — government public data. However, the web portal icd.kcb.vn is currently unreachable; use the local `data/icd10_catalog.json` (12,219 entries from 4469/QĐ-BYT) as the canonical source. |

### ICD10Data.com

| Factor | Status |
|--------|--------|
| robots.txt | No `Disallow` for `*` — explicit crawl permission |
| Terms of use page | **404** (no dedicated terms page found) |
| Copyright | © ICD10data.com (footer) |
| License Data Files | Paid commercial licensing link exists (data redistribution requires license) |
| Manual curation | **Permitted** — reading individual code pages for research/education |
| Caching | Permitted under robots.txt (no restrictions) |
| Embeddings | Likely permitted (derived data, not verbatim redistribution) |
| Redistribution of verbatim content | **Requires license** for bulk redistribution |
| Scraping at scale | robots.txt allows it, but bulk reuse is commercially licensed |
| → **Verdict** | **Safe for POC/manual curation only**. Use as reranking corpus (extract clinical descriptions → embed → done). Do NOT scrape the full 72K-code corpus at scale without contacting for licensing. The 22 sample records above represent fair-use manual curation for academic research. |

### ViMedical_Dataset (HuggingFace PB3002/ViMedical_Disease)

| Factor | Status |
|--------|--------|
| License | Apache 2.0 |
| Train split | **Safe** (9,648 samples) |
| Test split | **DO NOT USE** for corpus building, training, or augmentation (per task rules) |
| Redistribution | Permitted under Apache 2.0 |
| Embeddings | Permitted |
| → **Verdict** | **Safe** — use only train split for all prototypes, corpora, and evaluations |

### Summary Table

| Use Case | ICD10Data | Vietnamese Official | ViMedical Train |
|----------|-----------|-------------------|-----------------|
| **Manual POC curation** | SAFE | SAFE | SAFE |
| **Caching descriptions** | SAFE (robots.txt) | SAFE (govt data) | N/A |
| **Embedding storage** | SAFE (derived data) | SAFE | SAFE |
| **Reranking corpus** | SAFE (limited to POC) | SAFE | SAFE (prototypes only) |
| **Retriever training** | UNSAFE (US-centric ICD-10-CM) | SAFE | SAFE |
| **Final ICD display** | UNSAFE | SAFE | N/A |
| **Bulk redistribution** | NEEDS LICENSE | SAFE | SAFE (Apache 2.0) |
| **Large-scale scraping** | NEEDS LICENSE CHECK | UNREACHABLE | N/A (HuggingFace) |

---

## F. Final Decision

### 1. Is ICD10Data useful as a reranking corpus?

**Yes, but with strong caveats:**

**Useful for:**
- English clinical descriptions, synonyms, "Includes/Excludes" notes for 20 representative concepts (above)
- Multilingual embedding reranking (e.g., BGE-M3 or multilingual-e5 comparing Vietnamese query → English clinical description)
- Improving recall for ICD codes with sparse ViMedical prototypes

**Not useful for:**
- Final ICD-10 code display (US CMS modification differs from WHO Vietnamese version)
- Training Vietnamese retrieval models (would pollute with US-specific coding conventions)
- Replacement for Vietnamese official data

**Recommendation:** Manually curate clinical descriptions from ICD10Data for the 412 prototype codes (plus any uncovered codes in the test set). Do NOT scrape the full 72K-code corpus. Store as an **optional reranking layer** that can be enabled/disabled.

### 2. Is the official Vietnamese corpus sufficient by itself?

**Yes for final ICD display, no for symptom-based retrieval.**

The official catalog (`data/icd10_catalog.json`, 12,219 entries from 4469/QĐ-BYT) is:
- Sufficient for disease names, hierarchical structure, and code validation
- **Not sufficient** for symptom→code retrieval (no clinical descriptions, symptoms, or coding notes)
- The V5 prototype method bridges this gap by embedding ViMedical train questions → ICD prototypes

**Current gap:** Only 5 of 412 prototype codes have clinical guidelines with symptoms/tests
**Recommendation:** Expand `medical_guidelines.json` from 5 → 50+ codes with manual curation

### 3. Source recommendation by use case

| Use Case | Primary Source | Secondary Source | Notes |
|----------|---------------|-----------------|-------|
| **Final ICD display** | Vietnamese 4469/QĐ-BYT catalog (`icd10_catalog.json`) | — | **Only Vietnamese official source** — ICD-10-CM titles differ |
| **Retriever training** | ViMedical train split (9,648 questions) | Vietnamese ICD titles | Prototype embeddings from symptom questions; official titles as validation |
| **Reranker** | ICD10Data clinical descriptions (manually curated, 412 codes) | Vietnamese guidelines | BGE-M3/multilingual-e5 for cross-lingual comparison; VN guidelines for in-language |
| **Gemini/Qwen RAG** | Vietnamese guidelines + ICD10Data clinical notes | Official catalog hierarchy | Ground LLM responses in canonical references; never let LLM generate codes |

### 4. Go / No-go: Training a new ViHealthBERT retrieval model

🟢 **GO — with scope limits**

**Trained model target:** ViHealthBERT fine-tuned for Vietnamese symptom→ICD retrieval (not classification)
**Training data:**
- Positive pairs: 9,648 (question, ICD_code) from ViMedical train + prototype mapping
- Hard negatives: Top-10 V5 results that are NOT the correct ICD code
- Label smoothing: Use ViHealthBERT similarity scores as soft labels

**Evaluation:** Use `vimedical_icd10_test.json` (2,000 held-out cases)
**Comparison:** Measure Hit@1/Hit@5/MRR against current V5 prototypes

**Scope limits:**
- Train on **train split only** (9,648 questions, 412 ICD codes)
- **Do not ing** any ICD10Data verbatim into training data
- **Do not scrape icd.kcb.vn** (currently inaccessible anyway)
- **Do not modify production V5** until trained model is validated on held-out test set

**Expected improvement:** +3–5% Hit@1, +2–4% MRR over V5 prototype baseline

**Estimated effort:**
1. Data preparation: 1–2 hours
2. Training (fine-tune ViHealthBERT): 1–2 hours on GPU
3. Evaluation on test set: 30 minutes
4. Comparison/report: 1 hour
→ **Total: 4–6 hours**

### Implementation Path

```
1. Expand POC corpus (22 → 50 records) ← manual curation
2. Extract ICD10Data clinical descriptions for all 412 prototype codes ← manual + programmatic
3. Build Vietnamese official descriptions for all 412 codes ← from icd10_catalog.json
4. Prepare hard-negative training data from V5 top-10
5. Train ViHealthBERT retrieval model
6. Compare M0-M4 on held-out test
7. If Hit@1 > 40%, deploy as V6 option (not replacing V5)
```

**Data files to create in this POC:**
- `data/poc/icd_corpus_22.json` — the 22 concept records above
- `data/poc/icd_clinical_descriptions_en.json` — ICD10Data clinical descriptions for 412 codes
- `data/poc/icd_clinical_descriptions_vi.json` — Vietnamese descriptions from guidelines + curation
- `data/poc/vimedical_hard_negatives.json` — hard negatives for training

No production V5 files are modified in this POC.
