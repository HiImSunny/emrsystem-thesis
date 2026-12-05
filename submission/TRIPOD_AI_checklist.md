# TRIPOD+AI Reporting Checklist — `paper1_emr_ai_v7`

Reference: Collins GS, Moons KGM, Dhiman P, et al. *TRIPOD+AI statement: updated guidance for reporting clinical prediction models that use regression or machine learning methods.* BMJ 2024;385:e078378 (`doi:10.1136/bmj-2023-078378`).

**Manuscript Title:** *A Decoupled Retrieval-Augmented Generation System for Clinical Decision Support in Vietnamese Electronic Medical Records*

| Item | Section / Topic | Checklist Requirement | Status | Location in `paper1_emr_ai_v7` |
|---:|---|---|---:|---|
| 1 | Title | Identify study as developing/evaluating a clinical AI/RAG decision support system, target setting, and EMR context | Reported | Title (p. 1) |
| 2 | Abstract | Complete summary covering setting, data, methods, retrieval/generation/failover results, and implications ($\le 250$ words) | Reported | Abstract (p. 1, 228 words; Background→Problem→Approach→Results→Implications) |
| 3a | Background | Clinical/healthcare rationale and regulatory context for small Vietnamese outpatient clinics | Reported | §1 Introduction, §2 Related Work (Table 1) |
| 3b | Objectives | Clearly state four contributions across architecture, ICD-10 grounding, MLM anisotropy/calibration, and 3-assistant guardrails | Reported | §1 (contrib. 1–4), §4 intro |
| 4 | Study design & data source | Describe source corpus (`PB3002/ViMedical_Disease`), MOH catalogue/guidelines, licensing, and preprocessing before splitting | Reported | §3, §4.1, `EXCLUDED_DISEASES.md` |
| 5 | Setting & participants | Specify patient-authored symptom narratives vs outpatient charts and eligibility/exclusion criteria | Reported | §4.1 (50 excluded diseases / 1,000 rows; 514 exact duplicates removed) |
| 6 | Data preparation | Describe whitespace normalization, exact deduplication, and 3-character ICD-10 normalization | Reported | §4.1, `run_eval.py` |
| 7 | Outcome | Define open-catalogue 3-character ICD-10 retrieval (2,050 codes) and downstream generation guardrail compliance metrics | Reported | §4.1 Eq. (1), §4.5–§4.6 |
| 8 | Predictors / Inputs | Specify input representations (char 3–5 TF-IDF, syllable 1–2 TF-IDF/BM25, SBERT, ViHealthBERT mean/`[CLS]`, MOH RAG blocks) | Reported | §3, §4.1–§4.2, §4.5 |
| 9 | Sample size | Report retrieval corpus (12,060 -> 10,546; 8,413 train / 1,089 dev / 2,133 test) and generation/failover benchmarks ($n=49, 40, 30, 130$) | Reported | §4.1–§4.6 |
| 10 | Missing data | Detail handling of 50 unmapped diseases, 214 duplicate label conflicts, and single-case zero-support test code (`C71`) | Reported | §4.1, §4.3, `EXCLUDED_DISEASES.md` |
| 11 | Analytical methods | Specify centroids & fusion Eq. (2), anisotropy $\bar{\rho}_{\text{off}}$, BM25 ($k_1=1.5, b=0.75$), OOF GBM, Platt Eq. (3), LLM reranking, and guardrail audits | Reported | §4.1–§4.6, Eqs. (1)–(3) |
| 12 | Class imbalance / long tail | Document skewed code support across 326 supported codes and 1,724 zero-support national codes | Reported | §4.1, §4.2, §4.3 |
| 13 | Fairness / subgroup performance | Report per-chapter Hit@1 spread (Ch. XII 63.0% vs Ch. IV 20.0%) and seen vs unseen code breakdown | Reported | §4.3 (Table 4), §4.4 Error Analysis |
| 14 | Model output & clinical use | Detail `AISuggestions` isolation, code-locked JSON contracts, selective abstention thresholds, and mandatory physician sign-off | Reported | §3 (Fig. 1), §4.2 (Figs. 3–4), §4.5–§4.6, §5 |
| 15 | Training vs evaluation separation | Guarantee zero test leakage; document `tr`-only dev vectorizers and 5-fold OOF dev Platt fitting | Reported | §4.1, §4.2 (`calibration_v7.py`, `v7_ranker.py`) |
| 16 | Ethical approval | Explain IRB exemption for public dataset (`PB3002/ViMedical_Disease`, CC BY-NC-SA 4.0) and public MOH documents | Reported | §5 (Declarations — Ethics) |
| 17 | Open science & protocol | Supply code, split hash (`ac21ef14c65a30a9`), JSON/JSONL logs, automated verifier (`verify_emr_paper.py`), and primary/exploratory split | Reported | §4 intro, §4.1, §5 (Declarations) |
| 18 | Flow of data | Trace 12,060 -> 11,060 -> 10,546 -> 8,413/2,133, 200-case rerank subsample (seed 7), and generation/failover cohorts (seed 20261124) | Reported | §4.1, §4.3–§4.6 |
| 19 | Model development | Detail feature spaces, dev-tuned fusion weights, OOF GBM grid, ViHealthBERT pooling, and Platt estimation | Reported | §4.2, `v8_vihealthbert_eval.py`, `v7_ranker.py`, `calibration_v7.py` |
| 20 | Model specification | Report exact fusion weights (`1.0, 0.5, 2.0, 0.15`), BM25 ($k_1=1.5, b=0.75$), Platt parameters, and prompt contracts | Reported | §3, §4.2, §4.5 |
| 21 | Model performance | Report Hit@1/3/5, MRR@5, 95% Wilson CIs, 1-core latencies, anisotropy, McNemar tests, ECE/Brier, generation compliance, and failover latencies | Reported | Tables 3–7, Figs. 2–5 |
| 22 | Model updating / recalibration | Evaluate post-hoc two-parameter Platt scaling before/after ECE & Brier and monotonicity | Reported | §4.2, Fig. 4 |
| 23 | Interpretation | Synthesize why lexical retrieval locks candidates while MOH-RAG grounds generation, and explain 3B prompt-example drift | Reported | §4.2–§4.6, §5 |
| 24 | Limitations | Enumerate 6 specific limitations (technical faithfulness vs blinded physician outcomes, patient prose, 1,724 unseen codes, 10 guidelines, un-tuned ViHealthBERT, 3B chart/drift gap) | Reported | §5 (Threats to validity; Limitations) |
| 25 | Implications & usability | Explain human-in-the-loop sign-off, deterministic C# code injection, on-premise privacy, and two-level failover | Reported | §3, §4.5–§4.6, §5, §6 |
| 26 | Funding & competing interests | Declare no external funding and no competing interests | Reported | §5 (Declarations) |
| 27 | Author contributions & AI use | Report full CRediT roles and explicit Generative AI Disclosure | Reported | §5 (Declarations) |
