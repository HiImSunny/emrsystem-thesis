# emr-system-readme - Design Spec

> Human-readable design narrative. Machine-readable execution contract: `spec_lock.md`.

## I. Project Information

| Item | Value |
| ---- | ----- |
| **Project Name** | emr-system-readme |
| **Canvas Format** | PPT 16:9 (1280 x 720) |
| **Page Count** | 31 |
| **Design Style** | Attention-style technical + healthcare (medical_university layout base) |
| **Target Audience** | Hoi dong bao ve luan van CNTT, giang vien, sinh vien |
| **Use Case** | Bao ve luan van / bao cao du an |
| **Created Date** | 2026-06-30 |

## II. Canvas Specification

| Property | Value |
| -------- | ----- |
| **Format** | PPT 16:9 |
| **Dimensions** | 1280 x 720 px |
| **viewBox** | `0 0 1280 720` |
| **Margins** | left/right 40px, top 0px, bottom 35px |
| **Content Area** | x: 40-1240, y: 135-665 (content pages), y: 70-665 (free pages) |

## III. Visual Theme

### Theme Style

- **Style**: Attention-style technical + healthcare
- **Theme**: Light theme (white background + medical blue header)
- **Tone**: Professional, technical, data-driven, structured

### Color Scheme

| Role | HEX | Purpose |
| ---- | --- | ------- |
| **Background** | `#FFFFFF` | Page background |
| **Header bg** | `#0066B3` | Medical blue header bar |
| **Key message bg** | `#E6F3FA` | Light blue key message area |
| **Primary** | `#004080` | Deep medical blue — titles, chapter bg, icons |
| **Accent** | `#00A86B` | Life green — data highlights, success, health indicators |
| **Emphasis** | `#FF6B35` | Orange — left vertical bar, emphasis decor |
| **Body text** | `#1A202C` | Main body text |
| **Secondary text** | `#4A5568` | Captions, descriptions |
| **Tertiary text** | `#A0AEC0` | Footer, page numbers, dim text |
| **Border/divider** | `#E2E8F0` | Card borders, dividers |
| **Card surface** | `#F7FAFC` | Card background |
| **Card accent bg 1** | `#EBF4FA` | Light blue card (alternating rows) |
| **Card accent bg 2** | `#E8F5EE` | Light green card (alternating rows) |
| **Success** | `#38A169` | Positive indicators |
| **Warning** | `#E53E3E` | Issue/danger markers |

### Design Principles (Attention-style)

- Diagram-first: each technical concept gets a visual diagram/schema before text
- Component hierarchy: clear visual separation between architecture layers
- Spacing discipline: generous whitespace between logical blocks, 24px min gap
- Color as structure: blue for structure, green for data, orange for emphasis — never decorative only
- Tables use alternating row colors and clear headers
- Code/endpoint blocks use monospace in a distinct surface

## IV. Typography System

### Font Plan

**Concord — same family, weight-driven contrast:**

| Role | Chinese | English | Fallback tail |
| ---- | ------- | ------- | ------------- |
| **Title** | `"Microsoft YaHei"` | `"PingFang SC"` | `sans-serif` |
| **Body** | `"Microsoft YaHei"` | `"PingFang SC"` | `sans-serif` |
| **Code** | — | `Consolas, "Courier New"` | `monospace` |

**Per-role font stacks:**
- Title: `"Microsoft YaHei", "PingFang SC", sans-serif`
- Body: same as Title
- Code: `Consolas, "Courier New", monospace`

### Font Size Hierarchy

**Baseline**: Body = `22px` (live-presentation, relaxed)

| Purpose | Ratio to body | px Range | Weight |
| ------- | ------------- | -------- | ------ |
| Cover title | 2.5-5x | 55-110px | Bold |
| Chapter number | 280px | 280px | Bold |
| Chapter title | 52px | 52px | Bold |
| Page title (header) | 1.2-1.5x | 26-33px | Bold |
| Section title (in-content) | 1.1-1.3x | 24-28px | Bold |
| Subtitle | 1.0-1.2x | 22-26px | SemiBold |
| **Body** | **1x** | **22px** | Regular |
| Key message | 0.8-1.0x | 18-22px | Regular |
| Annotation/caption | 0.7-0.85x | 15-19px | Regular |
| Page number/footnote | 0.5-0.65x | 11-14px | Regular |
| Code | 0.7-0.85x | 15-19px | Regular |

## V. Layout Principles

### Page Structure (từ medical_university template)

| Area | Position/Height | Description |
| ---- | --------------- | ----------- |
| **Header** | y=0, h=70px | Medical blue bg + orange left bar + section/page title |
| **Key Message Bar** | y=70, h=50px | Light blue bg + green left bar + core insight |
| **Content Area** | y=135, h=515px | Main content — flexible layout |
| **Footer** | y=665, h=55px | Institution, section name, page number |

### Pattern Library

| Pattern | Suitable Scenarios |
| ------- | ----------------- |
| **Architecture diagram** | System overview, AI pipeline flow — boxes + arrows |
| **Asymmetric split (3:7)** | Diagram left, explanation right |
| **Two/three column cards** | Feature lists, model comparisons, tech stacks |
| **Table with header** | Performance results, comparisons, endpoint lists |
| **Top-bottom split** | Pipeline flow: input → processing → output |
| **Full-bleed chapter** | Chapter dividers (dark blue bg) |
| **Single column centered** | Cover, ending, key takeaway |
| **Card grid (2x2)** | Four-quadrant comparison |

## VI. Icon Usage Specification

### Source
- **Built-in icon library**: `tabler-outline`, stroke width `2`
- 36 icons synced to project `icons/`

### Icon Inventory

| Purpose | Icon Path |
| ------- | --------- |
| AI / Brain | `tabler-outline/brain` |
| ML / Robot | `tabler-outline/robot` |
| Code | `tabler-outline/code` |
| API | `tabler-outline/api` |
| Server | `tabler-outline/server` |
| Database | `tabler-outline/database` |
| Network | `tabler-outline/network` |
| Cloud | `tabler-outline/cloud-computing` |
| CPU / Processing | `tabler-outline/cpu` |
| Security / Lock | `tabler-outline/lock` |
| Shield | `tabler-outline/shield-lock` |
| Users | `tabler-outline/users-group` |
| Medical | `tabler-outline/stethoscope` |
| Health | `tabler-outline/health-recognition` |
| Heart rate | `tabler-outline/heart-rate-monitor` |
| Chart | `tabler-outline/chart-bar-popular` |
| Infographic | `tabler-outline/chart-infographic` |
| Report | `tabler-outline/report-medical` |
| Check | `tabler-outline/check` |
| Alert | `tabler-outline/alert-triangle` |
| Settings | `tabler-outline/settings` |
| Terminal | `tabler-outline/terminal-2` |
| Git | `tabler-outline/git-branch` |
| Search | `tabler-outline/search` |
| File | `tabler-outline/file-text` |
| Files | `tabler-outline/files` |
| List | `tabler-outline/list-search` |
| Book | `tabler-outline/book` |
| School | `tabler-outline/school` |
| Laptop | `tabler-outline/device-laptop` |
| Activity | `tabler-outline/activity-heartbeat` |
| Arrow up | `tabler-outline/arrow-big-up` |
| Shield user | `tabler-outline/user-shield` |
| Medical cross | `tabler-outline/medical-cross` |
| Microscope | `tabler-outline/microscope` |
| Pill | `tabler-outline/pill` |

## VII. Visualization Reference List

No chart templates — deck uses custom diagrams and tables, not statistical charts.

## VIII. Image Resource List

No images — deck uses text + diagrams + icons + tables only.

## IX. Content Outline

### Part 1: Mở đầu

#### P01 - Cover
- **Layout**: 01_cover template
- **Template**: `01_cover`
- **Title**: EMRSystem
- **Subtitle**: Hệ thống quản lý bệnh án điện tử tích hợp AI
- **Info**: Luận văn tốt nghiệp | DH22TIN01

#### P02 - Mục lục
- **Layout**: 02_toc template
- **Template**: `02_toc`
- **TOC items**: 1. Tổng quan & Công nghệ, 2. Phân hệ chính, 3. Kiến trúc AI (V1/V2/V3), 4. LLM Clinical Assistant, 5. Kết quả & Kết luận, 6. Cài đặt & Triển khai

### Part 2: Tổng quan & Công nghệ

#### P03 - Chapter: Tổng quan hệ thống
- **Layout**: 02_chapter template
- **Template**: `02_chapter`
- **Chapter**: 01 — Tổng quan hệ thống

#### P04 - Tổng quan dự án
- **Layout**: Free — left icon block + right text cards
- **Title**: EMRSystem — Hệ thống quản lý bệnh án điện tử
- **Key Message**: Hệ thống EMR 3-tier tích hợp 3 pipeline AI chẩn đoán cho phòng khám vừa và nhỏ
- **Content**: Mục tiêu (số hóa quy trình khám chữa bệnh + AI hỗ trợ bác sĩ), Kiến trúc 3 lớp (Web/Core/Infrastructure + Flask AI), 3 pipeline AI (V1 Classic ML, V2/V3 NLP, LLM Clinical Assistant)

#### P05 - Công nghệ sử dụng
- **Layout**: Free — 4-column icon cards
- **Title**: Công nghệ sử dụng
- **Key Message**: Stack công nghệ hiện đại: ASP.NET Core 8 + Python Flask AI + SQL Server
- **Content**: Backend (.NET 8, EF Core, JWT, BCrypt, AES-256), Frontend (Razor, Bootstrap, Lucide), AI Service (Flask, PyTorch, Transformers, scikit-learn, XGBoost, LightGBM), LLM (Gemini, Ollama, RAG)

#### P06 - Cấu trúc dự án
- **Layout**: Free — architecture layer diagram (3-tier + AI)
- **Title**: Cấu trúc dự án — Kiến trúc 3 tầng
- **Key Message**: Tách biệt Presentation (Web), Business Logic (Core), Data Access (Infrastructure) + Flask AI microservice
- **Content**: Sơ đồ 4 khối: EMRSystem.Web → EMRSystem.Core → EMRSystem.Infrastructure, EMRSystem.AI (Flask microservice)

### Part 3: Phân hệ chính

#### P07 - Chapter: Phân hệ chính
- **Layout**: 02_chapter template
- **Template**: `02_chapter`
- **Chapter**: 02 — Phân hệ chính

#### P08 - Tổng quan phân hệ
- **Layout**: Free — 3x4 card grid
- **Title**: 12 phân hệ chính của hệ thống
- **Key Message**: Hệ thống đầy đủ từ xác thực, quản lý bệnh nhân, lịch hẹn, khám bệnh, ICD-10, thuốc, đến AI và nhật ký
- **Content**: 12 cards: Xác thực & Phân quyền, Quản lý người dùng, Bệnh nhân, Khoa & Bác sĩ, Lịch hẹn, Hồ sơ khám bệnh, Triệu chứng, ICD-10, Thuốc & Đơn thuốc, AI Chat, Nhật ký hệ thống, Cấu hình hệ thống

#### P09 - Phân quyền
- **Layout**: Free — table
- **Title**: Phân quyền hệ thống
- **Key Message**: 3 vai trò: Admin (toàn quyền), Doctor (khám bệnh + AI), Receptionist (tiếp nhận)
- **Content**: Bảng phân quyền 3 cột (Admin / Doctor / Receptionist) x các chức năng chính

### Part 4: Kiến trúc AI

#### P10 - Chapter: Kiến trúc AI
- **Layout**: 02_chapter template
- **Template**: `02_chapter`
- **Chapter**: 03 — Kiến trúc AI

#### P11 - Kiến trúc AI tổng thể
- **Layout**: Free — architecture diagram (3 pipeline + 3 LLM services)
- **Title**: Kiến trúc AI — 3 Pipeline + 3 Dịch vụ LLM
- **Key Message**: ASP.NET gọi Flask AI qua HTTP; Flask chứa V1 Classic ML, V2/V3 NLP, và 3 LLM services
- **Content**: Sơ đồ kiến trúc tổng thể: ASP.NET Core → Flask AI Service → [V1 Pipeline | V2/V3 Pipeline | LLM Services] → Database

#### P12 - So sánh 3 pipeline AI
- **Layout**: Free — comparison table
- **Title**: So sánh 3 Pipeline AI
- **Key Message**: V1 (Classic ML: 833 features, 5 models), V2 (NLP hierarchical: ViHealthBERT L1→L2→Retriever), V3 (L1 + Retriever)
- **Content**: Bảng so sánh: Input, Model, Số class, Features, Output, Endpoint, Training, Accuracy

#### P13 - V1 Classic ML — Pipeline Flow
- **Layout**: Free — top-bottom flow diagram
- **Title**: V1 Pipeline: Classic ML Ensemble
- **Key Message**: Input (symptom IDs + vitals + demographics) → 833 features → 5 models ensemble → disease + ICD-10
- **Content**: Sơ đồ luồng dữ liệu: symptom_ids → MultiLabelBinarizer (40d) → +vitals (14d) → +notes (32d) → +engineered features → 833 features → [XGBoost, LightGBM, RF, MLP, Stacking] → Majority Vote → disease_name + icd10_code + confidence

#### P14 - V1 Feature Engineering
- **Layout**: Free — card grid + detail
- **Title**: V1 Feature Engineering — 833 Features
- **Key Message**: 88 features cơ bản + 745 features engineered = 833 tổng
- **Content**: Basic (40 symptom binary + 2 demographic + 14 vitals + 32 clinical notes), Engineered (symptom_count, severity_score, 9 group_ratios, chronicity_score, co-occurrence pairs, triple interactions)

#### P15 - V1 Ensemble + Kết quả
- **Layout**: Free — table + highlight card
- **Title**: V1 Ensemble Voting & Kết quả
- **Key Message**: XGBoost best: 80.93% accuracy, 80.64% Macro-F1 trên 36-class synthetic
- **Content**: Sơ đồ ensemble voting (5 models → majority vote + confidence tie-break), Bảng kết quả (XGBoost 80.93%, Stacking 79.54%, RF 78.94%, LR 78.56%, MLP 76.25%)

#### P16 - V2 Hierarchical NLP Overview
- **Layout**: Free — 3-stage pipeline diagram
- **Title**: V2 Pipeline: Hierarchical NLP (3-stage)
- **Key Message**: textify() → Level 1 (10 nhóm ICD-10) → Level 2 (603 bệnh/nhóm) → Retriever (12.219 mã)
- **Content**: Sơ đồ 3 giai đoạn: Input (symptoms text + clinical_data) → textify() → clinical text → L1: ViHealthBERT 10-class → "Hô hấp" (0.87) → L2: ViHealthBERT per-group → [Viêm phế quản 0.89, ...] → Retriever: cosine similarity → combined score → Top-3 ICD-10

#### P17 - Textify + Level 1
- **Layout**: Free — input/output comparison + group table
- **Title**: Textify & Level 1 — 10 Nhóm ICD-10
- **Key Message**: textify() chuyển form UI → clinical text; Level 1 phân loại vào 10 nhóm ICD-10
- **Content**: Ví dụ textify output, Bảng 10 nhóm ICD-10 (Bệnh truyền nhiễm, Cơ xương khớp, Hô hấp, Khác, Nội tiết, Thần kinh, Tiêu hóa, Tuần hoàn, Tâm thần, Ung bướu) kèm số bệnh mỗi nhóm

#### P18 - V2 Level 2 + Retriever
- **Layout**: Free — flow + table
- **Title**: V2: Level 2 + ICD-10 Semantic Retriever
- **Key Message**: Level 2 (10 classifier per-group, 15-170 bệnh) → Retriever (ViHealthBERT embedding, cosine similarity trên 12.219 mã)
- **Content**: Minh họa retriever (encode query → cosine similarity → top-k), Combined score = L2_confidence × similarity

#### P19 - V3 Pipeline
- **Layout**: Free — 3-mode diagram
- **Title**: V3 Pipeline: L1 Group + Retriever
- **Key Message**: 3 modes: retriever_only (trực tiếp), top1_filter (lọc 1 nhóm), top3_union (default: union 3 nhóm)
- **Content**: Sơ đồ V3 flow, so sánh 3 mode, Combined score = 0.7 × similarity + 0.3 × group_prior

### Part 5: LLM Clinical Assistant

#### P20 - Chapter: LLM Services
- **Layout**: 02_chapter template
- **Template**: `02_chapter`
- **Chapter**: 04 — LLM Clinical Assistant

#### P21 - LLM Architecture + RAG
- **Layout**: Free — architecture diagram
- **Title**: LLM Services: Kiến trúc & RAG Engine
- **Key Message**: LLM Router (Gemini → fallback Ollama), RAG Engine augment prompt với ICD-10 codes + clinical guidelines
- **Content**: Sơ đồ LLM Router (4 priority modes), Sơ đồ RAG (ICD-10 search + guideline retrieval → prompt augmentation)

#### P22 - AI #1: Clinical Diagnosis
- **Layout**: Free — flow diagram + output structure
- **Title**: AI #1: Clinical Diagnosis Assistant
- **Key Message**: Input (full patient data) → RAG augment → LLM → JSON output (diagnosis, reasoning, tests, warnings)
- **Content**: Flow: patient data → RAG (ICD-10 + guidelines) → prompt → LLM → JSON {suggested_diagnosis, confidence, candidates, reasoning, recommended_tests, warnings}

#### P23 - AI #2 + AI #3
- **Layout**: Free — 2-column split
- **Title**: AI #2: Medical Chatbot & AI #3: Clinical Summary
- **Key Message**: Chatbot (hội thoại y khoa, RAG context), Summary (tóm tắt bệnh án 6-section chuẩn)
- **Content**: Left: Chat features (multi-turn, clinical record context, Markdown output), Right: Summary structure (I-VI sections: Thông tin chung, Tình trạng, Khám lâm sàng, Chẩn đoán ICD-10, Điều trị, Lời khuyên & Tái khám)

#### P24 - LLM Services Comparison
- **Layout**: Free — comparison table
- **Title**: So sánh 3 Dịch vụ LLM
- **Key Message**: Diagnosis (JSON chẩn đoán có lập luận), Chat (Markdown hội thoại), Summary (Markdown tóm tắt 6-section)
- **Content**: Bảng so sánh: Purpose, Input, Output, RAG, Endpoint, Timeout, Provider

### Part 6: Kết quả & Kết luận

#### P25 - Chapter: Kết quả & Đánh giá
- **Layout**: 02_chapter template
- **Template**: `02_chapter`
- **Chapter**: 05 — Kết quả & Đánh giá

#### P26 - Kết quả thực nghiệm
- **Layout**: Free — tables + highlight
- **Title**: Kết quả thực nghiệm
- **Key Message**: V1 XGBoost 80.93% (synthetic 36-class), V2 dự kiến L1 75-85%, E2E 60-75%
- **Content**: Bảng V1 results (5 models), Bảng V2 expected (L1 Accuracy, L2 Avg, Retriever MRR, E2E Top-3)

#### P27 - So sánh tổng thể 3 pipeline
- **Layout**: Free — big comparison table
- **Title**: So sánh tổng thể 3 Pipeline AI
- **Key Message**: Mỗi pipeline phục vụ mục đích khác nhau: V1 nhanh/symptom-based, V2/V3 NLP coverage rộng, LLM clinical reasoning
- **Content**: Bảng 3 cột so sánh toàn diện: Input, Model, Class, Features, Output, Training, Accuracy, Use case

### Part 7: Cài đặt & Triển khai

#### P28 - Cài đặt & Triển khai
- **Layout**: Free — 3-column cards
- **Title**: Cài đặt & Triển khai
- **Key Message**: 4 bước: Init DB → Cài AI deps → Train models → Run (start.bat)
- **Content**: Step cards: 1. dotnet ef database update, 2. pip install -r requirements.txt, 3. python train_models.py + lightning.ai, 4. start.bat / start-web.bat

#### P29 - API Endpoints
- **Layout**: Free — endpoint table (grouped)
- **Title**: API Endpoints — 50+ Endpoints
- **Key Message**: .NET (Auth, Users, Patients, MedicalRecords, AIChat, AISettings...) + Flask AI (predict, predict-v2, predict-v3, diagnose, chat, summary)
- **Content**: Table grouped by module: Auth (4), Users/Roles (5), Patients (3), Medical Records (5+AI), AI Chat (5), Flask AI (10+)

#### P30 - Database Schema
- **Layout**: Free — entity diagram (mini ER)
- **Title**: Database Schema — AI-related Entities
- **Key Message**: 22 entities, AI-specific: AISuggestion, AIFeedback, AIChatSession, AIChatMessage, AISetting
- **Content**: Mini ER diagram: MedicalRecord → AISuggestion → AIFeedback, MedicalRecord → AIChatSession → AIChatMessage

### Part 8: Kết luận

#### P31 - Ending
- **Layout**: 04_ending template
- **Template**: `04_ending`
- **Content**: Cảm ơn — Q&A

## X. Speaker Notes Requirements

One file per page. Content: Vietnamese key talking points, timing cues.

## XI. Technical Constraints Reminder

### SVG Must Follow:
1. viewBox: `0 0 1280 720`
2. Background uses `<rect>`
3. Text wrapping uses `<tspan>` (no `foreignObject`)
4. `fill-opacity` / `stroke-opacity` (no `rgba()`)
5. FORBIDDEN: `mask`, `<style>`, `class`, `foreignObject`, `textPath`, `animate*`, `script`
6. Raw Unicode characters (no HTML named entities)
7. `clipPath` only on `<image>` elements
8. `<g opacity>` FORBIDDEN — set on each child individually
9. Inline styles only
