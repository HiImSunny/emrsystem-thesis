# Clinical Routing Post-Fix Case Validation

**Date:** 2026-07-02
**Record ID:** 616
**Model:** ViHealthBERT fine-tuned 15-group classifier
**Tokenizer:** `demdecuong/vihealthbert-base-syllable` (syllable-level)
**Hardware:** CPU inference
**Deployed service:** `ClinicalRoutingService.predict()` (exact code path, no mock)

---

## Case Evidence (from medical record 616)

| Field | Value |
|---|---|
| Chief complaint | "Dau bung vung ho chau phai 2 ngay" |
| Symptoms | Buon non, Chan an, Dau bung duoi, Sot nhe |
| Clinical note | "Bach cau 13.500/mm3 (bach cau trung tinh 82%). Sieu am bung: ruot thua to, duong kinh 9mm, thanh day, ep khong xep." |
| Temperature | 38.2 do C |
| Blood pressure | 118/76 |
| Heart rate | 96 l/p |
| Respiratory rate | 20 l/p |
| HPI | (blank) |
| Physical exam | (blank) |

---

## Inference Results (Real, Not Estimated)

### Variant A_raw_old — Pre-fix raw format
```
Text: "Dau bung vung ho chau phai 2 ngay. Buon non. Chan an. Dau bung duoi. Sot nhe"
Tokens: 27/128
```
| Rank | Group | Probability |
|---|---|---|
| #1 | Trieu chung | 0.1497 |
| #2 | Tam than | 0.1175 |
| #3 | Tim mach | 0.1148 |

**Result:** `show_suggestion=false`, confidence_level=low, confidence=0.1497

---

### Variant B_complaint — Complaint only
```
Text: "Dau bung vung ho chau phai 2 ngay"
Tokens: 11/128
```
| Rank | Group | Probability |
|---|---|---|
| #1 | Trieu chung | 0.3946 |
| #2 | Tam than | 0.1628 |
| #3 | Da lieu | 0.0659 |

**Result:** `show_suggestion=false`, confidence_level=low, confidence=0.3946

---

### Variant C_symptoms — Symptom tags only
```
Text: "Buon non, Chan an, Dau bung duoi, Sot nhe"
Tokens: 18/128
```
| Rank | Group | Probability |
|---|---|---|
| #1 | Tim mach | 0.2258 |
| #2 | Tieu hoa | 0.1980 |
| #3 | Khac | 0.0976 |

**Result:** `show_suggestion=false`, confidence_level=low, confidence=0.2258

---

### Variant D_plus_note — Post-fix: complaint + symptoms + clinical note (no vitals)
```
Text: "Ly do kham: Dau bung vung ho chau phai 2 ngay. Trieu chung: Buon non, Chan an, Dau bung duoi, Sot nhe. Ghi chu lam sang: Bach cau 13.500/mm3 (bach cau trung tinh 82%). Sieu am bung: ruot thua to, duong kinh 9mm, thanh day, ep khong xep."
Tokens: 83/128
```
| Rank | Group | Probability |
|---|---|---|
| #1 | Trieu chung | 0.1908 |
| #2 | Tieu hoa | 0.1250 |
| #3 | Co xuong khop | 0.1210 |

**Result:** `show_suggestion=false`, confidence_level=low, confidence=0.1908

---

### Variant E_full — Full post-fix clinical_text (all available fields)
```
Text: "Ly do kham: Dau bung vung ho chau phai 2 ngay. Trieu chung: Buon non, Chan an, Dau bung duoi, Sot nhe. Ghi chu lam sang: Bach cau 13.500/mm3 (bach cau trung tinh 82%). Sieu am bung: ruot thua to, duong kinh 9mm, thanh day, ep khong xep. Sinh hieu: Nhiet do 38.2 do C, Huyet ap 118/76, Nhip tim 96 l/p, Nhip tho 20 l/p"
Tokens: 121/128
```
| Rank | Group | Probability |
|---|---|---|
| #1 | Trieu chung | 0.1509 |
| #2 | Tieu hoa | 0.1199 |
| #3 | Co xuong khop | 0.1058 |

**Result:** `show_suggestion=false`, confidence_level=low, confidence=0.1509

---

### Variant E_full_256 — Full text, max_length=256
Same input as E_full. Token count 121/256 (no truncation at 128).

| Rank | Group | Probability |
|---|---|---|
| #1 | Trieu chung | 0.1509 |
| #2 | Tieu hoa | 0.1199 |
| #3 | Co xuong khop | 0.1058 |

**Result:** Identical to E_full. max_length=128 does not truncate this input (121 tokens fit).

---

## Key Findings

### 1. "Tieu hoa" is consistently #2, never above 0.20
Across all variants that include the clinical note (D, E), "Tieu hoa" ranks #2 with probability ~0.12-0.20. It never reaches the #1 position and never crosses the 0.70 threshold.

### 2. Model predicts "Trieu chung" for complaint-driven inputs
Variants A (raw), B (complaint only), D (with note), and E (full) all output "Trieu chung" as #1. This is consistent: the model sees abdominal pain + nausea + fever and maps it to a generic symptom cluster.

### 3. Model training quality is the constraint, not input format
The model has `test_acc=0.3878, test_f1=0.3602` (from `config.json`). With only 39% accuracy on its own test set, the 15-group classifier struggles to distinguish "Tieu hoa" from "Trieu chung" even for clear clinical presentations.

### 4. The fix is correct; the model is simply not strong enough
The server-side fix (structured Vietnamese labels, inclusion of clinical notes and vitals) is technically correct and gives the model the best possible input. However, the deployed ViHealthBERT routing classifier, trained on 11,448 ViMedical Q&A pairs (short questions, not clinical narratives), does not have sufficient discriminative power for this case.

### 5. Truncation is not the issue
max_length=256 produces identical results to max_length=128. The full clinical text (318 chars, 121 tokens) fits within the 128-token window.

---

## Input Format Comparison

| | Before fix | After fix |
|---|---|---|
| Fields used | complaint + symptom names | complaint + symptoms + clinical note + vitals |
| Labeled format | No | Yes (structured Vietnamese labels) |
| Max confidence achieved | 0.1497 (variant A_raw_old) | 0.1509 (variant E_full) |
| Top group | Trieu chung | Trieu chung |
| Tieu hoa confidence | Not ranked in top-3 | 0.1199 (#2) |

While the post-fix format does bring "Tieu hoa" into the top 3 (pre-fix it wasn't ranked), the absolute confidence remains far below the 0.70 threshold.

---

## Recommendations

1. **Model retraining needed** — The classifier needs to be retrained on clinical narrative data (structured admission notes, not Q&A pairs) to meaningfully distinguish symptom groups.
2. **Consider a simpler ensemble approach** — A keyword/rule-based layer combined with the current classifier could lift "Tieu hoa" cases above threshold.
3. **Lower threshold temporary workaround** — If routing suggestions are desired while the model is weak, the threshold could be lowered from 0.70 to 0.40 temporarily, but this would produce many false positives.
4. **The UI correctly shows the low-confidence fallback** — The current behavior (displaying "Chua du du tin cay de dua ra goi y phan luong") is the correct and honest response given model quality.

---

## API Flow Verification

The server-side fix is confirmed working:
- `GET /api/medical-records/{id}/clinical-routing` now constructs full `clinical_text` with all available DB fields
- The log shows `clinical_text_len=318, fields=complaint,symptoms,notes,vitals`
- The debug logs at `MedicalRecordService.cs:667-675` and `MedicalRecordService.cs:689-692` fire correctly
- The null-guard at `Index.cshtml:1567` prevents JS crash when routing card is not rendered
