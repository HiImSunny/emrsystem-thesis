# Clinical Routing Hybrid Fallback — Implementation Report

**Date:** 2026-07-02
**Status:** Deployed, tested, honest results reported

---

## Architecture

```
GET /api/medical-records/{id}/clinical-routing
    │
    ├─ Step 1: ViHealthBERT 15-group classifier (primary)
    │   └─ confidence >= 0.7 → "high_confidence" (source: vihealthbert)
    │
    └─ Step 2: (if confidence < 0.7) ICD Retrieval Fallback
        ├─ POST /api/diagnose-v5 (same payload as primary V5 diagnosis)
        ├─ Map each ICD-10 code → 15-group via ICD chapter first-character
        ├─ Aggregate similarity scores per clinical group (SUM)
        └─ Return top group → "reference_only" (source: icd_retrieval_fallback)
```

---

## Files Changed

### 1. `src/EMRSystem.Core/DTOs/MedicalRecordDto.cs:205-220`
Added fields: `RoutingSource`, `DisplayMode`, `RetrievedIcdCount`, `AggregatedGroupScores`.
`Confidence` changed to `double?` (nullable — for fallback path).

### 2. `src/EMRSystem.Infrastructure/Services/MedicalRecordService.cs`
- `GetClinicalRoutingAsync` (lines 690-720): After ViHealthBERT returns low confidence, calls `TryIcdRetrievalFallbackAsync`.
- `TryIcdRetrievalFallbackAsync` (lines 730-802): Calls V5 `/api/diagnose-v5` with same patient_data payload as the primary V5 diagnosis, maps ICD codes to groups, aggregates by chapter.
- `MapIcdCodeToGroup` (lines 804-850): ICD-10 first-character → 15-group lookup table (A→Nhiem trung, K→Tieu hoa, etc.)

### 3. `src/EMRSystem.Web/Views/MedicalRecords/Index.cshtml`
- Routing card HTML now supports both display modes with dynamic title, subtitle, background, and border styling.
- `loadClinicalRouting()` JS function handles 3 states:
  - `high_confidence`: green card, "Phan luong lam sang goi y", badge with %
  - `icd_retrieval_fallback`: amber card, "Nhom lam sang tham khao", ICD attribution text, no %
  - Fallback empty: "Chua du do tin cay..."
- "Phan tich lai" button moved outside the card for independent visibility.

---

## ICD-10 → Clinical Group Mapping Rules

| ICD-10 First Char | Clinical Group | Rationale |
|---|---|---|
| A, B | Nhiem trung | Infections & parasitic |
| C, D | Ung buou | Neoplasms |
| E | Noi tiet | Endocrine |
| F | Tam than | Mental disorders |
| G | Than kinh | Nervous system |
| H | Mat Tai | Eye/Ear |
| I | Tim mach | Cardiovascular |
| J | Ho hap | Respiratory |
| K | Tieu hoa | Digestive |
| L | Da lieu | Skin |
| M | Co xuong khop | Musculoskeletal |
| N | Tiet nieu Sinh duc | Genitourinary |
| O | San phu | Obstetrics |
| P-Q, U-Z | Khac | Other |
| R | Trieu chung | Symptoms/Signs |
| S, T | Co xuong khop | Trauma |

---

## Validation — Appendicitis Case (Record 616)

### ViHealthBERT Primary Result
```
Group: Triệu chứng, Confidence: 0.1509, Show: false
→ Falls through to ICD fallback
```

### V5 Retrieval Top-10
| Rank | ICD-10 | Similarity | Group |
|---|---|---|---|
| #01 | D02.0 | 0.6408 | Ung buou |
| #02 | J04 | 0.6401 | Ho hap |
| #03 | N61 | 0.6398 | Tiet nieu Sinh duc |
| #04 | Q67.6 | 0.6319 | Khac |
| #05 | M15.2 | 0.6315 | Co xuong khop |
| #06 | N62 | 0.6302 | Tiet nieu Sinh duc |
| #07 | A46 | 0.6291 | Nhiem trung |
| #08 | G51.0 | 0.6287 | Than kinh |
| #09 | K75.4 | 0.6280 | Tieu hoa |
| #10 | J01.3 | 0.6273 | Ho hap |

### Aggregated Fallback Result
```
Group: Tiet nieu Sinh duc (not Tiêu hóa)
Score: 1.2700 (N61 + N62)
Tiêu hóa: 0.6280 (K75.4 only — rank #9)
```

### Honest Assessment

**The ICD retrieval fallback does NOT produce "Tiêu hóa" for this case.**

Root cause: The V5 prototype retriever was trained on short ViMedical Q&A questions ("Toi bi dau bung, buon non la benh gi?"). When given structured clinical narratives, it retrieves ICD codes based on surface-level token similarity rather than medical semantics. Only 1 of the top 10 codes is a K-code (K75.4, autoimmune hepatitis), ranked #9 with similarity 0.6280.

The fallback *would* work for cases where V5 returns meaningful codes. The aggregation formula (SUM of similarities per ICD chapter group) is correct and would produce "Tieu hoa" if V5 returned predominantly K-codes (K35, K36, K37, K38). But V5 currently can't map this clinical narrative to the correct ICD chapter.

---

## Sample API Responses

### High Confidence Path
```json
{
  "group": "Tiêu hóa",
  "confidence": 0.825,
  "confidenceLevel": "moderate",
  "showSuggestion": true,
  "disclaimer": "Chỉ hỗ trợ phân luồng ban đầu – bác sĩ quyết định cuối cùng.",
  "routingSource": "vihealthbert",
  "displayMode": "high_confidence",
  "retrievedIcdCount": null,
  "aggregatedGroupScores": null
}
```

### Fallback Path (record 616 actual)
```json
{
  "group": "Tiết niệu Sinh dục",
  "confidence": null,
  "confidenceLevel": "reference",
  "showSuggestion": true,
  "disclaimer": "Được tổng hợp từ các mã ICD-10 liên quan, không phải chẩn đoán. Cần bác sĩ đánh giá thêm.",
  "routingSource": "icd_retrieval_fallback",
  "displayMode": "reference_only",
  "retrievedIcdCount": 10,
  "aggregatedGroupScores": "[{\"group\":\"Tiết niệu Sinh dục\",\"score\":1.27,\"count\":2}...]"
}
```

---

## UI Display Rules

| `displayMode` | Title | Badge | Background | Disclaimer |
|---|---|---|---|---|
| `high_confidence` | "Phân luồng lâm sàng gợi ý" | Green/Blue % badge | Green gradient | Standard |
| `reference_only` | "Nhóm lâm sàng tham khảo" | No badge | Amber gradient | ICD attribution text + doctor warning |
| (none/low) | Same card hidden | — | — | "Chưa đủ độ tin cậy..." |

---

## Aggregation Formula

```
For each V5 candidate with ICD code C and similarity S:
    group = ICD_TO_GROUP[C[0]]
    group_scores[group] += S

Return group with max total score.
```

This is a simple SUM aggregation. Each ICD code's retrieval similarity contributes equally to its chapter group. No normalization, no confidence modeling, no weighting by prototype_size.

---

## Known Limitations

1. **V5 retriever mismatch:** The prototype ICD retriever uses ViHealthBERT embeddings trained on ViMedical Q&A. Structured clinical notes produce embeddings in a different distribution, causing retrieval of semantically unrelated codes.
2. **No medical hierarchy awareness:** The first-char mapping is coarse (e.g., all K codes → "Tieu hoa"). K75.4 (autoimmune hepatitis) and K35 (appendicitis) get the same group despite being unrelated conditions.
3. **SUM aggregation bias:** Groups with many low-quality codes can outscore groups with fewer high-quality codes.
4. **No threshold on fallback quality:** Even if V5 codes are completely wrong, the fallback always returns a group. Only the UI disclaimer warns the doctor.

---

## Recommendations

1. **Retrain V5 retriever** on clinical narrative embeddings for better ICD code retrieval.
2. **Add a quality gate:** Only show fallback if the top aggregated group has >2 codes or >1.0 total score.
3. **Use hierarchical weighting:** Weight codes by their depth in the ICD hierarchy tree.
4. **Consider a simpler keyword fallback:** Map chief complaint + symptoms directly to ICD chapter groups using medical ontology rules rather than embedding similarity.
