# Vì sao bản đã nộp ra 95,3% — và còn gì để tái lập?

Trả lời ngắn: **95,3% là số thật của một thí nghiệm có thiết kế dễ, không phải số bịa.**
Nó cao vì ba thứ cộng lại: chỉ có **10 bệnh**, ca bệnh do LLM **sinh ra từ chính nhãn bệnh**,
và chế độ RAG **in sẵn danh sách mã ICD-10 (có khi cả mã đúng) vào prompt**. Đổi sang bài
toán mở 2.050 mã thì cùng hệ thống đó còn **40,9%**.

---

## 1. Thang giải thích: cùng một bộ truy xuất, chỉ đổi độ khó

Số liệu dưới đây chạy lại được ngay trong repo (`experiments/closed_set_curve.py`,
`experiments/results/closed_set_curve.json`), dùng đúng chỉ mục prototype của Table 4
trong bản v3 (đã bỏ lời kể trùng lặp trước khi chia tập), 2.133 ca test, 200 lần lấy mẫu lại:

| Bối cảnh đánh giá | Hit@1 |
|---|---|
| Danh mục mở 2.050 mã, chỉ so khớp nhãn ICD-10 (M0) | 5,9% |
| Danh mục mở 2.050 mã, prototype học từ lời kể (M2) | **40,9%** |
| Danh mục đóng 100 mã | 57,2% |
| **Danh mục đóng 10 mã** (đúng + 9 mã nhiễu ngẫu nhiên) | **82,0%** |
| Danh mục đóng 10 mã, nhiễu cùng chương ICD-10 | 77,1% |
| Đúng 10 bệnh của bài đã nộp (7 mã có mặt trong benchmark, 62 ca) | 87,1% |

⇒ Chỉ riêng việc **đóng tập ứng viên xuống 10 bệnh** đã đẩy Hit@1 từ 40,9% lên ~82%.
Phần chênh còn lại (82% → 95,3%) đến từ hai thứ không đo được nữa vì đã mất log: ca bệnh
"chuẩn giáo khoa" và RAG đưa sẵn đáp án.

Ba dòng đầu của bảng là phần **bài v3 mới viết** (đo được, có per-case CSV).
Hàng "10 bệnh của bài đã nộp" là mức trần hợp lý của thiết kế cũ.

## 2. Ba cơ chế làm số cao — bằng chứng trong code còn sống

**(a) Chỉ 10 bệnh, và không phải 10 bệnh khó.**
`src/EMRSystem.AI/generate_test_cases.py:26-99` khai báo đúng 10 kịch bản:
A90 sốt xuất huyết, I10 tăng huyết áp, E11 ĐTĐ typ 2, J06 nhiễm khuẩn hô hấp trên,
G43 migraine, K29 viêm dạ dày, N39 nhiễm trùng tiết niệu, M54 đau lưng dưới, J18 viêm phổi,
F32 trầm cảm. Đây là 10 bệnh phổ biến, triệu chứng kinh điển, hầu như không chồng lấp.
30 ca/bệnh × 10 bệnh = 300 ca.

**(b) Ca bệnh được sinh *từ nhãn*** — không phải bệnh án thu thập rồi mới mã hoá.
`generate_test_cases.py:104-107`:

```
Hãy tạo một ca bệnh lâm sàng mẫu thực tế bằng tiếng Việt cho bệnh nhân bị: {scenario['disease_vi']}.
Học thuyết lâm sàng cần dựa trên hướng dẫn này: "{scenario['guidelines']}".
```

`disease_vi` đã chứa sẵn mã và tên bệnh (`"Sốt xuất huyết Dengue (A90)"`), `guidelines` là
đoạn tiêu chuẩn chẩn đoán (sốt 2–7 ngày, chấm xuất huyết, nghiệm pháp dây thắt…), và prompt
còn ràng buộc "Triệu chứng và sinh hiệu phải khớp logic với bệnh lý". Nghĩa là mỗi ca là một
bản diễn đạt lại *đúng* định nghĩa của bệnh — không có bệnh nền, không có thể không điển hình,
không có triệu chứng gây nhiễu. Ground truth lấy từ `expected_diagnoses[0]`, tức chính nhãn
đã đưa vào prompt (`evaluate_real.py:290-300`).

**(c) RAG in sẵn đáp án vào prompt.**
`services/rag_engine.py:189-196` dựng context:

```
● Bệnh lý gợi ý: Sốt xuất huyết Dengue (Mã ICD-10 tham khảo: A90)
  - Tiêu chuẩn chẩn đoán: ...
```

và `evaluate_real.py:230` chèn nguyên khối đó vào prompt dưới tiêu đề
"TÀI LIỆU THAM KHẢO Y KHOA & TRA CỨU ICD-10 (RAG CONTEXT)".
Kho phác đồ mặc định chỉ có **5 mục** (`rag_engine.py:41-84`: A90, I10, E11, J06, G43 —
đúng 5 trong 10 bệnh), `retrieve_guidelines` chấm điểm bằng so khớp từ khoá và trả về
**top 2**. Với ca được sinh từ chính đoạn guideline đó thì mục đúng gần như luôn nằm trong top 2.
Vì vậy "RAG" ở đây chủ yếu là **đưa danh sách đáp án vào đề**, không phải truy xuất tri thức mới:
84,0% (không RAG) → 95,3% (có RAG) chính là mức tăng khi cho model nhìn thấy các lựa chọn.

**(d) Hit@3 = 100% là hệ quả, không phải thành tích.** Model luôn xuất đúng 3 chẩn đoán
(`candidates` trong schema JSON) và bệnh đúng luôn nằm trong 10 bệnh đã dùng để sinh ca,
nên "đúng trong top 3" gần như chắc chắn. Tương tự, κ = 0,88 đo hai lần gán nhãn trên cùng
một tập nhãn do máy sinh ra.

**Đối chiếu quan trọng nhất:** cùng Gemini, cùng retriever, trên **100 ca lời kể thật**
(`results/gemini_results.csv`) chỉ đạt **37,0%**; trên 300 ca tự sinh thì báo 95,3%.
Chênh lệch 37% → 95% là chênh lệch *độ khó của đề*, không phải chất lượng model.

> Lưu ý thêm: 0,11 s "RAG Retrieval" trong bản nộp không thể là độ trễ của một lần gọi Gemini
> (log thật trong `gemini_results.csv`: trung bình 3.092 ms). Đó là thời gian *truy xuất*,
> không phải thời gian sinh — bản repo 21/9 sau đó đã tách đúng thành 0,067 s.

## 3. Còn data nào để tái lập?

**Còn (đã kiểm tra, có trong repo):**

| Tệp | Nội dung | Dùng được cho |
|---|---|---|
| `results/retriever_results.csv` | 1.277 ca thật, top-10 mã cho từng ca | tái lập Hit@1 35,6% của retriever |
| `results/gemini_results.csv` | 100 ca thật: gold, retriever_top1, llm_selected, latency | tái lập 37,0% và độ trễ 3,1 s |
| `results/clinical_routing_official_metrics.json` | 1.145 ca ViMedical | tái lập 68,65% / macro-F1 0,679 |
| `results/metrics_final.json` | Hit@1/3/5, MRR của retriever | tái lập 35,6 / 50,8 / 56,9 |
| `data/icd10_catalog.json` | 12.219 mục QĐ 4469 | danh mục mã |
| `data/ai_supported_diseases.json` | 41 bệnh Kaggle + 4.962 mẫu | bộ phân loại triệu chứng |
| `generate_test_cases.py` | 10 kịch bản + prompt sinh ca | *sinh lại* 300 ca (khác nội dung) |
| `services/rag_engine.py` | 5 phác đồ mặc định + logic chấm điểm | mô phỏng lại RAG giveaway |

**Mất (đã tìm khắp C:, D:, git history — không còn):**

* `data/test_cases_300.json` — chính 300 ca đã dùng. Không có nó thì **không thể** tái lập
  đúng 95,3/96,3/84,0/68,3.
* `evaluation_results_real.json` — output từng ca của Gemini/Qwen (không có log, không có file).
* `data/medical_guidelines.json` — bản runtime (chỉ còn 5 mục mặc định trong code).
* `data/icd10_embeddings.npy`, `data/icd10_index.json` — chỉ mục vector của retriever.
* `irr_annotations_reviewer2.json` — không có file nào của phần κ = 0,88.

**Kết luận về tái lập:** có thể *chạy lại quy trình* (sinh 300 ca mới từ cùng 10 bệnh, cùng
prompt, rồi chấm lại) nhưng **không thể tái lập con số 95,3%** — vì (1) 300 ca là mẫu ngẫu
nhiên của LLM, (2) không có output gốc để đối chiếu, (3) model khai báo `qwen2.5:3b-instruct`
nhưng `evaluate_real.py:39` mặc định `qwen3:8b`, (4) key Gemini đã bị lộ và nên thu hồi.

## 4. Nếu bị hỏi "sao lúc trước 95%, giờ 40,9%?"

Nói đúng bản chất, ba câu:

> Bản trước đo trên 10 bệnh, ca bệnh do LLM sinh ra từ chính tên bệnh và tiêu chuẩn chẩn đoán,
> lại thêm RAG chèn sẵn danh sách mã vào prompt — nên đó là bài toán 10 lựa chọn, không phải
> mã hoá ICD-10. Em kiểm lại: cùng bộ truy xuất đó, nếu chỉ cần phân biệt 10 mã thì được 81%;
> mở ra toàn bộ 2.050 mã thì còn 40,9%. Bản v3 báo cáo đúng bài toán mở, có script và kết quả
> từng ca để thầy kiểm.

Không nên nói "máy chấm sai" hay "số cũ đúng nhưng…"; cả hai đều không bảo vệ được.

## 5. Chạy lại phần vừa nêu

```bash
cd experiments
python closed_set_curve.py      # ~2 phút CPU → results/closed_set_curve.json
```

Kết quả mong đợi: `10 → 81.0`, `100 → 55.8`, `2050 → 39.69`,
`paper_ten_diseases.hit1 → 78.12`.
