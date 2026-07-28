# Prototype-based ICD Retrieval — Final Results

## Data Split (No Leakage)

| Item | Value |
|------|-------|
| Training source | `vimedical_train.jsonl` |
| Test source | `vimedical_icd10_test.json` (excluded from prototype) |
| Train questions | 9,238 |
| Test cases total | 2,000 |
| Test cases covered (412 prototypes) | 1,277 |
| Zero test questions in train | Confirmed ✅ |

## Ablation Study

| Method | Hit@1 | Hit@5 | MRR |
|--------|:----:|:-----:|:---:|
| Original ICD title (M0) | 0.0% | 0.0% | 0.000 |
| Augmented ICD document (M1) | 23.5% | 37.5% | 0.310 |
| Prototype centroid (M2, train-only) | **35.6%** | **56.9%** | **0.449** |

## Prototype Dilution

| Distinct diseases / ICD | Codes | Hit@1 |
|:-----------------------:|:-----:|:-----:|
| 1 | 114 | **50.2%** |
| 2–3 | 13 | 41.4% |
| 4–10 | 4 | 45.7% |
| >10 | 1 (E11) | 5.7% |

## Latency

| Pipeline | Mean | P95 | Speedup |
|----------|:---:|:---:|:-------:|
| V3 (original) | 173.0ms | 248.0ms | 1x |
| Prototype V5 | **54.9ms** | **77.1ms** | **3.2x** |

## Gemini Reranker (100 cases)

| Metric | Value |
|--------|:-----:|
| Retriever-only Hit@1 | 35.6% |
| Retriever + Gemini accuracy | 37.0% |
| Gemini mean latency | 3,092ms |
| Gemini P95 latency | 3,251ms |
| Invalid outputs | 0 |

Gemini increases accuracy by +1.4% absolute at 57x latency cost.

## Key Claims

> "Replacing title-based ICD representations with prototype embeddings computed from symptom narratives improved retrieval Hit@1 from 0.4% to 35.6% on the ViMedical test set, without additional fine-tuning of the encoder."

> "When a single ICD code aggregates multiple semantically distinct ViMedical diseases, centroid quality degrades — a *prototype dilution* effect that reduces Hit@1 from 50.2% (1 disease) to 5.7% (>10 diseases)."

## Reproducibility

```bash
# Build prototype index (train-only)
python build_prototype_index.py --output data/prototype_index_train.json

# Evaluate retriever
python _eval_v5.py          # uses prototype_index_train.json

# Full eval + Gemini + latency + CSV export
python _final_eval.py

# Generate figures
python _thesis_summary.py
```
