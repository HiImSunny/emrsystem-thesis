# Lightning.ai Studio – EMRSystem Training Guide

## 1. Tạo Lightning Studio
- Vào https://lightning.ai/ → "Studios" → "New Studio"
- Chọn GPU: **T4** (free tier, 22h/month) hoặc L4 nếu có credit
- Chọn "Blank" template

## 2. Upload files
Kéo thả 3 file này vào Studio:
- `lightning_train_all.py`
- `requirements_lightning.txt`

(Không cần upload data – script tự tải từ HuggingFace)

## 3. Cài dependencies
Mở Terminal trong Studio và chạy:
```bash
pip install -r requirements_lightning.txt
```

## 4. Train
```bash
python lightning_train_all.py
```

## 5. Thời gian dự kiến (GPU T4)
| Model           | VRAM  | Thời gian |
|-----------------|-------|-----------|
| ViHealthBERT    | ~3 GB | ~20 min   |
| PhoBERT         | ~3 GB | ~20 min   |
| XLM-RoBERTa     | ~3 GB | ~20 min   |
| **Tổng**        |       | **~1h**   |

## 6. Download kết quả
Sau khi train xong, tải 2 folder về máy:
- `models/` – chứa 3 model đã train
- `results/` – chứa file `all_results.json` tổng hợp

Copy vào thư mục:
```
D:\Code Project\Website Coding\Code - Luận Văn\emr-system\src\EMRSystem.AI\
```

## 7. Sau khi download
Báo cho Droid biết kết quả để update paper và deploy model.
