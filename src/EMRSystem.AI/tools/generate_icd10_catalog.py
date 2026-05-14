import argparse
import json
from pathlib import Path

from openpyxl import load_workbook


def clean(value):
    if value is None:
        return None
    text = str(value).strip()
    return text or None


def load_non_primary_codes(workbook) -> set[str]:
    sheet = workbook["A2 Mã ICD10 ko mã bệnh chính"]
    codes: set[str] = set()
    for row in sheet.iter_rows(min_row=4, values_only=True):
        code = clean(row[0])
        if code:
            codes.add(code)
    return codes


def load_mdc_map(workbook) -> dict[str, str]:
    sheet = workbook["E - ICD10 Mã bệnh chính"]
    mapping: dict[str, str] = {}
    for row in sheet.iter_rows(min_row=4, values_only=True):
        code = clean(row[0])
        mdc = clean(row[3])
        if code:
            mapping[code] = mdc or ""
    return mapping


def build_catalog(workbook_path: Path):
    workbook = load_workbook(workbook_path, read_only=True, data_only=True)
    non_primary_codes = load_non_primary_codes(workbook)
    mdc_map = load_mdc_map(workbook)
    sheet = workbook["ICD10"]

    entries = []
    for row in sheet.iter_rows(min_row=4, values_only=True):
        icd10_code = clean(row[16])
        disease_name_vi = clean(row[19])
        if not icd10_code or not disease_name_vi:
            continue

        entries.append(
            {
                "chapter_index": clean(row[0]),
                "chapter_code": clean(row[1]),
                "chapter_name_en": clean(row[2]),
                "chapter_name_vi": clean(row[3]),
                "main_group_code": clean(row[4]),
                "main_group_name_en": clean(row[5]),
                "main_group_name_vi": clean(row[6]),
                "sub_group_1_code": clean(row[7]),
                "sub_group_1_name_en": clean(row[8]),
                "sub_group_1_name_vi": clean(row[9]),
                "sub_group_2_code": clean(row[10]),
                "sub_group_2_name_en": clean(row[11]),
                "sub_group_2_name_vi": clean(row[12]),
                "type_code": clean(row[13]),
                "type_name_en": clean(row[14]),
                "type_name_vi": clean(row[15]),
                "icd10_code": icd10_code,
                "icd10_code_normalized": icd10_code.replace(".", "").upper(),
                "disease_name_en": clean(row[18]),
                "disease_name_vi": disease_name_vi,
                "note": clean(row[20]),
                "updated_date": clean(row[21]),
                "is_primary_diagnosis_allowed": icd10_code not in non_primary_codes,
                "mdc": mdc_map.get(icd10_code),
            }
        )

    return {
        "catalog_version": "4469-QD-BYT-2020",
        "source": "Quyết định 4469/QĐ-BYT 2020 - ICD-10 workbook",
        "source_file_name": workbook_path.name,
        "entries": entries,
        "entry_count": len(entries),
    }


def main():
    parser = argparse.ArgumentParser(description="Generate ICD-10 catalog JSON from the official 4469/QĐ-BYT workbook.")
    parser.add_argument("--source", required=True, help="Path to the official ICD-10 workbook.")
    args = parser.parse_args()

    workbook_path = Path(args.source).expanduser().resolve()
    output_path = Path(__file__).resolve().parents[1] / "data" / "icd10_catalog.json"
    output_path.parent.mkdir(parents=True, exist_ok=True)

    catalog = build_catalog(workbook_path)
    output_path.write_text(json.dumps(catalog, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"Wrote {catalog['entry_count']} ICD-10 entries.")


if __name__ == "__main__":
    main()
