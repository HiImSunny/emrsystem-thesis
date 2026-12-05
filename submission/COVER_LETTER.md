# Cover Letter

**Date:** November 24, 2026  
**To:** Editorial Board / Program Committee  
**Manuscript Title:** *A Decoupled Retrieval-Augmented Generation System for Clinical Decision Support in Vietnamese Electronic Medical Records*  
**Authors:** Duy-Khang Luong$^{1}$ (`0009-0002-4052-6894`) and Van-Phuc Vo$^{2}$ (`0009-0007-8899-6904`)  
**Affiliation:** Faculty/Student of Information Technology, Nam Can Tho University, Can Tho City, Vietnam  
**Corresponding Contact:** `khang223131@student.nctu.edu.vn`, `vvphuc@nctu.edu.vn`

Dear Editors and Reviewers,

We submit our manuscript, *"A Decoupled Retrieval-Augmented Generation System for Clinical Decision Support in Vietnamese Electronic Medical Records"* (`paper1_emr_ai_v7`), for your consideration.

Small private outpatient clinics in Vietnam continue to rely on paper workflows because hospital-scale electronic medical record (EMR) platforms exceed local budgets and rule-based decision support tools cannot parse free-text Vietnamese patient narratives. We present and empirically audit an end-to-end decoupled ASP.NET Core and Python Flask EMR prototype that isolates advisory model outputs (`AISuggestions`) from authoritative clinical tables (`MedicalRecords`) and routes inference across cloud Gemini models and on-premise Ollama (`Qwen2.5-3B` on a 4 GB GPU) with automatic two-level failover.

Our empirical evaluation examines every layer of the decoupled retrieval-augmented generation (RAG) stack:
1. **Open-catalogue ICD-10 grounding over 2,050 national codes:** Evaluated on 10,546 deduplicated human-written symptom narratives (`PB3002/ViMedical_Disease`, 8,413/2,133 split), catalogue-only TF-IDF reaches 5.63% Hit@1, character 3–5 gram prototypes reach 40.88% in 17.7 ms, and segmenter-free syllable 1–2 gram Okapi BM25 reaches **50.30% Hit@1 in 0.7 ms/query** on one CPU core—statistically tying a 385.3 ms four-scorer neural-lexical fusion (50.40%, Holm-adjusted $p = 1.00$) and outperforming list-only Gemini 3.8 Flash reranking (27.5% vs. 48.0% at $K=20$).
2. **Domain MLM anisotropy vs. lexical retrieval:** Benchmarking `ViHealthBERT` (`demdecuong/vihealthbert-base-syllable`) directly on the same split shows that attention-masked mean pooling (`33.01%`, `91.2 ms`) outperforms general-domain Vietnamese SBERT (`27.80%`, $+5.20$ pp, $p = 4.41 \times 10^{-9}$) and `[CLS]` pooling (`20.30%`), yet remains bounded by narrow-cone centroid anisotropy ($\bar{\rho}_{\text{off}} = 0.955 \pm 0.018$).
3. **Calibration and selective automation:** Leak-free two-parameter Platt scaling (using 5-fold out-of-fold development margins for M7) lowers test ECE from 0.266–0.324 to 0.024–0.037 and enables interpretable selective abstention.
4. **Three-assistant generation faithfulness and safety guardrails:** Conditioning on curated Ministry of Health (MOH) guidelines lifts diagnostic test grounding on local `Qwen2.5-3B` from 14.3% to **100.0%** ($n=49$, $p = 4.55 \times 10^{-13}$) and medical chat pass rates from 42.5% to **72.5%** ($n=40$, vs. 90.0% on Gemini). RAG-disabled discharge summaries preserve **100.0%** of structured vitals and dosages ($n=30$) while uncovering **16.7% system-prompt example ICD drift** on the 3B model versus **0.0%** on Gemini—demonstrating why server-side deterministic code injection and mandatory physician sign-off are indispensable.
5. **Decoupled fault isolation and failover resilience:** Fault injection across 130 trials confirms **100.0%** `MedicalRecords` commit availability (`0.40 ms` median) during concurrent AI HTTP 504 stalls and **100.0%** automatic `LLMRouter` recovery under HTTP 503 and timeout faults.

We confirm that this manuscript is original, has not been published elsewhere, and is not under consideration by another venue. All code, split hashes, JSON logs, per-case predictions, automated verification (`experiments/verify_emr_paper.py`), and a completed 27-item **TRIPOD+AI** checklist (`submission/TRIPOD_AI_checklist.md`) accompany the sanitized submission archive (with all API credentials removed).

Sincerely,  
**Duy-Khang Luong** and **Van-Phuc Vo**  
Nam Can Tho University, Can Tho City, Vietnam
