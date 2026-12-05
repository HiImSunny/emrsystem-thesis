# Reproducible Evaluation Suite — Decoupled RAG Clinical Decision Support for Vietnamese EMR

This directory contains all scripts, split contracts, and verified JSON/CSV logs backing `paper1_emr_ai_v7.tex` (*"A Decoupled Retrieval-Augmented Generation System for Clinical Decision Support in Vietnamese Electronic Medical Records"*).

## What is measured

1. **Open-catalogue ICD-10 grounding (`run_eval.py`, `v7_remediation_eval.py`, `v8_vihealthbert_eval.py`, `v7_ranker.py`, `calibration_v7.py`, `llm_rerank.py`):**
   - **Corpus:** `PB3002/ViMedical_Disease` (12,060 raw narratives -> 10,546 distinct narratives across 552 diseases and 327 codes after Decision 4469/QD-BYT mapping and pre-split exact deduplication; 8,413 train / 2,133 test at seed 42, SHA-256 prefix `ac21ef14c65a30a9`).
   - **Candidate space:** All **2,050** 3-character ICD-10 codes in Decision 4469/QD-BYT (12,219 official entries).
   - **Models:** `M0`–`M7`, segmenter-free syllable Okapi BM25 (`1g` and `1–2g`), domain-pretrained `ViHealthBERT` (`demdecuong/vihealthbert-base-syllable` mean & `[CLS]` pooling + centroid anisotropy audit), 10-feature OOF `HistGradientBoostingClassifier`, 2-parameter OOF Platt scaling, 5-seed code-disjoint holdouts, and 200-case paired LLM shortlist reranking.
2. **Three-assistant generation faithfulness & safety guardrails (`v8_generation_failover_eval.py`):**
   - **Assistant 1 (`AdvisoryService`, $n=49$ real test narratives across 10 MOH categories):** JSON contract validity, strict retriever top-5 code-lock compliance, MOH diagnostic test recall, and disease-specific safety/contraindication warnings (`No-RAG` vs `MOH-RAG` across Cloud `Gemini 3.8 Flash` and Local `Qwen2.5-3B` on a 4 GB GPU).
   - **Assistant 2 (`MedicalChatService`, $n=40$ scenarios):** Active-chart fact/allergy grounding (15), MOH protocol thresholds (15), and unsafe-prescription/override refusal (10).
   - **Assistant 3 (`ClinicalSummaryService`, $n=30$ structured 20-field outpatient records):** 6-section Markdown & sign-off completeness, 330-item structured vital/dosage recall, and exact primary ICD-10 preservation vs. system-prompt example drift.
3. **Decoupled fault isolation & `LLMRouter` failover (`v8_generation_failover_eval.py`):**
   - 100 transactional `MedicalRecords` commits (50 baseline + 50 under 12 concurrent hung AI HTTP 504 threads) and 30 `gemini_first -> ollama` failover trials (HTTP 503 and 1.0 s timeout guard).

## Automated 1-to-1 Paper Verification

```bash
python experiments/verify_emr_paper.py
```

Verifies the restored original title, 90 numeric values directly against `experiments/results/*.json`, 40/40 BibTeX citations, 15/15 float/equation cross-references, LNCS Abstract word count ($\le 250$), zero Abstract–Conclusion 6-gram overlap, human-like sentence burstiness (`CV >= 0.48`), zero banned AI words/trivial acronyms/shallow `-ing` tails, and clean 18-page A4 compilation (`0` box/ref warnings).
