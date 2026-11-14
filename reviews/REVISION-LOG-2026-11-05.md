# Revision log — v5 rev2 (2026-11-05)

Thực thi "full gói sửa" sau review `reviews/REVIEW-2026-11-05-v4-vs-v5.md`.
Backup trước khi sửa: `paper1_emr_ai_v5.tex.bak-20261105-2004`, `refs.bib.bak-20261105-2004`.

Build cuối: **pdflatex → bibtex → pdflatex ×2**: 0 lỗi, 0 undefined ref, **0 overfull hbox**,
**13 trang** (đúng checklist HANDOFF 8.4), 32 mục tham khảo, 32 `\cite` key ↔ 32 bib entry
(1:1, không có key mồ côi hai chiều), abstract 232 từ.

## 1. Sửa metadata / trích dẫn sai

| key | trước | sau |
|---|---|---|
| `geminiteam2024gemini` | `@misc` "Gemini 3.1 Flash Lite" (model fallback, không phải model bài dùng) | tech report arXiv:2312.11805 "Gemini: A family of highly capable multimodal models" |
| `liu2024improving` | JAMIA 31(10):2115–2126, 2024 | JAMIA **32(4):605–615, 2025**, doi 10.1093/jamia/ocaf008 |
| `jin2021medqa` | Appl. Sci. 11(14):**5673** (bài VR phẫu thuật) | Appl. Sci. 11(14):**6421**, doi 10.3390/app11146421 |
| `vimedical2023` | `github.com/uit-nlp/ViMedical` (404) | `PB3002/ViMedical_Disease` (Hugging Face), CC BY-NC-SA 4.0 |
| `who2019` | WHO ICD-10 5th ed. (không có PDF tự do) | `decision4469` — QĐ 4469/QĐ-BYT, đúng nguồn catalogue 2.050 mã |

## 2. Thay 6 ref không lấy được full text bằng ref OA

| bỏ | thay bằng | lý do chọn |
|---|---|---|
| `weed1968` (NEJM, 403) | `yang2020soap` (arXiv:2007.08749, 21 trang) | cấu trúc SOAP, đúng chỗ trích dẫn |
| `matheny2020` (JAMA, paywall) | `jiang2017ai` (Stroke Vasc Neurol 2017, PMC5829945) | review AI y tế đại diện cho "early clinical AI" |
| `khiem2026lung` (Springer, paywall) | `rajpurkar2017chexnet` (arXiv:1711.05225) | phân loại X-quang phổi |
| `nguyen2024b` (HCMCOUJS, không có bản online) | `emwodew2021emr` (J Multidiscip Healthc 14:2597–2603, PMC8455291) | rào cản chấp nhận EMR ở nước thu nhập thấp |
| `tri2025stress` (không tìm thấy) | — (mệnh đề bị xoá) | chỉ là name-dropping, không có lập luận nào dựa vào |
| `who2019` | `decision4469` (snapshot HTML kcb.vn) | xem bảng trên |

## 3. §2 Related Work — viết lại theo cụm chủ đề

Đoạn thứ ba cũ (8 mệnh đề / 10 trích dẫn, mỗi ref một mẩu) được thay bằng **3 cụm**:

1. **Assigning codes, not labels** — `mullenbach2018caml` + `huang2022plmicd` (cùng họ phương
   pháp: phân loại đa nhãn trên tập mã quan sát được) → `chen2021`,`masud2023`,`fuster2024`
   (triển khai bệnh viện, tập nhãn nhỏ một trung tâm) → **phát hiện chung**: mọi phương pháp
   cố định không gian mã lúc train ⇒ mã không có note train là không thể với tới ⇒ đây chính là
   thứ §4.5 đo.
2. **Grounding instead of memorising** — `lewis2020retrieval` (định nghĩa) → `singhal2023large`,
   `nori2023capabilities` (y tế) → `liu2024improving` (review: lợi ích chủ yếu đến từ retriever)
   → `karpukhin2020dpr` (dense là mặc định) → `thakur2021beir` (lexical vẫn cạnh tranh khi đổi
   domain) → **nối vào kết quả của bài**: char n-gram thắng sentence encoder 13 điểm Hit@1 là
   bản thu nhỏ của phát hiện BEIR.
3. **Vietnamese clinical language** — `vihealthbert2022` → `rajpurkar2017chexnet`,
   `jin2021medqa`,`pal2022medmcqa`,`vimedical2023` → **khoảng trống**: chưa ai đánh giá code
   assignment trên toàn bộ catalogue quốc gia.

Đoạn 1 (§2) cũng được sửa: bỏ trích dẫn `nguyen2024b` khỏi câu "hội tụ", thêm một câu riêng so
sánh với bối cảnh nước thu nhập thấp khác (`emwodew2021emr`) để câu "hội tụ" vẫn đúng phạm vi.

## 4. Các sửa nội dung khác

- **Mâu thuẫn word-level vs deployed**: thêm giải thích word-level prototype cần word segmenter
  tiếng Việt còn char n-gram thì không, nên nó được báo cáo là *upper bound* của cùng ý tưởng
  chứ không phải lựa chọn triển khai.
- **Title** → "The Grounding Layer of a Retrieval-Augmented Clinical Decision Support System for
  Vietnamese Electronic Medical Records" (+ titlerunning), theo roadmap mục 7.
- **§1**: mô tả 3 assistant rút từ 7 dòng xuống 1 câu, trỏ sang §3 (roadmap mục 7).
- **Data/code availability**: gộp vào câu ở §4.1 — split, per-case predictions, kết quả, script
  nằm trong supplementary; corpus giữ CC BY-NC-SA 4.0; catalogue từ QĐ 4469 là văn bản công.
- **Nhất quán số liệu**: 68.26/73.65 → 68.3/73.7 (house style 1 chữ số thập phân); "ten diseases"
  → "ten conditions"; nêu rõ "ten documents in total" cho index guideline.
- **Bảng 1**: thêm `\cite{athena2024a}` vào câu so sánh athenaOne (trước chỉ trích ở §1).
- **Chữ nghĩa/hình thức**: `\emergencystretch=1.5em` (hết 3 overfull cũ ở §3), `tabcolsep` 5→2.5pt và
  tiêu đề cột bảng 4 rút gọn (bảng tràn 82pt → 0), `\allowbreak` trong `\texttt{medical\_guidelines.json}`
  và `\texttt{ViMedical\_Disease}`.

## 5. Kiểm tra full text tham khảo

`refs/pdf/` = 31 PDF, `refs/snapshots/` = bản HTML gốc của ref web. `refs/inventory.json` ghi
từng key với số trang, số ký tự và tỉ lệ khớp tiêu đề:

- **29 FULL**: PDF + khớp tiêu đề ≥3/4 từ khoá.
- **`decision4469` = HTML_SNAPSHOT**: văn bản quyết định hợp lệ, annex catalogue nằm trong repo
  (`src/EMRSystem.AI/data/icd10_catalog.json`).
- **`do2023` PARTIAL**: bài tiếng Việt, khớp 2/4 do từ khoá tiêu đề tiếng Anh không có trong thân bài.

Không còn tham khảo nào chỉ có abstract.

## 6. Hàng M7 trong Bảng 2 (đo mới, không suy đoán)

Chạy `experiments/profile_fusion.py` (mới; dùng lại đúng pipeline của `improve.py`, refit trên
train, trọng số fusion đọc từ `results/improvement.json`) → `results/fusion_profile.json`:

| | giá trị | kiểm chéo |
|---|---|---|
| Hit@1 | 50.40% (CI 48.3–52.5) | khớp `improvement.json` |
| Hit@3 / Hit@5 | 68.26 / 73.65 | khớp `improvement.json` |
| **MRR** | **0.614** | mới (tính từ `cache/fusion_test.npz`) |
| **Latency** | **385 ms** (p50 365, p95 531; 900 query) | mới, đo thật |

Đã thêm hàng `M7 fusion, 4 scorers` vào Bảng 2 và ghi rõ M7 là bản tham chiếu dense (chấm cả 4
chỉ số mỗi query), nên 385 ms là **cận trên chi phí**, không phải mục tiêu triển khai.

Kèm theo, sửa một chỗ sai có sẵn: Bảng 4 ghi latency 17 ms cho hàng "Fused retriever top-1",
nhưng 17 ms là của M2 sparse, còn `llm_rerank.py` đọc ma trận điểm fusion đã tính sẵn
(`cache/fusion_test.npz`) nên không đo retrieval. Nay hàng đó ghi 385 ms$^\dagger$ với chú thích
"retrieval cost from Table 2; fused scores precomputed, only generation time measured here".

## 7. Cách về lại 13 trang

Không cắt kết quả hay tham khảo nào. Đã nén ~35 dòng prose, tất cả là chỗ lặp lại hoặc diễn đạt
dài (số liệu đã có trong bảng/hình vẫn giữ nguyên giá trị):

- §1: gộp mô tả symptom-checkbox + SOAP + rule-based CDSS thành 2 câu.
- §2: gộp 3 câu về FPT.EMR/OpenEMR/athenaOne (Bảng 1 đã có).
- §3: mô tả 3 role, proxy/failover, hai index, item guideline, schema, chat assistant.
- §4.3: bỏ các số Hit@3/Hit@5/MRR lặp lại từ Bảng 2, giữ nguyên lập luận; gộp đoạn chapter.
- §4.4: gộp đoạn reranking + zero-shot, sửa câu latency.
- §4.5: gộp đoạn mở đầu; đoạn sau Bảng 3 viết lại ngắn hơn.
- §5: gộp 2 đoạn nói cùng một ý về router (trùng lặp thật), nén đoạn quy định + đoạn IRB.
- §6: bỏ các số đã nêu ở §4, giữ kết luận.
- Hình thức: `\emergencystretch=1.5em`, `\allowbreak` trong các `\texttt{}` dài, tabcolsep bảng 3.

## 8. Roadmap mục 9 — risk–coverage (đã làm)

`experiments/risk_coverage.py` → `results/risk_coverage.json` + `results/fig_risk_coverage*.pdf`.
Chọn confidence = **margin giữa top-1 và top-2** (thắng rõ so với max-score và z-score:
precision 87,3% ở 10% coverage so với 66,2%). Số trên test (M2 deployed):

| precision mục tiêu | ngưỡng global (tune trên dev) | ngưỡng theo chương (tune trên dev) |
|---|---|---|
| 50% | coverage 64.0% (đạt 53.2%) | 57.3% (đạt 54.6%) |
| 70% | 31.9% (đạt 72.4%) | 33.5% (đạt 66.0%) |
| 90% | 2.2% (đạt 89.4%) | 13.3% (đạt 83.1%) |

Kết luận đưa vào bài: ngưỡng theo chương chỉ mua **coverage ở đầu chặt** (13,3% ở 83,1% precision)
chứ không tăng accuracy ở giữa, nên "per-chapter acceptance thresholds" đã bị **bỏ khỏi phần
future work** (giờ là kết quả đo, không còn là đề xuất) và §5 đổi thành "chapter-aware prototypes".

Hình 3 của bài đổi từ hit@1-theo-chương (`fig_retrieval_chapter.pdf`, vẫn còn trong
`experiments/` cho báo cáo) sang đường risk–coverage một panel
(`fig_risk_coverage_single.pdf`, rộng 0,42\textwidth, caption 2 dòng) để giữ đúng 13 trang.

## 8b. Sửa phần cứng đo latency

§4.1 từng ghi "(AMD Ryzen 7 5800H, no GPU)" — copy từ bản v2/v4. Toàn bộ JSON/CSV trong
`experiments/results/` (kể cả 16,8 ms của M2) được sinh trên máy hiện tại, Intel i5-11300H,
nên đã sửa lại đúng máy đo. Nếu bản gốc thật sự đo trên Ryzen thì cần đổi lại và chạy lại E1.

## 9. Việc chưa làm

- Revoke Gemini API key + quyết định repo GitHub (đang chờ người dùng).

## 10. Hình to hơn (2026-11-14)

Độc giả phản hồi hình quá nhỏ. Đổi kích thước và vẫn giữ **13 trang**:

| Hình | trước | sau |
|---|---|---|
| Fig. 1 kiến trúc | `0.33\textwidth` (4,0 cm) | **`1.0\textwidth`** (12,2 cm) |
| Fig. 2 Hit@k | `0.50\textwidth` (6,1 cm) | **`0.95\textwidth`** (11,6 cm) |
| Fig. 3 risk–coverage | `0.42\textwidth` (5,1 cm) | **`0.80\textwidth`** (9,8 cm) |

Fig. 2 được **vẽ lại** ở `figsize=(4.5, 1.95)` in (`experiments/make_figures.py`, nhãn 5,6–6,6 pt)
để khi đặt ở `0.95\textwidth` chữ vẫn ~6,5 pt thay vì 4 pt như bản vẽ khổ 6,4 in bị thu nhỏ.
Fig. 3 vốn vẽ ở khổ 3,3 in nên đặt 0,80 là gần tỉ lệ 1:1.

Bù chỗ bằng cách nén prose (không bỏ số liệu hay kết quả nào): gộp câu mô tả M0–M4,
bỏ đoạn "qualitative review…" (gộp vào limitation 5), rút gọn câu router/IRB/limitation,
bỏ ví dụ narrative tiếng Việt trong §4.1, rút caption bảng 3–4.
Kiểm lại: 13 trang, 0 lỗi, 0 undefined ref, 0 overfull, abstract 229 từ, 32 ref ↔ 32 `\cite`.
