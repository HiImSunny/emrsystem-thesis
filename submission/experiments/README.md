# Reproducible ICD-10 retrieval evaluation

Everything reported in Section 4 of `paper1_emr_ai_v2.tex` is produced by the two
scripts in this directory. No API key, no GPU and no LLM are involved: the whole
evaluation runs on CPU in about four minutes and every per-case prediction is
written to `results/`.

## What is measured

Closed-vocabulary, open-catalogue retrieval of a 3-character ICD-10 code from a
Vietnamese patient narrative, against the **full** catalogue of 2,050 distinct
3-character codes (12,219 entries, Decision 4469/QĐ-BYT 2020). The 327 labels
seen in training are a closed vocabulary; the candidate space scored at query
time is the whole catalogue.

* Queries: `data/ViMedical_Disease.csv` — 12,060 narratives, 603 diseases
  (HuggingFace `PB3002/ViMedical_Disease`). Label filtering keeps 11,060 narratives
  over 553 diseases / 327 codes; `dedupe_exact()` then removes duplicate narratives
  **before** the split (514 rows, 214 of them carrying a different code), leaving
  10,546 narratives over 552 diseases and 327 codes.
* Labels: `src/EMRSystem.AI/research/icd_corpus_poc/disease_to_icd_dictionary.json`
  (553/603 diseases mapped; all 553 codes verified to exist in the catalogue; the
  50 unmapped/ambiguous diseases are dropped, not guessed).
* Split: per-disease 80/20, seed 42 → 8,413 train / 2,133 test (hash
  `ac21ef14c65a30a9`). No narrative can appear on both sides of the split.
* Leakage control: vectorizer vocabulary, prototype centroids, LSA projection,
  sentence-encoder centroids and the chapter router are fitted on the training
  split only.

## Reproduce

```bash
uv venv venv --python 3.12
VIRTUAL_ENV=$PWD/venv uv pip install numpy scipy scikit-learn matplotlib sentence-transformers
python experiments/run_eval.py        # metrics, per-case CSVs, results.json  (~4 min)
python experiments/run_eval.py --holdout-codes 0.2 \
       --out results_code_disjoint.json --prefix cd_   # code-disjoint (~4 min)
python experiments/make_figures.py    # figures + results/table_retrieval.tex
python experiments/closed_set_curve.py  # candidate-space sensitivity (~2 min)
python experiments/improve.py         # 4-scorer fusion + shortlist curve (~6 min)
python experiments/profile_fusion.py  # MRR + per-query latency of the fusion (row M7 of Table 2)
python experiments/risk_coverage.py  # selective prediction: precision vs coverage (Fig. 3 of the paper)
python experiments/llm_ci.py          # Wilson CIs for the stored LLM runs (no API calls)
python experiments/v5_ranker.py 2>&1 | tee logs/v5_ranker.log   # recall@k + learned ranker (~1 min)
# LLM reranking (needs OPENAI_BASE_URL / OPENAI_API_KEY, any OpenAI-compatible endpoint,
# e.g. ollama on 127.0.0.1:11434/v1 with qwen2.5:3b):
python experiments/llm_rerank.py --n 200 --k 20 --model qwen2.5:3b
```

The Vietnamese Sentence-BERT model (`keepitreal/vietnamese-sbert`) is downloaded
on first use and cached in `cache/` (34 MB). If `sentence-transformers` is not
installed, the script still runs and simply skips M5/M6.

## Configurations

| id | configuration |
|----|---------------|
| M0 | rank official ICD-10 label text (code, chapter, group, disease names), no learning |
| M1 | M0 + disease names seen in the training split |
| M2 | centroid of the char n-gram TF-IDF vectors of each code's training narratives (**deployed**) |
| M3 | M2 after 256-dimensional LSA |
| M5 | centroid of 768-d Vietnamese Sentence-BERT embeddings of each code's training narratives |
| M6 | 0.5·M2 + 0.5·M5 score average |
| M4 | TF-IDF + logistic-regression chapter router (top-3 chapters) then M2 inside them |
| M7 | 1.0·P_word + 0.5·K_char + 2.0·K_sbert + 0.15·P_sbert (weights from the dev slice; reference implementation, not deployed) |

## Outputs

| file | content |
|------|---------|
| `results/results.json` | all metrics, Wilson CIs, McNemar tests, per-chapter breakdown, timings, environment |
| `results/per_case_<id>.csv` | one row per test narrative: gold code, top-1/3/5 predictions, hit flags |
| `results/table_retrieval.tex` | the LaTeX table used in the paper (regenerated, not hand-typed) |
| `results/fig_hitk.pdf` | Figure 2 of the paper |
| `results/fig_chapter.pdf` | Figure 3 of the paper |
| `results/summary.txt` | flat text summary |
| `results/closed_set_curve.json` | Hit@1 as a function of the candidate-set size (`closed_set_curve.py`) |
| `results/improvement.json` | component ablation, dev-tuned fusion, McNemar M2 vs fusion, shortlist curve (`improve.py`) |
| `results/results_code_disjoint.json` | the same evaluation with 20% of the codes removed from training |
| `results/llm_ci.json` | Wilson CIs and the retriever baseline for every stored LLM run |
| `results/v5_ranker.json` | generator recall@k (80.3@10, 86.5@20, 94.2@50, 97.5@100) and the out-of-fold learned ranker (`v5_ranker.py`, log in `logs/v5_ranker.log`) |
| `results/llm_*.json`, `results/llm_rerank_cases.jsonl` | LLM shortlist-rerank and zero-shot runs (`llm_rerank.py`) |
| `data/eval_cases_{train,test}.jsonl` | the exact split used (also hashed in `results.json`) |

## Headline numbers (`results/results.json`)

| configuration | Hit@1 | Hit@3 | Hit@5 | MRR | latency |
|---|---|---|---|---|---|
| M0 label match | 5.91 | 10.50 | 12.99 | 0.084 | 7.1 ms |
| M1 + disease names | 10.83 | 16.50 | 19.46 | 0.140 | 7.1 ms |
| **M2 prototype** | **40.88** | **59.17** | **66.01** | **0.505** | **16.8 ms** |
| M3 + LSA-256 | 24.75 | 41.49 | 49.55 | 0.340 | 5.1 ms |
| M5 + SBERT | 27.80 | 42.66 | 49.84 | 0.360 | 46.4 ms |
| M6 hybrid | 41.54 | 59.92 | 66.85 | 0.513 | 63.3 ms |
| M4 chapter cascade | 41.16 | 52.37 | 55.79 | 0.469 | 17.1 ms |

Paired McNemar (Hit@1): M0→M2 `b=40, c=786, p<10^-4`; M2 vs M4 `p=0.78`;
M2 vs M5 `b=377, c=98, p<10^-4`; M2 vs M6 `b=34, c=48, p=0.15`. The fusion
(`improve.py`, weights tuned on a 1,089-query dev slice carved out of *train*,
then frozen) scores 50.40 [48.3, 52.5] on the test split, McNemar vs M2
`b=73, c=276, p<10^-4`.

## Code-disjoint evaluation (`--holdout-codes 0.2`)

65 of the 327 codes lose every training narrative; 368 of the 2,133 test cases
(17.3%) then have a gold code the index has never seen. M2: 36.71% on all cases,
**0.00%** on those 368 (95% CI 0.0-1.0), 44.39% on the 1,764 seen-code cases;
M0 label matching keeps 7.61%, because the official name stays in the catalogue.
This is the measurement behind §4.4 of the paper.

## What is deliberately *not* claimed

The scripts do not measure LLM output quality. Scoring differential diagnoses or
test recommendations requires a clinician-annotated Vietnamese benchmark that
does not exist for this prototype, so the paper reports those assistants
qualitatively and says so explicitly.
