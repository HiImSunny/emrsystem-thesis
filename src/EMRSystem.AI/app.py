from flask import Flask, jsonify, request
from flask_cors import CORS
import os
import time

from config import Config
from services.prediction_service import PredictionService, PredictionUnavailableError
from services.textify import textify
from services.stage1_classifier import Stage1Classifier
from services.icd10_retriever import ICD10Retriever

app = Flask(__name__)
app.config.from_object(Config)
app.config["MAX_CONTENT_LENGTH"] = getattr(Config, "MAX_CONTENT_LENGTH", 1 * 1024 * 1024)

CORS(app, origins=Config.CORS_ORIGINS)

os.makedirs(Config.MODEL_PATH, exist_ok=True)
prediction_service = PredictionService(Config.MODEL_PATH)

# ---------------------------------------------------------------------------
# Two-stage pipeline initialisation
# ---------------------------------------------------------------------------

# Stage 1: Disease classifier
stage1_classifier = Stage1Classifier(Config.STAGE1_MODEL_PATH)

# Stage 2: ICD-10 semantic retriever
stage2_retriever: ICD10Retriever | None = None
stage2_load_error: str | None = None

try:
    embeddings_path = Config.ICD10_EMBEDDINGS_PATH
    index_path = Config.ICD10_INDEX_PATH
    if os.path.exists(embeddings_path) and os.path.exists(index_path):
        stage2_retriever = ICD10Retriever.load(embeddings_path, index_path)
    else:
        stage2_load_error = (
            f"ICD-10 embeddings not found. Run precompute_embeddings.py first. "
            f"Missing: {embeddings_path if not os.path.exists(embeddings_path) else ''}"
            f"{index_path if not os.path.exists(index_path) else ''}"
        )
except Exception as exc:
    stage2_load_error = f"Failed to load ICD-10 retriever: {exc}"


PIPELINE_VERSION = "v2"


# ---------------------------------------------------------------------------
# Helper: build clinical text from v2 input format
# ---------------------------------------------------------------------------

def _build_v2_clinical_text(
    symptoms: list[str],
    clinical_data: dict | None = None,
) -> str:
    """Build a Vietnamese clinical text string from v2 API input.

    Parameters
    ----------
    symptoms : list[str]
        List of Vietnamese symptom strings.
    clinical_data : dict | None
        Optional dict with keys: age, gender, temperature,
        blood_pressure, heart_rate, respiratory_rate, clinical_notes.

    Returns
    -------
    str
        Coherent Vietnamese clinical text.
    """
    parts: list[str] = []

    # Symptoms
    if symptoms:
        parts.append(f"Trieu chung: {', '.join(symptoms)}")

    if clinical_data:
        # Clinical notes
        notes = clinical_data.get("clinical_notes")
        if notes and notes.strip():
            parts.append(f"Ghi chu lam sang: {notes.strip()}")

        # Vital signs
        vitals_parts: list[str] = []
        temp = clinical_data.get("temperature")
        if temp is not None:
            vitals_parts.append(f"Nhiet do {temp}C")
        bp = clinical_data.get("blood_pressure")
        if bp:
            bp_clean = str(bp).replace(" mmHg", "").strip()
            vitals_parts.append(f"Huyet ap {bp_clean}")
        hr = clinical_data.get("heart_rate")
        if hr is not None:
            vitals_parts.append(f"Nhip tim {hr} l/p")
        rr = clinical_data.get("respiratory_rate")
        if rr is not None:
            vitals_parts.append(f"Nhip tho {rr} l/p")
        if vitals_parts:
            parts.append("Sinh hieu: " + ", ".join(vitals_parts))

    return ". ".join(parts)


# ---------------------------------------------------------------------------
# Legacy endpoints (unchanged)
# ---------------------------------------------------------------------------

@app.route("/health", methods=["GET"])
def health():
    models_info = prediction_service.get_models_info()
    stage1_info = stage1_classifier.get_info()
    return (
        jsonify(
            {
                "status": "healthy",
                "prediction_ready": models_info["ready"],
                "version": prediction_service.model_version,
                "catalog_version": models_info["catalog_version"],
                "models": {
                    "stage1": "loaded" if stage1_info["is_loaded"] else "not_loaded",
                    "stage2": "loaded" if stage2_retriever is not None and stage2_retriever.is_loaded else "not_loaded",
                },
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
        temperature = data.get("temperature")
        blood_pressure = data.get("blood_pressure")
        heart_rate = data.get("heart_rate")
        respiratory_rate = data.get("respiratory_rate")
        weight = data.get("weight")
        height = data.get("height")
        clinical_notes = data.get("clinical_notes")

        if not symptom_ids:
            return jsonify({"success": False, "error": "symptom_ids cannot be empty"}), 400

        result = prediction_service.predict(
            symptom_ids,
            age,
            gender,
            temperature=temperature,
            blood_pressure=blood_pressure,
            heart_rate=heart_rate,
            respiratory_rate=respiratory_rate,
            weight=weight,
            height=height,
            clinical_notes=clinical_notes,
        )

        response_data = {
            "is_available": True,
            "status_message": result.get("status_message"),
            "suggested_diagnosis": f"{result['ensemble']['disease_name']} ({result['ensemble']['icd10_code']})",
            "disease_id": result["ensemble"]["disease_id"],
            "disease_name": result["ensemble"]["disease_name"],
            "icd10_code": result["ensemble"]["icd10_code"],
            "confidence": result["ensemble"]["confidence"],
            "model_version": result["model_version"],
            "low_confidence_warning": result.get("low_confidence_warning", False),
            "details": {
                **result["predictions"],
                "ensemble_votes": result["ensemble"]["votes"],
                "ensemble_candidates": result["ensemble"]["top_candidates"],
            },
        }

        return (jsonify({"success": True, "data": response_data}), 200)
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
                "models": list(prediction_service.models.keys()),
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


# ---------------------------------------------------------------------------
# V2 Pipeline: POST /api/predict-v2
# ---------------------------------------------------------------------------

def _validate_predict_v2_request(data: dict | None) -> tuple[dict, int] | None:
    """Validate the /api/predict-v2 request body.

    Returns a (response, status_code) tuple on error, or None if valid.
    """
    if data is None:
        return (jsonify({"success": False, "error": "Invalid JSON body"}), 400)

    # symptoms must be present
    if "symptoms" not in data:
        return (
            jsonify(
                {
                    "success": False,
                    "error": {
                        "code": "VALIDATION_ERROR",
                        "message": "Missing required field: symptoms",
                    },
                }
            ),
            400,
        )

    symptoms = data.get("symptoms")

    # symptoms must be a list
    if not isinstance(symptoms, list):
        return (
            jsonify(
                {
                    "success": False,
                    "error": {
                        "code": "VALIDATION_ERROR",
                        "message": "symptoms must be a non-empty array of strings",
                    },
                }
            ),
            400,
        )

    # symptoms must not be empty
    if len(symptoms) == 0:
        return (
            jsonify(
                {
                    "success": False,
                    "error": {
                        "code": "VALIDATION_ERROR",
                        "message": "symptoms must not be empty",
                    },
                }
            ),
            400,
        )

    # every symptom must be a string
    for i, s in enumerate(symptoms):
        if not isinstance(s, str):
            return (
                jsonify(
                    {
                        "success": False,
                        "error": {
                            "code": "VALIDATION_ERROR",
                            "message": f"symptoms[{i}] must be a string, got {type(s).__name__}",
                        },
                    }
                ),
                400,
            )

    # clinical_data, if present, must be a dict
    clinical_data = data.get("clinical_data")
    if clinical_data is not None and not isinstance(clinical_data, dict):
        return (
            jsonify(
                {
                    "success": False,
                    "error": {
                        "code": "VALIDATION_ERROR",
                        "message": "clinical_data must be an object",
                    },
                }
            ),
            400,
        )

    return None  # valid


@app.route("/api/predict-v2", methods=["POST"])
def predict_v2():
    try:
        # Check content type
        if request.content_type is None or "application/json" not in request.content_type:
            return (
                jsonify(
                    {
                        "success": False,
                        "error": {
                            "code": "UNSUPPORTED_MEDIA_TYPE",
                            "message": "Content-Type must be application/json",
                        },
                    }
                ),
                415,
            )

        # Parse JSON body
        data = request.get_json(silent=True)

        # Validate request
        error_response = _validate_predict_v2_request(data)
        if error_response is not None:
            return error_response

        # Check model readiness
        if not stage1_classifier.is_loaded:
            return (
                jsonify(
                    {
                        "success": False,
                        "error": {
                            "code": "MODEL_NOT_LOADED",
                            "message": stage1_classifier.load_error or "Stage 1 model not loaded",
                        },
                    }
                ),
                503,
            )

        if stage2_retriever is None or not stage2_retriever.is_loaded:
            return (
                jsonify(
                    {
                        "success": False,
                        "error": {
                            "code": "MODEL_NOT_LOADED",
                            "message": stage2_load_error or "Stage 2 ICD-10 retriever not loaded",
                        },
                    }
                ),
                503,
            )

        symptoms: list[str] = data["symptoms"]
        clinical_data: dict | None = data.get("clinical_data")

        # Build clinical text
        clinical_text = _build_v2_clinical_text(symptoms, clinical_data)

        # Stage 1: Disease classification
        t0 = time.perf_counter()
        stage1_predictions = stage1_classifier.predict(clinical_text, top_k=3)
        stage1_time_ms = (time.perf_counter() - t0) * 1000.0

        # Stage 2: ICD-10 retrieval for the top disease prediction
        t1 = time.perf_counter()
        top_disease = stage1_predictions[0]["disease"] if stage1_predictions else ""
        stage2_results = stage2_retriever.search(top_disease, top_k=3)
        stage2_time_ms = (time.perf_counter() - t1) * 1000.0

        total_time_ms = stage1_time_ms + stage2_time_ms

        # Build response
        response = {
            "success": True,
            "stage1": {
                "predictions": stage1_predictions,
                "model": "ViHealthBERT",
                "inference_time_ms": round(stage1_time_ms, 2),
            },
            "stage2": {
                "icd10_codes": [
                    {
                        "code": r["icd10_code"],
                        "description": r["disease_name_vi"],
                        "similarity": round(r["similarity"], 6),
                    }
                    for r in stage2_results
                ],
                "model": "ICD-10 Semantic Retriever",
                "catalog_size": 12219,
            },
            "pipeline_version": PIPELINE_VERSION,
            "total_inference_time_ms": round(total_time_ms, 2),
        }

        return (jsonify(response), 200)

    except ValueError as exc:
        return (
            jsonify(
                {
                    "success": False,
                    "error": {
                        "code": "INFERENCE_ERROR",
                        "message": "An internal error occurred during inference",
                    },
                }
            ),
            500,
        )
    except RuntimeError as exc:
        return (
            jsonify(
                {
                    "success": False,
                    "error": {
                        "code": "MODEL_NOT_LOADED",
                        "message": str(exc),
                    },
                }
            ),
            503,
        )
    except Exception as exc:
        return (
            jsonify(
                {
                    "success": False,
                    "error": {
                        "code": "INFERENCE_ERROR",
                        "message": "An internal error occurred during inference",
                    },
                }
            ),
            500,
        )


# ---------------------------------------------------------------------------
# V2 Pipeline: GET /api/predict-v2/info
# ---------------------------------------------------------------------------

@app.route("/api/predict-v2/info", methods=["GET"])
def predict_v2_info():
    stage1_info = stage1_classifier.get_info()
    return (
        jsonify(
            {
                "success": True,
                "pipeline_version": PIPELINE_VERSION,
                "stage1": {
                    "model": "ViHealthBERT",
                    "num_classes": stage1_info["num_classes"],
                    "type": "text-classification",
                    "is_loaded": stage1_info["is_loaded"],
                },
                "stage2": {
                    "model": "ICD-10 Semantic Retriever",
                    "catalog_size": 12219,
                    "method": "cosine-similarity",
                    "is_loaded": stage2_retriever is not None and stage2_retriever.is_loaded,
                },
                "inference": {
                    "device": stage1_info["device"],
                    "framework": "pytorch",
                },
            }
        ),
        200,
    )


# ---------------------------------------------------------------------------
# Error handlers
# ---------------------------------------------------------------------------

@app.errorhandler(413)
def request_entity_too_large(_error):
    return (
        jsonify(
            {
                "success": False,
                "error": {
                    "code": "PAYLOAD_TOO_LARGE",
                    "message": "Request body exceeds maximum allowed size",
                },
            }
        ),
        413,
    )


@app.errorhandler(405)
def method_not_allowed(error):
    allowed = getattr(error, "valid_methods", None)
    headers = {}
    if allowed:
        headers["Allow"] = ", ".join(allowed)
    return (
        jsonify(
            {
                "success": False,
                "error": {
                    "code": "METHOD_NOT_ALLOWED",
                    "message": f"Method {request.method} not allowed",
                },
            }
        ),
        405,
        headers,
    )


# ---------------------------------------------------------------------------
# Main
# ---------------------------------------------------------------------------

if __name__ == "__main__":
    print(f"Starting EMRSystem AI Service v{prediction_service.model_version}")
    print(f"Pipeline v2: Stage1 loaded={stage1_classifier.is_loaded}, Stage2 loaded={stage2_retriever is not None and stage2_retriever.is_loaded}")
    print(f"Listening on {Config.HOST}:{Config.PORT}")
    app.run(host=Config.HOST, port=Config.PORT, debug=Config.DEBUG)
