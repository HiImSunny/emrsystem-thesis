# Đánh giá Bộ phân loại Phân luồng Lâm sàng

**Nhiệm vụ:** Phân luồng lâm sàng 15 nhóm, không phải chẩn đoán bệnh hoặc ICD.

## Dữ liệu
| Thông tin | Giá trị |
|-----------|---------|
| Nguồn | ViMedical_Disease (PB3002/ViMedical_Disease) |
| Tổng mẫu | 12060 |
| Sau khử trùng lặp | 11448 |
| Nhóm | 15 |
| Seed | 42 |
| Train/Val/Test | 9159/1144/1145 |
| Rò rỉ | Không |

## So sánh Baseline
| Phương pháp | Acc | Prec | Recall | F1 | W-F1 | Lat |
|---|---|---|---|---|---|---|
| B0: TF-IDF+LR | 67.9% | 65.5% | 67.9% | 66.3% | 67.9% | 15.1ms |
| B1: Frozen BERT | 42.3% | 42.2% | 46.9% | 41.3% | 40.9% | 3.2ms |
| **B2: Fine-tuned** | 68.7% | 67.1% | 69.6% | **67.9%** | 68.5% | 157.4ms |

## F1 theo nhóm
| Nhóm | F1 | Support |
|------|:--:|:-------:|
| Cơ xương khớp | 77.9% | 68 |
| Da liễu | 86.3% | 50 |
| Hô hấp | 56.2% | 25 |
| Khác | 60.6% | 120 |
| Mắt Tai | 82.0% | 110 |
| Nhiễm trùng | 51.0% | 107 |
| Nội tiết | 47.5% | 61 |
| Sản phụ | 76.3% | 57 |
| Thần kinh | 55.6% | 45 |
| Tim mạch | 63.9% | 82 |
| Tiêu hóa | 72.7% | 94 |
| Tiết niệu Sinh dục | 74.0% | 140 |
| Triệu chứng | 79.5% | 33 |
| Tâm thần | 63.0% | 26 |
| Ung bướu | 72.2% | 127 |
## Confidence Calibration
| Ngưỡng | Coverage | Accuracy |
|:------:|:--------:|:--------:|
| ≥0.3 | 98.9% | 69.3% |
| ≥0.5 | 85.8% | 75.7% |
| ≥0.7 | 70.6% | 82.3% |
| ≥0.9 | 43.1% | 90.3% |
## Model Artifacts
| File | Size | SHA256 |
|------|------|--------|
| classifier_head.pt | 47 KB | 49ae1fdfe57136b3... |
| bert_weights.pt | 515 MB | 9b325a7f291f094e... |
| label_encoder.pkl | 1 KB | e923c8495d216a3b... |
## Kết luận
- **Official Macro F1: 67.9%**
- Cải thiện +1.6% so với TF-IDF baseline
- Đã deploy với policy: ≥0.7 hiển thị gợi ý, <0.7 ẩn
