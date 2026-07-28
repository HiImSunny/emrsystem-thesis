"""Generate a ZIP file containing clinical cases as text files.

This is the standard format required by Tab 1 (Tạo Câu Hỏi) of the E-Mini Framework.
It reads the 300 clinical cases from data/test_cases_300.json, formats them as 
Vietnamese clinical narratives, and packages them into results/emr_cases_dataset.zip.
"""

import json
import os
import sys
import shutil
import tempfile
from pathlib import Path

if sys.platform == "win32":
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")

# Paths
BASE_DIR = Path(__file__).resolve().parent.parent
CASES_JSON_PATH = BASE_DIR / "src" / "EMRSystem.AI" / "data" / "test_cases_300.json"
OUTPUT_ZIP_DIR = BASE_DIR / "results"
OUTPUT_ZIP_PATH = OUTPUT_ZIP_DIR / "emr_cases_dataset"  # .zip extension added by shutil


def format_case_to_text(case: dict) -> str:
    """Format a clinical case dict into a Vietnamese clinical narrative string."""
    case_id = case.get("case_id", "Unknown")
    icd = case.get("icd10_code", "")
    disease = case.get("disease_name", "")
    specialty = case.get("specialty", "")
    cc = case.get("chief_complaint", "")

    symptoms_list = case.get("symptoms", [])
    symptoms = ", ".join(symptoms_list) if isinstance(symptoms_list, list) else str(symptoms_list)

    vitals_dict = case.get("vitals", {})
    vitals_parts = []
    if isinstance(vitals_dict, dict):
        for k, v in vitals_dict.items():
            if v is not None:
                vitals_parts.append(f"{k}: {v}")
    vitals = ", ".join(vitals_parts)

    hpi = case.get("history_of_present_illness", "")
    pe = case.get("physical_examination", "")

    expected_diags = ", ".join(case.get("expected_diagnoses", []))
    expected_tests = ", ".join(case.get("expected_tests", []))

    text = f"""=== HỒ SƠ BỆNH ÁN CHI TIẾT: CASE_{case_id:03d} ===
Chuyên khoa: {specialty}
Chẩn đoán chính (ICD-10): {icd} - {disease}

1. LÝ DO KHÁM (CHIEF COMPLAINT):
{cc}

2. TRIỆU CHỨNG LÂM SÀNG (SYMPTOMS):
{symptoms}

3. CHỈ SỐ SINH HIỆU (VITALS):
{vitals}

4. BỆNH SỬ (HISTORY OF PRESENT ILLNESS):
{hpi}

5. KHÁM THỰC THỂ (PHYSICAL EXAMINATION):
{pe}

6. CHẨN ĐOÁN XÁC ĐỊNH & PHÂN BIỆT ĐỀ XUẤT:
{expected_diags}

7. XÉT NGHIỆM ĐỀ XUẤT (RECOMMENDED TESTS):
{expected_tests}
"""
    return text.strip()


def main():
    print("=" * 65)
    print("  E-Mini Framework — EMR Case Packager")
    print("=" * 65)

    if not CASES_JSON_PATH.exists():
        print(f"Error: Could not find clinical cases file at: {CASES_JSON_PATH}")
        return

    # Create output dir
    OUTPUT_ZIP_DIR.mkdir(parents=True, exist_ok=True)

    print(f"Reading clinical cases from: {CASES_JSON_PATH.name}...")
    with open(CASES_JSON_PATH, "r", encoding="utf-8") as f:
        cases = json.load(f)

    print(f"Loaded {len(cases)} clinical cases.")

    # Create temp directory
    with tempfile.TemporaryDirectory() as temp_dir:
        temp_path = Path(temp_dir)
        cases_folder = temp_path / "emr_cases"
        cases_folder.mkdir()

        print("Formatting and writing clinical text files...")
        for case in cases:
            case_id = case.get("case_id", 0)
            text_content = format_case_to_text(case)

            filename = f"case_{case_id:03d}.txt"
            file_path = cases_folder / filename

            with open(file_path, "w", encoding="utf-8") as f_out:
                f_out.write(text_content)

        # Compress into zip
        print(f"Zipping clinical cases into: {OUTPUT_ZIP_PATH}.zip...")
        shutil.make_archive(str(OUTPUT_ZIP_PATH), "zip", cases_folder)

    zip_file = Path(f"{OUTPUT_ZIP_PATH}.zip")
    if zip_file.exists():
        size_mb = zip_file.stat().st_size / (1024 * 1024)
        print(f"SUCCESS: Packaged {len(cases)} cases into ZIP.")
        print(f"ZIP path: {zip_file}")
        print(f"Size: {size_mb:.2f} MB")
        print("\n👉 Upload this ZIP file to Tab 1 (Tạo Câu Hỏi) in E-Mini Framework.")
    else:
        print("Error: ZIP packaging failed.")
    print("=" * 65)


if __name__ == "__main__":
    main()
