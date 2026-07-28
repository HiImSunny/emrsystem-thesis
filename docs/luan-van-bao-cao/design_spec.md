# EMRSystem — Design Spec (Academic White Style)

## I. Project Information

| Item | Value |
| ---- | ----- |
| **Project Name** | EMRSystem — Bảo vệ Khóa luận Tốt nghiệp |
| **Canvas Format** | PPT 16:9 (1280×720) |
| **Page Count** | 29 |
| **Design Style** | Academic White — inspired by "Attention Is All You Need" |
| **Target Audience** | Hội đồng chấm khóa luận, giảng viên Khoa CNTT |
| **Use Case** | Báo cáo khóa luận tốt nghiệp Đại học (live presentation) |

## II. Canvas Specification

| Property | Value |
| -------- | ----- |
| **Format** | PPT 16:9 |
| **Dimensions** | 1280×720 |
| **viewBox** | `0 0 1280 720` |
| **Margins** | left/right 60px, top/bottom 50px |
| **Content Area** | 1160×620 (from 60,50 to 1220,670) |

## III. Visual Theme

- **Style**: Academic White — clean, minimal, paper-like
- **Background**: White (#FFFFFF)
- **Tone**: Professional, scholarly, clear

| Role | HEX | Purpose |
| ---- | --- | ------- |
| **Background** | `#FFFFFF` | Page background |
| **Surface** | `#F5F7FA` | Card/section backgrounds |
| **Primary** | `#1A365D` | Headings, key text |
| **Accent** | `#3182CE` | Accent bars, highlights, links |
| **Body text** | `#1A202C` | Main body text |
| **Secondary text** | `#4A5568` | Captions, annotations |
| **Tertiary text** | `#A0AEC0` | Supplementary info |
| **Border** | `#E2E8F0` | Card borders, divider lines |

## IV. Typography

- **Headings**: Georgia (serif) — academic, authoritative
- **Body**: Arial (sans-serif) — clean, readable
- **CJK fallback**: Microsoft YaHei for both

| Purpose | Size | Weight |
| ------- | ---- | ------ |
| Cover title | 56px | Bold |
| Section title | 40px | Bold |
| Page title | 34px | Bold |
| Subtitle | 20px | SemiBold |
| Body | 16px | Regular |
| Annotation | 13px | Regular |
| Footnote | 11px | Regular |

## V. Layout Principles

- **Header**: 4px accent bar at top-left, page title below
- **Content**: Minimal, generous whitespace, card-based with subtle borders
- **Footer**: Small page number at bottom-right
- **Box style**: White bg, #E2E8F0 border 1.5px, 8px radius, optional subtle shadow

## VI. Page Roster

P01: Cover — project name, author, advisor, institution
P02: Table of Contents — 6 sections
P03: Problem — 4 pain points
P04: Problem + Approach
P05: Objectives
P06: Scope & User Roles
P07: Research Methodology
P08: Features
P09: General Workflow
P10: Workflow — Management
P11: Workflow — Examination
P12: Workflow — Appointment
P13: System Architecture
P14: Database & Tech Stack
P15: Results — Auth & Roles
P16: Results — Patient Management
P17: Results — Appointment
P18: Results — AI Chatbot & Settings
P19: Results — Dashboard & User Management
P20: AI Pipeline Overview
P21: BERT Model
P22: XGBoost & Ensemble
P23: LLM + RAG (Gemini 3.1 Flash Lite)
P24: Evaluation & Metrics
P25: Feedback API
P26: Strengths
P27: Conclusion
P28: Limitations & Future Work
P29: Closing / Thank You

## VII. Forbidden

Same as spec_lock.md — no rgba(), style tags, foreignObject, etc.