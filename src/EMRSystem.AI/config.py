import os
from dotenv import load_dotenv

load_dotenv()


class Config:
    """Flask AI service config"""

    # Flask
    DEBUG = os.getenv("DEBUG", "False") == "True"
    HOST = os.getenv("HOST", "0.0.0.0")
    PORT = int(os.getenv("PORT", 5000))

    # Model paths
    _BASE = os.path.dirname(os.path.abspath(__file__))
    MODEL_PATH = os.path.join(_BASE, "models")
    STAGE1_MODEL_PATH = os.path.join(_BASE, "models", "stage1_603")
    HIERARCHICAL_MODEL_PATH = os.path.join(_BASE, "models", "hierarchical")

    # Data
    DATA_PATH = os.path.join(_BASE, "data")
    ICD10_EMBEDDINGS_PATH = os.path.join(_BASE, "data", "icd10_embeddings.npy")
    ICD10_INDEX_PATH = os.path.join(_BASE, "data", "icd10_index.json")
    GUIDELINES_PATH = os.path.join(_BASE, "data", "medical_guidelines.json")

    # Request limits
    MAX_CONTENT_LENGTH = 1 * 1024 * 1024

    # CORS
    CORS_ORIGINS = os.getenv("CORS_ORIGINS", "http://localhost:5173,http://localhost:5000").split(",")
