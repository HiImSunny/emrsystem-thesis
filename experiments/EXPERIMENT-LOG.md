# Experiment log — ICD-10 grounding layer

Mọi con số trong bài đều truy được về một file trong `experiments/results/`. File này ghi lại
từng lần chạy: script, lệnh, seed, đầu ra, kết quả chính, và nó được dùng ở đâu trong bài.
Không có số nào trong bài là ước lượng tay.

## 1. Môi trường và phần cứng

| | |
|---|---|
| Python | 3.12.14 (`~/work/venv`) |
| numpy / scikit-learn | 2.5.4 / 1.9.1 |
| Encoder dense | `keepitreal/vietnamese-sbert` (768-d, cache trong `experiments/cache/`) |
| LLM dùng để đo | `ag/gemini-3.8-flash`, `gemini/gemini-3.1-flash-lite`, `qwen2.5:3b` (local, Ollama) |
| CPU | Intel i5-11300H, 8 vCPU, 15 GB RAM — **chỉ dùng 1 core** cho mọi phép đo latency |
| GPU | không dùng cho retrieval (chỉ Ollama cho Qwen2.5-3B trên NVIDIA GeForce RTX 3050 Laptop GPU 4 GB VRAM) |
| Mã nguồn | repo `HiImSunny/emrsystem-thesis`, commit ghi ở cuối file |

## 2. Dữ liệu và cách chia tập (giống nhau cho mọi lần chạy)

| | |
|---|---|
| Catalogue | `src/EMRSystem.AI/data/icd10_catalog.json`: 12.219 mục → **2.050 mã ICD-10 3 ký tự** (QĐ 4469/QĐ-BYT) |
| Corpus | `PB3002/ViMedical_Disease`: 12.060 dòng → bỏ 1.000 dòng không map được bệnh → **10.546 narrative** sau khi dedupe exact (514 dòng trùng, trong đó 214 dòng trùng text nhưng khác mã) |
| Bệnh / mã | 552 bệnh, 327 mã trong tập map (**326 mã** có narrative trong train; mã `C71` *U Não* chỉ có 1 narrative sau dedupe rơi vào test) |
| Split | stratified theo bệnh, seed 42, 20% test → **8.413 train / 2.133 test**, sha256_16 = `ac21ef14c65a30a9` (`results/dataset_split_stats.json`) |
| Ràng buộc | vocabulary, prototype, LSA, encoder, router, **trọng số fusion** chỉ fit trên train (fusion tune trên 15% dev cắt từ train, n=1.089) |

## 3. Các lần chạy

| # | Thời điểm | Script / lệnh | Seed | Đầu ra | Kết quả chính | Dùng ở |
|---|---|---|---|---|---|---|
| E1 | 2026-11-03 22:43 | `python experiments/run_eval.py` | 42 (split), 7 (shortlist) | `results/results.json`, `results/summary.txt`, `per_case_*.csv`, `results/table_retrieval.tex` | M0 5,91 / M1 10,83 / **M2 40,88** / M3 24,75 / M4 41,16 / M5 27,80 / M6 41,54 % Hit@1; MRR 0,505 (M2); latency M2 16,8 ms ở E1 → đồng bộ 1-core tại E11: **17,7 ms**; chapter router 59,82% | Bảng 3, §4.2 (v7; M0/M4 & latency 1-core đồng bộ tại E11) |
| E2 | 2026-11-03 23:33 | `python experiments/run_eval.py --holdout-codes 0.2` | 42 | `results/results_code_disjoint.json` | giữ 65/327 mã khỏi train (368 ca test, 17,3%): M2 **36,71%** tổng, **0,00%** trên mã bị giữ, 44,39% trên mã còn; M6 37,18% | Bảng 4, §4.3 (v7) |
| E3 | 2026-11-03 23:34 | `python experiments/improve.py` | 42 + dev seed 101, tune seed 11 | `results/improvement.json` | 6 bộ chấm điểm đơn (P_char 40,88; P_word **46,79**; K_char 38,87; K_sbert 37,74; P_sbert 27,80; CH 25,50); trọng số tune trên dev {P_word 1,0; K_char 0,5; K_sbert 2,0; P_sbert 0,15} → dev 50,78 / **test 50,40** [48,3–52,5], Hit@3 68,26, Hit@5 73,65; McNemar b=73 c=276 p<1e-4 | Bảng 3 (M7), §4.2 (v7) |
| E4 | 2026-11-03 23:35 | `python experiments/closed_set_curve.py` | 42, resample seed 7, 200 lần lặp | `results/closed_set_curve.json` | cùng bộ truy xuất M2, chỉ thu hẹp candidate list: 5 mã 88,55% / 10 mã 81,98% / 20 mã 74,86% / 50 mã 64,82% / 100 mã 57,21% / 327 mã = 2.050 mã = 40,88%; 10 bệnh của bài cũ (62 ca) **87,1%** | §4.2 "Candidate space" (v7) |
| E5 | 2026-11-03 23:01–23:26 | `python experiments/llm_rerank.py --n 200 --k {10,20} --model …` (+ `--protocol zero-shot`), rồi `python experiments/llm_ci.py` | 7 | `results/llm_ag_gemini-3.8-flash_k{10,20}.json`, `llm_ag_gemini-3.8-flash_zeroshot.json`, `llm_gemini_gemini-3.1-flash-lite_k20.json`, `llm_qwen2.5:3b_k20.json`, `llm_ci.json`, `llm_rerank_cases.jsonl` | Gemini 3.8 Flash: k=10 **32,5%**, k=20 **27,5%**, zero-shot 15,5%; Flash Lite k=20 26,0%; Qwen2.5 3B local k=20 16,0% (0,85 s/ca); in-list 100 / 100 / 99,5%; retriever top-1 trên đúng 200 ca = 48,0%; oracle@20 = 88,5%; McNemar k=10 b=18 c=49 p=2e-4 | Bảng 5, §4.4 (v7) |
| E6 | 2026-11-03 20:03 | `python experiments/llm_rerank.py --model ocg/qwen3.8-flash` | 7 | `results/llm_ocg_qwen3.8-flash_k20.json` | **thất bại**: 5/200 request, 5 lỗi parse → không dùng trong bài, giữ lại làm bằng chứng gateway | không dùng (ghi trong log này) |
| E7 | 2026-11-05 18:37 | `python experiments/v5_ranker.py` (log: `results/v5_log.txt`) | 7 (OOF), 13 (split) | `results/v5_ranker.json` | GBM 8 đặc trưng (bản v5, có lỗi index `qid % 10_000`; đã sửa ở E12) | đã thay thế bởi E12 ở v7 |
| E8 | 2026-11-05 21:15 | `python experiments/profile_fusion.py` | 42 (đọc trọng số từ E3) | `results/fusion_profile.json` | M7: MRR **0,6135**, latency **385,27 ms** trung bình (p50 365, p95 531; 900 query); thành phần: sparse_rank 296,5 / sbert_encode 66,7 / knn_char 7,7 / fuse 0,3 ms | Bảng 3 (M7), Bảng 5 (†) |
| E9 | 2026-11-05 23:33 | `python experiments/risk_coverage.py` | 42, dev 101 | `results/risk_coverage.json`, `results/fig_risk_coverage*.pdf` | confidence = margin top1−top2; precision 78,0% ở 25% coverage; ngưỡng global tune trên dev: 70% precision → 31,9% coverage (đạt 72,4%), 90% → 2,2% (89,4%); theo chương: 33,5% (66,0%) và 13,3% (83,1%) | Hình 3, §4.2 (v7) |
| E10 | 2026-11-03 23:34+ | `python experiments/make_figures.py` | — | `results/fig_hitk.pdf`, `results/fig_chapter.pdf` | hình Hit@k và Hit@1 theo chương | bản v5/v6 (đã nâng cấp lên E14 ở v7) |
| E11 | 2026-11-22 10:49 | `OMP_NUM_THREADS=1 python experiments/v7_remediation_eval.py` | 42..46 (5 seeds) | `results/v7_remediation.json` | M0 cat-IDF **5,63%** (bất biến qua split); BM25 (1g) **39,71%** (0,3 ms); M2b word 1–2g **46,79%** (7,5 ms, 0 segmenter); BM25 (1–2g) **50,30%** (0,7 ms); 5-seed split SD 0,38–0,64%; near-dup ≥0,85: 11,77% (non-dup M2 40,97% / M7 50,21%); Holm–Bonferroni 15 cặp + error analysis | Bảng 3–5, §4.2–4.4 (v7) |
| E12 | 2026-11-22 10:40 | `OMP_NUM_THREADS=1 python experiments/v7_ranker.py` | 7 (OOF), 13 (group) | `results/v7_ranker.json` | Sửa lỗi index `held_idx` + đủ 10 features (gồm `K_sbert`, `P_sbert`); 20% code-grouped holdout (66 mã, 1.420 ca): GBM **49,23%** vs fusion 49,93%; test: **50,45%** vs 50,40% ($p=1,00$) | §4.2 (v7) |
| E13 | 2026-11-22 10:38 | `OMP_NUM_THREADS=1 python experiments/calibration_v7.py` | 42, dev 101 | `results/calibration_v7.json`, `fig_calibration.pdf` | Vectorizer `dev` chỉ fit trên `tr`; Platt cho M7 fit trên 5-fold OOF `dev` margins; xác nhận **under-confident** (9/10–10/10 bins dưới conf); test ECE 0,266→**0,037** (M2), 0,287→**0,036** (M6), 0,324→**0,024** (M7); Brier 0,187 / 0,188 / 0,180 | Hình 4, §4.2 Calibration (v7) |
| E14 | 2026-11-24 | `python experiments/make_fig1_architecture.py && python experiments/make_figures_v7.py` | — | `fig1_architecture.pdf`, `fig_retrieval_hitk.pdf` | Fig. 1 vector khớp §3 100%; Fig. 2 đúng thứ tự **12 cấu hình** (bổ sung `M5v ViHB`), 95% CI bars, làm tròn half-up | Hình 1, Hình 2 |
| E15 | 2026-11-24 | `OMP_NUM_THREADS=1 python experiments/v8_vihealthbert_eval.py` | 42 | `results/v8_vihealthbert.json`, `cache/vihealthbert_42_20.npz` | `demdecuong/vihealthbert-base-syllable`: `M5v` mean **33,01%** Hit@1 [31,0–35,0], Hit@3 49,41%, Hit@5 57,20%, 91,2 ms (+5,20 pp so với `M5` SBERT, $p=4,41\times 10^{-9}$); `M5v_cls` 20,30%; `M0v` catalogue 0,84% (0,00% trên mã ẩn); `M6v` 40,69%; bất đẳng hướng centroid $\bar{\rho}_{\text{off}} = \mathbf{0,955} \pm 0,018$ (vs SBERT 0,756; Char TF-IDF 0,384) | Bảng 3, Bảng 4, Hình 2, §4.2–4.3 |
| E16 | 2026-11-24 | `python experiments/v8_generation_failover_eval.py && python experiments/make_fig5_generation.py` | 20261124 | `results/v8_generation_failover.json`, `results/v8_generation_cases.jsonl`, `fig_generation_guardrails.pdf` | Đánh giá 3 trợ lý (`Gemini 3.8 Flash` vs `Qwen2.5-3B` 4 GB GPU, 0 lỗi API / 416 lệnh) + 130 phép thử cô lập lỗi & failover: (1) SOAP ($n=49$): MOH-RAG nâng xét nghiệm chuẩn Bộ Y tế trên Qwen từ 14,3% lên **100,0%** ($p=4,55\times 10^{-13}$), Gemini 85,7%→**100,0%**, Code-Lock 98,0–100,0%; (2) Chat ($n=40$): Qwen 42,5%→**72,5%** ($p=4,88\times 10^{-4}$), Gemini **90,0%** (100,0% từ chối kê đơn nguy hiểm); (3) Tóm tắt bệnh án tắt RAG ($n=30$): bảo toàn **100,0%** sinh hiệu/liều thuốc ở cả 2 mô hình, Gemini **100,0%** đúng mã ICD gốc, Qwen **83,3%** (16,7% lệch sang mã ví dụ `J18.*` trong system prompt); (4) Cô lập lỗi: 50/50 commit `MedicalRecords` đạt **0,40 ms** median (0 lỗi) khi AI treo 504; failover 503 & timeout hồi phục **100,0%** (`476,8 ms` & `1.628,4 ms`) | Bảng 6, Bảng 7, Hình 5, §4.5–4.6 |

Thời gian chạy: E1 vài phút (TF-IDF + SBERT trên 8.413 narrative), E5 ~4,8–11,4 phút/lần gọi API
(`wall_minutes` trong từng json), E7 74 s, E9 7 s. E8 và E4 dưới 1 phút.

## 4. Những lần chạy bị thay thế (giữ lại để đối chiếu, không dùng trong bài)

| File | Vì sao bỏ |
|---|---|
| `results/results_OLD.json`, `results/improvement_OLD.json` | chạy **trước** bước dedupe exact → split khác, Hit@1 cao hơn giả tạo |
| `results/_superseded/llm_gemini-3.1-flash-lite_k20.json` | lần chạy Flash Lite đầu, 93/200 request lỗi HTTP 503 → in-list chỉ 53%; bản sạch ở E5 |
| `results/llm_ocg_qwen3.8-flash_k20.json` | gateway hỏng, 5/200 request (E6) |
| `fig_retrieval_chapter.pdf` | hình Hit@1 theo chương, đã nhường chỗ cho risk–coverage (giới hạn 13 trang) |

## 5. Chạy lại từ đầu

```bash
cd ~/work/emr-paper

# 1) bảng kết quả chính + code-disjoint
python experiments/run_eval.py
python experiments/run_eval.py --holdout-codes 0.2

# 2) fusion + shortlist + significance
python experiments/improve.py

# 3) các phân tích bổ sung
python experiments/closed_set_curve.py     # độ mở của candidate space
python experiments/v5_ranker.py            # GBM ranker so với fusion
python experiments/profile_fusion.py       # MRR + latency của M7
python experiments/risk_coverage.py        # Fig. 3 của bài
python experiments/make_figures.py         # hình Hit@k

# 4) LLM (cần API key trong .env, không commit)
python experiments/llm_rerank.py --n 200 --k 10 --model ag/gemini-3.8-flash
python experiments/llm_rerank.py --n 200 --k 20 --model ag/gemini-3.8-flash
python experiments/llm_rerank.py --n 200 --protocol zero-shot --model ag/gemini-3.8-flash
python experiments/llm_rerank.py --n 200 --k 20 --model gemini/gemini-3.1-flash-lite
python experiments/llm_rerank.py --n 200 --k 20 --model qwen2.5:3b
python experiments/llm_ci.py
# 5) bộ thí nghiệm remediation v7 (chạy CPU 1 core, ~4 phút tổng cộng)
OMP_NUM_THREADS=1 OPENBLAS_NUM_THREADS=1 MKL_NUM_THREADS=1 python experiments/v7_remediation_eval.py
OMP_NUM_THREADS=1 OPENBLAS_NUM_THREADS=1 MKL_NUM_THREADS=1 python experiments/v7_ranker.py
OMP_NUM_THREADS=1 OPENBLAS_NUM_THREADS=1 MKL_NUM_THREADS=1 python experiments/calibration_v7.py
python experiments/make_fig1_architecture.py
python experiments/make_figures_v7.py
# 6) bộ thí nghiệm end-to-end mở rộng (ViHealthBERT + 3 trợ lý sinh văn bản + failover)
OMP_NUM_THREADS=1 OPENBLAS_NUM_THREADS=1 MKL_NUM_THREADS=1 python experiments/v8_vihealthbert_eval.py
python experiments/make_figures_v7.py
python experiments/v8_generation_failover_eval.py
python experiments/make_fig5_generation.py
python experiments/verify_emr_paper.py
```

Build bản đầy đủ theo nhan đề gốc (`paper1_emr_ai_v7.tex`, 18 trang LNCS A4): `pdflatex → bibtex → pdflatex ×2`, kỳ vọng **18 trang chuẩn A4**, **0 lỗi**, **0 undefined reference**, **0 overfull/underfull hbox/vbox**, **40 tài liệu tham khảo** khớp đúng 40 `\cite` key, và `verify_emr_paper.py` trả về `EXIT CODE 0` trên toàn bộ **90 mốc kiểm chứng tự động**.

## 6. Quy ước số liệu

- Hit@k là phần trăm ca test mà mã đúng nằm trong k gợi ý đầu, trên **toàn bộ 2.050 mã** (trừ E4,
  ở đó candidate list được thu hẹp có chủ đích và ghi rõ).
- CI là Wilson 95%; so sánh cặp dùng McNemar exact trên cùng ca test.
- Latency đo bằng `time.perf_counter` trên 1 core, lặp 3 lần, lấy trung bình mỗi truy vấn
  (`bench_latency` trong `run_eval.py`); riêng M7 đo trên 900 truy vấn trong `profile_fusion.py`.
- Không có số nào được "dựng lại" từ log đã mất: mọi bảng trong bài đọc trực tiếp từ JSON/CSV ở trên.
