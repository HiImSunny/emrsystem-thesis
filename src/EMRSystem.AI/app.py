from flask import Flask, jsonify, request
from flask_cors import CORS
import os

from config import Config
from services.prediction_service import PredictionService, PredictionUnavailableError


app = Flask(__name__)
app.config.from_object(Config)

CORS(app, origins=Config.CORS_ORIGINS)

os.makedirs(Config.MODEL_PATH, exist_ok=True)
prediction_service = PredictionService(Config.MODEL_PATH)


@app.route("/health", methods=["GET"])
def health():
    models_info = prediction_service.get_models_info()
    return (
        jsonify(
            {
                "status": "healthy",
                "prediction_ready": models_info["ready"],
                "version": prediction_service.model_version,
                "catalog_version": models_info["catalog_version"],
            }
        ),
        200,
    )


@app.route("/api/predict", methods=["POST"])
def predict():
    try:
        data = request.get_json()
        if not data or "symptom_ids" not in data:
            return jsonify({"success": False, "error": "symptom_ids required"}), 400

        symptom_ids = data.get("symptom_ids", [])
        age = data.get("age", 30)
        gender = data.get("gender", "Nam")

        if not symptom_ids:
            return jsonify({"success": False, "error": "symptom_ids cannot be empty"}), 400

        result = prediction_service.predict(symptom_ids, age, gender)

        return (
            jsonify(
                {
                    "success": True,
                    "data": {
                        "is_available": True,
                        "status_message": None,
                        "suggested_diagnosis": f"{result['ensemble']['disease_name']} ({result['ensemble']['icd10_code']})",
                        "disease_id": result["ensemble"]["disease_id"],
                        "disease_name": result["ensemble"]["disease_name"],
                        "icd10_code": result["ensemble"]["icd10_code"],
                        "confidence": result["ensemble"]["confidence"],
                        "model_version": result["model_version"],
                        "details": {
                            "random_forest": result["predictions"]["random_forest"],
                            "svm": result["predictions"]["svm"],
                            "logistic_regression": result["predictions"]["logistic_regression"],
                            "ensemble_votes": result["ensemble"]["votes"],
                            "ensemble_candidates": result["ensemble"]["top_candidates"],
                        },
                    },
                }
            ),
            200,
        )
    except PredictionUnavailableError as exc:
        models_info = prediction_service.get_models_info()
        return (
            jsonify(
                {
                    "success": False,
                    "error": "AI models unavailable",
                    "status_message": str(exc),
                    "details": models_info,
                }
            ),
            503,
        )
    except ValueError as exc:
        return jsonify({"success": False, "error": str(exc)}), 400
    except Exception as exc:
        return jsonify({"success": False, "error": str(exc)}), 500


@app.route("/api/models", methods=["GET"])
def get_models():
    models_info = prediction_service.get_models_info()
    return (
        jsonify(
            {
                "models": ["random_forest", "svm", "logistic_regression"],
                "version": prediction_service.model_version,
                "ensemble": "majority_voting_with_confidence_tiebreak",
                "ready": models_info["ready"],
                "catalog_version": models_info["catalog_version"],
                "ai_supported_count": models_info["ai_supported_count"],
                "artifacts": models_info["artifacts"],
                "message": models_info["message"],
            }
        ),
        200,
    )


if __name__ == "__main__":
    print(f"Starting EMRSystem AI Service v{prediction_service.model_version}")
    print(f"Listening on {Config.HOST}:{Config.PORT}")
    app.run(host=Config.HOST, port=Config.PORT, debug=Config.DEBUG)
