
# Hướng dẫn sửa Luận Văn - Chuyển từ Tabular ML sang NLP ViHealthBERT

File: `DH22TIN01_luanvan.md`

---

## 1. Dòng 760-767: Module AI hỗ trợ chẩn đoán (1.2.2.3)

**Hiện tại:**
> Đề tài xây dựng và so sánh hiệu năng của năm mô hình phân loại gồm Random Forest, XGBoost, LightGBM, MLP và một mô hình Stacking Ensemble kết hợp

**Sửa thành:**
> Đề tài sử dụng mô hình ngôn ngữ y tế tiếng Việt ViHealthBERT - một pre-trained transformer model chuyên biệt cho văn bản y tế - được fine-tune trên hai bộ dữ liệu thực tế: PB3002/ViMedical_Disease (12.060 mẫu mô tả triệu chứng tiếng Việt) và birgermoell/icd10-clinical-notes (1.802 clinical notes đa ngôn ngữ, bao gồm tiếng Việt). Đề tài xây dựng và so sánh hiệu năng của bốn mô hình: ViHealthBERT, PhoBERT-base, XLM-RoBERTa, và TF-IDF + LogisticRegression baseline để xác định kiến trúc tối ưu cho phân loại văn bản lâm sàng tiếng Việt.

**Lý do:** Chuyển từ 5 model tabular ML (RF, XGB, LGBM, MLP, Stacking) sang 4 model NLP + 1 baseline truyền thống.

---

## 2. Dòng 757-763: Đoạn mô tả tiền xử lý dữ liệu

**Hiện tại:**
> Dữ liệu triệu chứng trước khi đưa vào mô hình được tiền xử lý kỹ lưỡng: làm sạch, chuẩn hóa và mã hóa one-hot, kết hợp với các kỹ thuật trích xuất đặc trưng bổ sung để chuyển về dạng số phù hợp các thuật toán học máy.

**Sửa thành:**
> Dữ liệu đầu vào từ giao diện người dùng (triệu chứng, lý do khám, ghi chú lâm sàng, sinh hiệu) được chuyển đổi thành văn bản tiếng Việt tự nhiên thông qua hàm textify. Văn bản này sau đó được tokenizer bởi ViHealthBERT và đưa qua mô hình phân loại 10 nhóm ICD-10 để gợi ý chẩn đoán.

**Lý do:** Không còn one-hot encoding và feature engineering nữa, thay bằng NLP pipeline textify -> tokenize -> inference.

---

## 3. Dòng 800-805: Đối tượng nghiên cứu - Mô hình học máy

**Hiện tại:**
> Đề tài nghiên cứu việc ứng dụng các thuật toán học máy - cụ thể là Logistic Regression, Random Forest và SVM - vào bài toán phân loại triệu chứng lâm sàng

**Sửa thành:**
> Đề tài nghiên cứu việc ứng dụng xử lý ngôn ngữ tự nhiên (NLP) và mô hình ngôn ngữ pre-trained cho tiếng Việt - cụ thể là ViHealthBERT và PhoBERT - vào bài toán phân loại văn bản lâm sàng nhằm gợi ý chẩn đoán theo nhóm ICD-10.

---

## 4. Section 3.4: TỔNG QUAN VỀ AI TRONG HỖ TRỢ CHẨN ĐOÁN Y TẾ (dòng ~328-341)

**Cần bổ sung:** Thêm một subsection mới sau 3.4.2 (CDSS):

### 3.4.3 Xử lý ngôn ngữ tự nhiên trong y tế (Clinical NLP)

> Một hướng tiếp cận hiện đại trong hỗ trợ chẩn đoán là sử dụng các mô hình ngôn ngữ đã được pre-train (pre-trained language models) để phân loại văn bản lâm sàng. Đối với tiếng Việt, ViHealthBERT (Nguyen et al., 2022) là mô hình BERT được pre-train trên hơn 10GB văn bản y tế tiếng Việt, cho phép hiểu ngữ cảnh lâm sàng và thuật ngữ chuyên ngành mà không cần trích xuất đặc trưng thủ công như phương pháp học máy truyền thống. Các mô hình transformer như ViHealthBERT có khả năng đọc hiểu văn bản mô tả triệu chứng của bệnh nhân và ánh xạ sang mã bệnh ICD-10 một cách tự động.

**Lý do:** Luận văn cần có cơ sở lý thuyết về Clinical NLP và ViHealthBERT.

---

## 5. Section 5.2: ĐÁNH GIÁ HIỆU NĂNG MÔ HÌNH AI (dòng ~412)

**Cần viết lại toàn bộ section này với nội dung:**

### 5.2.1 Bộ dữ liệu

Hai bộ dữ liệu được sử dụng:
- **PB3002/ViMedical_Disease**: 12.060 mẫu mô tả triệu chứng tiếng Việt, 603 tên bệnh
- **birgermoell/icd10-clinical-notes**: 1.802 clinical notes đa ngôn ngữ, 53 mã ICD-10

Cả hai được ánh xạ về 10 nhóm ICD-10: Bệnh truyền nhiễm, Ung bướu, Nội tiết, Tâm thần, Thần kinh, Tuần hoàn, Hô hấp, Tiêu hóa, Cơ xương khớp, Khác.

### 5.2.2 Mô hình so sánh

| Mô hình | Vai trò |
|---------|--------|
| ViHealthBERT | Mô hình chính: NLP y tế tiếng Việt |
| PhoBERT-base | Baseline: NLP tiếng Việt tổng quát |
| XLM-RoBERTa | So sánh đa ngôn ngữ (dataset global) |
| TF-IDF + LogisticRegression | Baseline học máy truyền thống |

### 5.2.3 Kết quả (đã train xong trên Lightning.ai GPU L4, 13/06/2026)

| Mô hình | Accuracy (%) | Macro F1 | Weighted F1 | Thời gian |
|---------|-------------|----------|-------------|-----------|
| TF-IDF + LogReg | 64.80 | 0.4980 | 0.6500 | CPU |
| ViHealthBERT | 68.99 | 0.5555 | 0.6802 | 4.5 phút |
| PhoBERT-base | 67.99 | 0.5315 | 0.6679 | 4.4 phút |
| XLM-RoBERTa | 64.97 | 0.4975 | 0.6380 | 6.4 phút |

**Kết luận:** ViHealthBERT cho kết quả tốt nhất (69.0%), hơn TF-IDF baseline 4.2 điểm %. Mô hình chuyên biệt tiếng Việt (ViHealthBERT, PhoBERT) vượt trội hơn mô hình đa ngôn ngữ (XLM-R). Các lớp ít mẫu (Nội tiết 270 mẫu, Thần kinh 202 mẫu, Tâm thần 141 mẫu) có F1 thấp hơn, cần thêm dữ liệu để cải thiện.

---

## 6. Chapter 6: KẾT LUẬN VÀ KIẾN NGHỊ (dòng ~414-425)

**Cần cập nhật:**

**6.1 KẾT QUẢ ĐẠT ĐƯỢC:** Thay "năm mô hình học máy (Random Forest, XGBoost...)" bằng "bốn mô hình NLP và học máy (ViHealthBERT, PhoBERT, XLM-RoBERTa, TF-IDF)".

**6.4 NHƯỢC ĐIỂM:** Bổ sung:
> Mô hình transformer (ViHealthBERT) yêu cầu GPU để huấn luyện và dung lượng lưu trữ lớn hơn (~500MB) so với các mô hình học máy truyền thống. Phân loại 10 nhóm ICD-10 làm giảm độ chi tiết so với phân loại từng mã ICD-10 riêng lẻ.

**6.5 HƯỚNG PHÁT TRIỂN:** Bổ sung:
> Huấn luyện thêm các kỹ thuật xử lý class imbalance (weighted loss, oversampling) để cải thiện macro F1 cho các lớp thiểu số. Mở rộng phân loại từ 10 nhóm ICD-10 lên mức mã ICD-10 chi tiết hơn khi có thêm dữ liệu annotated tiếng Việt. Mở rộng phân loại từ 10 nhóm ICD-10 lên mức mã ICD-10 chi tiết hơn khi có thêm dữ liệu annotated tiếng Việt. Tích hợp thêm các bộ dữ liệu lâm sàng tiếng Việt quy mô lớn hơn.

---

## 7. TÀI LIỆU THAM KHẢO (cuối file)

**Bổ sung 5 tài liệu mới:**

1. Nguyen, M., Tran, V. H., Hoang, V., et al. (2022). ViHealthBERT: Pre-trained Language Models for Vietnamese in Health Text Mining. *LREC 2022*.
2. Nguyen, D. Q., & Nguyen, A. T. (2020). PhoBERT: Pre-trained Language Models for Vietnamese. *EMNLP 2020 Findings*.
3. Conneau, A., et al. (2020). Unsupervised Cross-lingual Representation Learning at Scale. *ACL 2020*.
4. PB3002. (2024). ViMedical_Disease Dataset. Hugging Face. https://huggingface.co/datasets/PB3002/ViMedical_Disease
5. Moell, B. (2024). icd10-clinical-notes Dataset. Hugging Face. https://huggingface.co/datasets/birgermoell/icd10-clinical-notes

---

## Tổng kết: 7 vị trí cần sửa

| # | Vị trí | Nội dung cần sửa |
|---|--------|-----------------|
| 1 | Dòng 760-767 | Module AI: 5 model tabular -> 4 model NLP |
| 2 | Dòng 757-763 | Tiền xử lý: one-hot -> textify NLP pipeline |
| 3 | Dòng 800-805 | Đối tượng NC: RF/SVM -> ViHealthBERT/PhoBERT |
| 4 | Section 3.4 | Thêm subsection Clinical NLP + ViHealthBERT |
| 5 | Section 5.2 | Viết lại toàn bộ: dataset thực, 4-model, 10 nhóm ICD-10 |
| 6 | Chapter 6 | Cập nhật kết quả, ưu/nhược điểm, hướng phát triển |
| 7 | Tài liệu TK | Bổ sung 5 references mới |
