import os
from dotenv import load_dotenv

load_dotenv()

class Config:
    """Flask AI service config"""

    # Flask
    DEBUG = os.getenv('DEBUG', 'False') == 'True'
    HOST = os.getenv('HOST', '0.0.0.0')
    PORT = int(os.getenv('PORT', 5000))

    # Model
    MODEL_VERSION = '1.0.0'
    MODEL_PATH = os.path.join(os.path.dirname(__file__), 'models')

    # CORS
    CORS_ORIGINS = os.getenv('CORS_ORIGINS', 'http://localhost:5173,http://localhost:5000').split(',')
