import os
from dotenv import load_dotenv

load_dotenv()


class Config:
    """Flask AI service config"""

    # Flask
    DEBUG = os.getenv("DEBUG", "False") == "True"
    HOST = os.getenv("HOST", "0.0.0.0")
    PORT = int(os.getenv("PORT", 5000))

    # Model
    MODEL_PATH = os.path.join(os.path.dirname(__file__), "models")
    STAGE1_MODEL_PATH = os.path.join(os.path.dirname(__file__), "models", "stage1_603")

    # Data
    DATA_PATH = os.path.join(os.path.dirname(__file__), "data")
    ICD10_EMBEDDINGS_PATH = os.path.join(os.path.dirname(__file__), "data", "icd10_embeddings.npy")
    ICD10_INDEX_PATH = os.path.join(os.path.dirname(__file__), "data", "icd10_index.json")

    # Request limits
    MAX_CONTENT_LENGTH = 1 * 1024 * 1024  # 1 MB

    # CORS
    CORS_ORIGINS = os.getenv("CORS_ORIGINS", "http://localhost:5173,http://localhost:5000").split(",")