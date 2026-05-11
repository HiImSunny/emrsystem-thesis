from flask import Flask, request, jsonify
from flask_cors import CORS
from config import Config
from services.prediction_service import PredictionService
import os

app = Flask(__name__)
app.config.from_object(Config)

# CORS
CORS(app, origins=Config.CORS_ORIGINS)

# Init prediction service
os.makedirs(Config.MODEL_PATH, exist_ok=True)
prediction_service = PredictionService(Config.MODEL_PATH)

@app.route('/health', methods=['GET'])
def health():
    """Health check"""
    return jsonify({
        'status': 'healthy',
        'version': Config.MODEL_VERSION
    }), 200

@app.route('/api/predict', methods=['POST'])
def predict():
    """
    Predict disease from symptoms

    Request body:
    {
        "symptom_ids": [1, 5, 12],
        "age": 25,
        "gender": "Nam"
    }
    """
    try:
        data = request.get_json()

        # Validate
        if not data or 'symptom_ids' not in data:
            return jsonify({
                'error': 'symptom_ids required'
            }), 400

        symptom_ids = data.get('symptom_ids', [])
        age = data.get('age', 30)
        gender = data.get('gender', 'Nam')

        if not symptom_ids:
            return jsonify({
                'error': 'symptom_ids cannot be empty'
            }), 400

        # Predict
        result = prediction_service.predict(symptom_ids, age, gender)

        return jsonify({
            'success': True,
            'data': {
                'suggested_diagnosis': f"{result['ensemble']['disease_name']} ({result['ensemble']['icd10_code']})",
                'disease_id': result['ensemble']['disease_id'],
                'disease_name': result['ensemble']['disease_name'],
                'icd10_code': result['ensemble']['icd10_code'],
                'confidence': result['ensemble']['confidence'],
                'model_version': Config.MODEL_VERSION,
                'details': {
                    'random_forest': result['predictions']['random_forest'],
                    'svm': result['predictions']['svm'],
                    'logistic_regression': result['predictions']['logistic_regression'],
                    'ensemble_votes': result['ensemble']['votes']
                }
            }
        }), 200

    except Exception as e:
        return jsonify({
            'success': False,
            'error': str(e)
        }), 500

@app.route('/api/models', methods=['GET'])
def get_models():
    """Get available models info"""
    return jsonify({
        'models': ['random_forest', 'svm', 'logistic_regression'],
        'version': Config.MODEL_VERSION,
        'ensemble': 'majority_voting'
    }), 200

if __name__ == '__main__':
    print(f"Starting EMRSystem AI Service v{Config.MODEL_VERSION}")
    print(f"Listening on {Config.HOST}:{Config.PORT}")
    app.run(host=Config.HOST, port=Config.PORT, debug=Config.DEBUG)
