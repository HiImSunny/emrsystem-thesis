# EMRSystem AI Service

Flask microservice for synthetic-data medical diagnosis assistance.

## What is in this module

- Full local ICD-10 source file in `data/icd10_catalog.json`
- AI-supported subset in `data/ai_supported_diseases.json`
- Stable symptom feature vocabulary in `data/symptom_vocabulary.json`
- Real sklearn training pipeline for:
  - Random Forest
  - SVM
  - Logistic Regression
- Preprocessing artifacts:
  - `MultiLabelBinarizer` for symptom one-hot encoding
  - `LabelEncoder` for diagnosis labels
- Evaluation artifacts:
  - `accuracy_score`
  - `classification_report`
  - `confusion_matrix`
  - `cross_val_score` with 5-fold K-Fold
- Runtime ensemble inference with majority voting and confidence tie-break

## Setup

```bash
cd src/EMRSystem.AI
python -m venv venv
venv\Scripts\activate
pip install -r requirements.txt
```

## Generate catalog

The committed ICD-10 catalog is generated from the official workbook `4469/QĐ-BYT 2020`.

Regenerate with:

```bash
venv\Scripts\python tools/generate_icd10_catalog.py --source "C:\path\to\4469_QĐ-BYT_2020 - ... ICD-10.xlsx"
```

## Train models

```bash
venv\Scripts\python train_models.py --samples 800 --seed 20260514
```

Artifacts written to `models/`:

- `rf_model.pkl`
- `svm_model.pkl`
- `lr_model.pkl`
- `symptom_binarizer.pkl`
- `label_encoder.pkl`
- `model_metadata.json`
- `evaluation_report.json`
- `synthetic_training_dataset.json`

If these artifacts are missing, runtime inference is disabled and `/api/predict` returns `503`.

## Run

```bash
venv\Scripts\python app.py
```

Default: `http://localhost:5000`

## API

### `GET /health`

Returns service liveness plus `prediction_ready`.

### `GET /api/models`

Returns:

- runtime readiness
- model version
- catalog version
- artifact status
- AI-supported disease count

### `POST /api/predict`

Request:

```json
{
  "symptom_ids": [1, 2, 5],
  "age": 28,
  "gender": "Nam"
}
```

Success response:

```json
{
  "success": true,
  "data": {
    "is_available": true,
    "status_message": null,
    "suggested_diagnosis": "Nhiem trung duong ho hap tren (J06.9)",
    "disease_id": null,
    "disease_name": "Nhiem trung duong ho hap tren",
    "icd10_code": "J06.9",
    "confidence": 82.5,
    "model_version": "EMR-AI-2026.05-real"
  }
}
```

Unavailable response:

```json
{
  "success": false,
  "error": "AI models unavailable",
  "status_message": "Thiếu model_metadata.json. Hãy chạy train_models.py trước khi dùng AI."
}
```

## Tests

Run smoke tests:

```bash
venv\Scripts\python -m unittest discover -s tests
```
