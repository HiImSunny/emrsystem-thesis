# EMRSystem AI Service

Flask microservice for disease prediction using ML models.

## Models

- Random Forest Classifier
- Support Vector Machine (SVM)
- Logistic Regression
- Ensemble: Majority voting

## Setup

```bash
cd src/EMRSystem.AI
python -m venv venv
source venv/bin/activate  # Windows: venv\Scripts\activate
pip install -r requirements.txt
```

## Run

```bash
python app.py
```

Default: `http://localhost:5000`

## API Endpoints

### Health Check
```
GET /health
```

### Predict Disease
```
POST /api/predict
Content-Type: application/json

{
  "symptom_ids": [1, 5, 12],
  "age": 25,
  "gender": "Nam"
}
```

Response:
```json
{
  "success": true,
  "data": {
    "suggested_diagnosis": "Cảm cúm (J11)",
    "disease_id": 1,
    "disease_name": "Cảm cúm",
    "icd10_code": "J11",
    "confidence": 0.85,
    "model_version": "1.0.0",
    "details": {
      "random_forest": {...},
      "svm": {...},
      "logistic_regression": {...},
      "ensemble_votes": 3
    }
  }
}
```

### Get Models Info
```
GET /api/models
```

## Environment Variables

Create `.env` file:
```
DEBUG=False
HOST=0.0.0.0
PORT=5000
CORS_ORIGINS=http://localhost:5173,http://localhost:5000
```

## Integration with ASP.NET Core

Update `MedicalRecordService.cs` to call Flask API:

```csharp
var httpClient = new HttpClient();
var response = await httpClient.PostAsJsonAsync(
    "http://localhost:5000/api/predict",
    new { symptom_ids = dto.SymptomIds, age = dto.Age, gender = dto.Gender }
);
```

## Training Models

Place trained models in `models/` directory:
- `rf_model.pkl` - Random Forest
- `svm_model.pkl` - SVM
- `lr_model.pkl` - Logistic Regression

If models not found, service uses mock predictions.
