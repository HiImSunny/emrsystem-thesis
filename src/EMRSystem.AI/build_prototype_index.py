"""Build and save prototype ICD index from ViMedical data.

Usage:
    python build_prototype_index.py
    python build_prototype_index.py --output data/prototype_index.json

Output:
    data/prototype_index.json  : { prototypes, icd_codes, prototype_sizes, ... }
"""
from __future__ import annotations

import argparse
import json
import re
import time
from collections import defaultdict
from pathlib import Path

import numpy as np

from services.prototype_retriever import PrototypeICDRetriever
from services.icd10_retriever import ICD10Retriever


def normalize(s: str) -> str:
    s = s.lower().strip().replace("-", " ")
    s = re.sub(r"[^a-z0-9\sàáảãạâầấẩẫậăằắẳẵặèéẻẽẹêềếểễệđìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ]", " ", s)
    s = re.sub(r"\s+", " ", s).strip()
    return s


HARDCODED_ICD = {
    "alzheimer": "G30.9", "buồng trứng đa nang": "E28.2",
    "bệnh parkinson": "G20", "bệnh sốt xuất huyết": "A90",
    "bệnh tăng huyết áp": "I10", "bệnh tiểu đường": "E11.9",
    "suy tim": "I50.9", "tăng huyết áp": "I10", "trầm cảm": "F32.9",
    "viêm phổi": "J15.9", "sốt xuất huyết": "A90", "mất ngủ": "G47.0",
    "bệnh tim": "I51.9", "tai biến mạch máu não": "I64",
    "thoái hóa cột sống": "M48.9", "loãng xương": "M81.9",
    "bệnh crohn": "K50.9", "viêm họng": "J02.9", "lao": "A15.9",
    "viêm gan b": "B18.1", "hen suyễn": "J45.9", "bệnh basedow": "E05.0",
    "bệnh gout": "M10.0", "bệnh bạch hầu": "A36.9",
}


def build_code_map(ret: ICD10Retriever) -> dict[str, str]:
    code_map: dict[str, str] = {}
    for entry in ret.catalog_entries:
        code = entry.get("icd10_code", "") or ""
        vi = entry.get("disease_name_vi", "") or ""
        en = entry.get("disease_name_en", "") or ""
        for name in [vi, en]:
            if name and name.strip():
                clean = re.sub(r"\(.*?\)", "", name).strip().lower()
                code_map[clean] = code
        if " - " in vi:
            short = vi.split(" - ")[0].strip().lower()
            if short not in code_map:
                code_map[short] = code
    for k, v in HARDCODED_ICD.items():
        code_map[k.strip().lower()] = v
    return code_map


def disease_to_icd(disease_name: str, code_map: dict[str, str]) -> str | None:
    nd = normalize(disease_name)
    nd_no_prefix = re.sub(r"^bệnh\s+", "", nd)
    for name in [nd, nd_no_prefix, disease_name.strip().lower()]:
        if name in code_map:
            return code_map[name]
    for key, code in code_map.items():
        if nd in key or key in nd or (nd_no_prefix and (nd_no_prefix in key or key in nd_no_prefix)):
            return code
    tokens_nd = set(nd.split())
    best_code, best_score = None, 0
    for key, code in code_map.items():
        tokens_key = set(key.split())
        overlap = len(tokens_nd & tokens_key)
        total = len(tokens_nd | tokens_key)
        score = overlap / total if total > 0 else 0
        if score > best_score:
            best_score = score
            best_code = code
    return best_code if best_score >= 0.3 else None


def main():
    parser = argparse.ArgumentParser(description="Build prototype ICD index from ViMedical")
    parser.add_argument("--output", default="data/prototype_index.json", help="Output path")
    parser.add_argument("--model", default="demdecuong/vihealthbert-base-syllable", help="ViHealthBERT model")
    args = parser.parse_args()

    base = Path(__file__).resolve().parent
    output_path = base / args.output
    output_path.parent.mkdir(parents=True, exist_ok=True)

    # Load ICD retriever for code map
    print("Loading ICD catalog...")
    icd_ret = ICD10Retriever.load(
        str(base / "data" / "icd10_embeddings.npy"),
        str(base / "data" / "icd10_index.json"),
        model_name=args.model,
    )
    code_map = build_code_map(icd_ret)
    print(f"  Code map entries: {len(code_map)}")

    # Load ViMedical data
    with open(base / "data" / "vimedical.jsonl", "r", encoding="utf-8") as f:
        vimedical_all = [json.loads(l.strip()) for l in f]
    full_q_to_disease = {d["question"].strip(): d["disease"] for d in vimedical_all}

    # Load train split
    with open(base / "data" / "vimedical_train.jsonl", "r", encoding="utf-8") as f:
        train_raw = [json.loads(l.strip()) for l in f]

    # Only keep train questions that exist in vimedical.jsonl
    all_data = []
    for d in train_raw:
        q = d["question"].strip()
        disease = full_q_to_disease.get(q)
        if disease:
            all_data.append({"question": q, "disease": disease, "group": d.get("group", "")})
    print(f"  Train entries: {len(all_data)}")

    # Build disease -> ICD map
    unique_diseases = sorted(set(d["disease"] for d in all_data))
    disease_questions = defaultdict(list)
    for d in all_data:
        disease_questions[d["disease"]].append(d["question"])

    disease_to_icd_map = {}
    for disease in unique_diseases:
        icd = disease_to_icd(disease, code_map)
        if icd:
            disease_to_icd_map[disease] = icd
    print(f"  Diseases mapped to ICD: {len(disease_to_icd_map)}/{len(unique_diseases)}")

    # Encode all questions
    print("Encoding train questions with ViHealthBERT...")
    proto_ret = PrototypeICDRetriever(model_name=args.model)
    all_questions = list(set(d["question"] for d in all_data))
    t0 = time.time()
    all_embs = proto_ret.encode_batch(all_questions, batch_size=256)
    q_to_emb = dict(zip(all_questions, all_embs))
    print(f"  {len(all_questions)} train questions in {time.time()-t0:.1f}s")

    # Build prototypes
    print("Building ICD prototypes...")
    icd_embeddings: dict[str, list[np.ndarray]] = defaultdict(list)
    for d in all_data:
        disease = d["disease"]
        question = d["question"]
        icd = disease_to_icd_map.get(disease)
        if icd and question in q_to_emb:
            icd_embeddings[icd].append(q_to_emb[question])

    icd_codes = sorted(icd_embeddings.keys())
    prototypes = []
    prototype_sizes = []
    for icd in icd_codes:
        embs = icd_embeddings[icd]
        prototype_sizes.append(len(embs))
        centroid = np.mean(embs, axis=0)
        norm = np.linalg.norm(centroid)
        centroid = centroid / norm if norm > 0 else centroid
        prototypes.append(centroid.tolist())

    # Save
    index_data = {
        "prototypes": prototypes,
        "icd_codes": icd_codes,
        "prototype_sizes": prototype_sizes,
        "model_name": args.model,
        "dim": 768,
        "n_codes": len(icd_codes),
        "n_questions": len(all_questions),
    }
    output_path.write_text(json.dumps(index_data, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"\nPrototype index saved to {output_path}")
    print(f"  ICD codes: {len(icd_codes)}")
    print(f"  Avg prototype size: {np.mean(prototype_sizes):.1f} questions")
    print(f"  Dim: {len(prototypes[0]) if prototypes else 0}")


if __name__ == "__main__":
    main()
