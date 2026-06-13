# Paper & Thesis Update Guide: Two-Stage ICD-10 Pipeline

> **Target Documents:**
> - Paper: paper1_emr_ai_v2.tex (LaTeX, LNCS format)
> - Thesis: DH22TIN01_luanvan.md (Markdown)
>
> **Purpose:** Guide the author through updating both documents to reflect the new two-stage pipeline architecture, replacing the previous single-stage approaches documented in each.

---

## Table of Contents

1. [Architecture Overview: Two-Stage Pipeline](#1-architecture-overview-two-stage-pipeline)
2. [Old vs New Comparison](#2-old-vs-new-comparison)
3. [Paper Updates (paper1_emr_ai_v2.tex)](#3-paper-updates-paper1_emr_ai_v2tex)
4. [Thesis Updates (DH22TIN01_luanvan.md)](#4-thesis-updates-dh22tin01_luanvanmd)
5. [Proposed Metrics Tables](#5-proposed-metrics-tables)
6. [Placeholder Templates for Results](#6-placeholder-templates-for-results)
7. [Figures to Update](#7-figures-to-update)

---

## 1. Architecture Overview: Two-Stage Pipeline

The new pipeline replaces the previous single-stage approaches with a two-stage architecture that mirrors real clinical workflow: symptoms -> disease name -> ICD-10 code lookup.

`
USER INPUT (symptoms + vitals + demographics + clinical_notes)
        |
        v
   textify() --> Vietnamese clinical text
        |
        v
STAGE 1: ViHealthBERT Disease Classifier (603 classes)
   - Model: ViHealthBERT fine-tuned for 603-class classification
   - Input: Vietnamese clinical text string (from textify())
   - Output: Top-3 disease names + confidence scores (softmax)
   - Training: lightning.ai GPU (standalone script)
   - Dataset: PB3002/ViMedical_Disease (12,060 samples, 603 diseases)
   - Task: Predict specific disease name, NOT chapter group
        |
        v  ["Viem phoi" (0.89), "Lao phoi" (0.72), "Hen phe quan" (0.65)]
        |
STAGE 2: ICD-10 Semantic Retriever (12,219 codes)
   - Model: ViHealthBERT base (768-dim embeddings, no classification head)
   - Catalog: 12,219 ICD-10 codes from 4469/QD-BYT-2020
   - Method: Encode disease name -> cosine similarity vs precomputed embeddings
   - Runtime: CPU, < 100ms per query
   - Output: Top-3 ICD-10 codes + Vietnamese descriptions + similarity scores
        |
        v
FINAL OUTPUT: Top-3 ICD-10 codes with metadata
   - J18.9: "Viem phoi, khong xac dinh" (0.92)
   - J15.9: "Viem phoi do vi khuan" (0.78)
   - A16.9: "Lao ho hap" (0.71)
`

### Key Design Decisions

1. **603 specific disease classes** (not 10 chapter groups): The previous 10-group approach had ~31% misclassification within groups. Predicting specific disease names enables precise ICD-10 lookup at Stage 2.
2. **Semantic retrieval for ICD-10 coding**: Instead of training a classifier on 12,219 codes (extreme class imbalance), the retriever uses ViHealthBERT base embeddings and cosine similarity against all catalog entries.
3. **Backward compatibility**: The existing /api/predict endpoint remains unchanged. The new /api/predict-v2 endpoint exposes the two-stage pipeline additively.

---

## 2. Old vs New Comparison

| Dimension | Old Approach (Paper) | Old Approach (Thesis) | New Two-Stage Pipeline |
|-----------|---------------------|----------------------|------------------------|
| Architecture | Single-stage: symptoms -> 10 ICD-10 groups | Single-stage: symptoms -> 35 diseases + UNKNOWN | Two-stage: symptoms -> 603 diseases -> 12,219 ICD-10 codes |
| Model | ViHealthBERT (10-class), PhoBERT, XLM-R, TF-IDF+LR | LightGBM, XGBoost, RF, MLP, Stacking Ensemble | Stage 1: ViHealthBERT (603-class); Stage 2: ViHealthBERT embeddings |
| Classification granularity | 10 ICD-10 chapter groups | 35 specific diseases + UNKNOWN | 603 specific disease names |
| ICD-10 coverage | Chapter-level only (10 groups) | 35 disease names mapped manually | Full catalog lookup (12,219 codes via semantic search) |
| Dataset | ViMedical_Disease (12,060) + icd10-notes (1,802) | 36,000 synthetic samples | ViMedical_Disease (12,060 samples, 603 diseases) |
| Best accuracy | ViHealthBERT: 69.0% (10-group) | LightGBM: 82.60% (36-class) | [Insert Stage 1 accuracy] |
| Training platform | GPU (NVIDIA A100) | Local CPU/GPU | Stage 1: lightning.ai GPU; Stage 2: CPU (precomputed) |
| Inference | Transformer, GPU-dependent | scikit-learn, CPU | Stage 1: ViHealthBERT CPU; Stage 2: numpy dot, < 100ms |
| API endpoint | /api/predict -> 10-group | /api/predict -> 36-class | /api/predict-v2 -> {stage1, stage2} structure |

---

## 3. Paper Updates (paper1_emr_ai_v2.tex)

### 3.1 Section 4.1: Dataset and Preprocessing

**LaTeX label:** \subsection{Dataset and Preprocessing}

**Current state:** Describes mapping to 10 ICD-10 chapter groups for both ViMedical_Disease and icd10-clinical-notes datasets.

**Changes needed:**

1. **Replace the 10-group mapping** with the 603-class disease classification approach:
   - ViMedical_Disease already contains 603 unique disease names with Vietnamese symptom descriptions. Use these as classification targets directly (no group mapping needed).
   - icd10-clinical-notes is no longer used for Stage 1 (the focus is on Vietnamese-only disease classification).
   - For Stage 2, the ICD-10 catalog (12,219 entries from 4469/QD-BYT-2020) is used as the retrieval corpus.

2. **Update dataset split description:**
   - ViMedical_Disease: 80/20 stratified split -> 9,648 train / 2,412 test (603 classes, not 10 groups).
   - Add note about label distribution across 603 classes (expected long-tail imbalance).

3. **Add ICD-10 catalog description:**
   - The 4469/QD-BYT-2020 catalog (12,219 entries) for semantic retrieval.
   - Each entry has: ICD-10 code, Vietnamese disease name, chapter reference.

### 3.2 Section 4.2: Models and Training

**LaTeX label:** \subsection{Models and Training}

**Current state:** Compares 4 models (ViHealthBERT, PhoBERT, XLM-RoBERTa, TF-IDF+LogReg) on a 10-class head. Table with incomplete results (dashes for transformers).

**Changes needed:**

1. **Replace the model comparison** with the two-stage approach:
   - Stage 1: Single model (ViHealthBERT) fine-tuned for 603-class classification.
   - Stage 2: ViHealthBERT base (RobertaModel) for embedding extraction, no fine-tuning needed.

2. **Update Table settings** to show Stage 1 training configuration:
   - ViHealthBERT with 603-class classification head.
   - Hyperparameters: lr=2e-5, batch_size=16, epochs=5, max_seq_length=128, fp16=True.
   - Training platform: lightning.ai (NVIDIA GPU).

3. **Remove** the TF-IDF, PhoBERT, and XLM-RoBERTa comparisons (or move to brief mention).

4. **Add Stage 2 semantic retrieval description:**
   - ViHealthBERT base model encodes disease names into 768-dim embeddings.
   - All 12,219 catalog entries precomputed into numpy array.
   - Cosine similarity at inference, < 100ms on CPU.

### 3.3 Section 4.3: Evaluation Metrics

**LaTeX label:** \subsection{Evaluation Metrics}

**Current state:** Describes holdout accuracy and macro F1 for the 10-group task. Table has placeholder dashes.

**Changes needed:**

1. **Replace Table results** with new tables for Stage 1 (603-class) and Stage 2 (retrieval).

2. **Stage 1 table layout:**
`
Metric           | Value
Accuracy         | [Insert]%
Macro F1         | [Insert]
Weighted F1      | [Insert]
Top-3 Accuracy   | [Insert]%
Top-5 Accuracy   | [Insert]%
`

3. **Stage 2 retrieval table layout:**
`
Metric           | Value
MRR              | [Insert]
Precision@1      | [Insert]%
Precision@3      | [Insert]%
Recall@3         | [Insert]%
Avg similarity   | [Insert]
`

4. **Add comparison table** (old single-stage vs new two-stage).

5. **Add MRR and Precision@k metrics** alongside macro F1 equation.

### 3.4 Section 3: Our Proposed System

**LaTeX label:** \section{Our Proposed System}

**Current state:** Describes decoupled AI microservice with single-stage pipeline. Includes Figure architecture and Figure ai-workflow.

**Changes needed:**

1. **Update AI workflow description**: Replace single-stage prediction with the two-stage pipeline description. Explain textify() -> Stage 1 -> Stage 2 flow.

2. **Update Figure ai-workflow**: Show two-stage flow with separate boxes for Stage 1 (disease classifier) and Stage 2 (ICD-10 semantic retriever).

3. **Update textify description** to note it feeds into the two-stage pipeline.

### 3.5 Section 5: Discussion

**LaTeX label:** \section{Discussion}

**Current state:** References incomplete transformer training, 10-group limitations.

**Changes needed:**

1. **Replace limitations** about incomplete training with completed results.
2. **Update comparison with prior work** to reflect 603-class classification.
3. **Discuss advantages** of two-stage approach: hierarchical nature matches clinical workflow, interpretable Stage 2 (similarity scores), full ICD-10 coverage.
4. **Add class imbalance discussion** across 603 classes.
5. **Update limitations**: GPU requirement for Stage 1, ViMedical coverage, embedding quality for rare diseases.

### 3.6 Section 6: Conclusion

**LaTeX label:** \section{Conclusion}

**Current state:** Summarizes 10-group results (ViHealthBERT 69.0%, macro F1 0.5555).

**Changes needed:**

1. **Replace metrics** with new Stage 1 accuracy and Stage 2 MRR/Precision@k.
2. **Update the three contributions** to reflect two-stage design.
3. **Remove references** to PhoBERT and XLM-RoBERTa comparisons.

---

## 4. Thesis Updates (DH22TIN01_luanvan.md)

### 4.1 Section 1.2.2.3: Module AI ho tro chan doan

**Current state:** Describes 5 scikit-learn models (RF, XGBoost, LightGBM, MLP, Stacking) with 36,000 synthetic samples, 35 diseases + UNKNOWN.

**Changes needed:**

1. **Replace model list** with two-stage pipeline:
   - Stage 1: ViHealthBERT fine-tuned on ViMedical_Dataset (12,060 samples, 603 diseases).
   - Stage 2: Semantic search over 12,219 ICD-10 codes.
2. **Update data description** from 36,000 synthetic samples to ViMedical_Dataset (real data).
3. **Add two-stage workflow explanation**.

### 4.2 Section 3.4: Tong quan ve AI

**Current state:** Describes scikit-learn ML with 5 classifiers.

**Changes needed:**

1. **Add subsection 3.4.4** about Vietnamese clinical NLP and ViHealthBERT.
2. **Add description** of semantic search / embedding-based retrieval for ICD-10.
3. **Keep existing ML content** as background, add note about the shift to deep learning NLP.

### 4.3 Section 4.2: Thiet ke he thong

**Current state:** AI integration via Flask microservice with old pipeline.

**Changes needed:**

1. **Update UC-10 Sequence Diagram**: Replace single-step prediction with two-stage flow.
2. **Update Class Diagram**: Add ViHealthBERT model and ICD-10 retriever.
3. **Update processing flow**: Replace "vector one-hot" with "textify()" and "scikit-learn" with "ViHealthBERT + ICD-10 semantic retriever".

### 4.4 Section 5.2: Danh gia hieu nang mo hinh AI

**Current state:** Reports results for 5 models (LightGBM 82.60% best) on 36-class task. Table 5.1, Figure 5.17.

**Changes needed:**

1. **Replace Bang 5.1** with two-stage evaluation:
   - Stage 1 classification metrics (accuracy, macro F1, top-3, top-5).
   - Stage 2 retrieval metrics (MRR, Precision@1, @3, Recall@3).

2. **Replace performance discussion**: From LightGBM/XGBoost focus to ViHealthBERT 603-class results.

3. **Replace Figure 5.17** (XGBoost confusion matrix) with Stage 1 confusion matrix (aggregated or top-20 classes) or a retrieval performance chart.

### 4.5 Section 6: Ket luan va Kien nghi

**Current state:** Table 6.1 with 5 models, 36 diseases, 1,065 features.

**Changes needed:**

1. **Update Bang 6.1** to show two-stage metrics.
2. **Update limitation** from "35 benh" to 603 diseases.
3. **Remove** reference to 1,065 features (not applicable for transformer).
4. **Add new limitation**: Stage 1 requires GPU for training.

---

## 5. Proposed Metrics Tables

### Table A: Stage 1 Classification (603-class ViHealthBERT)

| Metric | Description | Value |
|--------|-------------|-------|
| Accuracy | Correctly classified test samples | [After training] |
| Macro F1 | Unweighted average per-class F1 | [After training] |
| Weighted F1 | Support-weighted average F1 | [After training] |
| Top-3 Accuracy | Ground truth in top-3 predictions | [After training] |
| Top-5 Accuracy | Ground truth in top-5 predictions | [After training] |
| Inference latency | Avg time per prediction (CPU) | [After training] |

### Table B: Stage 2 ICD-10 Retrieval (Semantic Search)

| Metric | Description | Expected Range |
|--------|-------------|----------------|
| MRR | Mean Reciprocal Rank of correct ICD-10 code | > 0.80 |
| Precision@1 | Top-1 ICD-10 code matches expected | > 70% |
| Precision@3 | Relevant ICD-10 code in top-3 | > 85% |
| Recall@3 | Correct code found in top-3 | > 80% |
| Avg similarity (correct) | Mean cosine similarity for correct matches | > 0.70 |
| Avg similarity (incorrect) | Mean cosine similarity for incorrect matches | < 0.50 |

### Table C: Old vs New Comparison

| Dimension | Single-Stage (Paper 10-group) | Two-Stage (Pipeline) | Improvement |
|-----------|------------------------------|---------------------|-------------|
| Classification granularity | 10 ICD-10 groups | 603 specific diseases | 60x finer |
| ICD-10 code support | Chapter-level (groups) | Code-level (12,219 codes) | Full catalog |
| Best accuracy | 69.0% (ViHealthBERT) | [Insert]% | [After training] |
| Clinical workflow fit | Low (group suggestion) | High (disease -> code) | Significant |

---

## 6. Placeholder Templates for Results

### Paper - Abstract Update
`
OLD: ...mapped to 10 ICD-10 chapter groups for unified classification...
OLD: ViHealthBERT achieved 69.0% test accuracy and 0.5555 macro F1 on 10 ICD-10 chapter groups...

NEW: ...classified into 603 specific disease names using ViHealthBERT, followed
by semantic retrieval over the full 12,219-entry ICD-10 catalog...
NEW: ViHealthBERT achieved [X]% test accuracy and [Y] macro F1 on 603
disease classes, with Stage 2 retrieval reaching [Z] MRR and [W]% Precision@1...
`

### Paper - Results Paragraph (Section 4.3)
`
Stage 1 classification with ViHealthBERT on the 603-class ViMedical_Disease
test set achieved [ACCURACY]% accuracy and [MACRO_F1] macro F1. The top-3
accuracy reached [TOP3]% and top-5 accuracy reached [TOP5]%, indicating that
the correct disease is typically within the top predictions even when the top-1
prediction is incorrect. Stage 2 retrieval achieved [MRR] MRR and
[PRECISION_AT_1]% Precision@1, confirming that the semantic retriever
effectively maps predicted disease names to corresponding ICD-10 codes.
`

### Paper - Discussion Update
`
The two-stage pipeline addresses two key limitations of the previous approach.
First, predicting specific disease names (603 classes) provides clinically
useful granularity compared to 10 chapter groups. Second, the semantic retrieval
stage covers the full 12,219-code ICD-10 catalog, enabling code-level rather
than group-level suggestions. The inference cost is modest: Stage 1 requires
approximately [X]ms on CPU, and Stage 2 requires < 100ms, for a total of
[Y]ms per request.
`

### Thesis - Section 5.2 Update (Vietnamese)
`
[Insert after training:]
Ket qua thuc nghiem tren tap kiem thu cho thay mo hinh ViHealthBERT 603-class
dat do chinh xac [ACC]% va macro-F1 [F1] trong giai doan phan loai benh.
Top-3 accuracy dat [TOP3]%, chung to benh thuc te thuong nam trong top 3 du
doan. Giai doan tra cuu ICD-10 dat MRR [MRR] va Precision@1 [P1]%, cho thay
kha nang tim dung ma ICD-10 tu ten benh du doan la hieu qua.
`

### Thesis - Bang ket qua (Section 6)
`
Bang 6.1 Ket qua thuc nghiem pipeline hai giai doan

Stage 1:
  - Accuracy: [ACC]%
  - Macro F1: [F1]
  - Top-3 Accuracy: [TOP3]%
  - So lop: 603 benh

Stage 2:
  - MRR: [MRR]
  - Precision@1: [P1]%
  - Precision@3: [P3]%
  - Danh muc: 12.219 ma ICD-10
`

---

## 7. Figures to Update

### Paper: Figure ai-workflow

**Current:** Symptoms -> textify -> single model prediction -> ranked ICD-10 candidates.

**Updated version needed:** Symptoms + vitals -> textify() -> Stage 1 ViHealthBERT (603-class) -> Top-3 disease names -> Stage 2 Semantic Retriever (12,219 ICD-10 codes) -> Top-3 ICD-10 codes with similarity scores.

**Suggested diagram flow:**
1. Input: "Trieu chung + Dau hieu sinh ton + Ghi chu lam sang"
2. Process: "textify() -> Van ban lam sang tieng Viet"
3. Stage 1: "ViHealthBERT 603-class -> Top 3 ten benh + Confidence"
4. Stage 2: "Semantic Retrieval (Cosine Similarity) -> Top 3 ma ICD-10"
5. Output: "Bac si xem xet, chap nhan/chinh sua chan doan"

### Thesis: UC-10 Sequence Diagram

**Current:** Single-step prediction in UC-10 sequence diagram.

**Updated version needed:** Show two-stage flow:
1. ASP.NET Core gui trieu chung den Flask
2. Flask thuc thi Stage 1 (ViHealthBERT -> disease names)
3. Flask thuc thi Stage 2 (semantic search -> ICD-10 codes)
4. Flask tra ve ket qua hai giai doan
5. Bac si xem xet va xac nhan
