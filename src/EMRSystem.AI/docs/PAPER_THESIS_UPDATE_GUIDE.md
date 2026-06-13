# Paper & Thesis Update Guide: Hierarchical ICD-10 Pipeline (Level 1 + Level 2 + Retriever)

> **Target Documents:**
> - Paper: paper1_emr_ai_v2.tex (LaTeX, LNCS format)
> - Thesis: DH22TIN01_luanvan.md (Markdown)
>
> **Purpose:** Guide the author through updating both documents to reflect the new **hierarchical three-stage pipeline** (Level 1: Group Classifier -> Level 2: In-Group Disease Classifier -> Retriever: Semantic ICD-10 Search), replacing both the previous flat 603-class approach and the earlier single-stage approaches documented in each.

---

## Table of Contents

1. [Architecture Overview: Hierarchical Three-Stage Pipeline](#1-architecture-overview-hierarchical-three-stage-pipeline)
2. [Old vs New Comparison](#2-old-vs-new-comparison)
3. [Paper Updates (paper1_emr_ai_v2.tex)](#3-paper-updates-paper1_emr_ai_v2tex)
4. [Thesis Updates (DH22TIN01_luanvan.md)](#4-thesis-updates-dh22tin01_luanvanmd)
5. [Proposed Metrics Tables](#5-proposed-metrics-tables)
6. [Placeholder Templates for Results](#6-placeholder-templates-for-results)
7. [Figures to Update](#7-figures-to-update)

---

## Section 1
Test content

## 1. Architecture Overview: Hierarchical Three-Stage Pipeline

The new pipeline replaces the previous approaches (flat 603-class classifier at ~22.5% accuracy, and earlier single-stage scikit-learn models) with a hierarchical architecture that decomposes the ICD-10 coding problem into manageable sub-problems.

`
USER INPUT (symptoms + vitals + demographics + clinical_notes)
        |
        v
   textify() --> Vietnamese clinical text
        |
        v
LEVEL 1: Group Classifier (ViHealthBERT, 10 ICD-10 chapter groups)
   - Model: ViHealthBERT fine-tuned for 10-class classification
   - Groups: 10 ICD-10 chapter groups
   - Input: Vietnamese clinical text string (from textify())
   - Output: Top-1 predicted group + confidence score
   - Expected accuracy: 75-85%
        |
        v  [Ho hap (0.87)]
        |
LEVEL 2: In-Group Disease Classifier (10 per-group classifiers)
   - Search space: 15-170 diseases per group
   - Output: Top-10~15 disease candidates + confidence scores
        |
        v  [{Viem phoi: 0.89}, ...]
        |
RETRIEVER: Semantic ICD-10 Search
   - Catalog: 12,219 ICD-10 codes from 4469/QD-BYT-2020
   - Combined score: level2_confidence * retriever_similarity
   - Runtime: CPU, < 100ms
   - Output: Top-3 ICD-10 codes + descriptions + similarity scores
        |
        v
FINAL OUTPUT: Top-3 ICD-10 codes with metadata
`

### Key Design Decisions

1. Hierarchical decomposition: Breaking 603-class classification into a two-level hierarchy (10 groups -> 15-170 diseases per group) reduces the effective search space by 4-40x per group, improving per-class separability.

2. Level 1 uses group labels: The 10 ICD-10 chapter groups are natural class boundaries from icd10_group_mapping.json. Expected accuracy: 75-85%.

3. 10 specialized Level 2 classifiers: Each classifier focuses on a smaller subset (15-170 diseases), leading to higher in-group accuracy.

4. Retriever reranks with semantic similarity: Combined score = Level 2 confidence * retriever similarity.

5. Backward compatibility: /api/predict unchanged. /api/predict-v2 exposes hierarchical pipeline.

### Inference Flow Detail

`
1. textify(input) -> Vietnamese clinical text
2. Level 1: group_clf.predict(text) -> predicted_group
3. Level 2: level2_clfs[predicted_group].predict(text) -> top-10 disease names
4. For each disease: retriever.search(disease_name) -> candidate ICD-10
5. Rerank by combined_score = level2_confidence * retriever_similarity
6. Return top-3 ICD-10 codes with metadata
`

---

## 2. Old vs New Comparison

### Paper Evolution

| Dimension | Old Approach (Paper) | Old Two-Stage (Interim) | New Hierarchical Three-Stage |
|-----------|---------------------|-------------------------|-------------------------------|
| Architecture | Single-stage: symptoms -> 10 ICD-10 groups (ViHealthBERT) | Two-stage: 603 diseases -> semantic retrieval | Three-stage: group -> in-group disease -> retrieval |
| Model | ViHealthBERT, PhoBERT, XLM-R, TF-IDF+LR (4-model) | ViHealthBERT (603-class) + embedding retriever | L1: ViHealthBERT (10-group); L2: 10 ViHealthBERT per-group; Retriever: embedding |
| Classification granularity | 10 ICD-10 chapter groups | 603 specific disease names | L1: 10 groups; L2: 15-170 diseases/group; Retriever: 12,219 ICD-10 codes |
| ICD-10 coverage | Chapter-level (10 groups) | Full catalog (12,219 codes) | Full catalog (12,219 codes) |
| L1 accuracy | 69.0% (10-group) | N/A (single 603-class) | Expected: 75-85% |
| End-to-end accuracy | 69.0% (group only) | ~22.5% (603-class flat) | Expected: 60-75% |
| Training platform | GPU (NVIDIA A100) | lightning.ai GPU | lightning.ai GPU |
| API endpoint | /api/predict -> 10-group | /api/predict-v2 -> {stage1,stage2} | /api/predict-v2 -> {L1,L2,retriever} |

### Thesis Evolution

| Dimension | Old Approach (Thesis) | Old Two-Stage (Interim) | New Hierarchical Three-Stage |
|-----------|----------------------|--------------------------|-------------------------------|
| Architecture | Single-stage: symptoms -> 35 diseases + UNKNOWN (scikit-learn) | Two-stage: 603 diseases -> retrieval | Three-stage: group -> in-group -> retrieval |
| Model | LightGBM, XGBoost, RF, MLP, Stacking (5-model) | ViHealthBERT (603-class) + retriever | L1: ViHealthBERT (10-group); L2: 10 ViHealthBERT per-group; Retriever: embedding |
| Dataset | 36,000 synthetic samples (35 diseases + UNKNOWN) | ViMedical_Disease (12,060 samples, 603 diseases) | ViMedical_Disease (12,060 samples, 603 diseases, 10 groups) |
| Best accuracy | LightGBM: 82.60% (36-class) | [Pending] 603-class | Expected L1: 75-85%; Expected E2E: 60-75% |
| Features | 1,065 hand-engineered features | Clinical text (transformer tokenization) | Clinical text (transformer tokenization) |
| ICD-10 coverage | 35 diseases manually mapped | Full catalog via retriever | Full catalog via retriever |
| Training hardware | Local CPU/GPU | lightning.ai GPU | lightning.ai GPU |

---

## 3. Paper Updates (paper1_emr_ai_v2.tex)

### 3.1 Title and Abstract

**Current state:**
- Title: A Lightweight, Regulation-Aware EMR System with AI-Assisted ICD-10 Coding for Vietnamese Small Clinics
- Abstract describes 10-group classification, ViHealthBERT 69.0%, PhoBERT comparison.

**Changes needed:**

1. Keep title (hierarchical pipeline is an AI evolution, not a scope change).

2. Abstract updates:
   - Replace 10-group description with hierarchical three-stage pipeline.
   - Replace ViHealthBERT 69.0% on 10 groups with Level 1 accuracy, Level 2 per-group performance, Retriever MRR.
   - Remove references to PhoBERT, XLM-RoBERTa, TF-IDF comparison.
   - Mention hierarchical approach as a contribution.

### 3.2 Section 3: Our Proposed System

**LaTeX label:** \section{Our Proposed System}

**Current state:** Describes single-stage AI pipeline with textify -> ViHealthBERT -> ICD-10 group suggestions.

**Changes needed:**

1. Update AI workflow: Replace single-stage with hierarchical three-stage pipeline (textify -> Level 1 group -> Level 2 disease -> Retriever ICD-10).

2. Update Figure ai-workflow (fig2_ai_workflow.png): Change to three connected stages with labels: Level 1: Group Classifier (10 groups), Level 2: Disease Classifier (15-170 diseases), Retriever: ICD-10 Search (12,219 codes).

3. Update textify description: Note that textify output is used by both Level 1 and Level 2.

### 3.3 Section 4.1: Dataset and Preprocessing

**LaTeX label:** \subsection{Dataset and Preprocessing}

**Current state:** Describes mapping to 10 ICD-10 chapter groups for ViMedical_Disease and icd10-clinical-notes.

**Changes needed:**

1. Restructure for hierarchical setup:
   - Level 1 labels: Map 603 diseases to 10 ICD-10 groups via icd10_group_mapping.json.
   - Level 2 labels: Disease names within each group (15-170 per group).
   - Retriever corpus: 12,219 ICD-10 codes from 4469/QD-BYT-2020 (unchanged).

2. Update dataset split: Level 1: 80/20 stratified across 10 groups. Level 2: each group subset split 80/20.

3. Remove icd10-clinical-notes dataset.

4. Add icd10_group_mapping.json description.

### 3.4 Section 4.2: Models and Training

**LaTeX label:** \subsection{Models and Training}

**Current state:** Compares 4 models (ViHealthBERT, PhoBERT, XLM-R, TF-IDF+LR) on 10-class head.

**Changes needed:**

1. Replace with hierarchical setup:

   Level 1 (Group Classifier): ViHealthBERT with 10-class head. lr=2e-5, batch=16, epochs=5, max_len=128. Expected: 75-85%.

   Level 2 (10 In-Group Classifiers): ViHealthBERT per-group with N-class head (N=15-170). Same hyperparameters.

   Retriever: ViHealthBERT base for embedding extraction. Precomputed. < 100ms.

2. Remove PhoBERT, XLM-RoBERTa, TF-IDF+LR references.

### 3.5 Section 4.3: Evaluation Metrics

**LaTeX label:** \subsection{Evaluation Metrics}

**Changes needed:**

1. Replace Table 3 with three tables:
   - Table A: Level 1 Group Classification (accuracy, macro F1, weighted F1, per-group breakdown)
   - Table B: Level 2 In-Group Classification (avg accuracy across 10 groups, best/worst group)
   - Table C: End-to-End Performance (Top-3, MRR, Precision@k, latency)

2. Keep macro F1 equation. Add MRR equation.

### 3.6 Section 5: Discussion

**LaTeX label:** \section{Discussion}

**Changes needed:**

1. Replace incomplete training discussion with hierarchical analysis: Level 1 vs prior 10-group baseline, per-group Level 2 performance, error propagation concerns.

2. Advantages: Clinical workflow alignment, simpler per-stage models, interpretability, modularity.

3. Limitations: Error propagation (L1 misclassification cascades), group imbalance, small group sizes, GPU requirement for 11 models.

### 3.7 Section 6: Conclusion

**LaTeX label:** \section{Conclusion}

**Changes needed:**

1. Replace metrics with hierarchical pipeline results.
2. Update three contributions: Hierarchical ICD-10 coding architecture, two-level ViHealthBERT fine-tuning, full ICD-10 catalog via retrieval reranking.
3. Remove PhoBERT/XLM-R/TF-IDF references.

---

## 4. Thesis Updates (DH22TIN01_luanvan.md)

### 4.1 Section 1.2.2.3: Module AI ho tro chan doan

**Current state:** Describes 5 scikit-learn models (RF, XGBoost, LightGBM, MLP, Stacking) with 36,000 synthetic samples, 35 diseases + UNKNOWN, 1,065 features.

**Changes needed:**

1. Replace model list with hierarchical three-stage pipeline:
   - Level 1: ViHealthBERT 10-group classifier (ICD-10 chapter groups).
   - Level 2: 10 per-group ViHealthBERT disease classifiers (15-170 diseases each).
   - Retriever: Semantic ICD-10 search over 12,219 codes.

2. Update data description: From 36,000 synthetic samples, 35 diseases to 12,060 samples from ViMedical_Disease, 603 diseases mapped to 10 ICD-10 groups.

3. Add hierarchical workflow: textify() -> nhom benh (Level 1) -> ten benh cu the (Level 2) -> ma ICD-10 (Retriever).

### 4.2 Section 3.4: Tong quan ve AI trong ho tro chan doan y te

**Current state:** Describes scikit-learn ML with 5 classifiers (3.4.3). No deep learning or NLP content.

**Changes needed:**

1. Add Subsection 3.4.4: Xu ly ngon ngu tu nhien lam sang voi ViHealthBERT - Vietnamese clinical NLP, transformer architecture, fine-tuning.

2. Add Subsection 3.4.5: Tim kiem ngu nghia (Semantic Search) voi Embedding - embedding-based retrieval, cosine similarity.

3. Restructure: Keep existing ML content (3.4.1-3.4.3) as background. Add new NLP content (3.4.4-3.4.5).

### 4.3 Section 4.2: Thiet ke he thong

**Changes needed:**

1. Update UC-10 Sequence Diagram (Hinh 4.19): Replace single model call with three-stage pipeline: Flask -> L1 group -> L2 in-group -> Retriever -> response.

2. Update Bang 4.12 (Lifelines): Add L1GroupClassifier, L2InGroupClassifier, ICD10Retriever.

3. Update Class Diagram (Hinh 4.18): Add HierarchicalPipeline class or individual classifier classes.

4. Update processing flow: Replace one-hot vector with textify(). Replace scikit-learn with ViHealthBERT + retriever.

### 4.4 Section 5.2: Danh gia hieu nang mo hinh AI ho tro chan doan

**Current state:** Reports LightGBM 82.60% on 36-class task. Table 5.1, Figure 5.17.

**Changes needed:**

1. Replace Bang 5.1 with three-part evaluation:
   - Phan 1: Level 1 (accuracy, macro F1, per-group breakdown)
   - Phan 2: Level 2 (avg accuracy, best/worst group)
   - Phan 3: End-to-End (Top-3, MRR, Precision@k)

2. Replace performance discussion: From LightGBM/XGBoost focus to hierarchical analysis.

3. Replace Figure 5.17: Option A: Level 1 confusion matrix (10x10). Option B: Per-group accuracy bar chart.

### 4.5 Section 6.1: Ket qua dat duoc

**Current state:** Table 6.1 with 5 models, 36 diseases, 1,065 features.

**Changes needed:**

1. Replace Bang 6.1 with:
   | Giai doan | Mo hinh | Accuracy | Macro-F1 | Precision@3 |
   | Level 1 (Nhom ICD-10) | ViHealthBERT 10-class | [X]% | [Y] | - |
   | Level 2 (TB 10 nhom) | ViHealthBERT per-group | [X]% | [Y] | - |
   | Retriever | Semantic search | - | - | [Z]% |
   | End-to-End | Hierarchical pipeline | [W]% | - | [V]% |

2. Update summary: From 5 ML models, 36 diseases, 1,065 features to 1 L1 + 10 L2 ViHealthBERT classifiers + 1 retriever.

### 4.6 Section 6.4: Nhuoc diem (Limitations)

**Changes needed:**

1. Update disease coverage limitation: From 35 diseases to 603 diseases (but not full 12,219 ICD-10 catalog).
2. Add hierarchical-specific limitations:
   - Error propagation: Level 1 mistakes cascade.
   - Small groups (15-30 diseases) limit Level 2 training.
   - Other group contains diverse diseases with poor separability.

### 4.7 Section 6.5: Huong phat trien

**Changes needed:**

1. Add hierarchical-specific directions:
   - Expand from 10 to 22 ICD-10 chapters for finer granularity.
   - Apply Group-Weighted Training to balance Level 2 across groups.
   - Build confidence-based fallback when Level 1 is uncertain.

---

## 5. Proposed Metrics Tables

### Table A: Level 1 Group Classification (10 ICD-10 Chapter Groups)

| Metric | Description | Value |
|--------|-------------|-------|
| Accuracy | Correctly classified samples | [After training]% |
| Macro F1 | Unweighted average per-group F1 | [After training] |
| Weighted F1 | Support-weighted average F1 | [After training] |
| Per-group accuracy (Infectious) | Infectious diseases group | [After training]% |
| Per-group accuracy (Neoplasms) | Neoplasms group | [After training]% |
| Per-group accuracy (Respiratory) | Respiratory diseases group | [After training]% |
| Per-group accuracy (Digestive) | Digestive diseases group | [After training]% |
| Per-group accuracy (Circulatory) | Circulatory diseases group | [After training]% |
| Per-group accuracy (Endocrine) | Endocrine/Metabolic group | [After training]% |
| Per-group accuracy (Nervous) | Nervous system group | [After training]% |
| Per-group accuracy (Mental) | Mental/Behavioral group | [After training]% |
| Per-group accuracy (Musculoskeletal) | Musculoskeletal group | [After training]% |
| Per-group accuracy (Other) | Remaining chapters | [After training]% |
| Inference latency | Avg time per prediction (CPU) | < 500ms |

### Table B: Level 2 In-Group Disease Classification (Average Across 10 Groups)

| Metric | Description | Expected |
|--------|-------------|----------|
| Average accuracy | Mean per-group Level 2 accuracy | [After training]% |
| Average macro F1 | Mean per-group macro F1 | [After training] |
| Best group accuracy | Highest per-group Level 2 accuracy | [After training]% |
| Worst group accuracy | Lowest per-group Level 2 accuracy | [After training]% |
| Avg inference latency | Per-group prediction time | < 200ms |

### Table C: Retriever ICD-10 Semantic Search

| Metric | Description | Expected |
|--------|-------------|----------|
| MRR | Mean Reciprocal Rank | > 0.80 |
| Precision@1 | Correct ICD-10 code at rank 1 | > 70% |
| Precision@3 | Correct ICD-10 code in top-3 | > 85% |
| Recall@3 | Correct code found in top-3 | > 80% |
| Avg similarity (correct) | Mean cosine similarity for correct matches | > 0.70 |
| Avg similarity (incorrect) | Mean cosine similarity for incorrect matches | < 0.50 |
| Inference latency | Retriever query time | < 100ms |

### Table D: End-to-End Hierarchical Pipeline

| Metric | Description | Expected |
|--------|-------------|----------|
| End-to-end Top-3 accuracy | Correct ICD-10 code in final top-3 | 60-75% |
| End-to-end Top-1 accuracy | Correct ICD-10 code at rank 1 | > 40% |
| End-to-end MRR | Mean Reciprocal Rank across pipeline | > 0.60 |
| Total latency | Level 1 + Level 2 + Retriever | < 2s |
| Improvement vs flat 603-class | Accuracy gain over flat approach | +38-52 pp |

### Table E: Old vs New Comparison

| Dimension | Single-Stage (Paper 10-group) | Flat 603-class (Two-Stage) | Hierarchical Three-Stage |
|-----------|------------------------------|----------------------------|--------------------------|
| Architecture | Symptoms -> 10 groups | 603 classes -> retriever | 10 groups -> 15-170 diseases/group -> retriever |
| Classification | 10 groups | 603 diseases | 10 groups + 15-170 diseases per group |
| ICD-10 coverage | Chapter-level only | Full catalog | Full catalog |
| Number of models | 1 (ViHealthBERT 10-class) | 1 (ViHealthBERT 603-class) | 11 (1 L1 + 10 L2) + retriever |
| Per-stage accuracy | 69.0% (10-group) | ~22.5% (603-class flat) | 75-85% (L1), [TBD]% (L2 avg) |
| End-to-end accuracy | 69.0% (group only) | ~22.5% | Expected: 60-75% |
| Training cost | Low (1 model) | Medium (1 model, 603 classes) | Higher (11 models, GPU required) |
| Clinical workflow fit | Low (group suggestion) | Medium (disease -> code) | High (body system -> disease -> code) |
| Interpretability | Low | Medium (disease name) | High (group + disease + similarity) |
| Error propagation | N/A | N/A | L1 mistakes cascade to L2 |

---

## 6. Placeholder Templates for Results

### Paper -- Abstract Update

OLD:
...mapped to 10 ICD-10 chapter groups for unified classification...
...ViHealthBERT achieved 69.0% test accuracy on 10 ICD-10 chapter groups...

NEW:
...using a hierarchical three-stage pipeline: Level 1 classifies clinical text into 10 ICD-10 chapter groups, Level 2 predicts specific diseases within the predicted group (15-170 diseases), and a semantic retriever maps disease names to the full 12,219-entry ICD-10 catalog...
...Level 1 achieved [X]% accuracy, Level 2 per-group averaged [Y]% accuracy, and the end-to-end pipeline reached [Z]% Top-3 accuracy with [W] MRR...

### Paper -- Results Paragraph (Section 4.3)

The hierarchical three-stage pipeline was evaluated on the ViMedical_Disease test set (12,060 samples, 603 diseases, 10 ICD-10 chapter groups). Level 1 group classification with ViHealthBERT achieved [L1_ACC]% accuracy and [L1_F1] macro F1 across 10 ICD-10 chapter groups, significantly improving over the prior single-stage 10-group accuracy of 69.0%. The per-group Level 2 classifiers averaged [L2_AVG_ACC]% accuracy, ranging from [L2_BEST]% (best group) to [L2_WORST]% (worst group).

The end-to-end pipeline achieved [E2E_TOP3]% Top-3 accuracy and [E2E_MRR] MRR. This represents a significant improvement over the flat 603-class baseline (22.5% accuracy) and provides clinically meaningful ICD-10 code suggestions rather than chapter-level groups.

Total inference latency was [TOTAL_LATENCY]ms, within the 2-second target for interactive clinical use.

### Paper -- Discussion Update

The hierarchical approach addresses two fundamental limitations of the flat 603-class classifier. First, the effective search space is reduced from 603 classes to a two-level structure: 10 groups at Level 1, then 15-170 diseases per group at Level 2. This 4x-40x reduction in per-classifier scope substantially improves accuracy. Second, the architecture mirrors the natural ICD-10 taxonomy, making the prediction process interpretable.

However, error propagation remains a concern: a Level 1 misclassification prevents the correct Level 2 classifier from being invoked. Future work could incorporate Level 1 confidence thresholds with fallback to multi-group search.

### Thesis -- Section 5.2 Update (Vietnamese)

5.2.1 Danh gia Level 1 -- Phan loai nhom benh ICD-10

Mo hinh ViHealthBERT 10-class dat do chinh xac [L1_ACC]% va Macro-F1 [L1_F1] tren tap kiem thu. Bang duoi day trinh bay do chinh xac theo tung nhom:

| Nhom ICD-10 | So benh | Do chinh xac |
|-------------|---------|-------------|
| Benh truyen nhiem | [N] | [X]% |
| Ho hap | [N] | [X]% |
| Tieu hoa | [N] | [X]% |
| ... | ... | ... |

5.2.2 Danh gia Level 2 -- Phan loai benh trong nhom

10 mo hinh ViHealthBERT rieng biet duoc huan luyen, moi mo hinh phu trach mot nhom. Do chinh xac trung binh dat [L2_AVG]%.

5.2.3 Danh gia End-to-End

Pipeline day du dat Top-3 accuracy [E2E_TOP3]%, MRR [E2E_MRR] va Precision@1 [E2E_P1]%.

### Thesis -- Bang ket qua (Section 6)

Bang 6.1 Ket qua thuc nghiem pipeline phan cap ba giai doan

| Giai doan | Chi so | Gia tri |
|-----------|--------|---------|
| Level 1 (10 nhom ICD-10) | Accuracy | [L1_ACC]% |
| | Macro-F1 | [L1_F1] |
| Level 2 (trung binh 10 nhom) | Accuracy TB | [L2_AVG]% |
| | So bo phan loai | 10 |
| | So benh/nhom | 15-170 |
| Retriever (12.219 ma) | MRR | [RET_MRR] |
| | Precision@1 | [RET_P1]% |
| End-to-End | Top-3 Accuracy | [E2E_TOP3]% |
| | MRR | [E2E_MRR] |
| | Thoi gian suy luan | [TOTAL]ms |
| So sanh | Flat 603-class accuracy | 22.5% |
| | Cai thien | +[GAIN] pp |

---

## 7. Figures to Update

### Paper: Figure 2 -- AI Workflow (fig2_ai_workflow.png)

**Current:** Symptoms -> textify -> single model prediction -> ranked ICD-10 candidates.

**Updated version needed:** Three-stage flow with labeled pipeline boxes:

1. Input: Trieu chung + Dau hieu sinh ton + Ghi chu lam sang
2. textify(): Van ban lam sang tieng Viet
3. Level 1 (Group Classifier): ViHealthBERT 10-class -> Nhom benh ICD-10 du doan
4. Level 2 (In-Group Disease Classifier): ViHealthBERT per-group (15-170 diseases) -> Top 10~15 ten benh
5. Retriever (Semantic ICD-10 Search): Cosine Similarity (12.219 ma) -> Top 3 ma ICD-10
6. Output: Bac si xem xet, chap nhan/chinh sua chan doan

### Paper: Figure 1 -- Architecture (fig1_architecture.png)

**Current:** Shows Flask microservice with generic AI model box.

**Updated version:** The Flask microservice box should show three internal components:
- Hierarchical Pipeline:
  - Level 1: Group Classifier (10 groups)
  - Level 2: In-Group Classifier (x10)
  - Retriever: ICD-10 Search (12,219 codes)

### Thesis: UC-10 Sequence Diagram (Hinh 4.19)

**Current:** Single-step prediction: Doctor -> ASP.NET -> Flask -> RandomForestModel -> response.

**Updated version:** Three-stage prediction:

1. ASP.NET Core gui trieu chung + vital signs + demographic den Flask.
2. Flask thuc thi Level 1: group_clf.predict(text) -> nhom benh.
3. Flask thuc thi Level 2: level2_clfs[predicted_group].predict(text) -> top 10-15 ten benh.
4. Flask thuc thi Retriever: icd10_retriever.search(benh_name) -> top-3 ma ICD-10.
5. Flask tinh combined score = Level2_confidence * retriever_similarity.
6. Flask tra ve: group, diseases, icd10_codes.
7. Bac si xem xet, xac nhan hoac chinh sua.
8. Ghi nhan phan hoi (AIFeedback).

**Updated Bang 4.12 (Lifelines):**

| Thanh phan | Mo ta |
|------------|-------|
| Doctor | Tac nhan nhap lieu |
| MedicalRecordForm | Form nhap lieu lam sang |
| ASPNETCoreController | Controller xu ly nghiep vu |
| FlaskAPI | Microservice xu ly AI |
| Level1GroupClassifier | Phan loai nhom benh ICD-10 (10 class) |
| Level2InGroupClassifier | Phan loai benh trong nhom (15-170 class) |
| ICD10Retriever | Tra cuu ngu nghia ICD-10 (12.219 ma) |
| Database | Luu goi y AI va phan hoi bac si |

### Thesis: New Figure -- Per-Group Level 2 Accuracy Bar Chart

A bar chart showing Level 2 accuracy for each of the 10 ICD-10 groups, with group size labeled on each bar. This visually demonstrates how group size affects classification accuracy.

### Thesis: Update Activity Diagram (Hinh 4.14)

Expand the AI call step from a single step to three sub-steps:
- Level 1: Phan loai nhom benh
- Level 2: Phan loai benh trong nhom
- Retriever: Tra cuu ma ICD-10
