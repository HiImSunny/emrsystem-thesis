> **Phiên bản:** v5 (bản đã nộp là **v4**, lưu ở `archive/v4_da_nop/`). Khác biệt v4→v5: bỏ lời kể trùng lặp *trước* khi chia tập, thí nghiệm code-disjoint, đo lại toàn bộ baseline LLM, thêm recall@k + ranker học, cập nhật số trong bài (39,7→40,9).

# Giải trình gửi giảng viên: bài đã nộp sai ở đâu, đã sửa thế nào, và giá trị thật nằm ở đâu

**Tóm tắt một câu:** con số 95,3% trong bản đã nộp không phải số bịa, nhưng nó là điểm của một
*bài toán 10 lựa chọn có in sẵn đáp án trong đề*. Bản sửa đo đúng bài toán mở (2.050 mã): **40,9%**,
nâng lên **50,4%** bằng cách ghép bốn bộ chấm điểm. Và chính việc đo lại đã cho một kết quả có giá
trị hơn cả con số: **cùng một hệ thống, cùng dữ liệu, Hit@1 chạy từ 36,2% đến 85,8% chỉ vì đổi
không gian ứng viên** — nên bất kỳ con số nào không nêu rõ không gian ứng viên đều vô nghĩa.

---

## A. Vì sao bản đã nộp sai — giải thích đơn giản nhất

Hãy hình dung một đề kiểm tra:

1. **Đề chỉ có 10 bệnh** (sốt xuất huyết, tăng huyết áp, đái tháo đường…), mỗi bệnh 30 ca.
   Bài 10 lựa chọn thì đoán mò đã được 10%.
2. **Ca bệnh do máy sinh ra từ chính tên bệnh.** Lệnh sinh ca ghi: *"Hãy tạo một ca bệnh cho bệnh
   nhân bị: Sốt xuất huyết Dengue (A90). Học thuyết lâm sàng dựa trên hướng dẫn này: {tiêu chuẩn
   chẩn đoán}"*, kèm ràng buộc *"triệu chứng phải khớp logic với bệnh lý"*. Mỗi ca vì thế là bản
   diễn lại đúng định nghĩa của bệnh: không bệnh nền, không thể không điển hình, không triệu chứng
   gây nhiễu. "Đáp án" cũng lấy từ chính nhãn đã đưa vào prompt.
3. **Chế độ RAG in sẵn mã ICD-10 vào đề.** Hàm dựng ngữ cảnh sinh ra dòng
   `● Bệnh lý gợi ý: Sốt xuất huyết Dengue (Mã ICD-10 tham khảo: A90)` rồi chèn thẳng vào prompt;
   kho phác đồ mặc định chỉ có 5 mục — đúng 5 trong 10 bệnh. Nên "có RAG" chủ yếu là *cho model
   nhìn thấy danh sách đáp án*: 84,0% → 95,3%.
4. **Hit@3 = 100% chỉ là hệ quả:** model luôn xuất đúng 3 chẩn đoán, bệnh đúng luôn nằm trong 10
   bệnh đã dùng để sinh ca.

Phép đo cũ trả lời *"máy có chọn đúng 1 trong 10 bệnh vừa được mô tả trong đề không?"*, chứ không
trả lời *"máy có mã hoá đúng chẩn đoán thành mã trong 12.219 mã ICD-10 không?"* — mà câu thứ hai
mới là điều bài báo tuyên bố.

Đối chiếu thứ hai (đo mới trong v4): cho **chính model của bài** là Gemini 3.1 Flash Lite chọn
trong 20 mã ứng viên do bộ truy xuất đề xuất, nó chỉ đạt **15,5%** và có **47%** câu trả lời nằm
ngoài danh sách. Một model không giữ nổi 20 lựa chọn thì không thể đạt 95,3% trên 10 bệnh trừ khi
đề đã in sẵn đáp án.

Đối chiếu mạnh nhất: **cùng Gemini, cùng bộ truy xuất, trên 100 lời kể bệnh nhân thật chỉ đạt
37,0%**, còn trên 300 ca tự sinh thì báo 95,3%. Chênh 37 → 95 là chênh *độ khó của đề*, không phải
chất lượng mô hình. Ngoài ra dữ liệu gốc của phép đo cũ (`test_cases_300.json`, log từng ca, file
gán nhãn κ) đã mất cùng thư mục dự án, nên con số đó không thể tái lập — vì vậy bản sửa **không
giữ** 95,3 / 96,3 / 84,0 / 68,3 / κ = 0,88.

## B. Đã sửa lại thế nào

| Hạng mục | Bản đã nộp | Bản sửa (v3) |
|---|---|---|
| Bài toán | 10 bệnh, ca do LLM sinh từ nhãn | Truy xuất mã ICD-10 3 ký tự trên **toàn bộ 2.050 mã** (QĐ 4469/QĐ-BYT) |
| Dữ liệu | 300 ca tự sinh, không còn file | **10.546 lời kể bệnh nhân thật** (PB3002/ViMedical), 552 bệnh → 327 mã, sau khi bỏ 514 lời kể trùng nguyên văn **trước** khi chia tập |
| Chia tập | không có train/test | theo bệnh 80/20, seed 42: **8.413 / 2.133**, mọi thành phần chỉ fit trên train |
| Chấm điểm | 1 cấu hình, không log | **7 cấu hình**, có per-case CSV, Wilson CI, McNemar |
| RAG khi chấm | prompt chứa sẵn mã đúng | **không** dùng RAG (chỉ mô tả kiến trúc) |
| Số chính | Hit@1 95,3% | Hit@1 **40,9%** (KTC 95%: 38,8–43,0), Hit@3 59,2%, 16,8 ms/truy vấn |
| Tái lập | không thể | `python experiments/run_eval.py` (4 phút CPU, không cần API key) |

Điểm cộng: các phát hiện âm tính đều đo được — embedding dày kém hơn hẳn (27,8%), định tuyến theo
chương không có ý nghĩa (p = 0,78), rerank lai không có ý nghĩa (p = 0,15), Gemini rerank **giảm**
15,5 điểm so với chính bộ truy xuất, với độ trễ gấp hàng trăm lần.

### Bổ sung v4: baseline LLM trên cùng bài toán (200 ca, paired)

| Cấu hình | Hit@1 | Nằm trong shortlist | Độ trễ |
|---|---|---|---|
| Bộ truy xuất ghép, top-1 (không LLM) | **48,0** | — | 17 ms |
| Gemini 3.8 Flash, rerank 10 mã | 32,5 | 100% | 5,8 s |
| Gemini 3.8 Flash, rerank 20 mã | 27,5 | 100% | 5,7 s |
| Gemini 3.1 Flash Lite, rerank 20 | 26,0 | 98,5% | 12,1 s |
| Qwen2.5-3B chạy local (GPU 4 GB), rerank 20 | 16,0 | 99,5% | 0,9 s |
| Gemini 3.8 Flash, zero-shot (không có ứng viên) | 15,5 | — | 7,1 s |
| Oracle trong top-20 | 88,5 | — | — |

Kết luận: **LLM rerank làm giảm 15,5 điểm** so với chỉ dùng điểm truy xuất (32,5 vs 48,0 ở top-10;
McNemar b=18, c=49, p=0,0002), dù mã đúng nằm trong shortlist 82,5% số ca. Nghĩa là nút thắt là
truy xuất, không phải mô hình sinh — và đây là lý do bài không dùng LLM để "vá" Hit@1.

### Nếu thầy hỏi "sao không lên 80%?" — trả lời bằng phép đo, không bằng cách đổi thang đo

Hai tầng, đo trên 2.133 ca test:

* Bộ sinh ứng viên (ghép 4 bộ chấm điểm): mã đúng nằm trong **top-20 ở 86,5%** ca,
  top-50 ở 94,2%, top-100 ở 97,5% (`results/v5_ranker.json`). Tức hệ thống *tìm* được mã
  gần như luôn luôn; việc còn lại là *chọn*.
* Chọn bằng mô hình học: ranker gradient boosting trên 8 đặc trưng, train out-of-fold trên
  8.119 query, cho **50,63%** so với 50,40% của bộ ghép (test) và **kém hơn** trên nửa
  train dùng để chọn siêu tham số (48,8 vs 49,6). Không có cải thiện thật.

⇒ Muốn 80% Hit@1 trên danh mục mở thì phải tăng **chất lượng biểu diễn** (dữ liệu/kỹ thuật
mã hoá), không phải thêm bộ ghép hay reranker. Đây là hướng trung thực duy nhất, và chưa
có phép đo nào cho thấy nó đạt được.

## C. "Lên 80%" có giá trị học thuật không? — Trả lời thẳng: **không, nếu chỉ là con số**

Tôi đã kiểm lại chính đề xuất "80% nhờ giới hạn danh mục 100 mã" và **nó không đứng vững**:

* Khi rút không gian ứng viên xuống 100 mã (bốc ngẫu nhiên trong 326 mã có dữ liệu), bộ chấm điểm
  ghép đạt **65,6%**, không phải 80%.
* 80% chỉ xuất hiện khi không gian còn **cỡ 20 mã** (80,1%), và 85,8% ở 10 mã.
* Và kết quả đổi mạnh theo **cách chọn** tập ứng viên: cùng 100 mã, nếu lấy **100 mã phổ biến nhất**
  (đúng kiểu danh mục rút gọn của phòng khám) thì chỉ còn **36,2%** — vì các mã phổ biến cũng là
  các mã dễ nhầm nhất, và chỉ phủ được 57,7% số ca.

| Cấu hình | Hit@1 | Ghi chú |
|---|---|---|
| M2 (1 bộ chấm điểm), toàn 2.050 mã | 40,9 | baseline của bài |
| Ghép 4 bộ chấm điểm, toàn 2.050 mã | **50,4** | +9,5 điểm, không tốn LLM |
| Ghép, không gian 200 mã | 59,6 | |
| Ghép, không gian 100 mã ngẫu nhiên | 65,6 | |
| Ghép, không gian 50 mã | 71,9 | |
| Ghép, không gian 20 mã | 80,1 | |
| Ghép, không gian 10 mã | 85,8 | ≈ mức "10 bệnh" của bản cũ |
| Ghép, **100 mã phổ biến nhất** (coverage 57,7%) | 36,2 | mô phỏng triển khai thật |

⇒ Nếu báo cáo "80%" mà không nói rõ không gian ứng viên, ta lặp lại đúng lỗi của bản cũ, chỉ ở quy
mô nhỏ hơn. Vì vậy tôi **đã bỏ con số 80%** khỏi bản thảo và thay bằng bảng độ nhạy này. Con số
80% tự nó không có giá trị học thuật; cái có giá trị là *phát hiện rằng thang đo dịch chuyển rất
mạnh theo không gian ứng viên*, và phát hiện đó giải thích luôn vì sao bản cũ ra 95,3%.

### Vậy giá trị học thuật thật của bản sửa nằm ở đâu

1. **Một benchmark mở, tái lập được, cho tiếng Việt.** 10.546 lời kể bệnh nhân thật, 2.050 mã
   ICD-10, chia train/test theo bệnh, chống rò rỉ, có CSV từng ca và script chạy 4 phút trên CPU.
   Đây là thứ mà các bài "RAG y khoa tiếng Việt" trước đây không có (kể cả bản cũ của chính em).
2. **Kết quả âm tính có kiểm chứng.** Với lời kể ngắn tiếng Việt, prototype thưa (ký tự/từ) thắng
   embedding dày (40,9–50,4% so với 27,8%, McNemar p < 10⁻⁴); định tuyến theo chương và rerank lai
   không đáng chi phí; LLM rerank còn *giảm* điểm. Những điều này trái với giả định
   phổ biến "dùng embedding/LLM là tốt hơn".
3. **Nghiên cứu về độ nhạy của thang đo.** Cùng hệ thống, cùng dữ liệu: 82,0% (10 mã) → 85,8%
   (10 mã, bộ chấm mới) → 65,6% (100 mã) → 50,4% (2.050 mã) → và 36,2% nếu 100 mã đó là các mã phổ
   biến. Đây là đóng góp phương pháp luận, kiểm chứng được, và nó là lời giải thích trung thực cho
   sai sót của bản trước.
4. **Hệ thống chạy được** (ASP.NET Core + Flask, 3 trợ lý, LLMRouter 4 chế độ, failover) — đóng
   góp kỹ thuật, không phải đóng góp khoa học.

### Muốn con số cao *có giá trị* thì phải làm gì

* **Định nghĩa không gian ứng viên tiên nghiệm** từ một nguồn y tế chính thức (ví dụ danh mục bệnh
  thường gặp của BYT), công bố danh sách mã đó, và **báo cáo kèm coverage** (% ca có mã nằm trong
  danh mục). Khi đó "80%" mới so sánh được với hệ thống khác.
* **So sánh trên cùng không gian** với baseline mạnh: BM25, encoder tiếng Việt fine-tune, và một
  LLM mã hoá trực tiếp — không chỉ so với chính mình.
* **Đánh giá theo mức chấp nhận lâm sàng** thay vì khớp chính xác mã 3 ký tự: bác sĩ chấm 100 ca
  xem top-3 có chấp nhận được không. Đây là hướng có giá trị nhất và chưa làm.
* **Nút thắt thật để tăng trên không gian mở:** phủ dữ liệu. Hiện chỉ 326/2.050 mã có mẫu
  (trung vị 16 lời kể/mã); 1.724 mã chưa có mẫu nào nên không thể truy xuất. Thí nghiệm code-disjoint
  xác nhận: mã bị giữ ngoài train đạt **0,00%** Hit@1 với mọi cấu hình prototype. Không có dữ liệu cho
  phần lớn các mã thì không có mô hình nào đạt 80% trên toàn danh mục — đây là kết luận định lượng,
  không phải ý kiến.

## D. Nếu thầy hỏi nhanh

| Câu hỏi | Trả lời |
|---|---|
| Sao trước 95% giờ 39%? | Trước là 10 lựa chọn, ca sinh từ tên bệnh, RAG in sẵn mã trong đề. Giờ là 2.050 mã, lời kể thật, không RAG. |
| 95% cũ có phải bịa? | Không bịa, nhưng đo sai bài toán. Bộ chấm mới, nếu chỉ cần phân biệt 10 mã, cũng đạt 84–95% — đúng cỡ con số cũ. |
| Sao không giữ số cũ mà ghi chú? | Vì không còn 300 ca và log để tái lập; giữ lại là không kiểm chứng được. |
| 40,9% có thấp quá không? | So với baseline không grounding 5,9% là 6,9 lần; và đây là bài toán mở 2.050 mã, tiếng Việt chưa có benchmark chuẩn để so trực tiếp. |
| LLM có giúp tăng không? | Không: rerank 20 ứng viên làm Hit@1 giảm từ 48,0% xuống 27,5%; zero-shot 15,5%. |
| Có cách nào lên 80%? | Chỉ khi không gian ứng viên còn ~10–20 mã, hoặc khi có dữ liệu cho phần lớn 2.050 mã. Báo cáo "80%" mà không nêu không gian là lặp lại lỗi cũ. |
| Vậy đóng góp của bài là gì? | Benchmark mở tái lập được + kết quả âm tính về embedding dày/định tuyến/LLM rerank + phân tích độ nhạy của thang đo (85,8% → 36,2% chỉ vì đổi không gian ứng viên) + thí nghiệm code-disjoint cho thấy mã chưa có mẫu đạt 0,00%. |
| Số liệu kiểm được không? | `experiments/` có script, dataset, CSV từng ca, `results.json`; chạy 2 lệnh là ra lại toàn bộ bảng. |

## E. Thư ngắn gửi thầy (dùng được ngay)

> Kính gửi thầy Phúc,
>
> Em xin báo cáo lại phần đánh giá trong bài đã nộp. Bản nộp đo trên 10 bệnh, ca bệnh do LLM sinh ra
> từ chính tên bệnh và tiêu chuẩn chẩn đoán, và chế độ RAG chèn sẵn danh sách mã ICD-10 vào prompt —
> nên đó là bài toán 10 lựa chọn, không phải mã hoá ICD-10 trên toàn danh mục. Dữ liệu gốc của phép
> đo đó hiện không còn để tái lập, nên em không giữ con số 95,3% trong bản sửa.
>
> Bản sửa đo lại trên bài toán mở: 10.546 lời kể bệnh nhân thật, 2.050 mã ICD-10 (QĐ 4469/QĐ-BYT),
> chia train/test theo bệnh, không dùng RAG khi chấm. Kết quả: Hit@1 40,9% (KTC 95%: 38,8–43,0) so
> với baseline 5,9%; ghép thêm bốn bộ chấm điểm lên 50,4%. Em cũng đo độ nhạy của thang đo: cùng hệ
> thống đó đạt 85,8% nếu chỉ có 10 mã ứng viên và 36,2% nếu danh mục là 100 mã phổ biến nhất — nên
> em bỏ ý định báo cáo một con số "80%" và thay bằng bảng độ nhạy này.
>
> Toàn bộ script, dữ liệu và kết quả từng ca nằm trong thư mục `experiments/` để thầy kiểm tra. Em
> xin lỗi vì sai sót trong bản đã nộp và mong thầy góp ý trước khi gửi hội thảo.
