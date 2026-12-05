> **Phiên bản:** v5 (bản đã nộp là **v4**, lưu ở `archive/v4_da_nop/`). Khác biệt v4→v5: bỏ lời kể trùng lặp *trước* khi chia tập, thí nghiệm code-disjoint, đo lại toàn bộ baseline LLM, thêm recall@k + ranker học, cập nhật số trong bài (39,7→40,9).

# Bản nộp hội thảo (v3) — EMR + RAG cho phòng khám nhỏ Việt Nam

Tệp chính: `paper1_emr_ai_v2.tex` → `LuongDuyKhang_223131_DH22TIN01_GVHD-VoVanPhuc_EMRSystem.pdf`
(13 trang, LNCS, 32 tài liệu tham khảo, biên dịch bằng pdfLaTeX, đã kiểm tra không lỗi và không có tham chiếu treo).

## 1. Đã thay đổi những gì

**Giữ nguyên (không sửa):** kiến trúc 3 tầng ASP.NET Core 8 + Flask microservice, ba trợ lý
(AI Clinical Diagnosis / Medical Knowledge Chat / Clinical Summary Generator), `LLMRouter`
4 chế độ với failover, danh mục ICD-10 12.219 mục theo QĐ 4469/QĐ-BYT, phần Related Work,
Table 1–3, phần bàn luận về hạ tầng/bảo mật/chi phí, hướng phát triển.

**Thay thế toàn bộ §4** vì bản trước dựa trên 300 ca không còn log và không còn
`test_cases_300.json`. Số liệu mới được sinh tự động từ `experiments/`, có file kết quả
từng ca, chia train/test rõ ràng, không dùng API key, chạy lại được trên CPU trong ~4 phút.

**Sửa các lỗi trình bày mà phản biện sẽ bắt ngay cả khi có log:**

| Lỗi trong bản nộp trước | Xử lý |
|---|---|
| Ký hiệu chỉ báo trong Eq. (3) bị vỡ thành `o1(𝑦𝑖 ∈ 𝐷𝑖)` | gộp về một phương trình duy nhất dùng `\mathbf{1}` |
| Bảng corpus ghi nguồn "ICD-10-CM (2024 release)" | sửa thành "ICD-10 catalogue, Decision 4469/QĐ-BYT (2020)", ghi rõ 2.050 mã 3 ký tự |
| Hit@3 = 100% ở 3/4 cấu hình (trần do model luôn xuất đúng 3 chẩn đoán) | bỏ khỏi bài; Hit@3 giờ là chỉ số thật (57,7%) |
| TF-IDF baseline 100% > cả hai LLM, chỉ chữa bằng footnote | bỏ hẳn baseline closed-set; thay bằng ablation thật (M0 → M2) |
| "RAG làm giảm ECE" nhưng Qwen lại tăng 0,119 → 0,170 | bỏ ECE (không có log hiệu chuẩn) |
| 100% lab test phù hợp, κ = 0,88, McNemar b=11/c=14, BERTScore 72,5/69,6/72,1/72,1, keyword recall 27,11% | bỏ toàn bộ — không có artefact nào chứng minh |

## 3quinquies. Hai tầng: bộ sinh ứng viên + ranker học (v5)

Đo lại trên đúng chỉ mục ghép (seed 42, 2.133 ca test, `experiments/v5_ranker.py`,
log `logs/v5_ranker.log`, JSON `results/v5_ranker.json`):

| Chỉ số của bộ sinh ứng viên | Hit/recall@k |
|---|---|
| M2 (1 bộ chấm điểm) | @5 66,01 · @10 76,47 · @20 82,98 · @50 91,56 · @100 96,11 |
| **Ghép 4 bộ chấm điểm (đang dùng)** | **@5 73,65 · @10 80,31 · @20 86,50 · @50 94,19 · @100 97,52** |

Nghĩa là trong **86,5%** ca, mã đúng nằm trong 20 ứng viên đầu; 94,2% trong 50 ứng viên.
Đây là con số cao *có thật* và đúng thể thức triển khai (bộ sinh → bác sĩ/reranker chốt).

**Ranker học có giúp không? Không.** Gradient boosting trên 8 đặc trưng (5 điểm số,
chapter posterior, tần suất mã, thứ hạng ứng viên), train trên **8.119 query
out-of-fold** (5 fold; prototype/classifier của mỗi fold chỉ fit trên 4 fold còn lại:
811.900 dòng, 8.119 dương, 294 ca mã vàng không lọt top-100):

| | Hit@1 | Hit@3 | Hit@5 |
|---|---|---|---|
| Ghép (frozen) | 50,40 | 68,26 | 73,65 |
| Ranker học | 50,63 | 68,40 | 73,04 |
| Ranker vs ghép trên nửa B của train (cùng danh sách ứng viên) | 48,8 vs **49,6** | 66,8 vs 67,7 | 72,1 vs 74,8 |

⇒ chênh lệch trên test nằm trong nhiễu, và trên tập chọn siêu tham số thì ranker **kém hơn**.
Kết luận: nút thắt là **biểu diễn**, không phải bộ ghép — trùng khớp với kết quả LLM rerank
(giảm 15,5 điểm) và rerank lai (p = 0,15). Ba bộ rerank độc lập đều không thắng được bộ truy xuất.

## 2. Thực nghiệm mới (tái lập được)

* **Bài toán:** từ một lời kể bệnh nhân tiếng Việt, truy xuất đúng mã ICD-10 3 ký tự
  trong **toàn bộ** danh mục 2.050 mã (không phải tập đóng 10 bệnh).
* **Dữ liệu:** `PB3002/ViMedical_Disease` — 12.060 lời kể, 603 bệnh; ánh xạ được 553 bệnh →
  **327 mã 3 ký tự** (tất cả kiểm tra là có thật trong QĐ 4469); 50 bệnh mơ hồ và 1.000 lời kể
  của chúng bị loại chứ không đoán → còn **11.060 lời kể**. Bỏ tiếp 514 lời kể trùng lặp nguyên
  văn **trước khi chia tập** (214 trong số đó mang mã ICD-10 khác) → **10.546 lời kể**, 552 bệnh.
* **Chia tập:** theo bệnh 80/20, seed 42 → 8.413 train / 2.133 test (hash `ac21ef14c65a30a9`).
  Mọi thành phần (vocabulary, prototype, LSA, encoder, router) chỉ fit trên train.
* **8 cấu hình**, đo Hit@1/@3/@5, MRR, Wilson CI, McNemar chính xác, latency từng phần.

| Cấu hình | Hit@1 | Hit@3 | Hit@5 | MRR | ms/truy vấn |
|---|---|---|---|---|---|
| M0 so khớp nhãn ICD-10 (không grounding) | 5,91 | 10,50 | 12,99 | 0,084 | 7,1 |
| M1 nhãn + tên bệnh trong train | 10,83 | 16,50 | 19,46 | 0,140 | 7,1 |
| **M2 prototype (khuyến nghị)** | **40,88** | **59,17** | **66,01** | **0,505** | **16,8** |
| M3 M2 + LSA-256 | 24,75 | 41,49 | 49,55 | 0,340 | 5,1 |
| M5 M2 + Sentence-BERT tiếng Việt | 27,80 | 42,66 | 49,84 | 0,360 | 46,4 |
| M6 lai sparse + SBERT | 41,54 | 59,92 | 66,85 | 0,513 | 63,3 |
| M4 định tuyến theo chương rồi truy xuất | 41,16 | 52,37 | 55,79 | 0,469 | 17,1 |
| M7 fusion 4 bộ chấm điểm (tham chiếu) | **50,40** | 68,26 | 73,65 | **0,614** | 385 |

M7 (`experiments/profile_fusion.py` → `results/fusion_profile.json`) là **cận trên tham chiếu**, không phải
cấu hình triển khai: nó chấm cả 4 chỉ số cho mỗi truy vấn bằng ma trận dense nên tốn 385 ms, gấp 23 lần
M2 (16,8 ms). Con số đưa vào bài để trả lời "bốn tín hiệu đó chứa thêm bao nhiêu accuracy", không phải
để đề xuất dùng.

**Khi nào thì tin được gợi ý (risk–coverage, `experiments/risk_coverage.py`):** lấy margin giữa mã
top-1 và top-2 làm độ tin cậy, precision trên phần được chấp nhận là 78,0% ở 25% coverage và 40,9%
khi phủ toàn bộ. Cố định ngưỡng trên dev: đạt 70% precision ở 31,9% số ca (thực tế 72,4%), 90%
precision chỉ ở 2,2% số ca. Ngưỡng riêng từng chương **không** thắng ngưỡng global (33,5% và 13,3%
coverage ở 66,0% và 83,1% precision), nên bài bỏ "per-chapter thresholds" khỏi future work.

**Kiểm tra riêng vì sao thiết kế cũ ra 95,3%** (`experiments/closed_set_curve.py`): giữ nguyên bộ truy xuất M2, chỉ thu hẹp danh mục ứng viên → 100 mã: 57,2%; 10 mã: **82,0%**; đúng 10 bệnh của bài cũ: 87,1% (62 ca); trong khi danh mục mở 2.050 mã là 40,9%. Nghĩa là phần lớn chênh lệch nằm ở *độ mở của bài toán*, không ở mô hình. Câu này đã đưa vào §4 của bài.

McNemar (Hit@1): M0→M2 `b=40, c=786, p<10⁻⁴`; M2 vs M4 `p=0,78`; M2 vs M5 `b=377, c=98, p<10⁻⁴`;
M2 vs M6 `b=34, c=48, p=0,15`.

**Câu chuyện của bài:** grounding (lấy lời kể bệnh nhân làm prototype cho mã) là thứ tạo ra
6,9 lần cải thiện; embedding dày, định tuyến theo chương và rerank lai đều **không** thắng —
một phát hiện âm tính trung thực và dễ bảo vệ khi bị hỏi "sao không dùng model xịn hơn".

## 3. Những gì bài mới KHÔNG còn tuyên bố

* Không còn bất kỳ con số độ chính xác nào của Gemini/Qwen (không có log, không có key để chạy lại).
* Không còn κ, ECE, BERTScore, "100% lab test phù hợp", McNemar b=11/c=14.
* Ba trợ lý được mô tả + 1 trace minh hoạ, ghi rõ là minh hoạ chứ không phải kết quả đo.
* Limitations nói thẳng: chưa có benchmark do bác sĩ chấm cho phần sinh; Hit@1 40,9% nghĩa là
  59,1% ca gợi ý đầu tiên còn sai → bắt buộc bác sĩ xác nhận; và vì chỉ 326/2.050 mã có mẫu,
  hệ thống phủ 327 mã chứ không phủ cả danh mục (thí nghiệm code-disjoint, §4.4).

## 3ter. Baseline LLM (v4)

Trên 200 ca test (paired), cho LLM chọn 1 trong 20 mã do bộ truy xuất đề xuất:

| Cấu hình | Hit@1 | Trong shortlist | Latency |
|---|---|---|---|
| Bộ truy xuất ghép, top-1 | **48,0** | — | 17 ms |
| Gemini 3.8 Flash, top-10 | 32,5 | 100% | 5,8 s |
| Gemini 3.8 Flash, top-20 | 27,5 | 100% | 5,7 s |
| Gemini 3.1 Flash Lite, top-20 | 26,0 | 98,5% | 12,1 s |
| Qwen2.5-3B local (4 GB GPU), top-20 | 16,0 | 99,5% | 0,9 s |
| Gemini 3.8 Flash, zero-shot | 15,5 | — | 7,1 s |
| Oracle@20 | 88,5 | — | — |

McNemar (Gemini 3.8, top-10 vs retriever): b=18, c=49, p=0,0002 → rerank làm giảm 15,5 điểm (48,0 → 32,5);
ở top-20 là b=15, c=56, p<10⁻⁴, giảm 20,5 điểm. Vì vậy
v4 khẳng định nút thắt là truy xuất, không phải mô hình sinh. Script: `experiments/llm_rerank.py`.

## 3bis. Ghép bộ chấm điểm, và vì sao không có "80%"

Ghép 4 bộ chấm điểm (word prototype, char k-NN, SBERT k-NN, SBERT prototype), trọng số tune trên lát
dev 1.089 ca lấy từ tập train: **50,4%** Hit@1 (từ 40,9%), Hit@3 68,3%, Hit@5 73,7% — không tốn LLM;
trọng số đóng băng trước khi chấm test (McNemar M2 vs ghép: b=73, c=276, p<10⁻⁴).

Độ nhạy của thang đo (cùng hệ thống, cùng dữ liệu, chỉ đổi không gian ứng viên):

| Không gian ứng viên | Hit@1 |
|---|---|
| Toàn bộ 2.050 mã | 50,4 |
| 200 mã | 59,6 |
| 100 mã ngẫu nhiên | 65,6 |
| 50 mã | 71,9 |
| 20 mã | 80,1 |
| 10 mã | 85,8 |
| **100 mã phổ biến nhất** (coverage 57,7%) | **36,2** |

Kết luận: 80% chỉ đạt khi không gian còn ~10–20 mã; và cùng 100 mã nhưng chọn theo tần suất (đúng
kiểu danh mục phòng khám) chỉ còn 36,2%. Vì vậy bản thảo **không** báo cáo "80%"; §4 chỉ báo cáo
40,9% / 50,4% kèm bảng độ nhạy và cảnh báo rằng phải nêu rõ cả *kích thước* và *thành phần* của
không gian ứng viên. Chi tiết + câu trả lời cho từng câu hỏi của thầy: `GIAI-TRINH-GUI-GIANG-VIEN.md`.

## 3quater. Code-disjoint: mở cả *từ vựng*, không chỉ danh mục

Bỏ toàn bộ lời kể của 20% số mã (65/327, seed 42) khỏi train → 6.954 lời kể train;
368/2.133 ca test có mã chưa từng xuất hiện khi huấn luyện (`results_code_disjoint.json`,
tiền tố `cd_`). Kết quả Hit@1:

| Cấu hình | Toàn tập (2.133) | Mã bị giữ ngoài (368) | Mã đã thấy (1.764) |
|---|---|---|---|
| M0 so khớp nhãn | 5,95 | 7,61 | 5,56 |
| M1 nhãn + tên bệnh | 10,31 | 7,07 | 10,94 |
| M2 prototype | 36,71 | **0,00** (KTC 0,0–1,0) | 44,39 |
| M6 lai sparse+SBERT | 37,18 | **0,00** (KTC 0,0–1,0) | 44,95 |

Nghĩa là prototype **không thể** trả về mã mà corpus chưa mô tả, còn so khớp nhãn vẫn được
7,61% vì tên mã nằm sẵn trong danh mục. Trần của hệ thống do độ phủ dữ liệu quyết định,
không do bộ chấm điểm.

## 4. Tái lập

```bash
cd experiments
python run_eval.py        # ~4 phút CPU: metrics + per-case CSV + results.json
python make_figures.py    # sinh lại Figure 2, Figure 3 và bảng Table 4
```

Chi tiết trong `experiments/README.md`. `results/per_case_*.csv` cho phép kiểm từng ca.

## 5. Rủi ro còn lại

1. **Nếu thầy yêu cầu số liệu LLM** (Gemini/Qwen): cần API key + 2–3 ngày; khung thí nghiệm
   đã có sẵn trong `experiments/`, chỉ cần thêm runner gọi API. Không nên hứa trước.
2. **Repo GitHub** hiện còn bản cũ (95,3%): phải thay bằng bản này trước khi public.
3. **Dataset dùng lời kể bệnh nhân**, không phải ghi chép của bác sĩ → đã ghi trong Limitations.

## 6. Thư nháp gửi thầy Phúc

> Kính gửi thầy Phúc,
>
> Sau khi rà soát lại, em thấy phần đánh giá trong bản đã nộp (Hit@1 95,3%/96,3% trên 300 ca,
> κ = 0,88) không còn log và không còn tập `test_cases_300.json` để tái lập — thư mục dự án
> gốc trên máy em đã bị xoá. Vì vậy em **không** giữ các số đó trong bản chỉnh sửa.
>
> Bản v3 em gửi kèm thay §4 bằng một thực nghiệm tái lập được: truy xuất mã ICD-10 3 ký tự
> trên toàn bộ danh mục 2.050 mã (QĐ 4469/QĐ-BYT), dùng 10.546 lời kể bệnh nhân
> (PB3002/ViMedical_Disease) sau khi bỏ lời kể trùng lặp nguyên văn **trước** khi chia tập,
> 8.413 train / 2.133 test, mọi thành phần chỉ fit trên train.
> Kết quả: Hit@1 40,9% (KTC 95%: 38,8–43,0), Hit@3 59,2%, Hit@5 66,0%, 16,8 ms/truy vấn trên CPU;
> mốc so sánh không grounding chỉ 5,9% (McNemar p < 10⁻⁴). Định tuyến theo chương và
> rerank lai không cải thiện có ý nghĩa nên em không dùng.
>
> Ba trợ lý LLM em chỉ mô tả và minh hoạ, không gán điểm, vì chưa có benchmark do bác sĩ chấm
> cho tiếng Việt. Code, script và kết quả từng ca nằm trong thư mục `experiments/`.
>
> Nếu thầy muốn giữ phần so sánh Gemini/Qwen, em sẽ chạy lại đúng 300 ca có lưu log đầy đủ,
> dự kiến 2–3 ngày. Em xin lỗi vì sai sót này và mong thầy góp ý trước khi gửi hội thảo.
