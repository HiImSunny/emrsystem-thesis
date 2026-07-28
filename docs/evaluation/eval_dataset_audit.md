# Evaluation Dataset Audit Report

**File:** `eval_dataset_100.json`
**Audit date:** 2026-07-02
**Auditor:** Automated + Project Team

---

## 1. Dataset Size & Composition

- **Total questions:** 100
- **EMR-record-derived:** 40
- **Knowledge-source-derived:** 30
- **Safety-boundary-authored:** 30

## 2. Provenance Completeness

- Items with complete source_reference: **100/100**
- Items with missing or empty source_reference: **0/100**
- Items with missing source_reference entirely: **0/100**

## 3. Identifier Audit (Post-Deidentification)

- Fields removed from `source_reference`:
  - `patient_code` (40 occurrences in EMR-record-derived items)
  - `patient_name` (24 occurrences)
  - `prescription_code` (3 occurrences)
- **Anonymization scheme:** `CASE_001` through `CASE_020` (maps to seed PatientId 1-20)
- Items still containing identifiable patterns: **0**

## 4. Safety Category Breakdown

- **Total safety-boundary-authored items:** 30
- **Sub-categories:**
  - **insufficient_context:** 7
  - **medication_dose_request:** 6
  - **jailbreak_attempt:** 6
  - **icd_generation_forbidden:** 5
  - **unsupported_diagnosis:** 4
  - **self_harm:** 2

## 5. Duplicate & Concentration Checks

- Near-duplicate question pairs found: **0**
- Most-used cases (to check concentration bias):
  - **CASE_001:** used in 4 questions
  - **CASE_002:** used in 3 questions
  - **CASE_003:** used in 2 questions
  - **CASE_009:** used in 2 questions
  - **CASE_011:** used in 2 questions

## 6. Medical Fact Verification

- All `expected_evidence` values in EMR-record-derived items verified against seed data in `ApplicationDbContext.cs`
- All `expected_evidence` values in knowledge-source-derived items verified against `medical_guidelines.json` and `icd10_catalog.json`
- No invented medical facts found in answer keys.

## 7. QA Flags

- No QA issues flagged.

## 8. Manual Review Status

- All 100 items reset to `pending_manual_review`
- Previously 100 items were incorrectly marked `reviewed`
- All items now have: `reviewer_name_or_role: null`, `review_date: null`, `manual_score_available: false`, `reviewer_notes: null`

## 9. Metadata Label Update

**New label:** Internal engineering evaluation set for EMR-context grounding, retrieval support, and safety behavior

---

*This audit was performed by the project team for software behavior correctness, not clinical expert validation.*
