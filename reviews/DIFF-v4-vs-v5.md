# Diff prose: v4 (bản đã nộp) → v5 rev2

`-` = chỉ có ở v4 (bị bỏ) · `+` = chỉ có ở v5 (thêm mới) · `±` = câu sửa,
phần đổi được bôi trong ngoặc: `[-chữ bỏ-]{+chữ thêm+}`. Sinh tự động (pdftotext + difflib).

## Abstract   (7 → 8 câu · −7 +8 ±0)

- Small private outpatient clinics in Vietnam rely on paper-based records because existing Electronic Medical
   Record (EMR) platforms do not match local budgets or regulatory workflows.
- Traditional rule-based clinical decision support systems (CDSS) also fall short in capturing the nuances of
   narrative patient histories.
- This paper presents a clinical decision support prototype integrated into a lightweight, regulation-compliant
   EMR system, built around a decoupled architecture with three LLM- and RAG-driven assistants: an AI Clinical
   Diagnosis assistant generating structured JSON differential diagnoses, a Medical Knowledge Chat assistant, and
   a Clinical Summary Generator.
- The system is evaluated on 300 Vietnamese clinical cases, comparing Google Gemini 3.1 Flash Lite with a local
   Ollama Qwen-2.5:3B deployment under RAG and no-RAG ablation settings.
- With RAG, Gemini achieves Hit@1 of 95.3% (95% CI: 92.3% 97.2%) and Hit@3 of 100.0%, while Qwen-2.5:3B achieves
   Hit@1 of 96.3% (95% CI: 93.6% - 97.9%) and Hit@3 of 100.0%; without RAG, Hit@1 drops to 84.0% and 68.3%,
   respectively.
- Manual clinical validation confirms that 100% of suggested laboratory tests are clinically appropriate,
   supporting the feasibility of RAG-driven CDSS for Vietnamese outpatient settings.
- Keywords: Electronic Medical Record, Clinical Decision Support, Retrieval Augmented Generation, Large Language
   Models, Vietnamese Health NLP.
+ Small private clinics in Vietnam still run on paper: existing EMR platforms assume hospital-scale budgets and
   rule-based support cannot read a narrative history.
+ We present a decision support prototype embedded in a lightweight, regulation-compliant EMR: a decoupled ASP.NET
   Core and Flask architecture hosting three LLM/RAG assistants behind a four-mode router with automatic failover.
+ We then quan tify the grounding stage, which decides whether the assistants are usable at all.
+ On 10,546 Vietnamese patient narratives over 552 diseases and 327 ICD-10 codes, retrieved against the full
   2,050-code catalogue of Decision 4469/QD-BYT, we measure a closed-vocabulary, open-catalogue task under a
   leakage-free per-disease split (8,413/2,133) after removing exact duplicates.
+ Representing each code by the centroid of its training narratives lifts Hit@1 from 5.9% for official-label
   matching to 40.9% (95% CI 38.8–43.0), with Hit@3 of 59.2%, Hit@5 of 66.0% and 16.8 ms per query on one CPU
   core, whereas dense sentence embeddings (27.8%), chapter routing (41.2%) and hybrid reranking (41.5%) do not
   improve reliably, fusing four scorers adds 9.5 points, and the correct code is among the top-20 candidates for
   86.5% of narratives.
+ Opening the vocabulary removes the effect: with 20% of codes held out of training, prototypes return the correct
   code for none of the 368 affected cases, so coverage sets the ceiling.
+ A Gemini reranker over the shortlist lowers Hit@1 from 48.0% to 27.5% and zero-shot coding reaches 15.5%: the
   bottleneck is retrieval.
+ Keywords: Electronic Medical Record · Clinical Decision Support · Retrieval-Augmented Generation · Large
   Language Models · Vietnamese Health NLP.

## 1 Introduction   (18 → 10 câu · −17 +9 ±0)

- Despite Ministry of Health (MOH) efforts to promote EMR adoption through regulatory instruments - Circular
   46/2018/TT-BYT, Decision 4469/QD-BYT, Circular 27/2021/TT-BYT, Circular 13/2025/TT-BYT, and Decree 13/2023/ND-
   CP on personal data protection - paper-based workflows remain the norm.
- Available EMR platforms are expensive, complex, or assume hospital-scale workflows that do not match local
   clinic needs (FPT Information Systems, 2024; OpenEMR Project, 2024; Athenahealth, 2024).
- 2 Duy-Khang LUONG and Van-Phuc VO Traditional clinical AI systems typically ingest static symptom checkboxes to
   predict simple disease labels.
- In practice, however, patients present with a chronological narrative of their history of present illness (HPI)
   and physical exams.
- An effective CDSS must comprehend this narrative to generate reasoning, differential diagnoses, recommended lab
   tests, and safety warnings within a Subjective-Objective-Assessment-Plan (SOAP) structure (Weed, 1968).
- Rule-based CDSS (Sutton et al., 2020) and early clinical AI (Matheny et al., 2020) cannot process such narrative
   contexts.
- This paper addresses this gap by presenting a clinical decision support prototype integrated into a lightweight,
   regulation-compliant EMR system.
- The system combines three key contributions.
- First, a regulation-aware database design translates Vietnamese legal requirements into concrete system
   constraints covering EMR structure, electronic prescriptions, and data protection.
- Second, three decoupled AI assistants are implemented: (1) an AI Clinical Diagnosis assistant that ingests
   narrative HPI, physical exam notes, and vitals to generate structured clinical suggestions; (2) a Medical
   Knowledge Chat assistant providing real-time dialogue with RAG context from Vietnamese clinical guidelines and
   active patient history; and (3) a Clinical Summary Generator producing structured Vietnamese discharge
   summaries.
- Third, a security and privacy framework for low-resource clinics safeguards API credentials in ASP.NET Core,
   routing inferences dynamically to Google Gemini 3.1 Flash Lite (API identifier: gemini-3.1-flashlite) or local
   Ollama servers via a stateless proxy with automatic error-driven failover.
- The remainder of this paper is structured as follows.
- Section 2 reviews related work in outpatient EMRs, clinical language models, and RAG in healthcare.
- Section 3 details the proposed system architecture, database design, stateless proxy security, and the RAG
   pipeline.
- Section 4 presents the experimental setup, quantitative results, and qualitative evaluation.
- Section 5 discusses deployment trade-offs and limitations.
- Section 6 concludes the paper and outlines future directions.
+ Despite Ministry of Health (MOH) 2 Duy-Khang LUONG, Van-Phuc VO efforts to promote electronic medical record
   (EMR) adoption through regulatory instruments—such as Circular 46/2018/TT-BYT, Decision 4469/QD-BYT, Circular
   27/2021/TT-BYT, Circular 13/2025/TT-BYT, and Decree 13/2023/NDCP on personal data protection—paper-based
   workflows remain the norm.
+ Available EMR platforms are expensive, complex, or assume hospital-scale workflows that do not match local
   clinic needs [6,23,1].
+ Traditional clinical AI ingests static symptom checkboxes to predict simple labels, yet patients present a
   chronological narrative of their history of present illness (HPI) and physical examination.
+ A Clinical Decision Support System (CDSS) must read that narrative to produce reasoning, differential diagnoses,
   recommended tests and safety warnings within a Subjective-ObjectiveAssessment-Plan (SOAP) structure [28], which
   rule-based CDSS [30] and the early clinical AI surveyed by Jiang et al. [13] cannot do.
+ This paper presents an upgraded decision support prototype integrated into a lightweight, regulation-compliant
   EMR.
+ First, a regulation-aware schema translates Vietnamese legal requirements into constraints on record structure,
   electronic prescriptions and data protection.
+ Second, three decoupled assistants— diagnosis from narrative HPI, examination notes and vitals, guideline chat
   over the active record, and a structured discharge summary—share one retrieval layer (Section 3).
+ Third, a security and privacy framework for low-resource clinics keeps API credentials in ASP.NET Core and
   routes inferences to Google Gemini 3.8 Flash [9] or to local Ollama servers [26] through a stateless proxy with
   automatic failover.
+ Section 2 reviews related work, Section 3 describes the architecture and the RAG pipeline, Section 4 reports the
   evaluation, and Sections 5–6 discuss deployment trade-offs, limitations and future work.

## 2 Related Work   (18 → 20 câu · −17 +19 ±0)

- 2 Related Work EMR adoption in Vietnam has been examined from readiness assessments (Hochwarter et al., 2014),
   hospital-level implementation challenges (Bich et al., 2024; Thang et al., 2023), and physician-acceptance
   perspectives (Tuan & Chuong, 2024).
- These studies converge on common barriers: high licensing costs, user interface complexity, lack of local
   language support, and low institutional readiness.
- However, none propose a deployable, lightweight system architecture that addresses these constraints
   simultaneously for the local outpatient clinic setting.
- Commercial and open-source platforms each exhibit deployment assumptions that limit their suitability.
- FPT.EMR provides hospital-oriented functionality with native Vietnamese support, but its licensing model targets
   large facilities (FPT Information Systems, 2024).
- OpenEMR is an open-source alternative but requires substantial localization effort and dedicated IT staff to
   meet Vietnamese regulatory and language standards (OpenEMR Project, 2024).
- Table 1 summarizes these platform differences.
- A Decoupled RAG System for Clinical Decision Support in Vietnamese EMR 3 Table 1.
+ 2 Related Work Electronic Medical Record (EMR) adoption in Vietnam has been examined from readiness assessments
   [11], hospital-level implementation challenges [2,32], and physician-acceptance perspectives.
+ These studies converge on high licensing costs, interface complexity, weak local-language support and low
   institutional readiness, but none proposes a deployable lightweight architecture addressing them together for
   the local outpatient clinic.
+ Studies of the same barrier profile in other low-resource settings report that cost, infrastructure and staff
   training dominate, and that physician acceptance is the binding constraint on sustained use rather than the
   software itself [4].
+ Commercial and open-source platforms carry deployment assumptions that limit their fit: FPT.EMR offers native
   Vietnamese support but targets large facilities [6], OpenEMR needs substantial localisation and dedicated IT
   staff to meet Vietnamese regulatory and language standards [23], and athenaOne’s native NLP sits inside a U.S.
   billing workflow that a Vietnamese clinic cannot reuse [1].
+ Table 1 summarises the differences.
+ Grounding Layer of a RAG Decision Support System for Vietnamese EMR 3 Table 1.
- Dimension FPT.EMR OpenEMR athenaOne Proposed Licensing cost High Free High Low AI / CDSS Not pri- Rule-based
   NLP- LLM+RAG proto mary oriented type MOH regula- Native Requires locali- Not native Prototype-aligned tory fit
   zation Vietnamese lan- Native Partial Not native Native guage Clinic size fit Large-site Moderate U.S.-work-
   Small-clinic flow The application of LLMs and RAG in medicine has recently gained traction (Singhal et al.,
   2023; Nori et al., 2023).
- Domain-specific models have shown promise in understanding clinical vocabulary.
- Although several studies have applied traditional machine learning to predict ICD-10 codes (Fuster-Palà et al.,
   2024; Chen et al., 2021), they struggle with free-text notes and lack clinical reasoning.
- Retrieval-augmented generation enables LLMs to access external, verified guidelines to mitigate hallucinations
   and ground predictions (Lewis et al., 2020).
- For low-resource languages like Vietnamese, clinical NLP faces challenges such as tone marks and sparse corpora,
   motivating models like ViHealthBERT (Nguyen et al., 2022).
- Evaluation design draws on medical QA benchmarks such as MedQA (Jin et al., 2021) and ViMedical_Disease (PB3002,
   2024).
- In the Vietnamese health-AI landscape, related work includes stress prediction (Tri et al., 2025) and lung
   disease classification (Khiem et al., 2026).
- A key gap remains: no lightweight, regulation-compliant EMR architecture integrates real-time RAG-driven
   clinical decision support for local outpatient clinics.
- The proposed system addresses this by embedding a decoupled LLM+RAG diagnostic and summarization engine directly
   into a regulation-aware clinical workflow.
+ Dimension FPT.EMR OpenEMR athenaOne Proposed Licensing High Free High Low cost AI / CDSS Not primary Rule-based
   NLP-oriented LLM+RAG prototype MOH Native Requires Not native Prototyperegulatory fit localization aligned
   Vietnamese Native Partial Not native Native language Clinic size fit Large-site Moderate U.S.-workflow Small-
   clinic Assigning codes, not labels.
+ ICD-10 coding has been posed as multi-label classification over the label set observed in a corpus: attention
   over segments (CAML) and pretrained encoders (PLM-ICD) report strong micro-F1 on MIMIC over a few thousand
   codes [20,12].
+ In hospital systems the same task is solved as supervised prediction or manual coding with tool support [3,18],
   and symptom-based screening models are reported on small single-centre label sets [7].
+ All of them fix the code space at training time, so a code with no training note is unreachable by construction;
   Section 4.4 measures that loss.
+ Grounding instead of memorising.
+ Retrieval-augmented generation grounds an answer in retrieved evidence rather than in parameters [16].
+ In medicine it is used to attach guideline text to an answer [29,22], and a systematic review finds most
   reported gains come from the retriever, with few studies separating retriever from generator [17].
+ Retrieval itself is normally dense [15], but BEIR showed across eighteen datasets that a lexical baseline stays
   competitive once the domain shifts [31]; the clinical result below is the same finding in miniature, where a
   character n-gram index beats a Vietnamese sentence encoder by 13 points of Hit@1.
+ Vietnamese clinical language.
+ Vietnamese clinical text adds tone marks, ambiguous word boundaries and scarce annotated corpora, which
   motivated domainspecific encoders such as ViHealthBERT [21].
+ Downstream work applies them to chest radiograph classification [27] and draws evaluation material from public
   medical question answering [14,24] or from the Vietnamese symptom corpus used here [25].
+ None evaluates code assignment against the full national catalogue, which is the setting of Section 4.
+ The gap remains that no lightweight, regulation-compliant EMR architecture integrates RAG-driven decision
   support for local outpatient clinics.

## 3 Proposed System Architecture   (32 → 18 câu · −30 +16 ±0)

- 3 Proposed System Architecture The proposed system is designed around the operational structure of a small
   outpatient clinic.
- Three user roles are defined: the Admin manages user accounts, system configuration, audit logs, and database
   backup/restore operations; the Doctor records clinical examinations, symptoms, diagnoses, and prescriptions,
   and requests AI-assisted suggestions; and the Receptionist registers patients and schedules appointments.
- The functional scope covers the core clinical path - authentication, patient registration, appointment
   scheduling, medical record creation, prescription recording, and AI-supported diagnosis suggestion - so that
   the system remains simple to learn and operate.
- The architecture translates Vietnamese regulatory requirements into concrete design constraints governing record
   structure, ICD-10 code selection, prescription storage, and sensitive data protection.
- The system uses a standard three-tier architecture: the presentation layer uses Razor Views with Bootstrap 5.3;
   the business logic layer is 4 Duy-Khang LUONG and Van-Phuc VO implemented through ASP.NET Core MVC controllers
   and service classes; and the data access layer uses Entity Framework (EF) Core 8 with Microsoft SQL Server
   2019.
- Figure 1 illustrates this separation.
+ 3 Proposed System Architecture Three roles—admin (accounts, audit logs, backup), physician (examinations,
   prescriptions, AI suggestions) and receptionist (registration, appointments)—keep the interface learnable in a
   clinic without IT staff.
+ Vietnamese regulatory requirements are translated into constraints on record structure, ICD-10 selection, 4 Duy-
   Khang LUONG, Van-Phuc VO prescription storage and data protection.
+ A standard three-tier split separates Razor Views with Bootstrap 5.3, ASP.NET Core MVC services, and Entity
   Framework Core 8 over SQL Server 2019, so that clinic workflows are unaffected by AI-service latency or failure
   (Fig.
+ The clinical narrative (chief complaint, history of present illness, examination, test results) lives in
   MedicalRecords; each generated answer goes to AISuggestions with the suggested code, the model version, a JSON
   audit blob of candidates and the review state, so the model never writes to the clinical tables.
+ A stateless proxy keeps API keys off the client: every request is authenticated and forwarded by an ASP.NET Core
   controller, and LLMRouter offers four modes (gemini_first, ollama_first, gemini_only, ollama_only).
+ In the default mode requests go to the Gemini API [9] and fall back to the local Ollama Qwen service [26] after
   a 30 s timeout; if the Flask microservice itself does not answer within 10 s, the EMR queries Ollama directly,
   so neither an internet outage nor a service crash stops the clinic.
+ A two-stage retrieval pipeline grounds the suggestions: 1.
+ ICD-10 Catalogue Search: Two interchangeable indexes sit behind one interface: a dense 768-dimensional
   ViHealthBERT embedding (demdecuong/ vihealthbert-base-syllable) and a lexical character n-gram prototype index
   over training narratives; the latter measures better (Section 4.3) and is the default.
+ The top-k codes (default k = 5) are injected as context.
+ Medical Guidelines Retrieval: The guidelines index holds Vietnamese clinical protocols from the Ministry of
   Health (medical_guidelines.json); keywords extracted from the active record (symptoms, chief complaints) are
   matched against guideline-section metadata to retrieve diagnosis criteria and treatment guidance.
+ The index holds 12,219 catalogue entries (2,050 distinct 3-character codes, the candidate space of Section 4.3),
   five Ministry of Health guideline documents and five structured protocol summaries, i.e. ten documents in
   total.
+ These blocks are injected into the system prompt with the patient record, and the model must answer with a JSON
   payload holding suggested diagnoses, confidence scores, differentials, reasoning, recommended tests and
   warnings.
+ The Medical Knowledge Chat assistant answers open-ended multi-turn dialogue, retrieving guideline context from
   the doctor’s query and the active record; Fig.
- Isolating the ASP.NET Core EMR from the Flask AI microservice ensures local clinic workflows are unaffected by
   backend API latency or failure.
- The relational database schema captures both the clinical narrative and AI-generated support, implemented using
   C# entity models mapped to SQL Server tables via Entity Framework Core.
- The core entity structure is summarized in Table 2.
- Database entity schemas for MedicalRecords and AISuggestions.
- Column Name Data Type / Constraints RecordId int (PK, Identity) RecordCode nvarchar(20) (Unique) PatientId int
   (FK to Patients) DoctorId int (FK to Doctors) ChiefComplaint nvarchar(500) VitalSigns nvarchar(max) (JSON)
   ClinicalNotes nvarchar(max) HistoryOfPresentIllness nvarchar(max) (HPI) A Decoupled RAG System for Clinical
   Decision Support in Vietnamese EMR 5 PhysicalExamination nvarchar(max) DifferentialDiagnoses nvarchar(max)
   StatusId int (FK) Column Name Data Type / Constraints SuggestionId int (PK, Identity) RecordId int (FK to
   MedicalRecords) SuggestedDiagnosis nvarchar(max) ModelVersion nvarchar(50) Confidence float (0 - 1)
   CandidatesJson nvarchar(max) (JSON) ReasoningJson nvarchar(max) (JSON) RecommendedTests nvarchar(max) Warnings
   nvarchar(max) To secure sensitive API credentials and handle network-driven failures, a stateless proxy layer
   sits between the EMR system and the LLM APIs.
- All requests are routed through ASP.NET Core backend controllers, which handle authentication before forwarding.
- The proxy features a dynamic LLMRouter implementing four modes: gemini_first, ollama_first, gemini_only, and
   ollama_only.
- Under the default gemini_first mode, requests go to the cloud Gemini API; if a timeout (>30 s) or failure
   occurs, the system falls back to local Ollama Qwen.
- A secondary failover is configured at the ASP.NET Core EMR level: if the Flask microservice fails to respond
   within 10 s, the EMR routes queries directly to local Ollama, ensuring availability even during complete
   internet outages.
- The routing logic is formalized in Algorithm 1.
- Algorithm 1: Hybrid LLM Routing and Failover Input: Patient Record context R, Routing mode M Output: JSON
   suggestion payload S 1: if M = gemini_only then 2: return QueryCloudGemini(R, timeout=30s) 3: else if M =
   ollama_only then 4: return QueryLocalOllama(R, timeout=10s) 5: else if M = gemini_first then 6: try: 7: return
   QueryCloudGemini(R, timeout=30s) 8: catch TimeoutError or NetworkError: 9: return QueryLocalOllama(R,
   timeout=10s) 10: end if To ground the LLM's clinical reasoning in localized standard operating procedures, a
   two-stage RAG pipeline is implemented: 6 Duy-Khang LUONG and Van-Phuc VO 1.
- ICD-10 Chapter Search: Clinical notes and active symptoms are encoded into a 768-dimensional vector space using
   a pre-trained ViHealthBERT model (demdecuong/vihealthbert-base-syllable).
- A semantic similarity search is performed against the pre-embedded 12,219-entry ICD-10 catalog using cosine
   similarity: 𝑞⋅𝑑 ∑𝑛 𝑖=1 𝑞𝑖 𝑑𝑖 𝑆𝑖𝑚𝑖𝑙𝑎𝑟𝑖𝑡𝑦(𝑞, 𝑑) = = (1) |𝑞||𝑑| √∑𝑛 2 𝑛 2 𝑖=1 𝑞𝑖 √∑𝑖=1 𝑑𝑖 The top-k (default k =
   5) matching disease entries and their ICD-10 codes are extracted as context.
- Medical Guidelines Retrieval: The guidelines index contains Vietnamese clinical protocols from the Ministry of
   Health (stored in medical_guidelines.json).
- Guide lines are retrieved via keyword-phrase matching: keywords extracted from the active patient record are
   matched against guideline metadata to retrieve the corresponding diagnosis criteria and treatment guidelines.
- Knowledge corpus composition.
- Source Entries Format ICD-10-CM (2024 release) 12,219 Code + description Ministry of Health Guidelines 5 Full-
   text chunks Clinical protocol summaries 5 Structured JSON Total 12,229 Retrieved materials are formatted as
   context blocks and injected into the LLM system prompt, constraining output generation to established medical
   guidelines and correct ICD-10 mappings.
- The prompt template specifies patient clinical information (age, gender, chief complaint, HPI, physical exam,
   vitals) and medical RAG context (ICD10 disease names and guidelines), requiring the model to generate a
   structured JSON payload covering suggested diagnoses, confidence scores, differentials, clinical reasoning,
   recommended tests, and warnings.
- The Medical Knowledge Chat assistant provides a conversational interface for multi-turn dialogue, dynamically
   retrieving RAG context from guidelines based on the doctor's query and the active EMR.
- A Vietnamese system prompt instructs the model to act as a senior clinical consultant, respond concisely with
   medical accuracy, and always append a safety disclaimer.
- Output is formatted as Markdown for rich EMR UI rendering.
- The Clinical Summary Generator extracts information from over 20 EMR fields (HPI, vitals, prescriptions, etc.)
   to produce structured discharge summaries and referral letters containing administrative, diagnostic, and
   treatment sections.
- RAG is disabled for this assistant to prevent external hallucinations and ensure the summary is strictly
   grounded in the patient's own data.
- A Decoupled RAG System for Clinical Decision Support in Vietnamese EMR 7
+ Grounding Layer of a RAG Decision Support System for Vietnamese EMR 5 its Vietnamese system prompt casts the
   model as a senior consultant that answers concisely, with medical accuracy, and always appends a safety
   disclaimer.
+ The structured Clinical Summary Generator extracts information from over 20 EMR fields (HPI, vitals,
   prescriptions, etc.) to produce structured discharge summaries and referral letters containing administrative,
   diagnostic, and treatment sections.
+ RAG is disabled for this assistant to prevent external hallucinations and ensure the summary is strictly
   grounded in empirical patient data.

## 4 Evaluation   (55 → 84 câu · −55 +84 ±0)

_Trong v5, §4.4 'Opening the vocabulary: a code-disjoint split' và Hình risk–coverage là mới; §4.5 thay §4.4 cũ._

- 4 Evaluation A quantitative evaluation was conducted comparing Google Gemini 3.1 Flash Lite and local Ollama
   Qwen-2.5:3B across 300 realistic Vietnamese clinical cases (10 diseases × 30 cases; covering infectious
   diseases, cardiology, gastroenterology, endocrinology, and respiratory medicine).
- Cases were generated locally via LLM from WHO/MoH guidelines, then manually reviewed.
- Primary diagnoses were mapped to 3-character ICD-10 codes and cross-verified against Decision 4469/QD-BYT.
- Double-blind annotation achieved Cohen's κ = 0.88, with disagreements resolved by consensus.
- Each case includes unstructured HPI, physical exam narratives, and vital signs as CDSS inputs.
- To quantify performance, the evaluation uses four metrics.
- Hit@1 measures whether the model's top diagnosis matches the ground truth 3-character ICD-10 code across all N =
   300 cases: Hit@1 = ∑𝑁 ̂𝑖 = 𝑦𝑖 ) 𝑖=1 𝟙(𝑦 (2) 𝑁 Hit@1 measures whether the model's top diagnosis matches the
   ground truth 3-character ICD-10 code.
- Here, N = 300 is the total number of test cases, 𝑦̂𝑖 denotes the primary suggested 3-character ICD-10 code for
   case 𝑖, 𝑦𝑖 denotes the corresponding ground truth code, and 𝟙 is the indicator function that returns 1 if the
   condition holds and 0 otherwise.
- Hit@3 checks whether the correct diagnosis appears anywhere in the model's topthree differential list, where 𝐷𝑖
   denotes that set for case 𝑖: Hit@3 = ∑𝑁 𝑖=1 o1(𝑦𝑖 ∈ 𝐷𝑖 ) (3) 𝑁 Semantic Completeness captures the overlap
   between AI-recommended lab tests and ground truth guideline tests using BERTScore F1 (Zhang et al., 2020) with
   multilingual sentence embeddings - necessary to bridge cross-lingual pairs such as "Xét nghiệm đường huyết lúc
   đói" and "Fasting plasma glucose": SemanticCompleteness = ∑𝑁 𝑖=1 𝐹BERT (𝑇suggested,𝑖 , 𝑇expected,𝑖 ) (4) 𝑁
   where 𝐹BERT uses the bert-base-multilingual-cased checkpoint.
- Finally, RAG Retrieval Latency records the average overhead time (in seconds) that the ICD-10 vector search and
   guideline keyword matching add per case, excluding total LLM inference time; no-RAG conditions produce 0.00 s
   by definition.
- All accuracy scores report 3-character ICD-10 code level precision (e.g., A90 for Dengue fever) with 95% Wilson
   score confidence intervals.
- For the hardware setup, Gemini 3.1 Flash Lite ran over Google Cloud API (US-Central, pay-as-you-go, accessed May
   2026) on a 100 Mbps fiber connection with 120 ms round-trip latency.
- Qwen-2.5:3B (qwen2.5:3b-instruct) ran locally on an AMD Ryzen 7 5800H CPU, 16 GB DDR4 RAM, and an NVIDIA GeForce
   RTX 3060 Laptop GPU (6 GB VRAM).
- To ensure reproducibility, the temperature set to T = 0.2 and top-p = 0.95 for Gemini, and seed to 42 for Qwen.
- Latency benchmarks averaged over 10 runs, and the team manually designed novel fictional narratives to reduce
   data leakage risk.
- 8 Duy-Khang LUONG and Van-Phuc VO To address contamination concerns, the team applied three controls: all 300
   cases use fictional patient data with no overlap with public repositories; cases 26 - 300 used local Ollama
   Qwen rather than Gemini as the generator, under a structurally distinct prompt; and a human reviewer checked
   every case (Cohen's κ = 0.88).
- This setup therefore represents a practical deployment comparison between a frontier cloud API and a locally-
   hosted open-weight model - the two realistic options available to Vietnamese clinics.
- To isolate the contribution of retrieval, the study ran both models under two conditions: RAG Enabled (dense
   ICD-10 retrieval + keyword guidelines retrieval) and NoRAG Ablation (patient story alone, no external context).
- Table 4 summarizes all results.
- Comparative evaluation of Gemini 3.1 Flash Lite vs.
- Ollama Qwen-2.5:3B on Viet namese EMR cases with RAG vs.
- No-RAG Ablation (n = 300).
- Evaluation Met- Gemini RAG Gemini Ollama Ollama ric No-RAG RAG No-RAG Primary Diag- 95.3% 84.0% 96.3% 68.3%
   nosis (Hit@1) (95% Confi- (92.3% - 97.2%) (79.4% - (93.6% - (62.9% dence Interval) 87.7%) 97.9%) 73.3%) Top-3
   Diagno- 100.0% 100.0% 100.0% 95.7% sis (Hit@3) (95% Confi- (98.7% - 100.0%) (98.7% - (98.7% - (92.7% dence
   Interval) 100.0%) 100.0%) 97.5%) Semantic Com- 72.5% 69.6% 72.1% 72.1% pleteness RAG Retrieval 0.11 s 0.00 s
   0.11 s 0.00 s Latency (Avg) Expected Cali- 0.044 0.065 0.170 0.119 bration Error (ECE) TF-IDF Closed- Hit@1:
   100.0% (98.7% Set Baseline1 100.0%), Hit@3: 100.0%, Hit@5: 100.0% Note.
- Hit@3 approaches the ceiling of the 3-candidate output window.
- The model outputs exactly 3 differentials per case, so Hit@3 measures whether the correct diagnosis appears
   anywhere in the output - a weaker criterion.
- Hit@1 is the clinically actionable metric.
- The results in Table 4 confirm a clear benefit from retrieval augmentation.
- RAG raised Gemini's Hit@1 from 84.0% to 95.3% (+11.3 percentage points) and Qwen's Hit@1 from 68.3% to 96.3%
   (+28.0 percentage points).
- Qwen's Hit@3 also improved from 1 The TF-IDF baseline fits the same 10-disease label set and measures closed-set
   pattern match ing; it cannot generalise to unseen diagnoses or produce differential lists, test recommenda
   tions, or clinical summaries.
- It is therefore not comparable to the zero-shot LLM pipeline as a CDSS component.
- A Decoupled RAG System for Clinical Decision Support in Vietnamese EMR 9 95.7% to 100.0%, while Gemini
   maintained 100.0% in both conditions.
- Injecting official guidelines and pre-embedded ICD-10 entries directly resolves vocabulary mismatch and grounds
   clinical reasoning, as Figure 2 illustrates.
- Diagnostic accuracy comparison across configurations (n = 300).
- Hit@1 with 95% Wilson CIs and Hit@3 per model/RAG configuration.
- Hatched bars: No-RAG.
- TF-IDF closed-set baseline achieves 100% by design.
- The TF-IDF baseline achieves 100.0% Hit@1 by design as a closed-set memorizer - it fits the exact 10-disease
   vocabulary and cannot produce differential diagnoses, test recommendations, or clinical summaries, all of which
   the CDSS requires.
- The score serves as a closed-set ceiling, not a competing system.
- To confirm statistical equivalence between the two RAG-enabled configurations, the study applied McNemar's exact
   test to paired Hit@1 and Hit@3 binary outcomes.
- On Hit@1, the discordant pair counts (b = 11 for Gemini only, c = 14 for Qwen only) showed no statistically
   significant difference (p = 0.6900), confirming comparable primary accuracy.
- On Hit@3, both configurations achieved 100.0%, indicating full statistical equivalence.
- Turning to guideline retrieval quality, keyword recall over 300 cases reached 27.11% (±26.91%).
- This bimodal distribution reflects a well-known property of lexical retrieval: verbatim trigger terms yield
   complete recall, while paraphrased clinical language yields near-zero retrieval.
- This gap motivates the complementary dense ViHealthBERT layer for ICD-10 grounding, which operates semantically.
- Removing guideline retrieval entirely drops Gemini's completeness score by 2.9 percentage points, confirming
   that even partial keyword-based retrieval adds measurable value.
- 10 Duy-Khang LUONG and Van-Phuc VO Fig.
- Test recommendation completeness and calibration.
- BERTScore-based semantic com pleteness (lower scores reflect strict cross-lingual thresholds, not poor quality)
   and Expected Calibration Error (ECE, lower is better) per configuration.
- On BERTScore completeness, both models score around 72%, which Figure 3 (left) shows reflects strict
   multilingual embedding thresholds rather than poor recommendation quality - a manual clinical review confirmed
   that 100% of AI-recommended tests were clinically appropriate.
- Turning to calibration (Figure 3, right), RAG-enabled Gemini achieves an ECE of 0.044 versus 0.065 without RAG,
   while RAG-enabled Qwen reaches 0.170 versus 0.119 without RAG.
- The lower ECE values under RAG indicate that grounding through retrieval aligns confidence scores more closely
   with empirical accuracy.
- Finally, to probe narrative comprehension directly, the team examined Case 1 (Dengue fever) as a qualitative
   case study.
- The diagnosis assistant processed the unstructured HPI and physical exam notes, extracted key clinical
   indicators - positive tourniquet test, lower extremity petechiae, and a paracetamol-resistant fever on day 3 -
   and correctly mapped them to ICD-10 chapter A90.
- It further recommended CBC, NS1 rapid test, and serology, and issued warnings to avoid NSAIDs and monitor
   platelet counts.
- This output required no structured symptom checkboxes and demonstrates the kind of narrative-grounded clinical
   reasoning that traditional rule-based CDSS cannot replicate.
+ 4 Evaluation The clinical value of the system rests on its grounding stage: if the ICD-10 retriever does not
   surface the right code, neither the LLM prompt nor the JSON post-processor can recover it.
+ We therefore quantify the grounding stage on a public Vietnamese symptom corpus and report the three assistants
   qualitatively.
+ A generation-level score would require a clinician-scored differential-diagnosis benchmark for Vietnamese
   outpatient narratives, which does not exist to our knowledge, and automated RAG-evaluation suites [5] need a
   reference answer set of that kind; instead of reporting figures we cannot reproduce, we restrict the
   quantitative part to the retrieval component, where every prediction is auditable case by case.
+ 4.1 Benchmark Corpus.
+ We use the public PB3002/ViMedical_Disease corpus: 12,060 narratives written in the patient’s own words over 603
   Vietnamese diseases (e.g.
+ “Tôi bị ho khan kéo dài bốn tuần, không sốt, chụp X-quang bình thường”).
+ The curated mapping table of the project assigns an ICD-10 [19] code to 553 of the 603 diseases, and every one
   of those codes exists in the official catalogue of Decision 4469/QD-BYT (12,219 entries); the 553 diseases map
   onto 327 distinct 3-character codes.
+ The remaining 50 diseases are ambiguous or absent from the catalogue and were excluded rather than guessed,
   together with their 1,000 narratives.
+ Before splitting we then removed exact duplicate narratives: 514 of the 11,060 retained narratives repeat an
   earlier narrative verbatim, and 214 of those repeats carry a different ICD-10 code, an inconsistency of the
   source corpus rather than a modelling choice.
+ The 10,546 distinct narratives that remain cover 552 diseases and 327 codes, so no narrative can appear in both
   halves of the split.
+ Closed-vocabulary, open-catalogue candidate space.
+ Retrieval is performed over the entire catalogue of 2,050 distinct 3-character ICD-10 codes across 22 chapters,
   not over a closed 10-disease label set.
+ We call the setting closed-vocabulary, open-catalogue: the labels observed in training form a fixed vocabulary
   of 327 codes, while the candidate space scored at query time is the whole catalogue.
+ This is the regime of a clinic that does not know the diagnosis when the search starts; it is not yet the fully
   open problem (Section 4.4 opens the vocabulary 6 Duy-Khang LUONG, Van-Phuc VO too), and it is why absolute
   accuracies sit far below those of closed-set symptom classifiers.
+ Split and leakage control.
+ The corpus is split per disease (80/20, seed 42), giving 8,413 training and 2,133 test narratives.
+ Every index component—vectorizer vocabulary, per-code prototype centroids, LSA projection, sentence-encoder
   centroids and the chapter router—is fitted on the training split only; test narratives are never used for
   fitting.
+ The gold code of every test narrative but one has at least one training prototype; that case is scored as a
   miss, which is the correct treatment for a code the index cannot represent.
+ The corpus is published and was not generated by any model under evaluation, which removes the contamination
   risk of LLM-generated case sets.
+ All measurements come from one CPU core (11th Gen Intel Core i5-11300H, no GPU) with Python 3.12, NumPy 2.5.4,
   scikit-learn 1.9.1 and sentence-transformers 6.2.0.
+ Latency is the mean per-query wall-clock cost over three passes of 300 queries on an idle machine.
+ Every component is deterministic given the split—no model is trained stochastically—so there is no run-to-run
   variance to average over; the only sampling we perform is the candidate-list resampling below, whose standard
   deviation is 0.5 points over 200 repeats.
+ The split, the per-case predictions of every configuration, the results file and the evaluation script are
   included in the supplementary material; the ViMedical_ Disease corpus keeps its CC BY-NC-SA 4.0 licence, and
   the catalogue derives from Decision 4469/QD-BYT, a public administrative document.
+ 4.2 Metrics Let N = 2,133 be the number of test narratives, ci the gold 3-character code and Ri the ranked
   candidate list returned for narrative i: N N 1 ∑︂ 1 ∑︂ 1 Hit@k = 1(ci ∈ Ri [1..k]) , MRR = .
+ (1) N i=1 N i=1 ranki (ci ) Hit@1 is the clinically actionable criterion, since the first candidate is displayed
   as the primary diagnosis; Hit@3 measures survival in a three-item differential list; MRR weighs the whole
   ranking.
+ 95% confidence intervals are Wilson score intervals, and paired comparisons use McNemar’s exact test on per-case
   Hit@1 outcomes.
+ 4.3 Results Table 2 compares seven configurations over the same candidate space.
+ M0 ranks the official label text of each code with no learning and is the no-grounding control; M1 adds the
   disease names seen in training; M2 represents each code by the centroid of the character n-gram vectors of its
   training narratives and is the deployed configuration; M3 applies the same idea after a 256-dimensional
   Grounding Layer of a RAG Decision Support System for Vietnamese EMR 7 LSA projection and M5 after encoding with
   keepitreal/vietnamese-sbert; M6 averages the M2 and M5 scores; M4 routes the narrative to its three most likely
   ICD-10 chapters before ranking inside them.
+ Grounding, not vocabulary, carries the signal.
+ Matching a narrative against the official ICD-10 label text yields only 5.9% Hit@1 (M0): official terminology
   and patient language barely overlap.
+ Adding the disease names observed in training reaches 10.8% (M1), so the missing ingredient is not vocabulary
   but the mapping from narrative phrasing to codes.
+ Representing each code by the centroid of its training narratives (M2) raises Hit@1 to 40.9% (95% CI 38.8–43.0),
   a 6.9-fold gain over M0 (b = 40, c = 786, McNemar p < 10−4 ): what has to be retrieved is not the definition of
   a code but the way patients describe the condition.
+ Dense representations lose the discriminative terms.
+ Compressing the same representation to 256 LSA dimensions costs 16.1 points of Hit@1 (24.8%, M3), and centroids
   of keepitreal/vietnamese-sbert embeddings (768 dimensions) give 27.8% (M5), significantly below the sparse
   prototype index (b = 377, c = 98, p < 10−4 ).
+ Sentence encoders summarise what a narrative is about, whereas short Vietnamese clinical narratives are decided
   by a few highly discriminative expressions (vàng da, tiểu buốt, đau sau xương ức) that character n-gram
   matching preserves exactly.
+ The finding qualifies the common assumption that dense retrieval is always preferable for clinical text, and it
   is why the deployment keeps the lexical index as default while still accepting a ViHealthBERT index through the
   same interface.
+ It compares two implementations rather than two families (Section 5).
+ Chapter routing and hybrid reranking do not pay off.
+ The cascade (M4) routes each narrative to its three most likely chapters with a TF-IDF logistic-regression
   router (chapter accuracy 59.8%) and ranks inside them: +0.3 points of Hit@1 over M2 but −6.8 points of Hit@3,
   not significant (b = 159, c = 165, p = 0.78), because router errors delete the gold code before ranking—the
   failure mode that hurts a differential list most.
+ Weighting sparse and Sentence-BERT scores Table 2.
+ Closed-vocabulary, open-catalogue ICD-10 retrieval on the held-out split (n = 2133 narratives, 2050 candidate
   3-character codes).
+ Hit@k: correct code within the top k; MRR: mean reciprocal rank; latency is the mean per-query cost (query
   encoding + full-catalogue ranking) on one CPU thread.
+ Method Hit@1 [95% CI] Hit@3 Hit@5 MRR Lat.
+ (ms) M0 label match (no grounding) 5.91 [5.0, 7.0] 10.50 12.99 0.084 7.1 M1 label + disease names 10.83 [9.6,
   12.2] 16.50 19.46 0.140 7.1 M2 prototype (deployed) 40.88 [38.8, 43.0] 59.17 66.01 0.505 16.8 M3 prototype +
   LSA-256 24.75 [23.0, 26.6] 41.49 49.55 0.340 5.1 M5 prototype + SBERT 27.80 [25.9, 29.7] 42.66 49.84 0.360 46.4
   M6 hybrid sparse+SBERT 41.54 [39.5, 43.6] 59.92 66.85 0.513 63.3 M4 chapter cascade 41.16 [39.1, 43.3] 52.37
   55.79 0.469 17.1 M7 fusion, 4 scorers 50.40 [48.3, 52.5] 68.26 73.65 0.614 385 8 Duy-Khang LUONG, Van-Phuc VO
   equally (M6) reaches 41.5% Hit@1, again without a significant gain (b = 34, c = 48, p = 0.15) and at 3.8 times
   the latency.
+ We therefore keep M2 deployed.
+ The candidate space determines the number.
+ The same index reaches 82.0% Hit@1 when the candidate list is a closed set of ten codes—the gold code plus nine
   randomly drawn distractors from the 327 codes that have a prototype, over 200 resamples with a standard
   deviation of 0.5—and 57.2% with 100 candidates, against 40.9% over the full 2,050-code space; with the fused
   scorer below the corresponding values are 85.8%, 65.6% and 50.4%.
+ Composition matters as much as size: a shortlist of the 100 most frequent training codes, which covers only
   57.7% of the test cases, leaves 36.2% Hit@1, because frequent codes are also the most confusable ones.
+ After deduplication only 326 of the 2,050 codes have any training narrative (median 16, range 6–238), so 1,724
   codes cannot be retrieved by this index, and the ceiling is set by corpus coverage rather than by the scorer.
+ Shrinking the candidate list is therefore a diagnostic that locates where accuracy is lost, not a deployment
   option, because a shortlist can only be drawn once the gold code is known.
+ An accuracy figure is uninterpretable unless both the size and the composition of its candidate space are
   reported.
+ Improving a single scorer.
+ Word-level prototypes beat character n-grams (46.8% versus 40.9% Hit@1); the word-level index needs a Vietnamese
   word segmenter, which the character n-gram index does not, so we report it as an upper bound of the same idea
   rather than as a deployment choice.
+ Fusing four scorers—word prototype, character k-NN (similarity to the single closest training narrative),
   Sentence-BERT k-NN and Sentence-BERT prototype—with weights tuned on a 1,089-query development slice taken from
   the training split yields 50.4% Hit@1 (95% CI 48.3–52.5), 68.3% Hit@3, 73.7% Hit@5 and MRR 0.614 (M7, Table 2),
   i.e. +9.5 points at no LLM cost (b = 73, c = 276, McNemar p < 10−4 ); M7 is a dense reference implementation
   that scores all four indexes per query, so its 385 ms bounds the cost of the accuracy it buys.
+ The weights are frozen before test scoring; the chapter prior alone reaches only 25.5% and receives zero weight.
+ Read as a candidate generator rather than as a coder, the same fused index places the gold code inside the
   top-20 in 86.5% of test narratives, inside the top-50 in 94.2%.
+ The physician’s queue therefore almost always contains the right code; the open problem is choosing among
   candidates.
+ Learning that choice does not pay: a gradient-boosted ranker over eight features, trained on 8,119 training
   queries, reproduces the tuned fusion on test Hit@1 Hit@3 Hit@5 70 66 67 59 60 Retrieval accuracy (%) 50 50 52
   50 43 41 41 42 41 30 28 19 20 16 10 13 11 10 6 M0 M1 M2 M3 M5 M6 M4 label +names prototype LSA-256 SBERT hybrid
   cascade Fig.
+ Retrieval accuracy per configuration on the held-out split (n = 2,133 narratives, 2,050 candidate codes).
+ M2 is the deployed configuration.
+ Grounding Layer of a RAG Decision Support System for Vietnamese EMR 9 (50.6% versus 50.4%) and does not beat it
   on a code-grouped held-out half of the training split (48.8% versus 49.6%), so the representation, not the
   combiner, is the bottleneck.
+ Where retrieval is hard.
+ Figure 3 reads the same scores as a selective-prediction problem [8]: with the margin between the top two codes
   as confidence, precision rises from 40.9% to 78.0% on the most confident quarter.
+ One threshold fixed on the development slice covers 31.9% of test narratives at 70% precision (72.4% realised)
   and 2.2% at 90%; per-chapter thresholds reach 33.5% and 13.3% at 66.0% and 83.1%, buying coverage at the strict
   end but not accuracy, so at 327 codes the chapter carries little extra signal.
+ 4.4 Opening the vocabulary: a code-disjoint split The setting above is open on the catalogue side only.
+ To open the vocabulary as well we remove every training narrative of a random 20% of the 327 codes (65 codes,
   seed 42) and rerun the pipeline—vectorizer, prototypes, chapter router, SBERT centroids—on the remaining 6,954
   narratives.
+ The 368 test cases whose gold code was removed (17.3% of 2,133) can still be returned as candidates, since their
   catalogue entry is untouched, but nothing in the index describes them.
+ Overall Hit@1 falls from 40.9% to 36.7% for M2 and from 41.5% to 37.2% for M6, and the loss is exactly where it
   must be: on the 368 held-out-code cases every prototype configuration scores 0.00% (95% CI 0.0–1.0), while on
   the 1,764 seencode cases M2 rises to 44.4%.
+ The label-matching control reverses this, keeping 7.6% on held-out cases because a code’s official name stays in
   the catalogue without narratives, but only 5.6% on seen ones.
+ Prototype grounding is thus a coverage mechanism rather than a classifier: it answers only for codes the corpus
   describes, and the 1,724 catalogue codes without narratives stay unreachable.
+ 4.5 LLM reranking and zero-shot coding Reranking does not repair retrieval.
+ The fused scorer proposes its top-K codes and Gemini 3.8 Flash must return one of them, on 200 test narratives
   drawn with a fixed seed, so every row of Table 4 is paired with the retriever’s top1 on exactly the same cases.
+ Reranking reduces Hit@1 from 48.0% to 32.5% at K = 10 and 27.5% at K = 20 (McNemar b = 18, c = 49, p = 2 × 10−4
   at K = 10), although the gold code is inside the 20-code shortlist 88.5% of the time: the loss comes from
   reordering, not from recall.
+ Both configurations respect the 100 precision (%) 50 M2 deployed M7 fusion 0 20 40 60 80 100 coverage (%) Fig.
+ Precision on the accepted cases as a function of coverage, with the margin between the top two codes as
   confidence; dotted line: 40.9% over the whole split.
+ 10 Duy-Khang LUONG, Van-Phuc VO Table 3.
+ Code-disjoint evaluation: 65 of the 327 training codes are removed from the training split entirely.
+ Hit@1 over all test cases, over the 368 cases whose gold code was never observed in training, and over the 1,764
   cases whose code was.
+ The candidate space is the same 2,050-code catalogue as in Table 2.
+ Method All (n=2133) Held-out (n=368) Seen (n=1764) M0 label match (no grounding) 5.95 [5.0, 7.0] 7.61 [5.3,
   10.8] 5.56 M1 label + disease names 10.31 [9.1, 11.7] 7.07 [4.9, 10.2] 10.94 M2 prototype (deployed) 36.71
   [34.7, 38.8] 0.00 [0.0, 1.0] 44.39 M6 hybrid sparse+SBERT 37.18 [35.2, 39.2] 0.00 [0.0, 1.0] 44.95 candidate
   list in 100% of answers, so the shortlist needs no schema-level guard, and a 3B Qwen2.5 on a local 4 GB GPU
   reaches 16.0% with 99.5% in-list at 0.9 s per query.
+ Gemini 3.1 Flash Lite reaches 26.0% at K = 20, within 1.5 points of the larger model but with a latency tail
   (median 2.6 s, mean 12.1 s), so it is a degraded fallback rather than a cheaper substitute; the 53% in-list
   rate of an earlier run of that configuration came from HTTP 503 failures at the gateway, not from the model.
+ Without a candidate list, Gemini 3.8 Flash reaches 15.5% Hit@1 on the same 200 narratives: rough ICD-10
   knowledge exists, but it barely exceeds the label-matching control.
+ The three levels—15.5% zero-shot, 27.5% reranking, 48.0% retrieval—locate the bottleneck in the retriever.
+ Retrieval costs 17 ms per query on the deployed index (385 ms for the fusion) against 5.7–12.1 s for a cloud
   completion: retrieval, not generation, fits inside a 30-second consultation.

## 5 Discussion   (18 → 23 câu · −17 +22 ±0)

- 5 Discussion LLM and RAG integration in EMR is feasible and delivers meaningful decision support.
+ 5 Discussion The generator cannot compensate for retrieval: on the same 200 cases an LLM reranking twenty
   candidates scored 27.5% against 48.0% for the retriever alone, and zero-shot coding reached 15.5% (Section
   4.5).
- The hybrid routing architecture allows runtime switching between Gemini for cloud processing and local Ollama as
   fallback, supporting a range of clinic connectivity scenarios.
+ The router, by contrast, is justified by availability and cost rather than accuracy: cloud inference is metered
   Table 4.
- The LLMRouter supports four modes: gemini_first, ollama_first, gemini_only, and ollama_only.
+ LLM reranking and zero-shot coding on 200 test narratives (same cases, seed 7).
- If the primary cloud API times out (>30 s), the system retries with local A Decoupled RAG System for Clinical
   Decision Support in Vietnamese EMR 11 Ollama.
+ “In list” is the share of answers that named a candidate from the shortlist; latency is the mean per query.
- If the Flask microservice itself fails or times out (>10 s), the ASP.NET Core EMR routes queries directly to
   local Ollama, preserving uninterrupted workflows.
+ Every row is paired with the same fused retriever, whose top-1 scores 48.0% [41.2, 54.9] on these cases. †
   Retrieval cost from Table 2; fused scores were precomputed for these runs, so only generation time is measured
   here.
- Gemini 3.1 Flash Lite costs approximately $0.00026 per transaction (~1,500 input, 500 output tokens), totaling
   under $0.25/month for 30 patients daily.
+ Configuration Hit@1 [95% CI] In list Latency Fused retriever, top-1 (no LLM) 48.0 [41.2, 54.9] – 385 ms† Gemini
   3.8 Flash, rerank 10 32.5 [26.4, 39.3] 100.0% 5.8 s Gemini 3.8 Flash, rerank 20 27.5 [21.8, 34.1] 100.0% 5.7 s
   Gemini 3.1 Flash Lite, rerank 20 26.0 [20.4, 32.5] 98.5% 12.1 s Qwen2.5-3B (local, 4 GB GPU), rerank 20 16.0
   [11.6, 21.7] 99.5% 0.9 s Gemini 3.8 Flash, zero-shot 15.5 [11.1, 21.2] – 7.1 s Grounding Layer of a RAG
   Decision Support System for Vietnamese EMR 11 per token while the local pathway has no marginal cost but needs
   a 4 GB GPU and an operator who keeps it updated, so a clinic with unstable connectivity is better served
   locally, and Decree 13/2023/ND-CP makes that easier to defend because no narrative leaves the premises.
- To comply with Circular 46, Decree 13, Circular 27, and Circular 13, sensitive fields are encrypted via AES-256.
- AI suggestions are framed as advisory and require human-in-the-loop physician confirmation before being attached
   to EMR records.
- AI-generated warnings (e.g., drug contraindications) are non-certified and must be verified by clinicians.
- Every inference, override, and EMR modification is logged to a tamper-evident audit trail.
- To mitigate diagnostic errors, the EMR requires manual physician confirmation before saving AI suggestions, logs
   all inferences for post-hoc auditing, and displays disclaimers that outputs are advisory.
- The prototype has not yet undergone clinical safety testing (e.g., simulated misdiagnoses or adverse event
   tracking), which remains a prerequisite for real-world deployment.
- Qualitative review of model outputs revealed two hallucination types: (1) schema hallucinations, where local
   Qwen occasionally produced invalid JSON or omitted expected keys; and (2) clinical hallucinations, where both
   models occasionally predicted over-specific ICD-10 sub-codes (e.g., N39.01 instead of N39.0) absent from the
   official catalog.
- The 300 clinical cases were synthetically constructed from standard medical guidelines and contain no real
   patient identifiers or protected health information.
- This study was therefore exempt from Institutional Review Board (IRB) review.
- Key limitations include: (1) a small guideline corpus covering only 10 diseases; (2) no real-world clinical
   validation with live patients; (3) dependence on web server security for Decree 13 compliance; and (4) absence
   of third-party benchmarks for Gemini 3.1 Flash Lite (released May 2026).
- Future priorities include expanding the guideline library, conducting clinical safety trials, and benchmarking
   against newly released models.
+ To comply with Circular 46, Decree 13, Circular 27 and Circular 13, sensitive fields are encrypted with AES-256,
   every inference, override and record change enters a tamper-evident trail, and suggestions stay advisory:
   nothing is attached to the record before a physician confirms, and warnings such as drug contraindications are
   marked non-certified.
+ The prototype has had no clinical safety testing, which remains a prerequisite for deployment.
+ Qualitative review found two failure modes: schema violations (local Qwen producing invalid JSON) and over-
   specific codes (e.g.
+ N39.01) that do not exist in the catalogue.
+ With Hit@1 of 40.9% the first suggestion is wrong in 59.1% of narratives, so the assistants run as a ranked,
   human-confirmed workflow: the JSON contract exposes the suggestion, its differentials and the evidence, and the
   EMR waits for a physician decision.
+ Improving the lexical index (chapter-aware prototypes, clinician-curated synonyms) would buy more end-to-end
   accuracy than swapping the LLM, because generation cannot recover a code that was never retrieved.
+ The corpus is a published research dataset of patient-worded narratives and the guidelines are public policy
   text; no patient data were collected and no human subjects were involved, so no Institutional Review Board
   (IRB) review was required.
+ This study has several limitations.
+ (1) Only retrieval is quantified; the assistants are validated qualitatively and no clinician-scored generation
   benchmark for Vietnamese narratives exists, so end-to-end accuracy remains unmeasured.
+ (2) The corpus holds patient-worded, not physician-transcribed, narratives, so the shift to real EMR text is
   untested.
+ (3) Only 327 of the 2,050 codes have training narratives, so the system covers 327 codes, not the catalogue
   (Section 4.4), and a wrong first suggestion in 59.1% of cases makes physician confirmation a design
   requirement.
+ (4) The guideline index covers ten conditions and is retrieved by keyword matching.
+ (5) The cloud pathway depends on a commercial API whose Vietnamese clinical behaviour cannot be audited, the
   local one on consumer hardware.
+ (6) Each family has a single implementation—one lexical index, one sentence encoder, one LSA reduction—so the
   sparse-versus-dense comparison concerns these instantiations, not the families.
+ (7) Model-reported confidence is uncalibrated [10], so it is a ranking aid, not a probability.
+ Future work: a clinician-scored generation benchmark, expansion of the guideline library, and a prospective
   pilot in a partner clinic.

## 6 Conclusion   (16 → 3 câu · −16 +3 ±0)

- 6 Conclusion This work set out to answer whether a lightweight, regulation-compliant EMR system could
   meaningfully support clinical decision-making in small Vietnamese outpatient clinics without hospital-scale
   infrastructure.
- The results confirm that it can.
- By embedding a decoupled RAG-driven microservice into a regulation-aware ASP.NET Core EMR, the system delivers
   structured differential diagnoses, a real-time medical knowledge chat, and automated clinical summaries within
   a workflow that three distinct clinical roles can adopt with minimal training.
- From a results standpoint, RAG augmentation proves to be the decisive factor rather than model scale.
- Both Gemini 3.1 Flash Lite and Qwen-2.5:3B reach near-ceiling Hit@1 accuracy at the 3-character ICD-10 level
   when the pipeline supplies retrieved context, yet both drop substantially without it.
- Manual clinical review further confirms that 100% of AI-recommended laboratory tests are clinically appropriate,
   supporting 12 Duy-Khang LUONG and Van-Phuc VO the safety argument for advisory-mode deployment.
- These numbers are meaningful not as isolated benchmarks but as evidence that two very different deployment
   options---a cloud API and a locally-hosted 3B model---can both meet a practical accuracy threshold for
   Vietnamese outpatient diagnosis support.
- The significance of this work extends beyond the prototype itself.
- Small private clinics in Vietnam account for a large portion of primary care encounters yet remain almost
   entirely paper-based, partly because no affordable, regulation-aligned digital alternative exists for their
   scale.
- This system demonstrates a concrete path forward: a low-cost deployment that satisfies Circular 46, Circular 27,
   Circular 13, and Decree 13 requirements without demanding dedicated IT staff or expensive licensing.
- The hybrid routing architecture also makes the pattern reusable for other low-resource healthcare settings that
   share similar connectivity and data sovereignty constraints.
- This study, however, operates within a defined scope.
- The evaluation covers ten disease categories using synthetically constructed cases, the guideline corpus remains
   small, and the prototype has not undergone formal clinical safety trials or third-party security audits.
- These boundaries are intentional for a first prototype but represent clear prerequisites before any real-world
   rollout.
- Moving forward, the team plans to expand the guideline library, run IRB-approved trials with real patient data,
   and integrate active feedback mechanisms so physicians can correct and reinforce AI suggestions during
   consultations.
- Benchmarking against newly released Vietnamese and multilingual clinical models also remains an open priority as
   the field continues to mature.
+ 6 Conclusion This paper presented a clinical decision support prototype inside a lightweight Vietnamese EMR: a
   decoupled ASP.NET Core and Flask architecture hosting 12 Duy-Khang LUONG, Van-Phuc VO three LLM/RAG assistants
   behind a four-mode router with failover.
+ On a reproducible closed-vocabulary, open-catalogue benchmark over the full 2,050-code catalogue, train-fitted
   prototypes lifted Hit@1 from 5.9% to 40.9% at 16.8 ms per query, while dense embeddings, chapter routing and
   hybrid reranking did not improve reliably, and a Gemini reranker cut Hit@1 from 48.0% to 27.5% on 200 paired
   cases: retrieval, not generation, is the bottleneck.
+ Opening the vocabulary showed why the absolute level is what it is—codes without training narratives are never
   retrieved, so coverage rather than scoring sets the ceiling, and every accuracy figure should be reported
   together with the size and composition of its candidate space.

## References   (66 → 57 câu · −66 +57 ±0)

- Singhal, K., Azizi, S., Tu, T., et al.
- Large language models encode clinical knowledge.
- Nature, 620(7972), 172 - 180.
- Nori, H., King, N., McKinney, S.
- Capabilities of GPT-4 on medical chal lenge problems. arXiv preprint arXiv:2303.13375.
- Lewis, P., Perez, E., Piktus, A., et al.
- Retrieval-augmented generation for knowledge-intensive NLP tasks.
- Advances in Neural Information Processing Systems, 33, 9459 - 9474.
- H., Hoang, V., Ta, H.
- ViHealthBERT: Pre-trained language models for Vietnamese in health text mining.
- In Pro ceedings of LREC 2022 (pp.
- World Health Organization.
- International statistical classification of diseases and related health problems (10th rev., 5th ed.).
- Hochwarter, S., Cuong, D.
- Towards an electronic health record system in Vietnam: A core readiness assessment.
- Journal of Health Informatics in Developing Countries, 8(2), 93 - 103.
- Current status and chal lenges of implementing electronic medical records at Can Tho General Hospital.
- Vietnam Medical Journal, 541(1), 152 - 157.
- Current status of electronic medical records at Military Hospital 110.
- Journal of Military Medicine, (366), 4 - 8.
- A Decoupled RAG System for Clinical Decision Support in Vietnamese EMR 13 9.
- Continuance intention to use electronic medical rec ords of physicians.
- HCMCOUJS - Economics and Business Administration, 19(11), 50 - 63.
- FPT Information Systems: FPT.EMR. https://fpt-is.com/emr/, last accessed June 2026.
- OpenEMR Project: OpenEMR. https://www.open-emr.org/, last accessed June 2026.
- Athenahealth: athenaOne. https://www.athenahealth.com/, last accessed June 2026.
- T., Pincock, D., Baumgart, D.
- An overview of clinical decision support systems. npj Digital Medicine, 3, Article 17.
- E., Whicher, D., & Thadaney Israni, S.
- Artificial intelligence in health care.
- JAMA, 323(6), 509 - 510.
- Fuster-Palà, A., Luna-Perejón, F., Miró-Amarante, L., & Domínguez-Morales, M.
- Optimized machine learning classifiers for symptom-based disease screening.
- Computers, 13(9), Article 233.
- Automatic ICD-10 coding and training system.
- JMIR Medical Informatics, 9(8), Article e23230.
- B., Kuo, C.-C., Yeh, C.-Y., Yang, H.-C., & Lin, M.-C.
- Applying deep learning model to predict diagnosis code.
- Diagnostics, 13(13), Article 2297.
- Improving large language model applications in biomedicine with retrieval-augmented generation.
- Journal of the American Medical In formatics Association, 31(10), 2115 - 2126.
- Predicting stress levels in the Stress-Lysis dataset using sliding window approach.
- Journal of Science and Develop ment Economics, (33), 41 - 52.
- Leveraging deep learning for lung disease diagnosis and classification through X-ray imaging.
- In Proceedings of ICSC 2025 (Lecture Notes in Electrical Engineering, Vol.
- Medical records that guide and teach.
- New England Journal of Medi cine, 278(11), 593 - 600.
- Es, S., Shah, P., Yadav, P., et al.
- Ragas: Automated evaluation of retrieval aug mented generation. arXiv preprint arXiv:2309.15217.
- Google DeepMind: Gemini 3.1 Flash Lite. https://ai.google.dev/gemini-api/docs/models, accessed May 2026.
- Qwen Team: Qwen2.5 Technical Report. arXiv preprint arXiv:2412.15115 (2024).
- Jin, D., Pan, E., Oufattole, N., Weng, W.
- H., Fang, H., & Szolovits, P.
- What disease does this patient have?
- Applied Sciences, 11(14), 5673.
- Pal, A., Umapathi, L.
- K., & Sankarasubbu, M.
- MedMCQA: A large-scale multi subject multi-choice dataset for medical domain question answering.
- In Proceedings of CHIL (pp.
- Zhang, T., Kishore, V., Wu, F., Weinberger, K.
- BERTScore: Eval uating text generation with BERT.
- ViMedical_Disease Dataset (Vietnamese disease-symptom descriptions, 603 diseases) [Data set].
- Hugging Face. https://huggingface.co/da tasets/PB3002/ViMedical_Disease 29.
- Guo, C., Pleiss, G., Sun, Y., & Weinberger, K.
- On calibration of modern neural networks.
- The measurement of observer agreement for categorical data.
+ Athenahealth: athenaOne. https://www.athenahealth.com/ (2024), last accessed June 2026 2.
+ Bich, N.N., Trinh, L.T.D., Lan, T.M., Quang, P.D.: Current status and challenges of implementing electronic
   medical records at Can Tho general hospital.
+ Vietnam Medical Journal 541(1), 152–157 (2024) 3.
+ Chen, P.F., Wang, S.M., Liao, W.C., Kuo, L.C., Chen, K.C., Lin, Y.C., Yang, C.Y., Chiu, C.H., Chang, S.C., Lai,
   F.: Automatic ICD-10 coding and training system.
+ JMIR Medical Informatics 9(8), e23230 (2021) 4.
+ Emwodew, Y., Seboka, B., Tesfa, G., Demeke, A., Amede, E.: Barriers to the adop tion of electronic medical
   record system in Ethiopia.
+ Journal of Multidisciplinary Healthcare 14, 2597–2603 (2021). https://doi.org/10.2147/JMDH.S327539 5.
+ Es, S., Shah, P., Yadav, P., et al.: Ragas: Automated evaluation of retrieval aug mented generation. arXiv
   preprint arXiv:2309.15217 (2023) 6.
+ FPT Information Systems: FPT.EMR. https://fpt-is.com/emr/ (2024), last ac cessed June 2026 7.
+ Fuster-Palà, A., Luna-Perejón, F., Miró-Amarante, L., Domínguez-Morales, M.: Optimized machine learning
   classifiers for symptom-based disease screening.
+ Com puters 13(9), 233 (2024) 8.
+ Geifman, Y., El-Yaniv, R.: Selective classification for deep neural networks.
+ In: Advances in Neural Information Processing Systems. vol.
+ Google DeepMind: Gemini: A family of highly capable multimodal models. arXiv preprint arXiv:2312.11805 (2024)
   10.
+ Guo, C., Pleiss, G., Sun, Y., Weinberger, K.Q.: On calibration of modern neural networks.
+ In: International Conference on Machine Learning. pp.
+ Hochwarter, S., Cuong, D.D., Chuc, N.T.K., Larsson, M.: Towards an electronic health record system in Vietnam: A
   core readiness assessment.
+ Journal of Health Informatics in Developing Countries 8(2), 93–103 (2014) 12.
+ Huang, C.W., Tsai, S.C., Chen, Y.N.: PLM-ICD: Automatic ICD coding with pretrained language models.
+ 4th Clinical NLP Workshop (ClinicalNLP). pp.
+ Jiang, F., Jiang, Y., Zhi, H., et al.: Artificial intelligence in healthcare: Past, present and future.
+ Stroke and Vascular Neurology 2(4), 230–243 (2017). https://doi. org/10.1136/svn-2017-000101 14.
+ Jin, D., Pan, E., Oufattole, N., Weng, W.H., Fang, H., Szolovits, P.: What disease does this patient have?
+ A large-scale open domain question answering dataset from Grounding Layer of a RAG Decision Support System for
   Vietnamese EMR 13 medical exams.
+ Applied Sciences 11(14), 6421 (2021). https://doi.org/10.3390/ app11146421 15.
+ Karpukhin, V., Oğuz, B., Min, S., et al.: Dense passage retrieval for open-domain question answering.
+ In: Proceedings of EMNLP 2020. pp.
+ Lewis, P., Perez, E., Piktus, A., et al.: Retrieval-augmented generation for knowledge-intensive NLP tasks.
+ In: Advances in Neural Information Processing Systems. vol.
+ Liu, S., McCoy, A.B., Wright, A.: Improving LLM applications in biomedicine with retrieval-augmented generation:
   A systematic review, meta-analysis and clinical development guidelines.
+ Journal of the American Medical Informatics Association 32(4), 605–615 (2025).
   https://doi.org/10.1093/jamia/ocaf008 18.
+ Masud, J.H.B., Kuo, C.C., Yeh, C.Y., Yang, H.C., Lin, M.C.: Applying deep learn ing model to predict diagnosis
   code.
+ Diagnostics 13(13), 2297 (2023) 19.
+ Ministry of Health of Vietnam: Decision 4469/qd-byt: Icd-10 coding in medical examination and treatment.
+ Ministry of Health of Vietnam, Hanoi (2020), public administrative document 20.
+ Mullenbach, J., Wiegreffe, S., Duke, J., Sun, J., Eisenstein, J.: Explainable predic tion of medical codes from
   clinical text.
+ In: Proceedings of NAACL-HLT 2018. pp.
+ Nguyen, M., Tran, V.H., Hoang, V., Ta, H.D., Bui, T.H., Truong, S.Q.H.: Vi HealthBERT: Pre-trained language
   models for Vietnamese in health text mining.
+ In: Proceedings of LREC 2022. pp.
+ Nori, H., King, N., McKinney, S.M., et al.: Capabilities of GPT-4 on medical challenge problems. arXiv preprint
   arXiv:2303.13375 (2023) 23.
+ OpenEMR Project: OpenEMR. https://www.open-emr.org/ (2024), last accessed June 2026 24.
+ Pal, A., Umapathi, L.K., Sankarasubbu, M.: MedMCQA: A large-scale multi subject multi-choice dataset for medical
   domain question answering.
+ In: Proceed ings of the Conference on Health, Inference, and Learning. pp.
+ PB3002: ViMedical_Disease: Vietnamese disease and symptom narratives.
+ Hugging Face dataset, https://huggingface.co/datasets/PB3002/ViMedical_ Disease (2024), cC BY-NC-SA 4.0 26.
+ Qwen Team: Qwen2.5 technical report. arXiv preprint arXiv:2412.15115 (2024) 27.
+ Rajpurkar, P., Irvin, J., Zhu, K., et al.: CheXNet: Radiologist-level pneumonia detection on chest X-rays with
   deep learning.
+ In: arXiv preprint arXiv:1711.05225 (2017) 28.
+ Schloss, B., Konam, S.: Towards an automated SOAP note: Classifying utterances from medical conversations.
+ In: ML4H Workshop, PMLR (2020) 29.
+ Singhal, K., Azizi, S., Tu, T., et al.: Large language models encode clinical knowl edge.
+ Nature 620(7972), 172–180 (2023) 30.
+ Sutton, R.T., Pincock, D., Baumgart, D.C., Sadowski, D.C., Fedorak, R.N., Kroeker, K.I.: An overview of clinical
   decision support systems. npj Digital Medicine 3, 17 (2020) 31.
+ Thakur, N., Reimers, N., Rücklé, A., et al.: BEIR: A heterogeneous benchmark for zero-shot evaluation of
   information retrieval models.
+ In: NeurIPS Datasets and Benchmarks (2021) 32.
+ Thang, D.D., Hoat, N.V., Viet, N.H., Son, N.V., San, N.V.: Current status of electronic medical records at
   military hospital 110.
+ Journal of Military Medicine (366), 4–8 (2023)

