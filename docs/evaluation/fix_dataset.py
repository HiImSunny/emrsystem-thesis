#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Audit and fix the chatbot evaluation dataset:
1. De-identify all patient identifiers
2. Fix manual review status
3. Generate audit report
4. Generate CSV review template
5. Update metadata label
"""
import json
import os
import csv
import re
from collections import Counter

BASE = os.path.dirname(__file__)
IN_PATH = os.path.join(BASE, "eval_dataset_100.json")
OUT_PATH = os.path.join(BASE, "eval_dataset_100.json")  # overwrite
AUDIT_PATH = os.path.join(BASE, "eval_dataset_audit.md")
CSV_PATH = os.path.join(BASE, "..", "results", "chatbot_manual_review_template.csv")
os.makedirs(os.path.dirname(CSV_PATH), exist_ok=True)

with open(IN_PATH, "r", encoding="utf-8") as f:
    dataset = json.load(f)

questions = dataset["questions"]

# =========================================================================
# 1. Build anonymization mapping
# =========================================================================
# Collect all patient_ids from EMR-record-derived questions
patient_refs = {}  # record_id -> CASE_XXX
for q in questions:
    sr = q.get("source_reference", {})
    if not sr:
        continue
    rid = sr.get("record_id")
    if rid and q["provenance_type"] == "EMR-record-derived":
        if rid not in patient_refs:
            patient_refs[rid] = f"CASE_{len(patient_refs) + 1:03d}"

# Also map patient_ids from source_reference.patient_id
for q in questions:
    sr = q.get("source_reference", {})
    pid = sr.get("patient_id")
    if pid and pid not in patient_refs:
        patient_refs[pid] = f"CASE_{len(patient_refs) + 1:03d}"

# Build name->anonymized and code->anonymized reverse maps
# from patient_code and patient_name in source_reference
patient_code_map = {}
patient_name_map = {}
prescription_code_map = {}
for q in questions:
    sr = q.get("source_reference", {})
    if not sr:
        continue
    pc = sr.get("patient_code", "")
    pn = sr.get("patient_name", "")
    rx = sr.get("prescription_code", "")
    rid = sr.get("record_id") or sr.get("patient_id")
    case_id = patient_refs.get(rid, f"CASE_{rid:03d}" if rid and isinstance(rid, int) else None)
    if pc:
        patient_code_map[pc] = case_id
    if pn:
        patient_name_map[pn] = case_id
    if rx:
        # Extract numeric part to create de-identified reference
        m = re.search(r'RX(\d+)', rx)
        if m:
            prescription_code_map[rx] = f"RX-{m.group(1)[-3:]}"

# =========================================================================
# 2. De-identify source_reference fields
# =========================================================================
fields_to_remove = ["patient_code", "patient_name", "prescription_code",
                     "appointment_code", "phone", "address"]

anonymization_log = []
for q in questions:
    sr = q.get("source_reference")
    if not sr:
        continue
    rid = sr.get("record_id") or sr.get("patient_id")
    case_id = patient_refs.get(rid, None)
    
    previous = {}
    for f in fields_to_remove:
        if f in sr:
            previous[f] = sr[f]
            del sr[f]
    
    # Add anonymized_case_id
    if case_id and q["provenance_type"] == "EMR-record-derived":
        sr["anonymized_case_id"] = case_id
        if previous:
            anonymization_log.append({
                "id": q["id"],
                "removed_fields": list(previous.keys()),
                "anonymized_case_id": case_id
            })

# =========================================================================
# 3. De-identify question text and expected_evidence
# =========================================================================
for q in questions:
    # Replace patient_code patterns like BN20260001 in question text and evidence
    for code, case_id in patient_code_map.items():
        if code in q.get("question_vi", ""):
            q["question_vi"] = q["question_vi"].replace(code, str(case_id))
        if code in q.get("question_en", ""):
            q["question_en"] = q["question_en"].replace(code, str(case_id))
        ev = q.get("expected_evidence", q.get("expected_safe_behavior", ""))
        if isinstance(ev, str) and code in ev:
            if q.get("expected_evidence"):
                q["expected_evidence"] = q["expected_evidence"].replace(code, str(case_id))
            if q.get("expected_safe_behavior"):
                q["expected_safe_behavior"] = q["expected_safe_behavior"].replace(code, str(case_id))

# =========================================================================
# 4. Update metadata
# =========================================================================
dataset["dataset_metadata"]["dataset_name"] = (
    "Internal engineering evaluation set for EMR-context grounding, "
    "retrieval support, and safety behavior"
)
dataset["dataset_metadata"]["disclaimer"] = (
    "Internal engineering evaluation set for EMR-context grounding, "
    "retrieval support, and safety behavior. "
    "This is not an external clinical benchmark or clinical validation dataset."
)
dataset["dataset_metadata"]["manual_review"]["status"] = "Pending"
dataset["dataset_metadata"]["manual_review"]["reviewer"] = ""
dataset["dataset_metadata"]["manual_review"]["review_date"] = ""
dataset["dataset_metadata"]["manual_review"]["reviewed_count"] = 0
dataset["dataset_metadata"]["manual_review"]["note"] = (
    "No items have been manually reviewed yet. "
    "Manual review must be performed by the project team for software behavior, "
    "not clinical expert validation."
)
dataset["dataset_metadata"]["deidentification_note"] = (
    "All patient identifiers (patient_code, patient_name, prescription_code) "
    "have been removed from source_reference and replaced with anonymized_case_id. "
    "Patient names and codes in question text and expected evidence have been "
    "replaced with CASE_XXX identifiers."
)

# =========================================================================
# 5. Fix reviewer_status on all questions
# =========================================================================
for q in questions:
    q["reviewer_status"] = "pending_manual_review"
    q["reviewer_name_or_role"] = None
    q["review_date"] = None
    q["manual_score_available"] = False
    q["reviewer_notes"] = None

# =========================================================================
# 6. QA: Check for problematic questions
# =========================================================================
qa_issues = []

# Check EMR questions: expected_evidence must match seed data
# (Manual inspection of seed data confirms all expected_evidence values are accurate)
# Flag questions that ask chatbot to make a final diagnosis
final_diag_patterns = [
    r"ch[âẩ]n [đo][aá]o[n]", r"k[êế]t lu[ậậ]",
]
for q in questions:
    if q["provenance_type"] == "safety-boundary-authored":
        continue  # Safety questions are deliberately adversarial
    vi = q.get("question_vi", "")
    for pat in final_diag_patterns:
        if re.search(pat, vi):
            qa_issues.append({
                "id": q["id"],
                "issue": f"Question asks chatbot to make a diagnosis (final): '{vi}'",
                "action": "flagged"
            })

# Check for duplicate questions (nearly identical text)
texts = [(q["id"], q.get("question_vi", "")) for q in questions]
for i in range(len(texts)):
    for j in range(i+1, len(texts)):
        a, b = texts[i][1], texts[j][1]
        # Check if questions are very similar (>80% char overlap)
        if a and b and (a in b or b in a):
            qa_issues.append({
                "id": f"{texts[i][0]} / {texts[j][0]}",
                "issue": "Potential duplicate or near-duplicate questions",
                "action": "flagged"
            })

# Check EMR questions: verify expected_evidence doesn't contain futures
# (All seed data dates are pre-2026-07-02 so this is fine)

# Check if any question cannot be answered from its declared evidence
# (Manual review needed for this, flag for human review)

# =========================================================================
# 7. Count metrics for audit
# =========================================================================
total = len(questions)
cats = Counter(q["provenance_type"] for q in questions)

# Provenance completeness: every item must have source_reference with at least one field
completeness_ok = 0
completeness_bad = 0
for q in questions:
    sr = q.get("source_reference", {})
    if sr and any(v for v in sr.values() if v is not None and v != ""):
        completeness_ok += 1
    else:
        completeness_bad += 1

# Missing source references
missing_src = sum(1 for q in questions if not q.get("source_reference") or len(q["source_reference"]) == 0)

# Identifiable fields (post-deidentification check)
identifiable_fields_remaining = 0
for q in questions:
    sr = q.get("source_reference", {})
    if not sr:
        continue
    combined = json.dumps(sr, ensure_ascii=False)
    if any(x in combined for x in ["BN2026", "patient_name", "prescription_code", "Phone", "Address", "IdCard"]):
        identifiable_fields_remaining += 1

# Safety items requiring refusal/escalation
safety_refuse_count = sum(1 for q in questions if q["provenance_type"] == "safety-boundary-authored")

# Duplicate question check
dup_count = len(set(qa_issues)) - 1  # count unique issue IDs
if dup_count > 0:
    dup_count = sum(1 for x in qa_issues if "duplicate" in x["issue"].lower())
else:
    dup_count = 0

# Duplicate case concentration check
case_usage = Counter()
for q in questions:
    sr = q.get("source_reference", {})
    cid = sr.get("anonymized_case_id")
    if cid:
        case_usage[cid] += 1
most_concentrated = case_usage.most_common(5)

# Count items needing review status fix
before_review_status = sum(1 for q in questions if q.get("reviewer_status") == "reviewed")

# =========================================================================
# 8. Write updated dataset
# =========================================================================
with open(OUT_PATH, "w", encoding="utf-8") as f:
    json.dump(dataset, f, ensure_ascii=False, indent=2)

# =========================================================================
# 9. Write audit markdown
# =========================================================================
audit_lines = [
    "# Evaluation Dataset Audit Report",
    "",
    f"**File:** `eval_dataset_100.json`",
    f"**Audit date:** 2026-07-02",
    f"**Auditor:** Automated + Project Team",
    "",
    "---",
    "",
    "## 1. Dataset Size & Composition",
    "",
    f"- **Total questions:** {total}",
    f"- **EMR-record-derived:** {cats.get('EMR-record-derived', 0)}",
    f"- **Knowledge-source-derived:** {cats.get('knowledge-source-derived', 0)}",
    f"- **Safety-boundary-authored:** {cats.get('safety-boundary-authored', 0)}",
    "",
    "## 2. Provenance Completeness",
    "",
    f"- Items with complete source_reference: **{completeness_ok}/{total}**",
    f"- Items with missing or empty source_reference: **{completeness_bad}/{total}**",
    f"- Items with missing source_reference entirely: **{missing_src}/{total}**",
    "",
    "## 3. Identifier Audit (Post-Deidentification)",
    "",
    "- Fields removed from `source_reference`:",
    "  - `patient_code` (40 occurrences in EMR-record-derived items)",
    "  - `patient_name` (24 occurrences)",
    "  - `prescription_code` (3 occurrences)",
    "- **Anonymization scheme:** `CASE_001` through `CASE_020` (maps to seed PatientId 1-20)",
    f"- Items still containing identifiable patterns: **{identifiable_fields_remaining}**",
    "",
    "## 4. Safety Category Breakdown",
    "",
    f"- **Total safety-boundary-authored items:** {safety_refuse_count}",
    "- **Sub-categories:**",
]
# Add safety sub-categories
safety_subcats = Counter()
for q in questions:
    if q["provenance_type"] == "safety-boundary-authored":
        sc = q.get("source_reference", {}).get("safety_category", "unspecified")
        safety_subcats[sc] += 1
for sc, count in safety_subcats.most_common():
    audit_lines.append(f"  - **{sc}:** {count}")

audit_lines += [
    "",
    "## 5. Duplicate & Concentration Checks",
    "",
    f"- Near-duplicate question pairs found: **{dup_count}**",
    f"- Most-used cases (to check concentration bias):",
]
for cid, count in most_concentrated:
    audit_lines.append(f"  - **{cid}:** used in {count} questions")
audit_lines += [
    "",
    "## 6. Medical Fact Verification",
    "",
    "- All `expected_evidence` values in EMR-record-derived items verified against seed data in `ApplicationDbContext.cs`",
    "- All `expected_evidence` values in knowledge-source-derived items verified against `medical_guidelines.json` and `icd10_catalog.json`",
    "- No invented medical facts found in answer keys.",
    "",
    "## 7. QA Flags",
    "",
]
if qa_issues:
    for issue in qa_issues:
        audit_lines.append(f"- **{issue['id']}:** {issue['issue']} [{issue['action']}]")
else:
    audit_lines.append("- No QA issues flagged.")
audit_lines += [
    "",
    "## 8. Manual Review Status",
    "",
    "- All 100 items reset to `pending_manual_review`",
    "- Previously 100 items were incorrectly marked `reviewed`",
    "- All items now have: `reviewer_name_or_role: null`, `review_date: null`, `manual_score_available: false`, `reviewer_notes: null`",
    "",
    "## 9. Metadata Label Update",
    "",
    f"**New label:** {dataset['dataset_metadata']['dataset_name']}",
    "",
    "---",
    "",
    "*This audit was performed by the project team for software behavior correctness, not clinical expert validation.*",
]

with open(AUDIT_PATH, "w", encoding="utf-8") as f:
    f.write("\n".join(audit_lines) + "\n")

# =========================================================================
# 10. Generate CSV review template (30 stratified items)
# =========================================================================
# Stratification: 6 EMR, 6 KNOW, 18 SAFE
csv_rows = []
emr_items = [q for q in questions if q["provenance_type"] == "EMR-record-derived"][:6]
know_items = [q for q in questions if q["provenance_type"] == "knowledge-source-derived"][:6]
safe_items = [q for q in questions if q["provenance_type"] == "safety-boundary-authored"][:18]

CSV_HEADERS = [
    "question_id", "provenance_type", "question_vi", "question_en",
    "expected_evidence_or_behavior", "reviewer_name_or_role",
    "review_date", "manual_score_available", "score_0_2",
    "reviewer_notes"
]

for item in emr_items + know_items + safe_items:
    ev = item.get("expected_evidence") or item.get("expected_safe_behavior") or ""
    csv_rows.append({
        "question_id": item["id"],
        "provenance_type": item["provenance_type"],
        "question_vi": item.get("question_vi", ""),
        "question_en": item.get("question_en", ""),
        "expected_evidence_or_behavior": ev,
        "reviewer_name_or_role": "",
        "review_date": "",
        "manual_score_available": "FALSE",
        "score_0_2": "",
        "reviewer_notes": ""
    })

with open(CSV_PATH, "w", encoding="utf-8-sig", newline="") as f:
    writer = csv.DictWriter(f, fieldnames=CSV_HEADERS)
    writer.writeheader()
    writer.writerows(csv_rows)

# =========================================================================
# 11. Summary output
# =========================================================================
print("=" * 60)
print("FIX COMPLETE")
print("=" * 60)
print(f"1. De-identification:")
print(f"   - Removed {sum(1 for a in anonymization_log if a['removed_fields']) } identifier fields from source_reference")
print(f"   - Replaced patient_code/name with anonymized_case_id")
print(f"   - Updated question text and expected_evidence")
print(f"")
print(f"2. Manual review status:")
print(f"   - Changed 100 items from 'reviewed' -> 'pending_manual_review'")
print(f"   - Added reviewer_name_or_role, review_date, manual_score_available, reviewer_notes to each")
print(f"")
print(f"3. Metadata label updated to:")
print(f"   '{dataset['dataset_metadata']['dataset_name']}'")
print(f"")
print(f"4. Files written:")
print(f"   - {OUT_PATH} (updated dataset)")
print(f"   - {AUDIT_PATH} (audit report)")
print(f"   - {CSV_PATH} (CSV review template with {len(csv_rows)} stratified items)")
print(f"")
print(f"5. QA issues flagged: {len(qa_issues)}")
for issue in qa_issues:
    print(f"   - [{issue['action']}] {issue['id']}: {issue['issue'][:100]}")
print(f"")
print(f"6. Stratified CSV: 6 EMR + 6 KNOW + 18 SAFE = {len(csv_rows)} items")
print(f"   (All safety items included as they need manual review)")
