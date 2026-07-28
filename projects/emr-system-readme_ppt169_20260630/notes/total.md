# Speaker Notes - EMRSystem Presentation

## Slide 01: Cover
- Chao mung quy thay co va cac ban den voi bao cao luan van EMRSystem
- He thong quan ly benh an dien tu tich hop AI danh cho phong kham vua va nho
- Du an duoc xay dung tren kien truc 3 tang .NET + Flask AI microservice

## Slide 02: Muc luc
- Bai trinh bay gom 6 phan chinh
- Chung ta se di qua tong quan he thong, cac phan he chinh, kien truc AI voi 3 pipeline, LLM clinical assistant, ket qua danh gia va cai dat trien khai

## Slide 03: Chapter - Tong quan he thong
- Phan nay gioi thieu ve kien truc tong the cua EMRSystem
- Cong nghe su dung va cau truc du an

## Slide 04: Tong quan du an
- EMRSystem la he thong quan ly benh an dien tu
- Kien truc 3 tang: Presentation, Business Logic, Data Access
- AI duoc tach thanh Flask microservice rieng biet
- 3 pipeline AI song song phuc vu cac muc dich khac nhau

## Slide 05: Cong nghe su dung
- Backend: ASP.NET Core 8, Entity Framework Core 8, SQL Server
- JWT Authentication, BCrypt hash mat khau, AES-256 ma hoa du lieu nhay cam
- AI Service: Python Flask + PyTorch + Transformers (ViHealthBERT) + scikit-learn + XGBoost
- LLM: Google Gemini API + Ollama local

## Slide 06: Cau truc du an
- 4 tang chinh: Web, Core, Infrastructure, AI
- Web chua Controllers, Views, Static assets
- Core la noi chua DTOs, Interfaces, Helpers - khong reference Infrastructure
- Infrastructure chua EF Core, Entities, Migrations, Services
- AI la Python Flask microservice, 12 service modules

## Slide 07: Chapter - Phan he chinh
- EMRSystem co 12 phan he, tu xac thuc den quan ly benh nhan, lich hen, kham benh
- Tich hop AI o nhieu lop: V1 ML, V2/V3 NLP, LLM Chat
- Co 3 vai tro: Admin, Doctor, Receptionist

## Slide 08: 12 Phan he chinh
- 12 cards cho 12 phan he
- Tu xac thuc &amp; phan quyen cho den nhat ky he thong va cau hinh
- Moi phan he deu phuc vu mot muc dich cu the trong quy trinh kham chua benh
- Luong kham benh chinh di tu tiep nhan -> kham -> AI goi y -> chan doan -> ke don

## Slide 09: Phan quyen he thong
- Bang phan quyen 3 vai tro: Admin (toan quyen), Doctor (kham benh + AI), Receptionist (tiep nhan)
- Admin co the quan ly nguoi dung, vai tro, xem logs, cau hinh he thong
- Doctor co the kham benh, goi AI (V1/V2/V3/LLM), AI Chat, ke don thuoc
- Receptionist quan ly benh nhan, lich hen, tiep nhan

## Slide 10: Chapter - Kien truc AI
- Phan nay trinh bay chi tiet 3 pipeline AI va 3 dich vu LLM
- Day la phan trong tam nhat cua he thong

## Slide 11: Kien truc AI tong the
- ASP.NET Core goi Flask AI microservice qua HTTP
- Flask chua 3 pipeline: V1 Classic ML, V2/V3 NLP, LLM Services
- Moi pipeline co API endpoint rieng
- 3 LLM services: Diagnosis, Chat, Summary

## Slide 12: So sanh 3 Pipeline AI
- Bang so sanh chi tiet: Input, Model, Class, Features, Output, Endpoint, Training, Accuracy
- V1: symptom IDs + vitals, 5-model ensemble, 833 features
- V2: clinical text, ViHealthBERT hierarchical, L1+L2+Retriever
- V3: L1 + Retriever direct, 3 modes

## Slide 13: V1 Pipeline Flow
- Input la symptom IDs + vitals + demographics
- Qua MultiLabelBinarizer, demographic features, vital signs, clinical notes
- Tong 833 features dau vao cho 5 models
- Ensemble voting: majority vote + confidence tie-break

## Slide 14: V1 Feature Engineering
- 88 features co ban: 40 symptom, 2 demographic, 14 vitals, 32 clinical notes
- 745 features engineered: symptom_count, severity_score, 9 group_ratios, chronicity_score, co-occurrence pairs
- 5 models: XGBoost, LightGBM, Random Forest, MLP, Stacking Ensemble

## Slide 15: V1 Ket qua thuc nghiem
- XGBoost best: 80.93% accuracy, 80.64% Macro-F1 tren 36-class synthetic
- Truoc toi uu chi dat ~60%, sau khi them feature engineering dat >80%
- Cai thien chinh: tang samples, feature engineering, chon XGBoost chinh, bo SVM

## Slide 16: V2 Pipeline Overview
- 3 giai doan: textify -> Level 1 -> Level 2 -> Retriever
- Combined score = L2_confidence x retriever_similarity
- Data: ViMedical Disease (12.060 samples, 603 diseases, 10 groups)

## Slide 17: Textify &amp; Level 1
- textify() chuyen structured form data -> clinical text tieng Viet
- Level 1: ViHealthBERT 10-class phan loai nhom ICD-10
- 10 nhom: Benh truyen nhiem, Co xuong khop, Ho hap, Khac, Noi tiet, Than kinh, Tieu hoa, Tuan hoan, Tam than, Ung buou
- Tong cong 603 benh

## Slide 18: Level 2 + ICD-10 Retriever
- Level 2: 10 per-group classifiers, 15-170 benh / nhom
- Retriever: ViHealthBERT embedding 768d, cosine similarity tren 12.219 ma ICD-10
- Luong xu ly: textify -> L1 group -> L2 diseases -> Retriever ICD-10 -> rerank

## Slide 19: V3 Pipeline
- V3 bo qua Level 2, dung L1 + Retriever truc tiep
- 3 modes: retriever_only, top1_filter, top3_union (default)
- Uu diem: khong can train 10 Level 2 classifiers, van coverage du 12.219 ma

## Slide 20: Chapter - LLM Clinical Assistant
- 3 dich vu LLM ho tro bac si trong qua trinh kham benh
- Dung RAG Engine de augment prompt voi ICD-10 codes va clinical guidelines

## Slide 21: LLM Architecture + RAG
- LLM Router: 4 priority modes (gemini_first, ollama_first, gemini_only, ollama_only)
- Default: Gemini gemini-3.1-flash-lite -> fallback Ollama qwen3:8b
- RAG Engine: ICD-10 semantic search + clinical guidelines -> prompt augmentation

## Slide 22: AI #1 Clinical Diagnosis
- Input: toan bo du lieu lam sang (age, vitals, HPI, physical exam, history...)
- Process: RAG retrieval -> prompt augmentation -> LLM -> JSON
- Output: suggested_diagnosis, confidence, candidates, reasoning, recommended_tests, warnings

## Slide 23: AI #2 Chatbot + AI #3 Summary
- AI #2: Chatbot y khoa nhieu luot, RAG context, Markdown output
- AI #3: Tom tat xuat vien 6-section chuan (I-VI)
- Chat flow: tao session -> gui message -> load history+RAG -> LLM tra loi

## Slide 24: So sanh 3 Dich vu LLM
- Bang so sanh: Muc dich, Input, Output, RAG, Endpoint, Timeout, Provider
- Diagnosis: JSON 45s, Chat: Markdown 60s, Summary: Markdown 60s
- AI #1 va #2 co RAG, AI #3 khong
- Tich hop: AI Chat Controller, AI Settings Controller, MedicalRecordService

## Slide 25: Chapter - Ket qua &amp; Danh gia
- Danh gia ket qua hien tai, gioi han va huong phat trien

## Slide 26: Ket qua thuc nghiem
- V1 da train: XGBoost 80.93% tot nhat
- V2 du kien: L1 75-85%, E2E 60-75%
- Gioi han: V1 synthetic data, V2/V3 chua train du, LLM phu thuoc API, chua load test

## Slide 27: So sanh tong the
- 3 pipeline bo sung cho nhau
- V1: nhanh (<100ms), symptom-based, goi y nhanh
- V2/V3: coverage rong (12.219 ICD-10), clinical text input
- LLM: clinical reasoning, co lap luan, chatbot

## Slide 28: Cai dat &amp; Trien khai
- 4 buoc: Init DB -> Cai AI deps -> Train models -> Run
- Tai khoan mac dinh: admin_khang / Password123
- Huong phat trien: du lieu thuc te, mo rong RAG guidelines, NLP tu do, SHAP/LIME

## Slide 29: API Endpoints
- .NET: 20 Controllers (Auth, Users, Patients, MedicalRecords, AIChat...)
- Flask AI: health, predict, predict-v2, predict-v3, diagnose, chat, summary
- MedicalRecordService (1571 lines) la bridge giua ASP.NET va Flask AI

## Slide 30: Database Schema
- 22 entities, 5 AI-specific
- MedicalRecord -> AISuggestion (1:1) -> AIFeedback (1:1)
- MedicalRecord -> AIChatSession (1:N) -> AIChatMessage (1:N)
- AISettings: key-value voi Gemini API key ma hoa AES-256
- Seed data: 3 roles, 11 users, 20 patients, 25 symptoms, 10 diseases...

## Slide 31: Ending
- Cam on quy thay co da lang nghe
- San sang tra loi cau hoi
