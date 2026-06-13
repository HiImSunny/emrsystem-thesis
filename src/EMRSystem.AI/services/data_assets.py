from __future__ import annotations

import json
import re
import unicodedata
from collections import defaultdict
from itertools import combinations
from pathlib import Path
from typing import Any

import numpy as np
from sklearn.preprocessing import MultiLabelBinarizer


BASE_DIR = Path(__file__).resolve().parents[1]
DATA_DIR = BASE_DIR / "data"
MODELS_DIR = BASE_DIR / "models"

UNKNOWN_ICD10 = "UNKNOWN"
UNKNOWN_DISEASE_NAME = "Không thể xác định / Ngoài phạm vi chẩn đoán"

KAGGLE_DISEASE_ICD10 = {
    "Fungal infection": ("B35.9", "Nhiễm nấm da, không đặc hiệu"),
    "Allergy": ("T78.4", "Dị ứng, không đặc hiệu"),
    "GERD": ("K21.9", "Bệnh trào ngược dạ dày - thực quản"),
    "Chronic cholestasis": ("K83.1", "Tắc ống mật"),
    "Drug Reaction": ("T88.7", "Phản ứng có hại của thuốc"),
    "Peptic ulcer diseae": ("K27.9", "Loét dạ dày - tá tràng"),
    "AIDS": ("B24", "Bệnh HIV, không đặc hiệu"),
    "Diabetes ": ("E11.9", "Đái tháo đường type 2"),
    "Diabetes": ("E11.9", "Đái tháo đường type 2"),
    "Gastroenteritis": ("A09", "Viêm dạ dày - ruột nhiễm trùng"),
    "Bronchial Asthma": ("J45.9", "Hen phế quản"),
    "Hypertension ": ("I10", "Tăng huyết áp vô căn"),
    "Hypertension": ("I10", "Tăng huyết áp vô căn"),
    "Migraine": ("G43.9", "Migraine"),
    "Cervical spondylosis": ("M47.9", "Thoái hóa cột sống"),
    "Paralysis (brain hemorrhage)": ("I69.3", "Di chứng nhồi máu não"),
    "Jaundice": ("R17", "Vàng da"),
    "Malaria": ("B54", "Sốt rét"),
    "Chicken pox": ("B01.9", "Thủy đậu"),
    "Dengue": ("A97.9", "Sốt xuất huyết Dengue"),
    "Typhoid": ("A01.0", "Thương hàn"),
    "hepatitis A": ("B15.9", "Viêm gan A"),
    "Hepatitis B": ("B16.9", "Viêm gan B cấp"),
    "Hepatitis C": ("B17.1", "Viêm gan C cấp"),
    "Hepatitis D": ("B17.0", "Viêm gan D"),
    "Hepatitis E": ("B17.2", "Viêm gan E cấp"),
    "Alcoholic hepatitis": ("K70.1", "Viêm gan do rượu"),
    "Tuberculosis": ("A15.9", "Lao phổi"),
    "Common Cold": ("J00", "Cảm lạnh thông thường"),
    "Pneumonia": ("J18.9", "Viêm phổi"),
    "Dimorphic hemmorhoids(piles)": ("K64.9", "Trĩ"),
    "Heart attack": ("I21.9", "Nhồi máu cơ tim cấp"),
    "Varicose veins": ("I83.9", "Giãn tĩnh mạch chi dưới"),
    "Hypothyroidism": ("E03.9", "Suy giáp"),
    "Hyperthyroidism": ("E05.9", "Cường giáp"),
    "Hypoglycemia": ("E16.2", "Hạ đường huyết"),
    "Osteoarthristis": ("M17.9", "Thoái hóa khớp gối"),
    "Arthritis": ("M06.9", "Viêm khớp dạng thấp"),
    "(vertigo) Paroymsal  Positional Vertigo": ("H81.1", "Chóng mặt tư thế lành tính"),
    "Acne": ("L70.9", "Trứng cá"),
    "Urinary tract infection": ("N39.0", "Nhiễm khuẩn đường tiết niệu"),
    "Psoriasis": ("L40.9", "Vảy nến"),
    "Impetigo": ("L01.0", "Chốc lở"),
}

SYMPTOM_GROUPS = {
    "systemic": [1, 6, 15, 23, 24, 40],
    "respiratory": [2, 3, 13, 14, 25, 26, 27, 28],
    "cardiovascular": [3, 4, 6, 19, 33, 34],
    "digestive": [7, 8, 9, 20, 29, 30, 31, 32],
    "neurologic_psych": [5, 6, 12, 22, 37],
    "skin": [11, 21, 24],
    "endocrine_metabolic": [6, 15, 16, 17, 23, 33, 40],
    "musculoskeletal": [10, 22, 35, 36, 37],
    "urinary": [7, 17, 18, 38, 39],
}

HIGH_SEVERITY_SYMPTOM_IDS = [3, 4, 18, 19, 31, 32, 34, 38, 40]
COMORBIDITY_RATE = 0.04
INCIDENTAL_SYMPTOM_RATE = 0.02
NOISE_LAMBDA = 0.10
SECONDARY_DISEASE_PROBABILITY_SCALE = 0.25
COMORBIDITY_OVERLAP_RATE = 0.04
NOISE_AGE_DEPENDENCY = 0.15

SYMPTOM_ACUTE_PROFILE = {
    1: 0.2,
    2: 0.4,
    3: 0.3,
    4: 0.3,
    5: 0.4,
    6: 0.5,
    7: 0.4,
    8: 0.3,
    9: 0.2,
    10: 0.8,
    11: 0.3,
    12: 0.9,
    13: 0.2,
    14: 0.3,
    15: 0.6,
    16: 0.7,
    17: 0.7,
    18: 0.2,
    19: 0.8,
    20: 0.5,
    21: 0.5,
    22: 0.6,
    23: 0.7,
    24: 0.2,
    25: 0.5,
    26: 0.2,
    27: 0.3,
    28: 0.2,
    29: 0.7,
    30: 0.5,
    31: 0.1,
    32: 0.2,
    33: 0.5,
    34: 0.2,
    35: 0.9,
    36: 0.7,
    37: 0.6,
    38: 0.2,
    39: 0.3,
    40: 0.8,
}

AGE_GROUPS = {
    "child": (0, 14),
    "young_adult": (15, 30),
    "middle_adult": (31, 55),
    "senior": (56, 120),
}

DEFAULT_VITAL_SIGNS = {
    "temperature": 36.8,
    "systolic_bp": 118.0,
    "diastolic_bp": 76.0,
    "heart_rate": 78.0,
    "respiratory_rate": 17.0,
    "weight": 60.0,
    "height": 165.0,
}

CLINICAL_NOTE_TERMS = {
    "sot": ("sot", "sot cao", "febrile"),
    "ho": ("ho", "ho dom", "ho khan"),
    "kho_tho": ("kho tho", "tho nhanh", "tho gang suc"),
    "dau_nguc": ("dau nguc", "tuc nguc"),
    "dau_dau": ("dau dau", "nhuc dau"),
    "chong_mat": ("chong mat", "hoa mat"),
    "dau_bung": ("dau bung", "dau thuong vi"),
    "buon_non": ("buon non", "non"),
    "tieu_chay": ("tieu chay", "phan long"),
    "phat_ban": ("phat ban", "noi ban"),
    "dau_hong": ("dau hong", "rat hong"),
    "so_mui": ("so mui", "nghet mui"),
    "met_moi": ("met moi", "u oai"),
    "khat_nuoc": ("khat nuoc", "uong nhieu nuoc"),
    "tieu_nhieu": ("tieu nhieu", "di tieu nhieu"),
    "tieu_buot": ("tieu buot", "dau rat khi tieu"),
    "phu_chan": ("phu chan", "sung chan"),
    "o_nong": ("o nong", "nong rat"),
    "ngua_da": ("ngua", "ngua da"),
    "dau_co": ("dau moi co", "dau co"),
    "chan_an": ("chan an", "an kem"),
    "on_lanh": ("on lanh", "ret run"),
    "kho_khe": ("kho khe", "ran rit"),
    "hach_co": ("hach co", "sung hach"),
    "tao_bon": ("tao bon", "phan cung"),
    "hoi_hop": ("hoi hop", "danh trong nguc"),
    "sut_can": ("sut can", "giam can"),
    "tang_huyet_ap": ("tang huyet ap", "huyet ap cao"),
    "stress": ("stress", "cang thang"),
    "mat_ngu": ("mat ngu", "kho ngu"),
    "nhiem_trung": ("nhiem trung", "viem"),
}




def _load_json(file_path: Path) -> dict[str, Any]:
    return json.loads(file_path.read_text(encoding="utf-8"))


def normalize_text(text: str | None) -> str:
    if not text:
        return ""

    normalized = unicodedata.normalize("NFKD", text)
    normalized = "".join(ch for ch in normalized if not unicodedata.combining(ch))
    normalized = normalized.lower()
    normalized = re.sub(r"[^a-z0-9\s/]", " ", normalized)
    normalized = re.sub(r"\s+", " ", normalized).strip()
    return normalized


def load_symptom_vocabulary() -> dict[str, Any]:
    payload = _load_json(DATA_DIR / "symptom_vocabulary.json")
    payload["symptoms"] = sorted(payload["symptoms"], key=lambda item: item["symptom_id"])
    return payload


def load_supported_diseases() -> dict[str, Any]:
    payload = _load_json(DATA_DIR / "ai_supported_diseases.json")
    payload["diseases"] = sorted(payload["diseases"], key=lambda item: item["icd10_code"])
    return payload


def load_icd10_catalog() -> dict[str, Any]:
    payload = _load_json(DATA_DIR / "icd10_catalog.json")
    payload["entries"] = sorted(payload["entries"], key=lambda item: item["icd10_code"])
    return payload



def build_simple_feature_matrix(symptom_ids, feature_symptom_ids):
    import numpy as np
    vector = np.zeros(len(feature_symptom_ids), dtype=np.float64)
    for sid in symptom_ids:
        if 1 <= sid <= len(feature_symptom_ids):
            vector[sid - 1] = 1.0
    return vector.reshape(1, -1)

def load_supported_disease_map() -> dict[str, dict[str, Any]]:
    return {
        disease["icd10_code"]: disease
        for disease in load_supported_diseases()["diseases"]
    }


def get_feature_symptom_ids() -> list[int]:
    return [item["symptom_id"] for item in load_symptom_vocabulary()["symptoms"]]


def filter_supported_symptom_ids(symptom_ids: list[int] | tuple[int, ...], feature_symptom_ids: list[int]) -> list[int]:
    supported_lookup = set(feature_symptom_ids)
    return sorted({int(symptom_id) for symptom_id in symptom_ids if int(symptom_id) in supported_lookup})


def encode_gender_value(gender: str) -> float:
    normalized = (gender or "").strip().lower()
    if normalized in {"nu", "nữ", "female", "f"}:
        return 1.0
    if normalized in {"nam", "male", "m"}:
        return 0.0
    return 0.5


def _gender_to_label(gender_value: float) -> str:
    if gender_value >= 0.75:
        return "Nữ"
    if gender_value <= 0.25:
        return "Nam"
    return "Khác"


def build_demographic_feature_matrix(rows: list[dict[str, Any]]) -> np.ndarray:
    return np.array(
        [
            [
                max(0.0, min(int(row["age"]), 100)) / 100.0,
                encode_gender_value(str(row["gender"])),
            ]
            for row in rows
        ],
        dtype=float,
    )


def parse_blood_pressure(value: str | None) -> tuple[float, float]:
    if not value:
        return DEFAULT_VITAL_SIGNS["systolic_bp"], DEFAULT_VITAL_SIGNS["diastolic_bp"]

    match = re.search(r"(\d{2,3})\s*/\s*(\d{2,3})", str(value))
    if not match:
        return DEFAULT_VITAL_SIGNS["systolic_bp"], DEFAULT_VITAL_SIGNS["diastolic_bp"]

    systolic = float(match.group(1))
    diastolic = float(match.group(2))
    return systolic, diastolic


def build_vital_sign_feature_matrix(rows: list[dict[str, Any]]) -> np.ndarray:
    features = []
    for row in rows:
        temperature = float(row.get("temperature") or DEFAULT_VITAL_SIGNS["temperature"])
        heart_rate = float(row.get("heart_rate") or DEFAULT_VITAL_SIGNS["heart_rate"])
        respiratory_rate = float(row.get("respiratory_rate") or DEFAULT_VITAL_SIGNS["respiratory_rate"])
        weight = float(row.get("weight") or DEFAULT_VITAL_SIGNS["weight"])
        height = float(row.get("height") or DEFAULT_VITAL_SIGNS["height"])
        systolic_bp, diastolic_bp = parse_blood_pressure(row.get("blood_pressure"))
        bmi = weight / max((height / 100.0) ** 2, 1e-3)

        features.append(
            [
                temperature / 45.0,
                systolic_bp / 220.0,
                diastolic_bp / 140.0,
                heart_rate / 220.0,
                respiratory_rate / 60.0,
                weight / 200.0,
                height / 220.0,
                bmi / 60.0,
                1.0 if temperature >= 37.8 else 0.0,
                1.0 if systolic_bp >= 140 or diastolic_bp >= 90 else 0.0,
                1.0 if heart_rate >= 100 else 0.0,
                1.0 if respiratory_rate >= 22 else 0.0,
                1.0 if bmi >= 25 else 0.0,
                1.0 if bmi < 18.5 else 0.0,
            ]
        )

    return np.array(features, dtype=float)


def build_clinical_note_feature_matrix(rows: list[dict[str, Any]]) -> np.ndarray:
    features = []
    for row in rows:
        normalized_note = normalize_text(str(row.get("clinical_notes") or ""))
        note_features = [1.0 if normalized_note else 0.0, min(len(normalized_note.split()), 50) / 50.0]

        for aliases in CLINICAL_NOTE_TERMS.values():
            note_features.append(
                1.0 if any(alias in normalized_note for alias in aliases) else 0.0
            )

        features.append(note_features)

    return np.array(features, dtype=float)


def get_symptom_interaction_pairs(feature_symptom_ids: list[int]) -> list[tuple[int, int]]:
    return list(combinations(feature_symptom_ids, 2))


def build_engineered_feature_matrix(
    x_symptoms: np.ndarray,
    x_demographics: np.ndarray,
    feature_symptom_ids: list[int],
    interaction_pairs: list[tuple[int, int]] | None = None,
) -> np.ndarray:
    symptom_index = {symptom_id: index for index, symptom_id in enumerate(feature_symptom_ids)}

    symptom_count = x_symptoms.sum(axis=1, keepdims=True)
    symptom_count_normalized = symptom_count / max(len(feature_symptom_ids), 1)

    high_severity_indices = [
        symptom_index[symptom_id]
        for symptom_id in HIGH_SEVERITY_SYMPTOM_IDS
        if symptom_id in symptom_index
    ]
    if high_severity_indices:
        severity_score = x_symptoms[:, high_severity_indices].sum(axis=1, keepdims=True) / len(high_severity_indices)
    else:
        severity_score = np.zeros((x_symptoms.shape[0], 1), dtype=float)

    group_features = []
    for symptom_ids in SYMPTOM_GROUPS.values():
        group_indices = [
            symptom_index[symptom_id]
            for symptom_id in symptom_ids
            if symptom_id in symptom_index
        ]
        if group_indices:
            group_features.append(x_symptoms[:, group_indices].sum(axis=1) / len(group_indices))
        else:
            group_features.append(np.zeros(x_symptoms.shape[0], dtype=float))
    x_groups = np.vstack(group_features).T if group_features else np.empty((x_symptoms.shape[0], 0))

    pairs = interaction_pairs or get_symptom_interaction_pairs(feature_symptom_ids)
    interaction_columns = []
    for left_id, right_id in pairs:
        left_index = symptom_index.get(int(left_id))
        right_index = symptom_index.get(int(right_id))
        if left_index is None or right_index is None:
            continue
        interaction_columns.append(x_symptoms[:, left_index] * x_symptoms[:, right_index])
    x_interactions = (
        np.vstack(interaction_columns).T
        if interaction_columns
        else np.empty((x_symptoms.shape[0], 0))
    )

    return np.hstack(
        [
            x_symptoms,
            x_demographics,
            symptom_count_normalized,
            severity_score,
            x_groups,
            x_interactions,
        ]
    )


def get_same_group_triple_interactions(feature_symptom_ids):
    id_set = set(feature_symptom_ids)
    triples = []
    for gids in SYMPTOM_GROUPS.values():
        valid = sorted(sid for sid in gids if sid in id_set)
        from itertools import combinations as _c
        triples.extend(_c(valid, 3))
    return triples

def build_triple_interaction_features(x_symptoms, feature_symptom_ids, triples=None):
    if triples is None:
        triples = get_same_group_triple_interactions(feature_symptom_ids)
    symptom_index = {sid: idx for idx, sid in enumerate(feature_symptom_ids)}
    cols = []
    for a, b, c in triples:
        ia = symptom_index.get(a)
        ib = symptom_index.get(b)
        ic = symptom_index.get(c)
        if ia is not None and ib is not None and ic is not None:
            cols.append(x_symptoms[:, ia] * x_symptoms[:, ib] * x_symptoms[:, ic])
    return np.vstack(cols).T if cols else np.empty((x_symptoms.shape[0], 0))

def build_age_group_features(ages):
    features = np.zeros((len(ages), len(AGE_GROUPS)), dtype=float)
    for idx, (_, (lo, hi)) in enumerate(AGE_GROUPS.items()):
        features[:, idx] = ((ages >= lo) & (ages <= hi)).astype(float)
    return features

def build_group_ratio_features(x_symptoms, feature_symptom_ids):
    symptom_index = {sid: idx for idx, sid in enumerate(feature_symptom_ids)}
    total_symptoms = x_symptoms.sum(axis=1).clip(min=1)
    ratios = []
    for gids in SYMPTOM_GROUPS.values():
        gi = [symptom_index[sid] for sid in gids if sid in symptom_index]
        if gi:
            ratios.append((x_symptoms[:, gi].sum(axis=1) / total_symptoms).reshape(-1, 1))
        else:
            ratios.append(np.zeros((x_symptoms.shape[0], 1), dtype=float))
    return np.hstack(ratios) if ratios else np.empty((x_symptoms.shape[0], 0))

def build_chronicity_score(x_symptoms, feature_symptom_ids):
    acute_values = np.array([SYMPTOM_ACUTE_PROFILE.get(sid, 0.5) for sid in feature_symptom_ids])
    symptom_present = x_symptoms.astype(float)
    total = symptom_present.sum(axis=1).clip(min=1)
    chronicity = (symptom_present * acute_values).sum(axis=1) / total
    return chronicity.reshape(-1, 1)

def build_enhanced_feature_matrix(rows, feature_symptom_ids, include_triple_interactions=True):
    symptom_binarizer = MultiLabelBinarizer(classes=feature_symptom_ids)
    filtered_symptom_lists = [
        filter_supported_symptom_ids(row["symptom_ids"], feature_symptom_ids)
        for row in rows
    ]
    x_symptoms = symptom_binarizer.fit_transform(filtered_symptom_lists)
    x_demographics = build_demographic_feature_matrix(rows)
    x_vitals = build_vital_sign_feature_matrix(rows)
    x_notes = build_clinical_note_feature_matrix(rows)
    ages = np.array([int(row["age"]) for row in rows], dtype=float)
    x_age_groups = build_age_group_features(ages)
    x_group_ratios = build_group_ratio_features(x_symptoms, feature_symptom_ids)
    x_chronicity = build_chronicity_score(x_symptoms, feature_symptom_ids)
    interaction_pairs = get_symptom_interaction_pairs(feature_symptom_ids)
    symptom_index = {sid: idx for idx, sid in enumerate(feature_symptom_ids)}

    symptom_count = x_symptoms.sum(axis=1, keepdims=True)
    symptom_count_normalized = symptom_count / max(len(feature_symptom_ids), 1)

    high_severity_indices = [symptom_index[sid] for sid in HIGH_SEVERITY_SYMPTOM_IDS if sid in symptom_index]
    if high_severity_indices:
        severity_score = x_symptoms[:, high_severity_indices].sum(axis=1, keepdims=True) / len(high_severity_indices)
    else:
        severity_score = np.zeros((x_symptoms.shape[0], 1), dtype=float)

    group_features = []
    for gids in SYMPTOM_GROUPS.values():
        gi = [symptom_index[sid] for sid in gids if sid in symptom_index]
        if gi:
            group_features.append(x_symptoms[:, gi].sum(axis=1) / len(gi))
        else:
            group_features.append(np.zeros(x_symptoms.shape[0], dtype=float))
    x_groups = np.vstack(group_features).T if group_features else np.empty((x_symptoms.shape[0], 0))

    interaction_columns = []
    for left_id, right_id in interaction_pairs:
        li = symptom_index.get(int(left_id))
        ri = symptom_index.get(int(right_id))
        if li is not None and ri is not None:
            interaction_columns.append(x_symptoms[:, li] * x_symptoms[:, ri])
    x_interactions = np.vstack(interaction_columns).T if interaction_columns else np.empty((x_symptoms.shape[0], 0))

    if include_triple_interactions:
        triples = get_same_group_triple_interactions(feature_symptom_ids)
        x_triples = build_triple_interaction_features(x_symptoms, feature_symptom_ids, triples)
    else:
        x_triples = np.empty((x_symptoms.shape[0], 0))

    return np.hstack([x_symptoms, x_demographics, x_vitals, x_notes, x_age_groups,
        symptom_count_normalized, severity_score, x_chronicity,
        x_groups, x_group_ratios, x_interactions, x_triples])


def _sample_age(
    rng: np.random.Generator,
    age_mean: int,
    age_stddev: int,
    age_min: int,
    age_max: int,
) -> int:
    sampled = int(round(rng.normal(loc=age_mean, scale=max(age_stddev, 1))))
    return max(age_min, min(age_max, sampled))


def _clip(value: float, lower: float, upper: float) -> float:
    return max(lower, min(upper, value))


def _estimate_body_metrics(rng: np.random.Generator, age: int, gender: str) -> tuple[float, float]:
    if age < 15:
        height = rng.normal(140 if gender == "Nam" else 138, 12)
        weight = rng.normal(38 if gender == "Nam" else 36, 10)
    else:
        height = rng.normal(168 if gender == "Nam" else 158, 8)
        weight = rng.normal(66 if gender == "Nam" else 56, 11)

    return (
        round(_clip(weight, 18.0, 120.0), 1),
        round(_clip(height, 105.0, 195.0), 1),
    )


def _sample_vital_signs(
    rng: np.random.Generator,
    disease: dict[str, Any],
    age: int,
    gender: str,
    symptom_ids: list[int],
) -> dict[str, Any]:
    symptom_set = set(symptom_ids)
    weight, height = _estimate_body_metrics(rng, age, gender)

    temperature = rng.normal(DEFAULT_VITAL_SIGNS["temperature"], 0.25)
    systolic_bp = rng.normal(115 + max(age - 30, 0) * 0.35, 10)
    diastolic_bp = rng.normal(74 + max(age - 30, 0) * 0.18, 7)
    heart_rate = rng.normal(DEFAULT_VITAL_SIGNS["heart_rate"], 8)
    respiratory_rate = rng.normal(DEFAULT_VITAL_SIGNS["respiratory_rate"], 2.5)

    category = normalize_text(str(disease.get("category", "")))
    disease_name = normalize_text(str(disease.get("disease_name", "")))

    if 1 in symptom_set or "nhiem" in category or "viem" in disease_name:
        temperature += rng.uniform(0.8, 2.2)
        heart_rate += rng.uniform(6, 18)

    if {2, 3, 25}.intersection(symptom_set):
        respiratory_rate += rng.uniform(3, 10)
        heart_rate += rng.uniform(4, 12)

    if {7, 8, 9, 16, 17}.intersection(symptom_set):
        systolic_bp -= rng.uniform(0, 10)
        diastolic_bp -= rng.uniform(0, 6)
        heart_rate += rng.uniform(2, 10)

    if {4, 19, 33, 34}.intersection(symptom_set):
        systolic_bp += rng.uniform(6, 20)
        diastolic_bp += rng.uniform(2, 12)
        heart_rate += rng.uniform(6, 20)

    if "tang huyet ap" in disease_name:
        systolic_bp += rng.uniform(18, 40)
        diastolic_bp += rng.uniform(10, 22)

    if "dai thao duong" in disease_name:
        weight += rng.uniform(4, 14)
        systolic_bp += rng.uniform(4, 14)
        diastolic_bp += rng.uniform(2, 8)

    if "cuong giap" in disease_name:
        heart_rate += rng.uniform(18, 34)
        weight -= rng.uniform(4, 10)

    if "thieu mau" in disease_name:
        heart_rate += rng.uniform(8, 18)
        systolic_bp -= rng.uniform(0, 10)

    if "tram cam" in disease_name or "mat ngu" in disease_name:
        heart_rate += rng.uniform(-4, 8)
        temperature += rng.uniform(-0.2, 0.2)

    if "viem pho" in disease_name:
        respiratory_rate += rng.uniform(6, 12)
        temperature += rng.uniform(0.6, 1.5)

    bmi = weight / max((height / 100.0) ** 2, 1e-3)
    if bmi > 29:
        heart_rate += rng.uniform(0, 6)
        respiratory_rate += rng.uniform(0, 3)

    systolic_bp = _clip(systolic_bp, 80.0, 200.0)
    diastolic_bp = _clip(diastolic_bp, 45.0, 130.0)
    heart_rate = _clip(heart_rate, 48.0, 160.0)
    respiratory_rate = _clip(respiratory_rate, 10.0, 40.0)
    temperature = _clip(temperature, 35.2, 40.8)
    weight = _clip(weight, 18.0, 120.0)
    height = _clip(height, 105.0, 195.0)

    return {
        "temperature": round(temperature, 1),
        "blood_pressure": f"{int(round(systolic_bp))}/{int(round(diastolic_bp))}",
        "heart_rate": int(round(heart_rate)),
        "respiratory_rate": int(round(respiratory_rate)),
        "weight": round(weight, 1),
        "height": round(height, 1),
    }


def _build_clinical_note(
    disease: dict[str, Any],
    symptom_ids: list[int],
    vital_signs: dict[str, Any],
    symptom_name_map: dict[int, str],
) -> str:
    symptom_names = [normalize_text(symptom_name_map.get(symptom_id, "")) for symptom_id in symptom_ids[:4]]
    symptom_names = [name for name in symptom_names if name]

    note_parts = []
    if symptom_names:
        note_parts.append("benh nhan " + ", ".join(symptom_names))

    if vital_signs["temperature"] >= 37.8:
        note_parts.append(f"sot {vital_signs['temperature']:.1f} do c")
    if vital_signs["heart_rate"] >= 100:
        note_parts.append(f"mach {vital_signs['heart_rate']} lan phut")
    if vital_signs["respiratory_rate"] >= 22:
        note_parts.append(f"tho nhanh {vital_signs['respiratory_rate']} lan phut")
    if normalize_text(disease.get("category", "")).find("nhiem") >= 0:
        note_parts.append("nghi nhiem trung")
    if "tang huyet ap" in normalize_text(disease.get("disease_name", "")):
        note_parts.append("tang huyet ap")
    if "cuong giap" in normalize_text(disease.get("disease_name", "")):
        note_parts.append("hoi hop, sut can")

    note_parts.append(f"huyet ap {vital_signs['blood_pressure']} mmhg")
    return ". ".join(note_parts).strip().capitalize() + "."


def _sample_symptoms(
    rng: np.random.Generator,
    disease: dict[str, Any],
    feature_symptom_ids: list[int],
) -> list[int]:
    selected: set[int] = set()
    probabilities = disease["symptom_probabilities"]
    core_symptom_ids = [int(symptom_id) for symptom_id in disease.get("core_symptom_ids", [])]
    core_lookup = set(core_symptom_ids)

    for symptom_id in feature_symptom_ids:
        probability = float(probabilities.get(str(symptom_id), 0.0))
        if symptom_id in core_lookup:
            probability = max(probability, 0.92)
        elif probability < 0.20:
            probability *= 0.50
        if rng.random() <= probability:
            selected.add(symptom_id)

    if core_symptom_ids:
        min_core_count = min(len(core_symptom_ids), max(2, int(np.ceil(len(core_symptom_ids) * 0.60))))
        selected_core_count = len(core_lookup.intersection(selected))
        if selected_core_count < min_core_count:
            missing_core = [symptom_id for symptom_id in core_symptom_ids if symptom_id not in selected]
            additions = rng.choice(
                missing_core,
                size=min(min_core_count - selected_core_count, len(missing_core)),
                replace=False,
            )
            selected.update(int(symptom_id) for symptom_id in additions)

    if not selected:
        ranked = sorted(
            feature_symptom_ids,
            key=lambda symptom_id: float(probabilities.get(str(symptom_id), 0.0)),
            reverse=True,
        )
        selected.add(ranked[0])

    if rng.random() <= INCIDENTAL_SYMPTOM_RATE:
        low_probability_symptoms = [
            symptom_id
            for symptom_id in feature_symptom_ids
            if symptom_id not in selected and float(probabilities.get(str(symptom_id), 0.0)) < 0.15
        ]
        if low_probability_symptoms:
            selected.add(int(rng.choice(low_probability_symptoms)))

    return sorted(selected)


def _sample_ood_symptoms(
    rng: np.random.Generator,
    diseases: list[dict[str, Any]],
    feature_symptom_ids: list[int],
) -> list[int]:
    selected: set[int] = set()

    symptom_ids_pool = list(feature_symptom_ids)
    num_symptoms = rng.integers(1, 6)

    sampled_ids = rng.choice(symptom_ids_pool, size=num_symptoms, replace=False)
    selected.update(int(s) for s in sampled_ids)

    combined_probabilities: dict[int, float] = defaultdict(float)
    for disease in diseases:
        for sym_id_str, prob in disease["symptom_probabilities"].items():
            sym_id = int(sym_id_str)
            combined_probabilities[sym_id] += float(prob)

    avg_probabilities = {
        sym_id: combined_probabilities[sym_id] / len(diseases)
        for sym_id in feature_symptom_ids
    }

    avg_prob = sum(avg_probabilities.get(s, 0) for s in selected) / max(len(selected), 1)
    if avg_prob > 0.25:
        extra_low = [
            s for s in feature_symptom_ids
            if s not in selected and avg_probabilities.get(s, 0) < 0.1
        ]
        if extra_low:
            replacement_count = min(len(extra_low), max(1, len(selected) // 2))
            replace_ids = rng.choice(extra_low, size=replacement_count, replace=False)
            drop_ids = rng.choice(list(selected), size=replacement_count, replace=False)
            for d in drop_ids:
                selected.discard(d)
            for r in replace_ids:
                selected.add(int(r))

    background_symptoms = [s for s in feature_symptom_ids if s not in selected]
    if background_symptoms and rng.random() <= 0.3:
        selected.add(int(rng.choice(background_symptoms)))

    return sorted(selected)


def _add_comorbidity_symptoms(
    rng: np.random.Generator,
    primary_symptoms: set[int],
    secondary_disease: dict[str, Any],
    feature_symptom_ids: list[int],
) -> set[int]:
    merged = set(primary_symptoms)
    probabilities = secondary_disease["symptom_probabilities"]

    for symptom_id in feature_symptom_ids:
        probability = float(probabilities.get(str(symptom_id), 0.0)) * SECONDARY_DISEASE_PROBABILITY_SCALE
        if rng.random() <= probability:
            merged.add(symptom_id)

    return merged


def generate_synthetic_dataset(
    sample_count: int | None = None,
    random_seed: int | None = None,
) -> tuple[list[dict[str, Any]], list[int], dict[str, Any]]:
    supported_payload = load_supported_diseases()
    feature_symptom_ids = get_feature_symptom_ids()
    symptom_name_map = {
        item["symptom_id"]: item["symptom_name"]
        for item in load_symptom_vocabulary()["symptoms"]
    }
    diseases = supported_payload["diseases"]
    defaults = supported_payload["dataset_defaults"]
    sample_count = sample_count or defaults["synthetic_sample_count"]
    random_seed = random_seed or defaults["random_seed"]

    rng = np.random.default_rng(random_seed)

    disease_count = len(diseases)
    unknowns_count = max(1, int(sample_count * 0.05))
    known_count = sample_count - unknowns_count

    base_count = known_count // disease_count
    remainder = known_count % disease_count

    rows: list[dict[str, Any]] = []
    distribution: dict[str, int] = defaultdict(int)

    for index, disease in enumerate(diseases):
        disease_samples = base_count + (1 if index < remainder else 0)

        for _ in range(disease_samples):
            age = _sample_age(
                rng=rng,
                age_mean=disease["age_mean"],
                age_stddev=disease["age_stddev"],
                age_min=disease["age_min"],
                age_max=disease["age_max"],
            )
            gender_float = rng.random()
            gender = _gender_to_label(gender_float)

            symptom_ids = _sample_symptoms(
                rng=rng,
                disease=disease,
                feature_symptom_ids=feature_symptom_ids,
            )
            primary_symptom_set = set(symptom_ids)

            has_comorbidity = rng.random() <= COMORBIDITY_RATE
            secondary_disease_code = None
            if has_comorbidity:
                other_diseases = [d for d in diseases if d["icd10_code"] != disease["icd10_code"]]
                if other_diseases:
                    secondary = other_diseases[rng.integers(0, len(other_diseases))]
                    merged = _add_comorbidity_symptoms(
                        rng, primary_symptom_set, secondary, feature_symptom_ids
                    )
                    primary_symptom_set = merged
                    secondary_disease_code = secondary["icd10_code"]

            noise_count = rng.poisson(lam=NOISE_LAMBDA)
            if noise_count > 0:
                non_selected = [
                    s for s in feature_symptom_ids
                    if s not in primary_symptom_set
                ]
                if non_selected:
                    noise_additions = rng.choice(
                        non_selected,
                        size=min(noise_count, len(non_selected)),
                        replace=False,
                    )
                    primary_symptom_set.update(int(s) for s in noise_additions)

            final_symptom_ids = sorted(primary_symptom_set)
            vital_signs = _sample_vital_signs(
                rng=rng,
                disease=disease,
                age=age,
                gender=gender,
                symptom_ids=final_symptom_ids,
            )
            clinical_note = _build_clinical_note(
                disease=disease,
                symptom_ids=final_symptom_ids,
                vital_signs=vital_signs,
                symptom_name_map=symptom_name_map,
            )

            rows.append(
                {
                    "icd10_code": disease["icd10_code"],
                    "disease_name": disease["disease_name"],
                    "age": age,
                    "gender": gender,
                    "symptom_ids": final_symptom_ids,
                    "temperature": vital_signs["temperature"],
                    "blood_pressure": vital_signs["blood_pressure"],
                    "heart_rate": vital_signs["heart_rate"],
                    "respiratory_rate": vital_signs["respiratory_rate"],
                    "weight": vital_signs["weight"],
                    "height": vital_signs["height"],
                    "clinical_notes": clinical_note,
                    "has_comorbidity": has_comorbidity,
                    "secondary_icd10_code": secondary_disease_code,
                }
            )
            distribution[disease["icd10_code"]] += 1

    for _ in range(unknowns_count):
        age = int(rng.integers(1, 90))
        gender_float = rng.random()
        gender = _gender_to_label(gender_float)

        ood_symptoms = _sample_ood_symptoms(rng, diseases, feature_symptom_ids)
        unknown_disease = {
            "disease_name": UNKNOWN_DISEASE_NAME,
            "category": "unknown",
        }
        unknown_vital_signs = _sample_vital_signs(
            rng=rng,
            disease=unknown_disease,
            age=age,
            gender=gender,
            symptom_ids=ood_symptoms,
        )
        unknown_note = _build_clinical_note(
            disease=unknown_disease,
            symptom_ids=ood_symptoms,
            vital_signs=unknown_vital_signs,
            symptom_name_map=symptom_name_map,
        )

        rows.append(
            {
                "icd10_code": UNKNOWN_ICD10,
                "disease_name": UNKNOWN_DISEASE_NAME,
                "age": age,
                "gender": gender,
                "symptom_ids": ood_symptoms,
                "temperature": unknown_vital_signs["temperature"],
                "blood_pressure": unknown_vital_signs["blood_pressure"],
                "heart_rate": unknown_vital_signs["heart_rate"],
                "respiratory_rate": unknown_vital_signs["respiratory_rate"],
                "weight": unknown_vital_signs["weight"],
                "height": unknown_vital_signs["height"],
                "clinical_notes": unknown_note,
                "has_comorbidity": False,
                "secondary_icd10_code": None,
            }
        )
        distribution[UNKNOWN_ICD10] += 1

    rng.shuffle(rows)

    dataset_summary = {
        "sample_count": len(rows),
        "random_seed": random_seed,
        "distribution": dict(sorted(distribution.items())),
        "disease_count": disease_count,
        "unknown_count": unknowns_count,
        "comorbidity_rate": COMORBIDITY_RATE,
        "noise_lambda": NOISE_LAMBDA,
        "incidental_symptom_rate": INCIDENTAL_SYMPTOM_RATE,
    }

    return rows, feature_symptom_ids, dataset_summary
