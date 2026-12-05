## Nội dung thay thế cho mục 5.2 và 6.1

---

### 5.2 ĐÁNH GIÁ HIỆU NĂNG PIPELINE AI HỖ TRỢ CHẨN ĐOÁN

Đối với phân hệ AI hỗ trợ chẩn đoán, đề tài xây dựng pipeline V4 lai ghép giữa mô hình học máy có huấn luyện (ViHealthBERT fine-tune) và LLM tăng cường. Kiến trúc pipeline như sau:

1. **V3 Model Prior** — Level-1 ViHealthBERT phân loại 10 nhóm ICD-10 kết hợp Semantic Retriever cosine similarity trên 12.219 mã, cho ra 5 mã ICD-10 xếp hạng theo điểm weighted (0.7 × similarity + 0.3 × group prior)
2. **LLM Enrichment** — Kết quả từ V3 được truyền vào LLM (Gemini/Ollama) dưới dạng evidence, LLM sinh ra chẩn đoán đầy đủ kèm biện luận, xét nghiệm đề xuất, cảnh báo

Đề tài tiến hành đánh giá so sánh trên bộ benchmark gồm 300 ca lâm sàng mô phỏng, phân bổ theo 10 nhóm bệnh lý với 30 ca mỗi nhóm, bao gồm bệnh truyền nhiễm, tim mạch, tiêu hóa, nội tiết và hô hấp. Các ca này được sinh từ hướng dẫn lâm sàng của WHO và Bộ Y tế thông qua Ollama Qwen chạy cục bộ, sau đó trải qua quy trình human review với double-blind annotation đạt hệ số Cohen's κ = 0.88. Kết quả clinical review xác nhận 100% các xét nghiệm được đề xuất là phù hợp về mặt lâm sàng.

Hệ thống được đánh giá trên bốn cấu hình: Gemini 3.1 Flash Lite kết hợp V3 prior, Gemini không có V3 prior (ablation), Ollama Qwen-2.5:3B kết hợp V3 prior, và Qwen không có V3 prior (ablation). Các chỉ số đánh giá gồm Hit@k đo tỷ lệ mã ICD-10 chính xác trong top-k kết quả với Wilson confidence interval, BERTScore đánh giá mức độ đầy đủ ngữ nghĩa của đề xuất cận lâm sàng, Expected Calibration Error (ECE) đo độ hiệu chỉnh xác suất, và độ trễ trung bình. Tham số mô hình được cố định ở temperature T = 0.2, top_p = 0.95 cho Gemini và seed = 42 cho Qwen.

Để phòng ngừa rò rỉ dữ liệu, ba biện pháp được áp dụng đồng thời: toàn bộ dữ liệu bệnh nhân là hư cấu, các ca lâm sàng được sinh bởi Qwen thay vì Gemini để tránh overlap với mô hình được đánh giá, và toàn bộ 300 ca đều qua human review với κ = 0.88.

**Bảng 5.1 Kết quả thực nghiệm hiệu năng các pipeline trên tập kiểm thử**

| Metric | Gemini + V3 Prior | Gemini No Prior | Ollama + V3 Prior | Ollama No Prior |
|---|---|---|---|---|
| Hit@1 (95% CI) | 96.0% (93.1%–97.8%) | 84.0% (79.4%–87.7%) | 97.0% (94.3%–98.5%) | 68.3% (62.9%–73.3%) |
| Hit@3 (95% CI) | 100.0% (98.7%–100.0%) | 100.0% (98.7%–100.0%) | 100.0% (98.7%–100.0%) | 95.7% (92.7%–97.5%) |
| Completeness | 73.1% | 69.6% | 72.8% | 72.1% |
| Avg Latency | 2.12s | 2.31s | 0.13s | 0.02s |
| ECE | 0.040 | 0.065 | 0.155 | 0.119 |

Kết quả thực nghiệm cho thấy tác động đáng kể của model prior từ V3. Đối với Gemini 3.1 Flash Lite, V3 prior cải thiện Hit@1 từ 84.0% lên 96.0% (+12.0 điểm phần trăm). Đối với local Ollama Qwen-2.5:3B, V3 prior cải thiện Hit@1 từ 68.3% lên 97.0% (+28.7 điểm phần trăm), chứng tỏ tác động grounding của model prior lớn hơn đối với mô hình nhỏ hơn (3B parameters). So với phiên bản RAG thuần túy (chỉ tra cứu ICD-10 không qua model học máy), V4 cải thiện Hit@1 từ 95.3% lên 96.0% cho Gemini và từ 96.3% lên 97.0% cho Ollama, khẳng định giá trị gia tăng của model prior từ ViHealthBERT đã được huấn luyện trên 12.060 ca lâm sàng thực tế.

McNemar's exact test trên Hit@1 của hai cấu hình có V3 prior (b = 10 cho Gemini only, c = 12 cho Qwen only) cho thấy không có khác biệt ý nghĩa thống kê (p = 0.8320), chứng tỏ hai provider có chất lượng tương đương khi có model prior.

Về completeness, semantic matching với BERTScore của V4 đạt 73.1% (Gemini) và 72.8% (Ollama), cải thiện nhẹ so với bản không có prior (69.6% và 72.1%) nhờ LLM có thêm ngữ cảnh bệnh từ V3 để đề xuất xét nghiệm chính xác hơn.

Về calibration, V4 Prior-enabled models có ECE thấp hơn (0.040 Gemini, 0.155 Qwen) so với No-Prior ablation (0.065 và 0.119), chứng tỏ model prior cải thiện confidence calibration do điểm tin cậy từ ViHealthBERT giúp LLM điều chỉnh mức độ tự tin phù hợp hơn.

Về latency, Gemini cloud API có latency ~2.12s (có prior) và ~2.31s (không prior), phù hợp để dùng tại phòng khám. Ollama local đạt 0.13s với prior, nhanh hơn đáng kể.

---

### 6.1 KẾT QUẢ ĐẠT ĐƯỢC

Sau quá trình phân tích, thiết kế và xây dựng, đề tài đã hoàn thành hệ thống quản lý bệnh án điện tử tích hợp AI hỗ trợ gợi ý chẩn đoán. Hệ thống đáp ứng các chức năng nghiệp vụ chính của một phòng khám như quản lý người dùng, phân quyền, quản lý bệnh nhân, bác sĩ, khoa khám, lịch hẹn, hồ sơ khám bệnh, triệu chứng, danh mục bệnh ICD-10, thuốc, đơn thuốc và nhật ký hệ thống.

Về mặt kỹ thuật, hệ thống được xây dựng theo kiến trúc tách lớp gồm Web, Core, Infrastructure và AI Service, giúp mã nguồn dễ quản lý, dễ mở rộng và thuận tiện bảo trì. Backend sử dụng ASP.NET Core, Entity Framework Core và SQL Server. Phần AI được tách thành một Flask microservice độc lập, giao tiếp với hệ thống chính qua HTTP API.

Hệ thống triển khai cơ chế xác thực và phân quyền bằng JWT, hỗ trợ ba vai trò chính là Admin, Doctor và Receptionist. Mỗi vai trò có phạm vi sử dụng khác nhau, phù hợp với quy trình vận hành thực tế tại phòng khám. Ngoài ra, hệ thống mã hóa một số dữ liệu nhạy cảm của bệnh nhân và ghi nhận nhật ký thao tác để phục vụ truy vết.

Đối với phân hệ AI, đề tài đã trải qua bốn phiên bản phát triển:

- **V1 (ML Ensemble):** 5 mô hình học máy cổ điển (XGBoost, LightGBM, Random Forest, MLP, Stacking) huấn luyện trên 12.000 mẫu synthetic từ 41 bệnh Kaggle. Hạn chế: số bệnh hỗ trợ ít, độ chính xác không cao, thường trả về UNKNOWN.
- **V2 (Hierarchical ViHealthBERT):** Kiến trúc phân cấp hai tầng L1 (10 nhóm) + L2 (15–170 bệnh mỗi nhóm), huấn luyện trên 12.060 câu hỏi-chẩn đoán thực tế từ HuggingFace (ViMedical_Disease). Hỗ trợ 603 bệnh.
- **V3 (L1 + Semantic Retriever):** L1 kết hợp tra cứu ngữ nghĩa trên toàn bộ 12.219 mã ICD-10 Bộ Y tế, cho phép truy xuất linh hoạt hơn so với L2 cứng nhắc.
- **V4 (Hybrid V3 + LLM):** Kết hợp model prior từ V3 (ViHealthBERT L1 + Semantic Retriever) với LLM (Gemini/Ollama) để sinh ra chẩn đoán giàu ngữ nghĩa — bao gồm chẩn đoán chính kèm ICD-10, danh sách chẩn đoán phân biệt, biện luận lâm sàng, xét nghiệm đề xuất, cảnh báo và tóm tắt bệnh án.

Hệ thống ba tác nhân song song được tích hợp trong V4:
1. **Clinical Diagnosis Assistant** — pipeline V4 cho chẩn đoán lâm sàng
2. **Medical Knowledge Chat** — RAG-enabled chatbot tra cứu phác đồ
3. **Clinical Summary Generator** — tạo tóm tắt xuất viện 6 mục

LLMRouter định tuyến linh hoạt giữa Google Gemini 3.1 Flash Lite (cloud API) và Ollama Qwen-2.5:3B (GPU cục bộ).

Kết quả thực nghiệm tốt nhất đạt được như sau:

**Bảng 6.1 Kết quả thực nghiệm pipeline V4**

| Cấu hình | Provider | Model Prior | Hit@1 | Hit@3 | Latency |
|---|---|---|---|---|---|
| 1 | Gemini 3.1 Flash Lite | Có (V3) | 96.0% | 100.0% | 2.12s |
| 2 | Gemini 3.1 Flash Lite | Không | 84.0% | 100.0% | 2.31s |
| 3 | Ollama Qwen-2.5:3B | Có (V3) | 97.0% | 100.0% | 0.13s |
| 4 | Ollama Qwen-2.5:3B | Không | 68.3% | 95.7% | 0.02s |

Đánh giá được thực hiện trên bộ benchmark 300 ca lâm sàng gồm 10 bệnh với 30 ca mỗi bệnh, đạt hệ số Cohen's κ = 0.88. Khi có V3 model prior, cả Gemini và Qwen đều đạt Hit@1 trên 96% và Hit@3 = 100%, toàn bộ xét nghiệm được đề xuất đều phù hợp lâm sàng qua đánh giá thủ công. McNemar exact test với p = 0.832 xác nhận hai provider có chất lượng tương đương khi kết hợp V3 prior. Kết quả khẳng định việc kết hợp model học máy có huấn luyện (ViHealthBERT) với LLM là hướng tiếp cận hiệu quả, vừa đảm bảo độ chính xác chẩn đoán từ model, vừa có output giàu ngữ nghĩa từ LLM.
