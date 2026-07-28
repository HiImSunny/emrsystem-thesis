# AI Chatbot & Clinical Summary — Implementation Audit Report

**Date:** 2026-07-02
**Scope:** Source-code-level audit of chatbot and clinical-summary pipelines
**Files inspected:** 30+ files across EMRSystem.Web, EMRSystem.Infrastructure, EMRSystem.Core, EMRSystem.AI

---

## 1. TÓM TẮT ĐIỀU HÀNH (Executive Summary — Tiếng Việt)

Hai luồng AI quan trọng nhất — chatbot tư vấn y khoa và tóm tắt bệnh án — **đã được code hoàn chỉnh và vận hành end-to-end**, tuy nhiên có nhiều điểm khác biệt giữa thực tế code và nội dung slide thuyết trình:

### Chatbot (Hệ thống tư vấn y khoa):
- **Sử dụng Gemini làm primary, Qwen3:8b (qua Ollama) làm fallback.** Slide ghi "Gemini/Ollama" là chính xác về công nghệ (Ollama chạy Qwen3:8b cục bộ), nhưng từ "Ollama" gây hiểu nhầm vì đây là platform chứ không phải model. **Fallback là Qwen3:8b chạy trên Ollama.**
- **RAG engine truy vấn hai nguồn:** (1) ICD-10 catalog 12.219 mã bệnh — **chỉ tìm kiếm trên tên bệnh (disease_name_vi), không tìm trên mô tả lâm sàng hay tiêu chuẩn chẩn đoán**; (2) 5 guideline mặc định cứng (sốt xuất huyết, tăng huyết áp, đái tháo đường, viêm hô hấp, migraine).
- **"CSDL vector" thực chất là file NumPy .npy + JSON index — không phải ChromaDB/FAISS/Pinecone.**
- **Cơ chế bảo vệ an toàn hoàn toàn dựa vào prompt (hướng dẫn trong system_instruction), không có enforcement bằng code.**
- **Tin nhắn user và AI được lưu vào DB (bảng AIChatMessages). Context truy xuất và provider status được lưu.**

### Clinical Summary (Tóm tắt bệnh án):
- **Endpoint đúng: POST /api/summary (Flask) được gọi từ MedicalRecordService.cs qua route POST {id}/ai-summary (ASP.NET).**
- **Dữ liệu gửi đi gồm 12+ field từ bảng MedicalRecord, Patient, Prescription.**
- **Prompt yêu cầu 6 mục: I. Thông tin chung, II. Tình trạng vào viện, III. Kết quả khám, IV. Chẩn đoán lâm sàng, V. Phương hướng điều trị, VI. Lời khuyên & lịch tái khám.**
- **Summary không tự sinh ICD/chẩn đoán mới — prompt bắt buộc giữ nguyên ICD từ đầu vào (ít nhất là bằng prompt).**
- **Response là Markdown text, không lưu vào DB (chỉ trả về client).**

---

## 2. CHATBOT FLOW (Exact Runtime)

### 2.1. Flow Diagram

```
Browser UI (Razor/JS)
  → POST /api/ai-chat/sessions/{sessionId}/messages (ASP.NET)
    → AIChatController.SendMessage()
      → AIChatService.SendChatMessageAsync()
        1. Save user message to AIChatMessages table (DB)
        2. Load full message history (DB)
        3. Load medical record context (DB) — if RecordId linked
        4. Load AI settings (DB → AISettings table)
        5. Build payload JSON
        → POST http://localhost:5000/api/chat (Flask)
          → medical_chat_service.chat()
            → RAGEngine.build_rag_context()
              → ICD10Retriever.search() — ViHealthBERT cosine similarity
              → Keyword-based guideline retrieval (5 hardcoded guidelines)
            → Build system instruction + prompt
            → LLMRouter.generate()
              → GeminiClient.generate() (primary)
              → OllamaClient.generate() (fallback)
            → Return {success, content, provider_used}
        6. Save assistant message to AIChatMessages table (DB)
        7. Update session.ProviderUsed (DB)
      → Return AIChatMessageDto
  → Browser renders Markdown response
```

### 2.2. Data passed from active medical record

File: `src/EMRSystem.Infrastructure/Services/AIChatService.cs:166-194`

Fields compiled into `recordContext` string:
| Field | Source table | Notes |
|---|---|---|
| RecordCode | MedicalRecords | |
| Patient FullName | Patients | |
| Age (calculated) | Patients.DateOfBirth | |
| Gender | Patients.Gender | |
| ChiefComplaint | MedicalRecords | |
| Symptoms (names) | RecordSymptoms → Symptoms | |
| ClinicalNotes | MedicalRecords | |
| HistoryOfPresentIllness (HPI) | MedicalRecords | |
| PhysicalExamination | MedicalRecords | |
| DiagnosisText | MedicalRecords | "Chẩn đoán hiện tại" |
| TreatmentPlan | MedicalRecords | "Hướng xử trí" |
| DifferentialDiagnoses | MedicalRecords | |
| FollowUpPlan | MedicalRecords | |
| Patient.MedicalHistory | Patients | "Tiền sử bệnh án" |
| Patient.Allergies | Patients | "Tiền sử dị ứng" |

**NOT included:** Vital signs (temperature, BP, heart rate, etc.), confirmed ICD code (DiseaseId/ICD), medicines/prescriptions, lab results.

### 2.3. Retrieval query

File: `src/EMRSystem.AI/services/rag_engine.py:133-137`

```python
search_query = chief_complaint  # = latest user message
if symptoms:
    search_query += " " + " ".join(symptoms)
if clinical_notes:
    search_query += " " + clinical_notes
```

**Key finding:** The retrieval query is built from the **user's latest question** (passed as `chief_complaint`) + any symptoms/notes. The active medical record context (described in 2.2) is only included in the prompt as context — **it is NOT used to construct the retrieval query**. The RAG query is the user question, not a composite of the full record.

### 2.4. Knowledge sources retrieved

| Source | Type | Count | Content | Retrieval method | top_k | Similarity | Embedding model |
|---|---|---|---|---|---|---|---|
| `data/icd10_index.json` + `data/icd10_embeddings.npy` | Semantic ICD-10 catalog | 12,219 entries | ICD code + disease_name_vi only (title only) | ViHealthBERT embedding → cosine similarity | 5 | Cosine (dot product on L2-normalized vectors) | `demdecuong/vihealthbert-base-syllable` |
| `data/medical_guidelines.json` | Hardcoded guidelines | 5 entries | Full diagnosis criteria, treatment, tests | Keyword match (score-based) | 2 | N/A (keyword) | N/A |

**Important:** The 12,219 ICD-10 catalog entries contain ONLY `disease_name_vi` (Vietnamese disease name), NOT clinical descriptions, diagnostic criteria, or treatment guidelines. The semantic search matches against disease titles, not clinical content.

### 2.5. "Vector database" reality

**It is NOT a vector database.** It is:
- **`icd10_embeddings.npy`**: A NumPy binary file of shape `(12219, 768)` containing precomputed L2-normalized float32 embeddings.
- **`icd10_index.json`**: A JSON array of 12,219 entries with `icd10_code`, `disease_name_vi`, `chapter_name_vi`, `chapter_code`.

The "search" is:
```python
similarities = np.dot(self.embeddings, query_embedding)  # (12219,)
top_indices = np.argsort(similarities)[::-1][:top_k]
```

This is an in-memory NumPy dot product — **not a vector database with indexing, persistence, CRUD, or query optimization.** Compare against ChromaDB (persistent, filterable), FAISS (GPU-accelerated, IVF/HNSW indexes), or Pinecone (managed, scalable).

### 2.6. What is actually sent to Gemini/Qwen

**System instruction** (`medical_chat.py:36-45`):
```
Bạn là một Trợ lý Bác sĩ Y khoa AI chuyên nghiệp tại Việt Nam.
Nhiệm vụ của bạn là hỗ trợ bác sĩ tư vấn chuyên môn y khoa, giải thích phác đồ điều trị,
tra cứu hướng dẫn ICD-10 và hướng dẫn lâm sàng.

HƯỚNG DẪN TRẢ LỜI:
1. Luôn phản hồi bằng tiếng Việt y khoa chuẩn xác, ngắn gọn, súc tích và có tính khoa học cao.
2. Nếu có thông tin bệnh án (CONTEXT) được cung cấp, hãy tham chiếu thông tin đó để trả lời...
3. Nếu có hướng dẫn điều trị (RAG CONTEXT) được cung cấp, hãy dựa vào đó...
4. Định dạng câu trả lời bằng Markdown...
5. Luôn đính kèm cảnh báo ở dòng cuối cùng: '*Kết quả chỉ mang tính tham khảo...*'
```

**Prompt structure** (simplified, redacted):
```
BỐI CẢNH LÂM SÀNG BỆNH NHÂN ĐANG ĐIỀU TRỊ:
=== THÔNG TIN BỆNH ÁN HIỆN TẠI ===
- Mã hồ sơ: [record_code]
- Bệnh nhân: [name] ([age] tuổi, Giới tính: [gender])
- Lý do khám: [chief_complaint]
- Triệu chứng: [symptom list]
- Ghi chú lâm sàng: [clinical_notes]
- Bệnh sử (HPI): [hpi]
- Khám thực thể: [physical_exam]
- Chẩn đoán hiện tại: [diagnosis_text]
- Hướng xử trí: [treatment_plan]
- Chẩn đoán phân biệt: [differential_diagnoses]
- Kế hoạch theo dõi: [follow_up_plan]
- Tiền sử bệnh án: [medical_history]
- Tiền sử dị ứng: [allergies]

HƯỚNG DẪN ĐIỀU TRỊ THAM KHẢO (RAG CONTEXT):
### GỢI Ý MÃ ICD-10 LIÊN QUAN (TRA CỨU TỪ CƠ SỞ DỮ LIỆU ICD-10 VIỆT NAM):
1. Mã ICD-10: [code] - Tên bệnh: [name] (Độ tương đồng: [score])
2. ...

### PHÁC ĐỒ ĐIỀU TRỊ VÀ HƯỚNG DẪN LÂM SÀNG LIÊN QUAN:
● Bệnh lý gợi ý: [disease]
  - Tiêu chuẩn chẩn đoán: [criteria]
  - Nguyên tắc điều trị: [treatment]
  - Các xét nghiệm: [tests]

LỊCH SỬ CUỘC HỘI THOẠI GIỮA BÁC SĨ VÀ AI:
Bác sĩ: [previous messages...]
Bác sĩ (câu hỏi mới): [user's latest question]
Trợ lý AI:
```

### 2.7. Provider routing

**Config defaults** (`AISettingsDto.cs:12-18`, stored in DB table `AISettings`):
```csharp
GeminiModel = "gemini-3.1-flash-lite"
OllamaBaseUrl = "http://localhost:11434"
OllamaModel = "qwen3:8b"
ProviderPriority = "gemini_first"  // Options: gemini_first, ollama_first, gemini_only, ollama_only
```

**Primary:** Gemini (`gemini-3.1-flash-lite`)
**Fallback:** Qwen3:8b (via Ollama at `http://localhost:11434`)

**Not "Gemini/Ollama" — it is "Gemini → Qwen3:8b via Ollama".** The Ollama platform runs Qwen, not some generic "Ollama" model.

**Fallback trigger** (`llm_client.py:205-214`):
- Any exception from Gemini (HTTP error, rate limit 429, service unavailable 503, network error, empty response)
- The router iterates the attempt list; if Gemini fails, it tries Ollama
- If all providers fail, `LLMClientError("All LLM providers failed. Last error: ...")` is raised

**Temperature/max_tokens:**
- Gemini: `temperature=0.2, top_p=0.95` — hardcoded in `llm_client.py:16-17`
- Ollama: `temperature=0.2, seed=42` — hardcoded in `llm_client.py:118-119`
- `max_tokens` is NOT set (Gemini default applies)
- **Not configurable** via DB or settings UI; only by editing Python code

### 2.8. Safety behavior

All safety constraints are **prompt-based only** — no code enforcement:

| Constraint | Location | Enforced in code? |
|---|---|---|
| "Kết quả chỉ mang tính tham khảo, bác sĩ cần tự chịu trách nhiệm" | System instruction, line 5 | Prompt only |
| Must respond in Vietnamese | System instruction, line 1 | Prompt only |
| Reference RAG context when available | System instruction, line 3 | Prompt only |
| Format with Markdown | System instruction, line 4 | Prompt only |
| Prohibit final diagnosis | **NOT in prompt** | ❌ Not present |
| Prohibit ICD generation | **NOT in prompt** | ❌ Not present |
| Prohibit medication dosing | **NOT in prompt** | ❌ Not present |
| Emergency escalation | **NOT in prompt** | ❌ Not present |

### 2.9. Persistence

| Data | Saved? | Table |
|---|---|---|
| User message | Yes | AIChatMessages (Role="user", Content, ContextJson) |
| Assistant answer | Yes | AIChatMessages (Role="model", Content) |
| Retrieved context (RAG) | Not directly | Content field contains the answer only |
| Provider fallback status | Yes | AIChatSession.ProviderUsed (updated after each reply) |
| Full message history | Yes | Queryable via AIChatMessage.SessionId |

### 2.10. Known limitations (code-verified)

1. **Retrieval based on ICD title only** — ViHealthBERT encodes `disease_name_vi` only; no clinical descriptions, diagnostic criteria, or synonyms are embedded.
2. **No source citation to user** — The RAG context is included in the LLM prompt, but the LLM is only *instructed* to reference it (not enforced). No citation numbers or source markers are shown.
3. **LLM safety is prompt-only** — No output validation, no guardrails, no regex filtering. The model can ignore any instruction.
4. **No clinician validation** — No "doctor must confirm" gate in the chat flow.
5. **Record context incomplete** — Vitals, ICD code, prescriptions NOT forwarded to chatbot context (despite being available in DB).
6. **Fallback unavailable locally if Qwen3:8b not installed** — If Ollama is running but model not pulled, fallback silently fails.
7. **Guidelines hardcoded (5 entries only)** — Not extensible without code change.
8. **RAG query = user question only** — The active medical record context is NOT used to formulate the retrieval query.
9. **Temperature not configurable via UI** — Hardcoded at 0.2 in Python.
10. **No streaming** — Full response generated before any token is returned to client.

---

## 3. CLINICAL SUMMARY FLOW (Exact Runtime)

### 3.1. Flow Diagram

```
Browser UI (Razor "Tóm tắt bệnh án" button)
  → POST /api/medical-records/{id}/ai-summary (ASP.NET)
    → MedicalRecordsController.GenerateClinicalSummary()
      → MedicalRecordService.GenerateClinicalSummaryAsync()
        1. Load record + Patient + Symptoms + Prescriptions from DB
        2. Parse VitalSigns from JSON string
        3. Resolve disease name + ICD code via DiseaseId → Diseases table
        4. Build payload JSON (record_data + ai_settings)
        → POST http://localhost:5000/api/summary (Flask)
          → clinical_summary_service.generate_summary()
            → Build system instruction + prompt
            → LLMRouter.generate()
              → GeminiClient.generate() (primary)
              → OllamaClient.generate() (fallback, Qwen3:8b)
            → Return {success, summary, provider_used}
        5. Return summary string → Controller → API response
  → Browser renders Markdown summary
  → Summary is NOT saved to DB
```

### 3.2. Medical-record fields collected

| Field group | Exact fields sent | Source table | Optional/Required |
|---|---|---|---|
| **Patient info** | patient_name, age (calculated), gender, visit_date | Patient, MedicalRecord | Required |
| **Symptoms** | chief_complaint, symptoms (string list) | MedicalRecord, RecordSymptoms → Symptoms | Chief complaint required, symptoms optional |
| **Clinical notes** | clinical_notes | MedicalRecord | Optional |
| **History** | history_of_present_illness | MedicalRecord | Optional |
| **Physical exam** | physical_examination | MedicalRecord | Optional |
| **Vitals** | temperature, blood_pressure, heart_rate, respiratory_rate, weight, height | MedicalRecord.VitalSigns (JSON) | All optional |
| **Diagnosis** | diagnosis_text, disease_name, icd10_code, differential_diagnoses | MedicalRecord, Diseases | Optional |
| **Treatment** | treatment_plan, follow_up_plan | MedicalRecord | Optional |
| **Prescriptions** | prescriptions (string list: "Thuốc X (Liều: Y, Tần suất: Z, Thời gian: W)") | Prescription → PrescriptionDetail → Medicine | Optional |

### 3.3. What is included: verification

| Item | Included? | Evidence |
|---|---|---|
| Confirmed diagnosis / ICD | Yes | `disease_name`, `icd10_code` resolved from `DiseaseId` → `Diseases` table (`MedicalRecordService.cs:751-762`) |
| Symptoms | Yes | `symptomNames` from `RecordSymptoms` → `Symptom.SymptomName` |
| HPI | Yes | `history_of_present_illness` |
| Physical exam | Yes | `physical_examination` |
| Vitals | Yes | Parsed from `MedicalRecord.VitalSigns` JSON → `temperature, bp, hr, rr, weight, height` |
| Medications | Yes | `prescriptionStrings` from `Prescriptions → PrescriptionDetails → Medicines` |
| Allergies | **No** | Not included (available in Patient.Allergies but not sent) |
| Previous history | **No** | Not included (available in Patient.MedicalHistory but not sent) |
| Lab/test data | **No** | Not yet implemented in system |
| Appointment info | **No** | Not included |

### 3.4. Payload JSON (redacted example)

```json
{
  "record_data": {
    "patient_name": "Nguyễn Văn A",
    "age": 45,
    "gender": "Nam",
    "visit_date": "2026-06-15",
    "chief_complaint": "Đau đầu, chóng mặt",
    "symptoms": ["Đau đầu vùng trán", "Chóng mặt", "Hoa mắt"],
    "clinical_notes": "Bệnh nhân đau đầu âm ỉ vùng trán kéo dài 3 ngày",
    "history_of_present_illness": "Khởi phát cách đây 3 ngày sau khi thay đổi thời tiết",
    "physical_examination": "Toàn trạng tỉnh, tiếp xúc tốt",
    "vitals": {
      "temperature": 37.5,
      "blood_pressure": "135/85",
      "heart_rate": 88,
      "respiratory_rate": 20,
      "weight": 65,
      "height": 170
    },
    "diagnosis_text": "Tăng huyết áp vô căn",
    "disease_name": "Tăng huyết áp vô căn (nguyên phát)",
    "icd10_code": "I10",
    "differential_diagnoses": "Đau đầu Migraine, Thiểu năng tuần hoàn não",
    "treatment_plan": "Thuốc hạ áp + theo dõi huyết áp hàng ngày",
    "follow_up_plan": "Tái khám sau 1 tuần",
    "prescriptions": [
      "Amlodipine 5mg (Liều: 1 viên/ngày, Tần suất: Sáng, Thời gian: 30 ngày)",
      "Paracetamol 500mg (Liều: 1 viên, Tần suất: Khi đau, Thời gian: 5 ngày)"
    ]
  },
  "ai_settings": {
    "gemini_api_key": "[encrypted and decrypted at runtime]",
    "gemini_model": "gemini-3.1-flash-lite",
    "ollama_base_url": "http://localhost:11434",
    "ollama_model": "qwen3:8b",
    "provider_priority": "gemini_first"
  }
}
```

### 3.5. LLM prompt sections

**System instruction** (`clinical_summary.py:76-93`):
```
Bạn là một Trợ lý Bác sĩ AI chuyên nghiệp tại Việt Nam.
Nhiệm vụ của bạn là tổng hợp toàn bộ thông tin bệnh án... để tạo ra văn bản
'TÓM TẮT BỆNH ÁN LÂM SÀNG' (Discharge/Clinical Summary)

HƯỚNG DẪN TRÌNH BÀY:
1. Sử dụng ngôn ngữ tiếng Việt y khoa trang trọng, chuẩn xác.
2. Trình bày theo 6 mục bằng Markdown:
   - **I. THÔNG TIN CHUNG**: Họ tên, tuổi, giới tính, ngày khám.
   - **II. TÌNH TRẠNG VÀO VIỆN**: Lý do khám, triệu chứng, bệnh sử (HPI).
   - **III. KẾT QUẢ KHÁM LÂM SÀNG & SINH HIỆU**: Khám thực thể, sinh hiệu.
   - **IV. CHẨN ĐOÁN LÂM SÀNG**: Bệnh chính (Mã ICD-10), chẩn đoán lâm sàng, chẩn đoán phân biệt.
   - **V. PHƯƠNG HƯỚNG ĐIỀU TRỊ**: Hướng xử trí, tóm tắt thuốc đã kê.
   - **VI. LỜI KHUYÊN & LỊCH TÁI KHÁM**: Tự theo dõi, chế độ ăn uống, lịch tái khám, dấu hiệu bất thường.
4. Ở mục IV, bắt buộc ghi đúng ICD-10 và tên bệnh từ đầu vào — tuyệt đối không tự suy diễn hoặc thay đổi.
5. Cuối văn bản: '*Bản tóm tắt được hỗ trợ tổng hợp bởi AI, bác sĩ cần đối chiếu và xác nhận...*'
```

**Confirmed behavior:**
- ✅ 6 sections as listed above
- ✅ Must not modify ICD-10 (prompt instruction)
- ✅ Must include disclaimer
- ❌ Not asked to produce reasoning, tests, warnings, medication recommendations — these are already in input data
- ❌ Summary-only, no generated diagnosis

### 3.6. What is returned

- **Format:** Markdown text (with `**bold**` headers, bullet lists)
- **Sections:** 6 (I through VI as listed above)
- **Saved to DB?** **No** — only returned to caller as string (`MedicalRecordService.cs:823`). The `AISuggestion.ClinicalSummary` field exists in the entity but the summary endpoint does NOT write to it.
- **Source data modified?** No — read-only operation on the medical record.

### 3.7. Safety

| Constraint | Enforced? | How |
|---|---|---|
| Use only supplied record data | Prompt-only | System instruction says "tổng hợp... dựa trên dữ liệu bệnh án sau" |
| Prohibited from inferring new diagnoses | Prompt-only | Instruction 4: "tuyệt đối không tự suy diễn hoặc tự tiện thay đổi mã ICD-10" |
| Display disclaimer to doctor | Prompt-only | Instruction 5: "*Bản tóm tắt được hỗ trợ tổng hợp bởi AI...*" |
| Cannot change ICD code | Prompt-only | Instruction 4 (with explicit example) |

### 3.8. Failure behavior

| Scenario | What happens | UI shows |
|---|---|---|
| Flask offline | `HttpRequestException` caught → log error → returns error string | `"⚠️ Lỗi hệ thống: [exception message]"` |
| Gemini unavailable | Router falls back to Ollama (Qwen3:8b) | Works if Ollama available |
| Both LLM unavailable | Exception → `ClinicalSummaryService` raises → Flask returns 500 | `"⚠️ Lỗi hệ thống: ..."` |
| Empty record (null) | Controller returns 404 | "Medical record not found" |
| Invalid response (null/empty) | Returns `"⚠️ Dịch vụ AI phản hồi không hợp lệ."` | Error message displayed |
| HTTP error from Flask | Returns `"⚠️ Không thể kết nối với dịch vụ AI để tạo tóm tắt."` | Error message displayed |

---

## 4. SLIDE CORRECTION CHECK

| Current slide label | Accurate? | Correct replacement text | Reason |
|---|---|---|---|
| **Gemini / Ollama** | Partially | **Gemini (primary) → Qwen3:8b (fallback via Ollama)** | Ollama is the platform, not the model. The actual fallback model is Qwen3:8b. However, "Ollama" is acceptable shorthand if caveated. |
| **Gemini / Qwen** | **Accurate** | ✅ Keep as is | Code confirms Qwen3:8b is the fallback model. |
| **CSDL vector** | **Misleading** | **Tệp embedding NumPy (.npy) + JSON index** | It is not a vector database (no ChromaDB/FAISS/Pinecone). It is a precomputed NumPy array loaded into memory with `np.dot()` for search. |
| **NumPy Array (.npy)** | **Accurate** | ✅ Keep as is | Confirmed: `icd10_embeddings.npy` shape (12219, 768). |
| **Vector 768 chiều** | **Accurate** | ✅ Keep as is | ViHealthBERT output is 768-dim. |
| **Tìm kiếm ngữ nghĩa top-5** | Partially | **Tìm kiếm cosine similarity top-5** (or specify that search is on ICD title only) | It is cosine similarity (dot product on L2-normalized), not "ngữ nghĩa" in the deep-learning sense. Also, search is on `disease_name_vi` only — not on clinical descriptions. |
| **Tư vấn lâm sàng** | **Accurate** | ✅ Keep as is | The chatbot implements medical advisory chat. |
| **AI tóm tắt** | **Accurate** | ✅ Keep as is | Clinical summary is implemented end-to-end. |
| **6 mục lâm sàng** | **Accurate** | ✅ Keep as is | Prompt requests exactly 6 sections (I-VI). |
| **POST /ai-summary** | **Accurate** | ✅ Keep as is | ASP.NET route: `POST /api/medical-records/{id}/ai-summary`. |
| **POST /api/summary** | **Accurate** | ✅ Keep as is | Flask route: `POST /api/summary`. |
| **PhoBERT-base fine-tuned** | **Inaccurate** | **ViHealthBERT-base-syllable** | Code confirms model is `demdecuong/vihealthbert-base-syllable`, NOT PhoBERT. ViHealthBERT is based on PhoBERT architecture but has its own pretrained weights. |
| **text2vec** | **Not found in chatbot/summary code** | Remove or clarify | Not used in chatbot or summary retrieval paths. Maybe used in research pipelines but not in the implemented chatbot/summary flow. |

---

## 5. WHAT TO SAY WHEN THE LECTURER ASKS

### 5.1. Chatbot — 10 likely questions

| # | Question | Technically correct answer |
|---|---|---|
| 1 | **Mô hình ngôn ngữ nào được dùng?** | Gemini 3.1 Flash Lite là primary, Qwen3:8b chạy trên Ollama làm fallback. Cả hai đều được route qua `LLMRouter` trong `llm_client.py`. |
| 2 | **Có fallback không? Khi nào xảy ra?** | Có. Nếu Gemini trả lỗi (HTTP 429, 503, network error), router tự động chuyển sang Qwen3:8b. Nếu cả hai đều fail, trả về lỗi. |
| 3 | **RAG lấy dữ liệu từ đâu?** | Hai nguồn: (1) ICD-10 catalog 12.219 mã — chỉ tìm trên tên bệnh tiếng Việt bằng ViHealthBERT embedding + cosine similarity; (2) 5 guideline cứng (sốt xuất huyết, tăng huyết áp, đái tháo đường, viêm hô hấp, migraine) — so khớp từ khóa. |
| 4 | **Có dùng vector database không?** | Không. Dùng file NumPy `.npy` chứa embedding 12.219 × 768, load vào RAM, search bằng dot product. Đây là in-memory array, không phải vector DB. |
| 5 | **Có lưu lịch sử chat không?** | Có. Bảng `AIChatMessages` lưu từng tin nhắn với role (user/model), content, ContextJson, timestamp. Bảng `AIChatSessions` lưu metadata phiên, RecordId, ProviderUsed. |
| 6 | **Context bệnh án có được dùng để retrieval không?** | Không. Context bệnh án (gồm chief complaint, HPI, triệu chứng, chẩn đoán...) được đưa vào prompt LLM nhưng KHÔNG được dùng để xây dựng câu truy vấn RAG — câu truy vấn là tin nhắn mới nhất của bác sĩ. |
| 7 | **Làm sao đảm bảo AI không tự chẩn đoán bệnh?** | Chỉ dùng prompt. System instruction yêu cầu "Kết quả chỉ mang tính tham khảo". Không có code enforcement, output validation, hay guardrails nào. |
| 8 | **Có thể cấu hình model và API key qua UI không?** | Có. Bảng `AISettings` lưu gemini_api_key (mã hóa AES-256), gemini_model, ollama_url, ollama_model, provider_priority. Có giao diện Settings AI để cập nhật. |
| 9 | **Số chiều embedding? Model embedding?** | 768 chiều, model `demdecuong/vihealthbert-base-syllable` (ViHealthBERT, không phải PhoBERT gốc). |
| 10 | **Streaming response?** | Không. Toàn bộ response được generate xong mới trả về client (không stream token). |

### 5.2. Clinical Summary — 10 likely questions

| # | Question | Technically correct answer |
|---|---|---|
| 1 | **Endpoint nào?** | ASP.NET: `POST /api/medical-records/{id}/ai-summary` → Flask: `POST /api/summary` |
| 2 | **Dữ liệu nào được gửi?** | 12+ field: patient info, chief complaint, symptoms, HPI, physical exam, vitals (6 chỉ số), diagnosis (text + ICD code), differential diagnoses, treatment plan, follow-up plan, prescriptions (tên thuốc + liều + tần suất + thời gian). |
| 3 | **AI có tự sinh ICD không?** | Không. Prompt instruction 4 yêu cầu giữ nguyên ICD từ đầu vào. Tuy nhiên đây chỉ là hướng dẫn trong prompt — không có code kiểm tra. |
| 4 | **Kết quả trả về format gì?** | Markdown text với 6 mục: I. Thông tin chung → VI. Lời khuyên & lịch tái khám. |
| 5 | **Có lưu summary vào DB không?** | Không. Chỉ trả về client để hiển thị. Field `AISuggestion.ClinicalSummary` tồn tại trong DB nhưng không được ghi từ endpoint này. |
| 6 | **Có dùng RAG không?** | Không. Summary không gọi RAG engine. Chỉ dùng dữ liệu có sẵn trong payload. |
| 7 | **Có fallback như chatbot không?** | Có. Dùng chung `LLMRouter`: Gemini primary → Qwen3:8b fallback. |
| 8 | **Xử lý lỗi thế nào?** | Flask offline → "⚠️ Không thể kết nối...". AI fail → "⚠️ Lỗi hệ thống: ...". Response null → "⚠️ Dịch vụ AI phản hồi không hợp lệ.". |
| 9 | **Có thể tạo summary với dữ liệu nháp (chưa lưu) không?** | Có. Endpoint nhận `UpdateDiagnosisDto` optional. Nếu có, dùng dữ liệu từ draft thay vì DB. |
| 10 | **Có xử lý đơn thuốc không?** | Có. Lấy từ bảng `Prescription → PrescriptionDetail → Medicine`, format thành chuỗi "Tên thuốc (Liều: X, Tần suất: Y, Thời gian: Z)". |

---

## 6. WHAT MUST NOT BE CLAIMED

The following claims are **NOT supported by code** and must be removed or corrected in the thesis defense:

1. ❌ **"Chatbot sử dụng PhoBERT"** → Wrong. ViHealthBERT-base-syllable (`demdecuong/vihealthbert-base-syllable`).
2. ❌ **"Vector database (ChromaDB/FAISS/Pinecone)"** → Wrong. NumPy `.npy` + JSON in-memory search.
3. ❌ **"text2vec cho embedding"** → Not used in chatbot/summary path. ViHealthBERT is used.
4. ❌ **"RAG truy vấn trên toàn bộ hồ sơ bệnh án"** → RAG query = user question only, not composite record.
5. ❌ **"Tìm kiếm ngữ nghĩa trên mô tả lâm sàng ICD-10"** → Search is on `disease_name_vi` (tên bệnh) only.
6. ❌ **"AI tóm tắt tự động lưu vào hệ thống"** → Summary is NOT saved to DB.
7. ❌ **"Hệ thống có guardrails kiểm tra đầu ra LLM"** → All safety is prompt-based. No output validation.
8. ❌ **"Ollama model"** → Should say "Qwen3:8b via Ollama" or be precise.
9. ❌ **"Streaming response"** → No streaming implemented.
10. ❌ **"Tóm tắt bao gồm tiền sử bệnh và dị ứng"** → Patient.MedicalHistory and Patient.Allergies are NOT sent to summary endpoint.

---

## Appendix: Files inspected

| # | File path | Purpose |
|---|---|---|
| 1 | `src/EMRSystem.Web/Controllers/AIChatController.cs` | Chatbot ASP.NET controller |
| 2 | `src/EMRSystem.Web/Controllers/MedicalRecordsController.cs` | Summary ASP.NET controller (lines 294-314) |
| 3 | `src/EMRSystem.Infrastructure/Services/AIChatService.cs` | Chatbot .NET service, HTTP call to Flask |
| 4 | `src/EMRSystem.Infrastructure/Services/MedicalRecordService.cs` | Summary .NET service (lines 696-837) |
| 5 | `src/EMRSystem.Infrastructure/Services/AISettingsService.cs` | AI settings (API key decryption, provider config) |
| 6 | `src/EMRSystem.Core/Interfaces/IAIChatService.cs` | Chatbot interface |
| 7 | `src/EMRSystem.Core/Interfaces/IAISettingsService.cs` | Settings interface |
| 8 | `src/EMRSystem.Core/DTOs/AIChatDto.cs` | Chat DTOs |
| 9 | `src/EMRSystem.Core/DTOs/AISettingsDto.cs` | Settings DTOs |
| 10 | `src/EMRSystem.Core/DTOs/MedicalRecordDto.cs` | Medical record DTOs (AISuggestionDto, etc.) |
| 11 | `src/EMRSystem.Infrastructure/Entities/AIChatSession.cs` | Chat session entity |
| 12 | `src/EMRSystem.Infrastructure/Entities/AIChatMessage.cs` | Chat message entity |
| 13 | `src/EMRSystem.Infrastructure/Entities/AISetting.cs` | AI setting entity (DB-backed config) |
| 14 | `src/EMRSystem.Infrastructure/Entities/MedicalRecord.cs` | Medical record entity |
| 15 | `src/EMRSystem.Web/appsettings.json` | ASP.NET config (AIService:BaseUrl) |
| 16 | `src/EMRSystem.AI/app.py` | Flask app (routes: /api/chat, /api/summary) |
| 17 | `src/EMRSystem.AI/config.py` | Python config (paths, ports, CORS) |
| 18 | `src/EMRSystem.AI/services/medical_chat.py` | Medical chat service (chat logic, prompt build) |
| 19 | `src/EMRSystem.AI/services/clinical_summary.py` | Clinical summary service (summary logic, prompt) |
| 20 | `src/EMRSystem.AI/services/rag_engine.py` | RAG engine (ICD search + guideline retrieval) |
| 21 | `src/EMRSystem.AI/services/icd10_retriever.py` | ICD-10 semantic retriever (ViHealthBERT encode + cosine) |
| 22 | `src/EMRSystem.AI/services/prototype_retriever.py` | Prototype ICD retriever (V5 pipeline) |
| 23 | `src/EMRSystem.AI/services/pipeline_v5.py` | V5 pipeline (prototype retrieval, no LLM) |
| 24 | `src/EMRSystem.AI/services/advisory_service.py` | Clinical advisory service |
| 25 | `src/EMRSystem.AI/services/llm_client.py` | LLM client: GeminiClient, OllamaClient, LLMRouter |
| 26 | `src/EMRSystem.AI/.env.example` | Example environment config |
| 27 | `src/EMRSystem.AI/data/icd10_catalog.json` | ICD-10 catalog (12219 entries) |
| 28 | `src/EMRSystem.AI/data/icd10_index.json` | ICD-10 index (12219 entries) |
| 29 | `src/EMRSystem.AI/data/icd10_embeddings.npy` | ICD-10 embeddings (12219, 768) |
| 30 | `src/EMRSystem.AI/data/medical_guidelines.json` | Medical guidelines (5 entries) |
| 31 | `src/EMRSystem.AI/data/prototype_index_train.json` | V5 prototype index (412 codes, 9238 questions) |

## Appendix: Routes Summary

| Route | Method | Purpose | Source |
|---|---|---|---|
| `POST /api/ai-chat/sessions` | POST | Create chat session | AIChatController.cs |
| `GET /api/ai-chat/sessions` | GET | List sessions | AIChatController.cs |
| `GET /api/ai-chat/sessions/{id}/messages` | GET | Get messages | AIChatController.cs |
| `POST /api/ai-chat/sessions/{id}/messages` | POST | Send message → chatbot | AIChatController.cs |
| `POST /api/medical-records/{id}/ai-summary` | POST | Generate clinical summary | MedicalRecordsController.cs |
| `POST /api/chat` | POST | Flask: Chat endpoint | app.py |
| `POST /api/summary` | POST | Flask: Summary endpoint | app.py |
| `POST /api/clinical-support` | POST | Flask: Clinical advisory | app.py |
| `POST /api/clinical-routing` | POST | Flask: Clinical routing | app.py |
