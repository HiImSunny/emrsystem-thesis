# HANDOFF — EMR/RAG paper v4 → bản nộp lại

Cập nhật: 2026-11-03. Đọc hết file này trước khi sửa bất cứ thứ gì.

## 0. Trạng thái một dòng

Bản `v4` 13 trang LNCS đã compile sạch và đã được review 5 ghế (skill
`academic-paper-reviewer`) → **Major Revision**, chưa nộp lại được. Việc còn lại là
12 mục ở §7, tất cả đều cơ học, không phải làm lại nghiên cứu.

Bối cảnh lịch sử: bài nộp cũ (20/6) công bố Hit@1 95.3% là **sai bản chất** — đó là
accuracy closed-set trên 10 bệnh, không phải open-set trên 2,050 mã ICD-10. Log gốc
đã mất, **không được tái tạo/diễn giải lại số cũ** (xem §8).

## 1. Bản đồ file

| Đường dẫn | Nội dung |
|---|---|
| `~/work/emr-paper/paper1_emr_ai_v2.tex` | **Nguồn chính** (13 trang). `.tex.orig` = bản 14 trang trước khi nén |
| `~/work/emr-paper/paper1_emr_ai_v2.pdf` | PDF build hiện tại |
| `~/work/emr-paper/experiments/` | toàn bộ benchmark tái lập (xem §4) |
| `~/work/emr-paper/submission/` | bản đóng gói: tex + PDF đúng tên nộp + 3 file .md + figures + experiments/ |
| `~/work/emr-paper/submission_emr_v4.zip` | 3.2 MB, gói nộp |
| `~/work/emr-paper/results/` | artifact cũ của repo (metrics_final.json, gemini_results.csv, …) — **chỉ để tham chiếu, không dùng làm số của bài** |
| `~/work/emr-paper/src/EMRSystem.AI/data/icd10_catalog.json` | 12,219 entry → 2,050 mã 3 ký tự (QĐ 4469/QĐ-BYT) |
| `~/work/emr-paper/src/EMRSystem.AI/results/THESIS_SUMMARY.md` | tóm tắt kết quả repo cũ (nguồn của các con số "defensible") |

Tài liệu phụ (đã viết, cần cập nhật nếu số liệu đổi):
`submission/GIAI-TRINH-GUI-GIANG-VIEN.md` (giải trình cho giảng viên),
`submission/REPORT_VI.md` (báo cáo tiếng Việt), `submission/WHY_95_PERCENT.md`
(giải thích 95.3%), `experiments/README.md`.

## 2. Môi trường

```bash
export PATH="$HOME/.TinyTeX/bin/x86_64-linux:$PATH"   # pdflatex, splncs04.bst có sẵn
~/work/venv/bin/python                                 # numpy, sklearn, sentence-transformers
```

- **Ollama user-space**: binary `~/work/ollama/bin/ollama`, model `~/work/ollama/models`,
  server `127.0.0.1:11434` (khởi động: `OLLAMA_MODELS=$HOME/work/ollama/models ~/work/ollama/bin/ollama serve &`).
  Đã có `qwen2.5:3b` (1.9 GB).
- **9router gateway**: `http://localhost:20128/v1`, key trong `~/work/emr-paper/.env.local`
  (chmod 600, **không commit, không in ra chat**). Model dùng được: `gemini/gemini-3.8-flash`,
  `gemini/gemini-3.1-flash-lite`, `ocg/qwen3.8-flash`.
- **Ổ C: Windows hiện KHÔNG mount** (`/run/media/sunet/System`). `udisksctl mount -b /dev/nvme1n1p3`
  treo → đừng thử lại; hỏi người dùng cắm lại ổ nếu cần copy.
- Thư mục này **không phải git repo** → trước khi sửa hàng loạt, `cp paper1_emr_ai_v2.tex paper1_emr_ai_v2.tex.bak`.

## 3. Build

```bash
cd ~/work/emr-paper && pdflatex -interaction=nonstopmode paper1_emr_ai_v2.tex && pdflatex -interaction=nonstopmode paper1_emr_ai_v2.tex
grep -cE "^! |undefined" paper1_emr_ai_v2.log   # phải = 0
pdfinfo paper1_emr_ai_v2.pdf | grep Pages        # phải = 13
pdftotext -layout paper1_emr_ai_v2.pdf - | grep -c "??"   # phải = 0
```

Sau khi sửa xong, đồng bộ sang `submission/` và build lại zip:
```bash
cp paper1_emr_ai_v2.tex submission/paper1_emr_ai_v4_2026-11-03.tex
cp paper1_emr_ai_v2.pdf "submission/LuongDuyKhang_223131_DH22TIN01_GVHD-VoVanPhuc_EMRSystem.pdf"
rm -f submission_emr_v4.zip && zip -qr submission_emr_v4.zip submission -x "submission/experiments/cache/*"
```

## 4. Experiments (tái lập)

```bash
cd ~/work/emr-paper
~/work/venv/bin/python experiments/run_eval.py        # M0–M6, ~4 phút CPU → results/results.json
~/work/venv/bin/python experiments/improve.py         # ablation + fusion + shortlist → cache/fusion_test.npz
~/work/venv/bin/python experiments/closed_set_curve.py
~/work/venv/bin/python experiments/make_figures.py    # fig_hitk, fig_chapter, table_retrieval.tex
set -a; . .env.local; set +a
~/work/venv/bin/python experiments/llm_rerank.py --n 200 --k 20 --model gemini/gemini-3.8-flash
~/work/venv/bin/python experiments/llm_rerank.py --n 200 --k 20 --model qwen2.5:3b   # cần ollama
```

Dữ liệu: `experiments/data/ViMedical_Disease.csv` (12,060 dòng) →
`eval_cases_train.jsonl` (8,848) / `eval_cases_test.jsonl` (2,212), key `disease/question/code`.

## 5. Số liệu chuẩn (single source of truth)

Test n=2,212, không gian 2,050 mã, 327 mã có prototype:

| Cấu hình | Hit@1 | Hit@3 | Hit@5 | MRR | ms |
|---|---|---|---|---|---|
| M0 official-label | 5.06 | 9.86 | 12.16 | 0.076 | 7.0 |
| M1 | 9.31 | 16.05 | 19.17 | 0.130 | 6.8 |
| **M2 char-prototype** | **39.69** [37.7–41.7] | 57.73 | 64.92 | 0.493 | 14.1 |
| M3 sbert | 25.54 | 41.27 | 48.51 | 0.340 | 4.6 |
| M5 hybrid | 25.36 | 40.33 | 48.37 | 0.336 | 34.0 |
| M6 rerank | 40.01 | 57.69 | 65.19 | 0.496 | 47.9 |
| M4 chapter route | 40.78 | 51.13 | 54.93 | 0.462 | 14.3 |
| **Fusion (khuyến nghị)** | **49.82** | 66.0 | 71.38 | — | — |

McNemar: M0→M2 b=31/c=797; M2 vs M5 b=403/c=86; M2 vs M4 p=0.2095; M2 vs M6 p=0.4944.
**Chưa có test cho M2 vs Fusion** (đây là mục 5 của roadmap).

Shortlist (rút ngẫu nhiên trong 327 mã reachable, trung bình 200 lần):
M2 87.49/80.72/73.31/62.92/**55.49**/48.68 và fusion 89.92/84.25/78.38/70.11/64.06/58.38
tại K=5/10/20/50/100/200. Frequent-100: 36.3%, coverage 57.69%.

LLM (n=200, seed 7, retriever Hit@1 trên subset = 47.5):
rerank 3.8 Flash K=10 33.5 (b=17,c=45,p=5e-4) · K=20 31.0 (b=16,c=49,p=1e-4) ·
3.1 Flash Lite K=20 15.5 (in-list 53.0%, 0.7 s) · Qwen2.5-3B local 16.5 (in-list 99.5%, 2.1 s) ·
zero-shot 13.5 (6.8 s) · oracle@20 85.0.

Dữ liệu: 12,060 → 11,060 (bỏ 1,000 không map được, 50 bệnh mơ hồ) · 553 bệnh → 327 mã ·
107 mã có >1 tên bệnh (max 15) · 1,723/2,050 mã không có prototype.

## 6. Review đã chạy — phát hiện ĐÃ XÁC MINH (đừng kiểm lại, chỉ sửa)

| # | Sev | Bằng chứng | Cách kiểm |
|---|---|---|---|
| 1 | CRITICAL | `grep -c '\\cite{'` = **0**; trích dẫn kiểu author–year, danh mục đánh số tay, không theo thứ tự xuất hiện (Weed 1968 = mục 21) | như trên |
| 2 | CRITICAL | **168/2,212** narrative test trùng nguyên văn với train (7.6%), 287 trùng tiền tố 60 ký tự; Hit@1 54.2% trên nhóm trùng vs 49.5% còn lại | so `eval_cases_*.jsonl` |
| 3 | CRITICAL | "open-set" sai nhãn: **327/327 mã test đều có trong train** (split theo bệnh, không theo mã) | `set(train codes) & set(test codes)` |
| 4 | CRITICAL | §5 khuyến nghị `gemini-3.1-flash-lite` trong khi Bảng 4 cho thấy model đó trả lời ngoài danh sách 20 mã **47%** | Bảng 4 trong PDF |
| 5 | MAJOR | §4 ghi "55.8% với 100 ứng viên", kết quả thật **55.49** | `results/improvement.json` |
| 6 | MINOR | Kết luận ghi "two-thirds … incorrect" nhưng 39.7% → **60.3%** | — |
| 7 | MINOR | Abstract **299 từ** (LNCS khuyến nghị 150–250) | `pdftotext` + đếm |
| 8 | — | **Đã kiểm và KHÔNG phải lỗi**: prompt rerank có tên tiếng Việt từng mã, chỉ 0.1% trùng tên → kết quả âm của LLM là thật, không do thiếu ngữ nghĩa mã | `llm_rerank.py:_short` |

Phản biện mạnh nhất (Devil's Advocate) đã chấp nhận: rerank chỉ đưa narrative + 20 mã,
**không** đưa guideline/bệnh sử → phải thu hẹp câu "retrieval, not generation, is the
bottleneck" thành "a list-only reranker adds nothing", hoặc chạy thêm một biến thể có context.

## 7. Roadmap sửa (thứ tự thực hiện)

| # | Sev | Việc | Nơi sửa / cách làm |
|---|---|---|---|
| 1 | CRITICAL | Chuyển toàn bộ sang `\cite{}`: tạo `refs.bib` từ 28 mục hiện có, `\bibliographystyle{splncs04}`, `\bibliography{refs}` | `.tex` (backup trước) + `bibtex` chạy sau pdflatex |
| 2 | CRITICAL | Dedupe narrative **trước** khi split (exact text), rồi re-run `run_eval.py` + `improve.py` | thêm bước dedupe vào `run_eval.py` (hàm load), giữ seed 42 |
| 3 | CRITICAL | Đổi "open-set" → "closed-vocabulary, open-catalogue"; thêm thí nghiệm **code-disjoint**: giữ nguyên 20% số mã khỏi train, đo lại | `run_eval.py` (tham số `--holdout-codes 0.2`) |
| 4 | CRITICAL | Bỏ khuyến nghị flash-lite, hoặc thêm lớp validate output rồi đo lại | §5 + Bảng 4 |
| 5 | MAJOR | McNemar + CI cho M2 vs Fusion; CI cho mọi dòng LLM; ghi rõ fusion tuned trên dev | `improve.py` xuất thêm json; §4 |
| 6 | MAJOR | Thêm 5–8 ref: CAML (Mullenbach 2018), PLM-ICD (Huang 2022), MedCAT (Kraljevic 2021), Soroush 2024 (npj Digit Med), BEIR (Thakur 2021), RAG-health review, selective prediction | `refs.bib`, §2 |
| 7 | MAJOR | Đổi title/abstract về "grounding layer"; đưa mô tả 3 assistant xuống §3 | §1, §3 |
| 8 | MAJOR | Thêm Data/Code availability + licence ViMedical + ethics 2–3 câu | cuối §5 |
| 9 | MAJOR | Risk–coverage theo chương (precision @50/70/90% coverage) | `improve.py` (có sẵn ma trận điểm) |
| 10 | MAJOR | Thảo luận coverage: 327/2,050 mã so với case mix phòng khám | §5 |
| 11 | MINOR | 55.8→55.5; "two-thirds"→60.3%; abstract ≤250 từ; "cannot be retrieved at all"→"by this index"; thêm 1 câu phủ định "shrinking the list is a diagnostic, not a deployment option" | `.tex` |
| 12 | MINOR | Nêu tên model dense đã dùng; caveat "một implementation"; báo seed/variance cho shortlist | `.tex`, `experiments/README.md` |

Ước lượng: mục 1–5 + 11 ≈ 1 ngày; mục 6–10, 12 ≈ thêm 2–4 ngày (compute ~4 h).

## 8. Quy tắc bất khả xâm phạm

1. **Không bịa, không tái tạo, không "ước lượng lại" log/số liệu cũ.** Log của bài nộp
   tháng 6 đã mất — nếu ai hỏi, nói thẳng là mất.
2. Mọi con số accuracy phải kèm **kích thước + thành phần** không gian ứng viên.
3. Không đưa lại 95.3/96.3/84.0/68.3, κ, ECE, BERTScore, keyword recall vào bất kỳ file nào.
4. LNCS: 13 trang, 0 undefined ref, trích dẫn số, abstract ≤250 từ.
5. Repo GitHub `HiImSunny/emrsystem-thesis` **giữ private** cho tới khi thay bằng v4/v5
   (history vẫn còn commit `0be5d28` chứa 95.3%).
6. Gemini API key hardcoded trong `src/EMRSystem.AI/generate_test_cases.py` **phải revoke** —
   chưa làm.
7. Không commit/push khi chưa được yêu cầu.

## 9. Bẫy đã gặp (đừng dẫm lại)

- `llncs` + vntex: đổi tên `\figurename`/`\tablename` phải đặt **sau** `\begin{document}`, và
  `\hypersetup{hidelinks}` để PDF không có khung đỏ.
- `improve.py`: ma trận thưa → `(Qq @ Qt.T).toarray().astype(np.float32)`; dev embedding phải
  cắt từ `emb_train[dv_rows]`, không tính lại (lệch 2,212 vs 1,106); shortlist phải sample
  trong 327 mã có `counts > 0`, nếu sample cả 2,050 thì 87% ứng viên điểm = 0 → sai số.
- Ollama: asset GitHub là `.tar.zst` (`tar --zstd -xf`); `ollama.com/install.sh` 404 trên máy này.
- `pkill -f "udisksctl mount"` tự giết shell — dùng `pkill -f "^udisksctl"`.
- 9router trả **SSE dù `stream=false`** → phải parse `data:` lines; `max_tokens` ≥ 64 cho qwen.
- `Bảng 4` caption/`\label` đổi số khi thêm/bớt bảng → kiểm lại "Table~\ref" trong text.

## 10. Trạng thái sau rev2 (2026-11-05)

- Nguồn chính vẫn là `paper1_emr_ai_v5.tex`; bản rev2 build **13 trang**, 0 lỗi, 0 overfull, 32 ref ↔ 32 `\cite`.
  Chi tiết thay đổi: `reviews/REVISION-LOG-2026-11-05.md`. Report review: `reviews/REVIEW-2026-11-05-v4-vs-v5.md`.
- Kiểm full text tham khảo: `refs/pdf/` (32 PDF) + `refs/snapshots/` + `refs/inventory.json`
  (30 FULL, `decision4469` = HTML snapshot QĐ 4469, `do2023` khớp tiêu đề yếu do bài tiếng Việt).
- Thêm `geifman2017selective` (NeurIPS 2017, có full text) cho mục risk–coverage — mục 6 của roadmap.
- **Experiment log**: `experiments/EXPERIMENT-LOG.md` (E1–E10: lệnh, seed, file kết quả, số chính,
  ghi chú các lần chạy bị thay thế).
- 6 ref cũ bị thay vì không có full text: weed1968→yang2020soap, matheny2020→jiang2017ai,
  khiem2026lung→rajpurkar2017chexnet, nguyen2024b→emwodew2021emr, tri2025stress→(xoá mệnh đề),
  who2019→decision4469.
- Bảng 2 có thêm hàng `M7 fusion` (50.40%, MRR 0.614, 385 ms) đo bằng `experiments/profile_fusion.py`;
  Bảng 4 sửa latency 17 ms → 385 ms† cho hàng fused retriever (17 ms là của M2 sparse).
- Roadmap mục 9 (risk–coverage) **đã làm**: `experiments/risk_coverage.py` → `results/risk_coverage.json`
  + `results/fig_risk_coverage*.pdf`; Hình 3 của bài giờ là đường precision–coverage (confidence = margin
  top1−top2). Ngưỡng theo chương tune trên dev **không** thắng ngưỡng global (70% precision: 33,5% vs
  31,9% coverage, đạt 66,0% vs 72,4%), nên mục "per-chapter acceptance thresholds" đã bỏ khỏi future work.
- `submission/` đã sync: `paper1_emr_ai_v5_2026-11-05.tex`, `refs.bib`, PDF tên nộp bài 13 trang;
  `submission_emr_v5.zip` build lại (3.6 MB).
- **Đã push GitHub** (2026-11-05): `HiImSunny/emrsystem-thesis` nhánh `main`, commit `d3d74ea`
  (141 file, +82k dòng). `~/work/emr-paper` từ nay **là git repo** (remote `origin`, nhánh `main`);
  `.gitignore` bỏ dòng `*.pdf` (nếu không, PDF bài và hình không được track), vẫn bỏ
  `refs/pdf/`, `experiments/cache/`, `**/Backups/`, `*.zip`, file LaTeX trung gian.
  Lịch sử cũ của repo vẫn còn commit `0be5d28` (95,3%) — đã chấp nhận khi chọn push vào `main`.
