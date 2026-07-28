# EMRSystem - Hệ thống quản lý bệnh án điện tử tích hợp AI

## 1. Tổng quan

EMRSystem là hệ thống quản lý bệnh án điện tử dùng cho phòng khám hoặc cơ sở y tế quy mô nhỏ và vừa. Hệ thống hỗ trợ quản lý người dùng, bệnh nhân, bác sĩ, khoa khám, lịch hẹn, hồ sơ khám bệnh, triệu chứng, danh mục bệnh ICD-10, thuốc, đơn thuốc, nhật ký hệ thống và **ba hệ thống AI hỗ trợ chẩn đoán**:

1. **AI Pipeline V1 (Classic ML)**: Ensemble 5 model scikit-learn (XGBoost, LightGBM, Random Forest, MLP, Stacking) dự đoán bệnh từ symptom IDs + vitals + demographics với feature engineering 833 chiều.
2. **AI Pipeline V2/V3 (NLP Deep Learning)**: Hierarchical 3-stage pipeline dùng ViHealthBERT — Level 1 phân loại 10 nhóm ICD-10, Level 2 phân loại 603 bệnh trong từng nhóm, Retriever tìm kiếm ngữ nghĩa trên 12.219 mã ICD-10.
3. **AI Clinical Assistant (LLM + RAG)**: 3 dịch vụ LLM — Chẩn đoán lâm sàng (RAG-augmented), Chatbot y khoa, Tóm tắt bệnh án — hỗ trợ Gemini và Ollama với routing ưu tiên.

Dự án được xây dựng theo kiến trúc tách lớp:

- `EMRSystem.Web`: tầng giao diện web, controller API và MVC views.
- `EMRSystem.Core`: DTO, interface và logic nghiệp vụ lõi.
- `EMRSystem.Infrastructure`: Entity Framework Core, entities, migrations, service triển khai, seed data.
- `EMRSystem.AI`: Flask microservice bằng Python, chứa toàn bộ pipeline AI.
- `tests`: unit test và integration test.

Mục tiêu chính của hệ thống là số hóa quy trình khám chữa bệnh cơ bản, đồng thời cung cấp nhiều lớp AI hỗ trợ bác sĩ từ gợi ý mã ICD-10, chẩn đoán có lập luận, đến tóm tắt bệnh án và chatbot tra cứu y khoa.

## 2. Công nghệ sử dụng

### Backend

- ASP.NET Core 8 MVC/API.
- Entity Framework Core 8.
- SQL Server.
- JWT Authentication với access token và refresh token.
- BCrypt để băm mật khẩu.
- AES-256 để mã hóa dữ liệu nhạy cảm (CCCD, SĐT, API key).
- Swagger/OpenAPI để kiểm thử API.

### Frontend

- Razor Views.
- HTML, CSS, JavaScript.
- Bootstrap.
- Lucide icons.
- Clinical Clarity CSS cho giao diện quản trị và nghiệp vụ.

### AI Service (Python Flask)

- **Flask** — Web framework cho AI microservice.
- **PyTorch + Transformers** — ViHealthBERT, PhoBERT, XLM-RoBERTa cho text classification và embedding.
- **Scikit-learn** — Random Forest, Logistic Regression, MLP, MultiLabelBinarizer, LabelEncoder.
- **XGBoost, LightGBM** — Gradient boosting models.
- **NumPy, Pandas, Joblib** — Xử lý dữ liệu và serialization model.
- **LLM Integration** — Google Gemini API + Ollama (local) với routing ưu tiên/fallback.

### AI Platform

- **Lightning.ai Studio** — GPU cloud để train ViHealthBERT (T4/L4 GPU).
- **ViMedical_Disease dataset** — 12.060 samples, 603 bệnh, 10 nhóm ICD-10.

## 3. Cấu trúc thư mục

```text
EMRSystem/
├── src/
│   ├── EMRSystem.Web/                    # Presentation Layer
│   │   ├── Controllers/                  # 20 controllers (Auth, MedicalRecords, AIChat, AISettings...)
│   │   ├── Views/                        # Razor Views
│   │   ├── wwwroot/                      # Static assets (CSS, JS, images)
│   │   └── Program.cs                    # App configuration
│   │
│   ├── EMRSystem.Core/                   # Business Logic Layer
│   │   ├── DTOs/                         # Data Transfer Objects
│   │   ├── Interfaces/                   # IAIChatService, IAISettingsService, IMedicalRecordService...
│   │   ├── Services/                     # Business logic services
│   │   ├── Helpers/                      # Encryption, utilities
│   │   └── Validators/                   # FluentValidation
│   │
│   ├── EMRSystem.Infrastructure/         # Data Access Layer
│   │   ├── Data/ApplicationDbContext.cs  # 22 entities, seed data, Fluent API config
│   │   ├── Entities/                     # 22 entities (User, Patient, MedicalRecord, AISuggestion, AIChatSession...)
│   │   ├── Migrations/                   # EF Core migrations
│   │   └── Services/                     # MedicalRecordService, AIChatService, AISettingsService...
│   │
│   └── EMRSystem.AI/                     # Python Flask AI Service
│       ├── app.py                        # Flask entry point — 662 dòng, tất cả endpoint
│       ├── config.py                     # Cấu hình model paths, CORS, data paths
│       ├── train_models.py               # Train V1 (scikit-learn ensemble)
│       ├── train_stage1_603.py           # Train V2 Stage 1 (ViHealthBERT 603-class)
│       ├── precompute_embeddings.py      # Precompute ICD-10 embeddings cho retriever
│       ├── lightning_train_all.py        # Train script cho Lightning.ai GPU cloud
│       ├── requirements.txt              # Python dependencies
│       ├── requirements_lightning.txt     # Dependencies cho Lightning.ai
│       ├── data/                         # Dữ liệu JSON
│       │   ├── symptom_vocabulary.json   # 40 triệu chứng
│       │   ├── ai_supported_diseases.json # Bệnh AI hỗ trợ + xác suất triệu chứng
│       │   ├── icd10_catalog.json        # 12.219 mã ICD-10 (4469/QĐ-BYT 2020)
│       │   ├── icd10_group_mapping.json  # Map 603 bệnh → 10 nhóm ICD-10
│       │   ├── icd10_embeddings.npy      # (12219, 768) embeddings precomputed
│       │   ├── icd10_index.json          # Index metadata cho embeddings
│       │   └── medical_guidelines.json   # Phác đồ điều trị (RAG)
│       ├── models/                       # Model artifacts
│       │   ├── xgb_model.pkl             # XGBoost
│       │   ├── lgb_model.pkl             # LightGBM
│       │   ├── rf_model.pkl              # Random Forest
│       │   ├── mlp_model.pkl             # MLP Neural Network
│       │   ├── stacking_model.pkl        # Stacking Ensemble
│       │   ├── label_encoder.pkl         # Label encoder
│       │   ├── model_metadata.json       # Model metadata
│       │   ├── evaluation_report.json    # Báo cáo đánh giá
│       │   ├── stage1_603/               # ViHealthBERT 603-class classifier
│       │   └── hierarchical/             # Hierarchical models
│       │       ├── level1_group/         # Level 1: 10-class group classifier
│       │       └── level2_*/             # Level 2: per-group classifiers
│       ├── services/                     # 12 service modules
│       │   ├── prediction_service.py     # V1 ML ensemble inference
│       │   ├── data_assets.py            # Feature engineering + synthetic data
│       │   ├── textify.py                # UI fields → clinical text
│       │   ├── stage1_classifier.py      # ViHealthBERT 603-class classifier
│       │   ├── icd10_retriever.py        # ICD-10 semantic search (12.219 codes)
│       │   ├── hierarchical_classifier.py # V2: L1 → L2 → Retriever
│       │   ├── pipeline_v3.py            # V3: L1 + Retriever (no L2)
│       │   ├── rag_engine.py             # RAG: ICD-10 + guidelines → prompt
│       │   ├── clinical_diagnosis.py     # AI #1: Clinical Diagnosis Assistant
│       │   ├── medical_chat.py           # AI #2: Medical Chatbot
│       │   ├── clinical_summary.py       # AI #3: Discharge Summary Generator
│       │   └── llm_client.py             # LLM Router (Gemini + Ollama)
│       ├── tools/                        # Utility scripts
│       │   └── generate_icd10_catalog.py # Parse Excel ICD-10 workbook → JSON
│       └── tests/                        # AI unit/integration tests
│           ├── test_api_v2.py
│           ├── test_pipeline.py
│           ├── test_icd10_retriever.py
│           └── test_textify.py
├── tests/                                # .NET test project
├── config/
│   └── system-settings.json
├── docs/
│   └── luan-van-bao-cao/                 # Báo cáo + slide bảo vệ
├── start.bat                             # Chạy full (ASP.NET + Flask AI)
├── start-web.bat                         # Chạy ASP.NET riêng
└── start.sh                              # Linux/macOS start script
```

## 4. Các phân hệ chính

### 4.1. Xác thực và phân quyền

Hệ thống dùng JWT để xác thực người dùng. Sau khi đăng nhập thành công, client nhận access token (60 phút) và refresh token (7 ngày). Access token được dùng để gọi API cần đăng nhập, refresh token dùng để cấp lại access token khi token cũ hết hạn.

Endpoint chính:

```text
POST /api/auth/login
POST /api/auth/refresh
POST /api/auth/logout
```

### 4.2. Quản lý người dùng và vai trò

Admin có thể quản lý tài khoản trong hệ thống. Mỗi tài khoản gắn với một vai trò:

- `Admin`: quản trị hệ thống.
- `Doctor`: bác sĩ khám bệnh.
- `Receptionist`: lễ tân/tiếp nhận.

### 4.3. Quản lý bệnh nhân

Lưu thông tin hành chính và liên hệ của người bệnh. Dữ liệu nhạy cảm (CCCD, SĐT) được mã hóa AES-256.

### 4.4. Quản lý khoa và bác sĩ

Phân hệ khoa và bác sĩ phục vụ đặt lịch, phân công khám và thống kê. 5 khoa: Nội tổng quát, Ngoại, Sản, Nhi, Tai Mũi Họng.

### 4.5. Quản lý lịch hẹn

Trạng thái lịch hẹn: `Pending` → `Confirmed` → `Completed` / `Cancelled` / `No Show`.

Flow cơ bản:
1. Lễ tân tạo lịch hẹn cho bệnh nhân.
2. Lịch hẹn được gán bác sĩ/khoa.
3. Trạng thái chuyển từ chờ xác nhận sang đã xác nhận.
4. Khi bệnh nhân đến khám, hồ sơ khám được tạo.
5. Sau khi khám xong, lịch hẹn chuyển sang hoàn tất.

### 4.6. Hồ sơ khám bệnh

Hồ sơ khám bệnh là phân hệ trung tâm. Mỗi hồ sơ gắn với bệnh nhân, bác sĩ, triệu chứng, sinh hiệu, chẩn đoán, gợi ý AI và đơn thuốc.

Endpoint chính:

```text
POST   /api/medical-records
GET    /api/medical-records/{id}
PATCH  /api/medical-records/{id}/vital-signs
PATCH  /api/medical-records/{id}/diagnosis
POST   /api/medical-records/{id}/ai-predict          # V1 ML ensemble
POST   /api/medical-records/{id}/ai-diagnose          # LLM diagnosis (AI #1)
POST   /api/medical-records/{id}/ai-summary           # LLM summary (AI #3)
POST   /api/medical-records/{id}/ai-feedback          # Bác sĩ phản hồi
```

### 4.7. Triệu chứng

Danh mục 40 triệu chứng chuẩn nội bộ, dùng cho cả V1 (one-hot encoding) và V2/V3 (textify).

### 4.8. Danh mục bệnh ICD-10

Hệ thống có danh mục ICD-10 đầy đủ 12.219 mã từ 4469/QĐ-BYT-2020. AI hỗ trợ 603 bệnh thuộc 10 nhóm ICD-10 chính.

### 4.9. Thuốc và đơn thuốc

Quản lý danh mục thuốc, tạo đơn thuốc, kê đơn gắn với hồ sơ khám.

### 4.10. AI Chat & Cấu hình AI

- **AI Chat**: Bác sĩ có thể chat với AI để tra cứu kiến thức y khoa, có RAG context từ ICD-10 và phác đồ.
- **AI Settings**: Admin cấu hình Gemini API key (AES-encrypted), Ollama URL, model, provider priority.

### 4.11. Nhật ký hệ thống

Ghi nhận thao tác quan trọng: người thực hiện, hành động, module, record, giá trị cũ/mới, IP.

### 4.12. Cấu hình và bảo trì hệ thống

Cấu hình cơ sở khám, sao lưu/phục hồi database, quản lý trạng thái hệ thống.

## 5. Phân quyền

| Chức năng | Admin | Doctor | Receptionist |
|---|---|---|---|
| Đăng nhập | Có | Có | Có |
| Quản lý người dùng | Có | Không | Không |
| Quản lý vai trò | Có | Không | Không |
| Xem dashboard | Có | Có (giới hạn) | Có (giới hạn) |
| Quản lý bệnh nhân | Có | Xem/Cập nhật khi khám | Có |
| Quản lý khoa | Có | Xem | Xem |
| Quản lý bác sĩ | Có | Xem | Xem |
| Quản lý lịch hẹn | Có | Xem lịch liên quan | Có |
| Tạo hồ sơ khám | Có | Có | Có (tiếp nhận) |
| Khám bệnh và chẩn đoán | Không | Có | Không |
| Gọi AI V1 (symptom-based) | Không | Có | Không |
| Gọi AI #1 (LLM diagnosis) | Không | Có | Không |
| Gọi AI #3 (LLM summary) | Không | Có | Không |
| AI Chat (AI #2) | Không | Có | Không |
| Kê đơn thuốc | Không | Có | Xem/hỗ trợ |
| Cấu hình AI settings | Có | Không | Không |
| Xem logs hệ thống | Có | Không | Không |
| Sao lưu/phục hồi | Có | Không | Không |

## 6. Tổng quan kiến trúc AI

AI trong EMRSystem gồm **3 pipeline song song** và **3 dịch vụ LLM**, mỗi pipeline có luồng input → processing → output riêng:

### 6.1. Kiến trúc tổng thể

```
┌─────────────────────────────────────────────────────────────────┐
│                    ASP.NET CORE BACKEND                          │
│  MedicalRecordService → gọi Flask AI → lưu AISuggestion vào DB  │
└──────────────────────────┬──────────────────────────────────────┘
                           │ HTTP
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│                    FLASK AI SERVICE (:5000)                      │
│                                                                  │
│  ┌───────────────┐  ┌──────────────────┐  ┌──────────────────┐  │
│  │  V1 PIPELINE  │  │  V2/V3 PIPELINE  │  │  LLM SERVICES    │  │
│  │  (Classic ML) │  │  (NLP + Search)  │  │  (RAG + LLM)     │  │
│  │               │  │                  │  │                  │  │
│  │ XGBoost       │  │ ViHealthBERT     │  │ Gemini/Ollama    │  │
│  │ LightGBM      │  │ ICD-10 Retriever │  │ RAG Engine       │  │
│  │ Random Forest │  │ 12.219 codes     │  │ Clinical Guides  │  │
│  │ MLP           │  │                  │  │                  │  │
│  │ Stacking      │  │                  │  │                  │  │
│  └───────┬───────┘  └────────┬─────────┘  └────────┬─────────┘  │
│          │                   │                      │            │
│          ▼                   ▼                      ▼            │
│  /api/predict          /api/predict-v2       /api/diagnose      │
│                        /api/predict-v3       /api/chat          │
│                                              /api/summary       │
└─────────────────────────────────────────────────────────────────┘
```

### 6.2. Bảng so sánh 3 pipeline AI

| | V1 (Classic ML) | V2 (Hierarchical NLP) | V3 (L1 + Retriever) |
|---|---|---|---|
| **Input** | symptom_ids (int[]) + vitals + age/gender | symptoms (text[]) + clinical_data | symptoms (text[]) + clinical_data |
| **Model** | XGBoost, LightGBM, RF, MLP, Stacking | ViHealthBERT L1 + 10 L2 classifiers | ViHealthBERT L1 + Retriever |
| **Số class** | 66 diseases (Kaggle mapping) | L1: 10 nhóm, L2: 15-170 bệnh/nhóm | L1: 10 nhóm → 12.219 ICD-10 |
| **Features** | 833 features (engineered) | Clinical text (128 tokens) | Clinical text (128 tokens) |
| **Output** | 1 disease + confidence + top-3 | Nhóm → Top-10 bệnh → Top-3 ICD-10 | Top-N ICD-10 codes + similarity |
| **Endpoint** | POST /api/predict | POST /api/predict-v2 | POST /api/predict-v3 |
| **Training** | Local CPU: train_models.py | Lightning.ai GPU: ViHealthBERT | Lightning.ai GPU |
| **Accuracy** | ~80% (V1 synthetic 36-class) | L1: ~75-85% (expected) | N/A (retrieval-based) |

### 6.3. Bảng so sánh 3 dịch vụ LLM

| | AI #1: Diagnosis | AI #2: Chat | AI #3: Summary |
|---|---|---|---|
| **Mục đích** | Chẩn đoán lâm sàng có lập luận | Tra cứu y khoa hội thoại | Tóm tắt bệnh án xuất viện |
| **Input** | Patient data (triệu chứng, vitals, tiền sử...) | Chat history + context | Full medical record |
| **Output** | JSON (diagnosis, reasoning, tests, warnings) | Markdown text | Markdown (6-section discharge summary) |
| **RAG** | ICD-10 codes + clinical guidelines | ICD-10 codes + guidelines | Không dùng RAG |
| **Endpoint** | POST /api/diagnose | POST /api/chat | POST /api/summary |
| **Timeout** | 45s | 60s | 60s |
| **LLM Provider** | Gemini → fallback Ollama | Gemini → fallback Ollama | Gemini → fallback Ollama |

## 7. AI Pipeline V1: Classic ML Ensemble

### 7.1. Luồng dữ liệu: Input → Processing → Output

```
INPUT                          PROCESSING                              OUTPUT
───────────────────────────────────────────────────────────────────────────────────
symptom_ids: [1,2,3,25]   →   MultiLabelBinarizer (40 dims)       →  disease_name
age: 30                    →   Age normalize (0-1)                 →  icd10_code
gender: "Nam"              →   Gender encode (0/1)                 →  confidence
temperature: 38.5          →   Vital signs (14 dims)               →  model_version
blood_pressure: "120/80"   →   Clinical notes (32 dims)            →  top_candidates
heart_rate: 90             →   Engineered features:                →  low_confidence_warning
respiratory_rate: 20       →     - symptom_count
weight: 70                 →     - severity_score
height: 170                →     - 9 group_ratios
clinical_notes: "ho, sot"  →     - chronicity_score
                            →     - symptom_pairs
                            →   TOTAL: 833 features
                            →   Ensemble voting (5 models)
                            →   Majority vote + confidence tie-break
```

### 7.2. Feature Engineering chi tiết

**Feature cơ bản (88 dims):**
- 40 symptom binary features (MultiLabelBinarizer).
- 2 demographic: age (normalized 0-100), gender (0=male, 1=female, 0.5=other).
- 14 vital sign features: temperature, systolic/diastolic BP, heart rate, respiratory rate, weight, height, BMI, binary flags (fever >37.8, hypertension >140/90, tachycardia >100, tachypnea >22, overweight BMI>25, underweight BMI<18.5).
- 32 clinical note features: presence detection of 30 clinical term aliases + note length.

**Feature mở rộng (745 dims):**
- `symptom_count_normalized`: số lượng triệu chứng / 40.
- `severity_score`: điểm mức độ nặng (khó thở, đau ngực, tiểu máu, nôn ra máu, sụt cân).
- 9 `group_ratios`: tỉ lệ triệu chứng trong mỗi nhóm hệ cơ quan (hô hấp, tim mạch, tiêu hóa, thần kinh, da liễu, cơ xương khớp, tiết niệu, nội tiết, toàn thân).
- `chronicity_score`: điểm bệnh mãn tính.
- Symptom co-occurrence pairs: các cặp triệu chứng cùng xuất hiện.
- Symptom triple interactions.

**Tổng feature vector: ~833 features.**

### 7.3. Ensemble Voting

```
Feature Vector (833 dims)
    │
    ├── XGBoost   → predict_proba → top ICD-10 + confidence
    ├── LightGBM  → predict_proba → top ICD-10 + confidence
    ├── Random Forest → predict_proba → top ICD-10 + confidence
    ├── MLP       → predict_proba → top ICD-10 + confidence
    └── Stacking  → predict_proba → top ICD-10 + confidence
                                      │
                                      ▼
                              Majority Voting
                         (weighted by confidence sum)
                                      │
                                      ▼
                        Final: disease_name, icd10_code,
                        confidence, top-3 candidates
```

Confidence thresholds:
- < 60%: low confidence warning.
- < 40%: very low confidence — "AI không đủ tự tin, bác sĩ cần đánh giá độc lập".

### 7.4. Endpoint: POST /api/predict

Request:
```json
{
  "symptom_ids": [1, 2, 3, 25],
  "age": 30,
  "gender": "Nam",
  "temperature": 38.5,
  "blood_pressure": "120/80",
  "heart_rate": 90,
  "respiratory_rate": 20,
  "weight": 70,
  "height": 170,
  "clinical_notes": "ho khan, sot nhe 2 ngay"
}
```

Response:
```json
{
  "success": true,
  "data": {
    "is_available": true,
    "disease_name": "Viêm phế quản cấp, không đặc hiệu",
    "icd10_code": "J20.9",
    "confidence": 45.63,
    "model_version": "EMR-AI-2026.05.24-v2",
    "low_confidence_warning": true,
    "details": {
      "xgboost": { "disease_name": "...", "confidence": 50.2 },
      "lightgbm": { "disease_name": "...", "confidence": 42.1 },
      "random_forest": { "disease_name": "...", "confidence": 38.5 },
      "mlp": { "disease_name": "...", "confidence": 41.0 },
      "stacking": { "disease_name": "...", "confidence": 46.7 },
      "ensemble_votes": { "J20.9": 3, "J06.9": 2 },
      "ensemble_candidates": [...]
    }
  }
}
```

### 7.5. Train V1

Dữ liệu train là synthetic dataset sinh từ `ai_supported_diseases.json` (35 bệnh + UNKNOWN = 36 class).

```bash
cd src/EMRSystem.AI
python train_models.py --samples 10800 --seed 20260524
```

Thông số train:
```text
Samples: 10,800
Classes: 36
Features: 833
Best model: XGBoost
Comorbidity rate: 0.04
Noise lambda: 0.1
```

Artifacts sau train: xgb_model.pkl, lgb_model.pkl, rf_model.pkl, mlp_model.pkl, stacking_model.pkl, label_encoder.pkl, model_metadata.json, evaluation_report.json.

## 8. AI Pipeline V2: Hierarchical NLP (Level 1 + Level 2 + Retriever)

### 8.1. Luồng dữ liệu: Input → Processing → Output

```
INPUT                                  PROCESSING                           OUTPUT
───────────────────────────────────────────────────────────────────────────────────
symptoms: ["ho", "sot", "kho tho"]  →  textify()                          →  group
clinical_data: {                     →  "Trieu chung: ho, sot, kho tho.   →  group_confidence
  age: 30,                            →   Tuoi: 30. Gioi tinh: Nam.       →  top_diseases (10)
  gender: "Nam",                      →   Sinh hieu: Nhiet do 38.5C..."   →  icd10_codes (3)
  temperature: 38.5,                          │                           →  inference_time_ms
  blood_pressure: "120/80",                   ▼
  heart_rate: 90,                   ┌─────────────────────┐
  respiratory_rate: 20,             │ LEVEL 1: ViHealthBERT │
  clinical_notes: "ho 2 ngay"       │ 10-class Group       │
}                                   │ Classifier           │
                                    │ → "Hô hấp" (0.87)   │
                                    └─────────┬───────────┘
                                              │
                                              ▼
                                    ┌─────────────────────┐
                                    │ LEVEL 2: ViHealthBERT │
                                    │ In-Group Disease     │
                                    │ Classifier           │
                                    │ → [Viêm phế quản:    │
                                    │    0.89, Viêm phổi:  │
                                    │    0.76, ...] x10    │
                                    └─────────┬───────────┘
                                              │
                                              ▼
                                    ┌─────────────────────┐
                                    │ RETRIEVER: ICD-10    │
                                    │ Semantic Search      │
                                    │ 12.219 codes         │
                                    │ Cosine similarity    │
                                    │ → J20.9, J18.9, J45  │
                                    └─────────┬───────────┘
                                              │
                                              ▼
                                    Combined Score =
                                    L2_confidence * similarity
                                    → Top-3 ICD-10 codes
```

### 8.2. Textify: Bước chuyển đổi structured → text

Module `textify.py` chuyển form UI thành văn bản lâm sàng tiếng Việt:

```
Input fields:
  chief_complaint: "ho, sot"
  symptom_ids: [1, 2, 3, 25]
  clinical_notes: "ho khan 2 ngay, khong co dom"
  temperature: 38.5, blood_pressure: "120/80"
  heart_rate: 90, respiratory_rate: 20
  age: 30, gender: "Nam"

→ textify()

Output text:
"Ly do kham: ho, sot. Trieu chung: Ho, Sot, Kho tho, Dau nguc.
Tuoi: 30. Gioi tinh: Nam. Ghi chu lam sang: ho khan 2 ngay, khong co dom.
Sinh hieu: Nhiet do 38.5C, Huyet ap 120/80, Nhip tim 90 l/p, Nhip tho 20 l/p"
```

Text này được dùng làm input cho tất cả model NLP (ViHealthBERT, PhoBERT, XLM-RoBERTa).

### 8.3. 10 nhóm ICD-10 (Level 1)

| Nhóm | Số bệnh | Ví dụ |
|---|---|---|
| Bệnh truyền nhiễm | ~80 | Sốt xuất huyết, Viêm gan, Lao |
| Cơ xương khớp | ~60 | Thoái hóa khớp, Gout, Đau lưng |
| Hô hấp | ~50 | Viêm phế quản, Viêm phổi, Hen |
| Khác | ~170 | Tiết niệu, Da liễu, Chấn thương... |
| Nội tiết/Dinh dưỡng/Chuyển hóa | ~40 | Đái tháo đường, Béo phì, Suy giáp |
| Thần kinh | ~40 | Đau đầu, Động kinh, Parkinson |
| Tiêu hóa | ~60 | Viêm dạ dày, Trào ngược, Tiêu chảy |
| Tuần hoàn | ~50 | Tăng huyết áp, Suy tim, Rối loạn nhịp |
| Tâm thần | ~40 | Trầm cảm, Lo âu, Mất ngủ |
| Ung bướu | ~30 | Ung thư phổi, Ung thư gan, U lành |

Lưu ý: nhóm "Khác" được merge từ "Khác (Tiết niệu/Sinh dục/Da liễu/Chấn thương...)" để đảm bảo ánh xạ nhất quán.

### 8.4. ICD-10 Semantic Retriever

**Mục đích:** Tìm kiếm ngữ nghĩa mã ICD-10 từ tên bệnh.

**Cơ chế:**
1. Encode query (tên bệnh) → vector 768 chiều bằng ViHealthBERT (mean pooling + L2 normalize).
2. Tính cosine similarity với 12.219 embeddings ICD-10 đã precompute.
3. Trả về top-k kết quả kèm similarity score và chapter.

**Precompute embeddings:**
```bash
cd src/EMRSystem.AI
python precompute_embeddings.py
```
Tạo ra `data/icd10_embeddings.npy` (12219, 768) float32 và `data/icd10_index.json`.

**Combined Score (V2):**
```
combined_score = level2_confidence * retriever_similarity
```
Kết quả được rerank theo combined score để lấy top-3 ICD-10 cuối cùng.

### 8.5. Endpoint: POST /api/predict-v2

Request:
```json
{
  "symptoms": ["ho", "sot", "kho tho", "dau nguc"],
  "clinical_data": {
    "age": 45,
    "gender": "Nam",
    "temperature": 38.5,
    "blood_pressure": "130/85",
    "heart_rate": 95,
    "respiratory_rate": 22,
    "clinical_notes": "ho khan 3 ngay, kho tho khi gan suc"
  }
}
```

Response:
```json
{
  "success": true,
  "group": "Hô hấp",
  "group_confidence": 0.87,
  "top_diseases": [
    { "disease": "Viêm phế quản cấp", "confidence": 0.89 },
    { "disease": "Viêm phổi mắc phải cộng đồng", "confidence": 0.76 }
  ],
  "icd10_codes": [
    {
      "code": "J20.9",
      "description": "Viêm phế quản cấp, không đặc hiệu",
      "confidence": 0.89,
      "similarity": 0.92,
      "combined_score": 0.8188
    }
  ],
  "pipeline_version": "hierarchical-v1",
  "inference_time_ms": 850.23
}
```

## 9. AI Pipeline V3: L1 Group + Retriever (không có Level 2)

### 9.1. Luồng dữ liệu: Input → Processing → Output

```
INPUT                                  PROCESSING                           OUTPUT
───────────────────────────────────────────────────────────────────────────────────
symptoms: ["ho", "sot"]             →  textify()                          →  icd10_codes (top-k)
clinical_data: {...}                →  clinical text                      →  groups (top-3)
                                            │                             →  candidate_count
MODE: "top3_union" (default)               ▼                             →  inference_time_ms
                                    ┌────────────────────┐
                                    │ LEVEL 1: Predict    │
                                    │ Top-3 groups        │
                                    │ + soft priors       │
                                    └────────┬───────────┘
                                             │
                                             ▼
                                    ┌────────────────────┐
                                    │ FILTER: Union all   │
                                    │ diseases from top-3 │
                                    │ groups              │
                                    └────────┬───────────┘
                                             │
                                             ▼
                                    ┌────────────────────┐
                                    │ RETRIEVER: Search   │
                                    │ within filtered set │
                                    │ Score = 0.7*sim +   │
                                    │         0.3*prior   │
                                    └────────┬───────────┘
                                             │
                                             ▼
                                    Rerank by combined score
                                    → Top-k ICD-10 codes
```

### 9.2. Ba chế độ hoạt động

| Mode | Mô tả |
|---|---|
| `retriever_only` | Tìm kiếm ngữ nghĩa trực tiếp trên toàn bộ 12.219 mã ICD-10, không qua Level 1. |
| `top1_filter` | Level 1 dự đoán nhóm top-1 → lọc catalog theo nhóm đó → tìm kiếm trong tập đã lọc. |
| `top3_union` **(default)** | Level 1 dự đoán top-3 nhóm → union tất cả bệnh trong 3 nhóm → tìm kiếm có trọng số group prior. |

**Công thức scoring V3:**
```
combined_score = 0.7 * similarity + 0.3 * group_prior
```
Trong đó `group_prior` là xác suất nhóm từ Level 1 softmax.

### 9.3. Endpoint: POST /api/predict-v3

Request:
```json
{
  "symptoms": ["ho", "sot"],
  "clinical_data": {
    "age": 30,
    "gender": "Nam"
  }
}
```
Query params: `?mode=top3_union&top_k=5`

Response:
```json
{
  "success": true,
  "mode": "top3_union",
  "icd10_codes": [
    {
      "code": "J06.9",
      "description": "Nhiễm khuẩn đường hô hấp trên, không đặc hiệu",
      "similarity": 0.89,
      "group_prior": 0.87,
      "combined_score": 0.884,
      "chapter": "Bệnh lý đường hô hấp"
    }
  ],
  "groups": ["Hô hấp", "Bệnh truyền nhiễm", "Tai Mũi Họng"],
  "candidate_count": 156,
  "pipeline_version": "v3",
  "inference_time_ms": 245.67
}
```

## 10. Dịch vụ LLM (AI #1, #2, #3)

### 10.1. Kiến trúc LLM

```
┌─────────────────────────────────────────┐
│              LLM Router                  │
│                                          │
│  Priority modes:                         │
│  • gemini_first (default)                │
│  • ollama_first                          │
│  • gemini_only                           │
│  • ollama_only                           │
│                                          │
│  Default models:                         │
│  • Gemini: gemini-3.1-flash-lite         │
│  • Ollama: qwen3:8b                      │
│                                          │
│  Temperature: 0.2                        │
│  Retry: exponential backoff (max 5)      │
└─────────────────────────────────────────┘
```

### 10.2. RAG Engine

Trước khi gọi LLM, RAG Engine augment prompt với:

**Nguồn 1 — ICD-10 Semantic Search:**
- Dùng ICD10Retriever tìm top-k mã ICD-10 liên quan đến triệu chứng.
- Format: `Mã ICD-10: J06.9 - Nhiễm khuẩn đường hô hấp trên (Độ tương đồng: 0.92)`

**Nguồn 2 — Clinical Guidelines:**
- Load từ `data/medical_guidelines.json` (có thể mở rộng).
- Mặc định chứa phác đồ 5 bệnh: Sốt xuất huyết, Tăng huyết áp, Đái tháo đường, Nhiễm khuẩn hô hấp, Đau đầu Migraine.
- Tìm guideline khớp với triệu chứng bằng keyword matching.

**Prompt template cho LLM:**
```
### GỢI Ý MÃ ICD-10 LIÊN QUAN:
1. Mã ICD-10: J06.9 - Nhiễm khuẩn đường hô hấp trên, không đặc hiệu (Độ tương đồng: 0.92)

### PHÁC ĐỒ ĐIỀU TRỊ LIÊN QUAN:
● Nhiễm khuẩn hô hấp cấp tính (J06)
  - Tiêu chuẩn chẩn đoán: ...
  - Nguyên tắc điều trị: ...
  - Xét nghiệm đề xuất: ...

### DỮ LIỆU BỆNH NHÂN:
[Patient data từ form khám bệnh]

Hãy đưa ra chẩn đoán gợi ý dựa trên thông tin trên.
```

### 10.3. AI #1: Clinical Diagnosis Assistant

**Endpoint:** `POST /api/medical-records/{id}/ai-diagnose` (gọi qua ASP.NET)
**Flask endpoint:** `POST /api/diagnose`

**Input:** Toàn bộ dữ liệu lâm sàng từ hồ sơ khám:
- Tuổi, giới tính, lý do khám, triệu chứng.
- Sinh hiệu (nhiệt độ, huyết áp, nhịp tim, nhịp thở, cân nặng, chiều cao).
- Bệnh sử (HPI), khám thực thể, tiền sử bệnh, dị ứng.
- Ghi chú lâm sàng.

**Output (JSON structured):**
```json
{
  "suggested_diagnosis": "Viêm phế quản cấp (J20.9)",
  "confidence": 0.85,
  "candidates": [
    { "icd10_code": "J20.9", "disease_name": "Viêm phế quản cấp", "confidence": 0.85, "source": "RAG" },
    { "icd10_code": "J45.9", "disease_name": "Hen phế quản", "confidence": 0.62, "source": "LLM" }
  ],
  "reasoning": [
    "Bệnh nhân có triệu chứng ho khan 3 ngày, sốt nhẹ 38.5C",
    "Không có dấu hiệu khó thở nặng, SpO2 bình thường → loại trừ viêm phổi nặng",
    "Tiền sử không có hen → ưu tiên viêm phế quản cấp"
  ],
  "recommended_tests": [
    "Công thức máu (đánh giá nhiễm trùng)",
    "X-quang phổi (loại trừ viêm phổi)",
    "CRP (đánh giá mức độ viêm)"
  ],
  "clinical_summary": "Bệnh nhân nam 45 tuổi, vào viện vì ho khan...",
  "warnings": ["Theo dõi dấu hiệu khó thở tiến triển"]
}
```

### 10.4. AI #2: Medical Knowledge Chatbot

**Endpoint:** `POST /api/ai-chat/sessions/{sessionId}/messages` (gọi qua ASP.NET)
**Flask endpoint:** `POST /api/chat`

**Tính năng:**
- Hội thoại nhiều lượt, có context từ lịch sử chat.
- Tự động RAG từ tin nhắn mới nhất của bác sĩ.
- Có thể gắn với hồ sơ khám để có context lâm sàng đầy đủ.
- Trả lời bằng Markdown format (dễ đọc trong UI).

### 10.5. AI #3: Clinical Summary Generator

**Endpoint:** `POST /api/medical-records/{id}/ai-summary` (gọi qua ASP.NET)
**Flask endpoint:** `POST /api/summary`

**Output:** Bản tóm tắt xuất viện 6 phần:
1. **I. THÔNG TIN CHUNG** — Tên, tuổi, giới tính, ngày khám.
2. **II. TÌNH TRẠNG VÀO VIỆN** — Lý do khám, triệu chứng chính.
3. **III. KẾT QUẢ KHÁM LÂM SÀNG & SINH HIỆU** — Vitals, khám thực thể.
4. **IV. CHẨN ĐOÁN LÂM SÀNG** — Chẩn đoán + mã ICD-10 (phải khớp với input).
5. **V. PHƯƠNG HƯỚNG ĐIỀU TRỊ** — Thuốc, liều dùng, hướng dẫn.
6. **VI. LỜI KHUYÊN & LỊCH TÁI KHÁM** — Dặn dò, hẹn tái khám.

**Rule nghiêm ngặt:** Phần IV phải dùng chính xác mã ICD-10 từ input, không được LLM tự suy diễn.

Luôn kèm disclaimer: "*Bản tóm tắt được hỗ trợ tổng hợp bởi AI, bác sĩ cần đối chiếu và xác nhận tính chính xác trước khi ký.*"

## 11. Train AI Pipeline V2/V3 trên Lightning.ai

### 11.1. Tổng quan

Training ViHealthBERT (và PhoBERT, XLM-RoBERTa) yêu cầu GPU. Sử dụng Lightning.ai Studio với GPU T4 (free tier, 22h/tháng) hoặc L4.

### 11.2. Dữ liệu train: ViMedical_Disease

| Thuộc tính | Giá trị |
|---|---|
| Tổng samples | 12.060 |
| Số bệnh (diseases) | 603 |
| Số nhóm ICD-10 | 10 |
| Định dạng | Clinical text tiếng Việt |

**Cấu trúc label:**
- Level 1: 603 diseases → map vào 10 ICD-10 chapter groups (qua `disease_to_group.json`).
- Level 2: Mỗi group có 15-170 diseases riêng.

**Train/test split:**
- Level 1: 80/20 stratified trên 10 nhóm.
- Level 2: Mỗi nhóm split 80/20 riêng.

### 11.3. Quy trình train

```bash
# 1. Upload code lên Lightning Studio
#    - lightning_train_all.py
#    - requirements_lightning.txt

# 2. Cài dependencies
pip install -r requirements_lightning.txt

# 3. Train
python lightning_train_all.py
```

**Thời gian dự kiến (GPU T4):**

| Model | VRAM | Thời gian |
|---|---|---|
| ViHealthBERT Level 1 (10-class) | ~3 GB | ~20 min |
| PhoBERT Level 1 (10-class) | ~3 GB | ~20 min |
| XLM-RoBERTa Level 1 (10-class) | ~3 GB | ~20 min |
| 10x ViHealthBERT Level 2 (per-group) | ~3 GB/model | ~20 min/group |
| **Tổng (Level 1 + Level 2)** | | **~3-4h** |

### 11.4. Artifacts sau train

Download từ Lightning Studio về thư mục `src/EMRSystem.AI/models/`:

```
models/
├── stage1_603/                    # ViHealthBERT 603-class (tùy chọn)
│   ├── config.json
│   ├── model.safetensors
│   ├── label_encoder.pkl
│   └── label_classes.txt
│
└── hierarchical/                  # Hierarchical pipeline
    ├── hierarchical_metadata.json
    ├── disease_to_group.json
    ├── icd10_group_mapping.json
    ├── level1_group/              # Level 1: 10-class group classifier
    │   ├── config.json
    │   ├── model.safetensors
    │   ├── tokenizer_config.json
    │   ├── vocab.txt, bpe.codes
    │   ├── label_classes.txt
    │   └── label_encoder_classes.npy
    │
    ├── level2_benh_truyen_nhiem/
    ├── level2_co_xuong_khop/
    ├── level2_ho_hap/
    ├── level2_khac/
    ├── level2_noi_tiet/
    ├── level2_than_kinh/
    ├── level2_tieu_hoa/
    ├── level2_tuan_hoan/
    ├── level2_tam_than/
    └── level2_ung_buou/
        ├── config.json
        ├── model.safetensors
        ├── label_classes.txt
        └── icd10_diseases.json
```

### 11.5. Kết quả thực nghiệm V1 (đã train)

Train trên synthetic dataset 10.800 samples, 36 classes, 833 features:

| Model | Accuracy | Macro-F1 |
|---|---|---|
| XGBoost | 80.93% | 80.64% |
| Stacking Ensemble | 79.54% | 79.31% |
| Random Forest | 78.94% | 78.55% |
| Logistic Regression | 78.56% | 78.37% |
| MLP (Neural Network) | 76.25% | 75.97% |

**Lưu ý:** Kết quả trên là synthetic dataset, không phải dữ liệu bệnh án thực tế.

### 11.6. Kết quả thực nghiệm V2 (dự kiến)

| Giai đoạn | Chỉ số | Dự kiến |
|---|---|---|
| Level 1 (10 nhóm) | Accuracy | 75-85% |
| Level 1 (10 nhóm) | Macro-F1 | 75-85% |
| Level 2 (TB 10 nhóm) | Accuracy TB | 60-75% |
| Retriever | MRR | > 0.80 |
| Retriever | Precision@3 | > 85% |
| End-to-End | Top-3 Accuracy | 60-75% |
| End-to-End | MRR | > 0.60 |
| Tổng latency | Level 1 + 2 + Retriever | < 2s |

## 12. Database Schema (AI-related entities)

### 12.1. Entity Relationship

```
MedicalRecord (1) ────── (1) AISuggestion ────── (1) AIFeedback
     │                        │
     │                        ├── SuggestedDiagnosis (text)
     │                        ├── ModelVersion (text)
     │                        ├── Confidence (decimal)
     │                        ├── CandidatesJson (nvarchar(max))
     │                        ├── ReasoningJson (nvarchar(max))
     │                        ├── RecommendedTests (nvarchar(max))
     │                        ├── ClinicalSummary (nvarchar(max))
     │                        ├── Warnings (nvarchar(max))
     │                        └── ProviderUsed (text)
     │
     ├── AIChatSession (1:N)
     │        │
     │        └── AIChatMessage (1:N)
     │                ├── Role: "user" | "model"
     │                ├── Content (nvarchar(max))
     │                └── ContextJson (nvarchar(max))
     │
     └── RecordSymptom (1:N) → Symptom
```

### 12.2. AISettings (key-value, encrypted)

| Key | Mô tả | Encrypted |
|---|---|---|
| `gemini_api_key` | Google Gemini API key | Có (AES-256) |
| `gemini_model` | Model ID (gemini-3.1-flash-lite) | Không |
| `ollama_base_url` | Ollama server URL | Không |
| `ollama_model` | Ollama model name (qwen3:8b) | Không |
| `provider_priority` | gemini_first / ollama_first / ... | Không |
| `ai_disclaimer` | Disclaimer text hiển thị trong UI | Không |

## 13. Flow làm việc tổng quát

### 13.1. Flow đăng nhập

1. Người dùng nhập username và password.
2. Backend kiểm tra tài khoản và xác minh mật khẩu bằng BCrypt.
3. Nếu hợp lệ, backend cấp access token (60 phút) và refresh token (7 ngày).
4. Client gửi access token trong header `Authorization: Bearer {token}`.
5. Khi access token hết hạn, client gọi `/api/auth/refresh` để lấy token mới.
6. Khi đăng xuất, refresh token bị thu hồi.

### 13.2. Flow tiếp nhận và đặt lịch

1. Lễ tân tìm bệnh nhân cũ hoặc tạo bệnh nhân mới.
2. Lễ tân chọn khoa, bác sĩ và thời gian khám.
3. Hệ thống tạo lịch hẹn ở trạng thái `Pending` hoặc `Confirmed`.
4. Bệnh nhân đến khám, lịch hẹn được chuyển sang trạng thái phù hợp.
5. Hồ sơ khám bệnh được tạo từ lịch hẹn hoặc từ bệnh nhân.

### 13.3. Flow khám bệnh (đầy đủ 3 lớp AI)

1. Bác sĩ mở hồ sơ khám.
2. Bác sĩ ghi nhận lý do khám, triệu chứng và sinh hiệu.
3. **Tùy chọn 1 — V1 ML:** Bác sĩ chọn symptom IDs → gọi `/api/predict` → nhận gợi ý bệnh + confidence từ ensemble 5 model.
4. **Tùy chọn 2 — V2/V3 NLP:** Bác sĩ nhập triệu chứng dạng text → hệ thống gọi `/api/predict-v2` hoặc `/api/predict-v3` → nhận nhóm bệnh + top ICD-10 codes.
5. **Tùy chọn 3 — LLM Diagnosis (AI #1):** Bác sĩ gọi `/api/diagnose` → AI phân tích toàn bộ dữ liệu lâm sàng, trả về chẩn đoán có lập luận + đề xuất xét nghiệm + cảnh báo.
6. Bác sĩ xem gợi ý, đối chiếu chuyên môn và cập nhật chẩn đoán chính thức.
7. Bác sĩ gửi phản hồi (đồng ý/từ chối) qua `/api/ai-feedback`.
8. Nếu cần, bác sĩ dùng AI Chat (AI #2) để tra cứu thêm kiến thức y khoa.
9. Bác sĩ kê đơn thuốc.
10. Bác sĩ có thể gọi AI Summary (AI #3) để sinh tóm tắt bệnh án.
11. Hồ sơ được hoàn tất và lưu lại.

### 13.4. Flow AI Chat

1. Bác sĩ tạo chat session (có thể gắn với hồ sơ khám).
2. Bác sĩ gửi tin nhắn → hệ thống lưu vào DB, load toàn bộ lịch sử chat.
3. Hệ thống gọi RAG Engine lấy ICD-10 codes + guidelines liên quan.
4. Prompt được augment với RAG context + lịch sử chat + clinical record context.
5. LLM (Gemini → fallback Ollama) trả lời bằng Markdown.
6. Response được lưu vào DB và trả về client.

## 14. Dữ liệu và đồng bộ danh mục

Hệ thống có các service đồng bộ dữ liệu tham chiếu:

- `SymptomCatalogSyncService`: đồng bộ symptom vocabulary giữa DB và AI data.
- `DiseaseCatalogSyncService`: đồng bộ ICD-10/disease catalog giữa DB và AI data.
- `Icd10CatalogController`: browse và sync danh mục ICD-10.

Mục đích:
- Đảm bảo danh mục trong database khớp với dữ liệu AI.
- Giúp giao diện quản trị hiển thị triệu chứng và mã bệnh thống nhất.
- Tránh sai lệch giữa hồ sơ khám và input của model.

## 15. Cài đặt và chạy toàn hệ thống

### 15.1. Yêu cầu

- .NET 8 SDK.
- SQL Server (hoặc LocalDB).
- Python 3.10+.
- Git.
- (Tùy chọn) Ollama nếu dùng local LLM.
- (Tùy chọn) Google Gemini API key nếu dùng cloud LLM.

### 15.2. Khởi tạo database

```bash
dotnet ef database update --project src/EMRSystem.Infrastructure --startup-project src/EMRSystem.Web
```

### 15.3. Cài đặt AI Service

```bash
cd src/EMRSystem.AI
python -m venv venv

# Windows
venv\Scripts\activate
pip install -r requirements.txt

# Linux/Mac
source venv/bin/activate
pip install -r requirements.txt
```

### 15.4. Train AI (nếu chưa có model artifacts)

**Train V1 (scikit-learn):**
```bash
cd src/EMRSystem.AI
python train_models.py --samples 10800 --seed 20260524
```

**Train V2/V3 (ViHealthBERT - cần GPU):**
Xem hướng dẫn chi tiết tại `src/EMRSystem.AI/LIGHTNING_GUIDE.md`.

**Precompute ICD-10 embeddings (cho V2/V3):**
```bash
cd src/EMRSystem.AI
python precompute_embeddings.py
```

### 15.5. Chạy nhanh trên Windows

```bash
start.bat
```
Script này chạy cả ASP.NET app và Flask AI service.

### 15.6. Chạy từng phần

**Web:**
```bash
start-web.bat
# hoặc
dotnet run --project src/EMRSystem.Web
```

**AI Service:**
```bash
cd src/EMRSystem.AI
venv\Scripts\python app.py
```
Mặc định: `http://localhost:5000`

Nếu dữ liệu seed thay đổi, kiểm tra lại trong `src/EMRSystem.Infrastructure/Data/ApplicationDbContext.cs`.

## 17. API Endpoints đầy đủ

### Authentication
```text
POST   /api/auth/login
POST   /api/auth/refresh
POST   /api/auth/logout
```

### Users & Roles
```text
GET    /api/users
POST   /api/users
GET    /api/users/{id}
PATCH  /api/users/{id}/status
GET    /api/roles
```

### Patients
```text
GET    /api/patients
POST   /api/patients
GET    /api/patients/{id}
PATCH  /api/patients/{id}
```

### Appointments
```text
GET    /api/appointments
POST   /api/appointments
GET    /api/appointments/{id}
PATCH  /api/appointments/{id}/status
```

### Medical Records & AI
```text
POST   /api/medical-records
GET    /api/medical-records/{id}
PATCH  /api/medical-records/{id}/vital-signs
PATCH  /api/medical-records/{id}/diagnosis
POST   /api/medical-records/{id}/ai-predict      # V1: ML ensemble
POST   /api/medical-records/{id}/ai-diagnose      # AI #1: LLM diagnosis
POST   /api/medical-records/{id}/ai-summary       # AI #3: LLM summary
POST   /api/medical-records/{id}/ai-feedback      # Doctor feedback
```

### AI Chat
```text
POST   /api/ai-chat/sessions
GET    /api/ai-chat/sessions
GET    /api/ai-chat/sessions/{id}/messages
POST   /api/ai-chat/sessions/{id}/messages
POST   /api/ai-chat/sessions/{id}/close
```

### AI Settings
```text
GET    /api/system/ai-settings
POST   /api/system/ai-settings
POST   /api/system/ai-settings/test-gemini
POST   /api/system/ai-settings/ollama-status
```

### ICD-10 Catalog
```text
GET    /api/icd10-catalog
POST   /api/icd10-catalog/sync-diseases
```

### Departments, Doctors, Symptoms, Medicines, Prescriptions
```text
GET|POST /api/departments
GET|POST /api/doctors
GET|POST /api/symptoms
GET|POST /api/medicines
GET|POST /api/prescriptions
```

### System
```text
GET    /api/dashboard/stats
GET    /api/logs
POST   /api/system/backup
GET    /api/system/backups
POST   /api/system/restore
```

### Flask AI Service Endpoints
```text
GET    /health                          # Liveness + readiness
GET    /api/models                      # V1 model info
POST   /api/predict                     # V1: ML ensemble prediction
POST   /api/predict-v2                  # V2: Hierarchical NLP
GET    /api/predict-v2/info            # V2 pipeline info
POST   /api/predict-v3                  # V3: L1 + Retriever
GET    /api/predict-v3/info            # V3 pipeline info
POST   /api/diagnose                    # AI #1: LLM diagnosis (internal)
POST   /api/chat                        # AI #2: Medical chatbot (internal)
POST   /api/summary                     # AI #3: Clinical summary (internal)
POST   /api/gemini/test                 # Test Gemini connectivity
POST   /api/ollama/status               # Check Ollama server
POST   /api/ollama/pull                 # Pull Ollama model (SSE stream)
DELETE /api/ollama/models               # Delete Ollama model
```

## 18. Bảo mật

- Mật khẩu được băm bằng BCrypt (work factor 11).
- API dùng JWT để xác thực (HS256, 60 phút access token).
- Refresh token được lưu trong DB, có thể thu hồi.
- Dữ liệu nhạy cảm của bệnh nhân (CCCD, SĐT) được mã hóa AES-256.
- Gemini API key được mã hóa AES-256 trong DB.
- Các thao tác quan trọng được ghi log (người dùng, hành động, IP, thời gian).
- Production nên chạy HTTPS.
- Secret key, connection string và encryption key nên dùng biến môi trường, không hard-code.

## 19. Kiểm thử

### .NET Tests

```bash
dotnet test
```

Kết quả: 13/18 tests pass (72%).

- Working: JWT auth, role-based authorization, user listing, logs API, backup API, authorization checks.
- Partial: user create/update (validation issues in test setup), prescription APIs (FK constraints in InMemory DB).

### AI Tests

```bash
cd src/EMRSystem.AI
venv\Scripts\python -m unittest discover -s tests
```

Test files: test_api_v2.py, test_pipeline.py, test_icd10_retriever.py, test_textify.py.

## 20. Giới hạn hiện tại

- **V1 ML:** Dữ liệu train là synthetic, chưa phải dữ liệu bệnh án thực. 66 bệnh Kaggle mapping, không đầy đủ ICD-10.
- **V2/V3 NLP:** Cần GPU để train ViHealthBERT. Level 2 classifiers cần được train đầy đủ 10 nhóm. Error propagation: L1 misclassification → cascade sang L2.
- **LLM Services:** Phụ thuộc vào API key Gemini hoặc Ollama local. Chất lượng phụ thuộc vào model được chọn. Clinical guidelines còn hạn chế (5 bệnh mặc định).
- **Bảo mật:** Chưa có rate limiting, chưa audit log đầy đủ cho AI calls.
- **Hiệu năng:** Chưa load test, chưa tối ưu batch inference.

## 21. Hướng phát triển tiếp theo

- Thu thập dữ liệu bệnh án thực tế đã ẩn danh để train và đánh giá.
- Train đầy đủ 10 Level 2 classifiers với ViMedical_Disease dataset.
- Mở rộng clinical guidelines cho RAG engine (thêm phác đồ Bộ Y Tế).
- Thêm hierarchical classification chi tiết hơn (3-level: chapter → block → category).
- Tích hợp thêm LLM providers (Claude, GPT-4o).
- Thêm giải thích AI (SHAP/LIME) cho V1.
- Thêm báo cáo thống kê theo khoa, bác sĩ, bệnh và thời gian.
- Tối ưu inference latency với model quantization (ONNX, INT8).
- Thêm rate limiting, audit log cho AI calls.
- Viết thêm unit test cho AI services.

## 22. Tóm tắt

EMRSystem là hệ thống quản lý bệnh án điện tử có đầy đủ các phân hệ chính của phòng khám: người dùng, phân quyền, bệnh nhân, bác sĩ, khoa, lịch hẹn, hồ sơ khám, chẩn đoán, kê đơn, danh mục ICD-10, triệu chứng, thuốc, logs và cấu hình hệ thống.

Phần AI gồm **3 pipeline và 3 dịch vụ LLM**:

1. **V1 (Classic ML):** Ensemble 5 model scikit-learn (XGBoost best: 80.93% accuracy trên 36-class synthetic), 833 features, input = symptom IDs + vitals.

2. **V2/V3 (NLP + Semantic Search):** Hierarchical pipeline dùng ViHealthBERT — Level 1 phân loại 10 nhóm ICD-10 → Level 2 phân loại 603 bệnh → ICD-10 Retriever tìm kiếm ngữ nghĩa trên 12.219 mã. Input = clinical text tiếng Việt.

3. **LLM Clinical Assistant (RAG + Gemini/Ollama):** Chẩn đoán có lập luận (AI #1), Chatbot y khoa (AI #2), Tóm tắt bệnh án (AI #3). Dùng RAG Engine augment prompt với ICD-10 codes và clinical guidelines.

Tất cả được tích hợp qua Flask microservice, gọi từ ASP.NET Core backend qua HTTP. Model được train trên Lightning.ai GPU cloud với ViMedical_Disease dataset (12.060 samples, 603 diseases, 10 ICD-10 groups).
