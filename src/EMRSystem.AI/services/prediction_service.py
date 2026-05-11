import numpy as np
from sklearn.ensemble import RandomForestClassifier
from sklearn.svm import SVC
from sklearn.linear_model import LogisticRegression
import joblib
import os

class PredictionService:
    """ML prediction service - Random Forest, SVM, Logistic Regression"""

    def __init__(self, model_path):
        self.model_path = model_path
        self.models = {}
        self._load_models()

    def _load_models(self):
        """Load trained models or create mock ones"""
        model_files = {
            'random_forest': 'rf_model.pkl',
            'svm': 'svm_model.pkl',
            'logistic_regression': 'lr_model.pkl'
        }

        for name, filename in model_files.items():
            filepath = os.path.join(self.model_path, filename)
            if os.path.exists(filepath):
                self.models[name] = joblib.load(filepath)
            else:
                # Create mock model for demo
                if name == 'random_forest':
                    self.models[name] = RandomForestClassifier(n_estimators=100, random_state=42)
                elif name == 'svm':
                    self.models[name] = SVC(kernel='rbf', probability=True, random_state=42)
                else:
                    self.models[name] = LogisticRegression(max_iter=1000, random_state=42)

    def predict(self, symptom_ids, age, gender):
        """
        Predict disease based on symptoms, age, gender

        Args:
            symptom_ids: List[int] - symptom IDs
            age: int
            gender: str - 'Nam' or 'Nữ'

        Returns:
            dict with predictions from all models
        """
        # Feature engineering
        features = self._extract_features(symptom_ids, age, gender)

        # Mock predictions (replace with real model inference)
        predictions = {
            'random_forest': self._mock_predict('Random Forest', symptom_ids),
            'svm': self._mock_predict('SVM', symptom_ids),
            'logistic_regression': self._mock_predict('Logistic Regression', symptom_ids)
        }

        # Ensemble voting
        ensemble_result = self._ensemble_vote(predictions)

        return {
            'predictions': predictions,
            'ensemble': ensemble_result,
            'confidence': ensemble_result['confidence']
        }

    def _extract_features(self, symptom_ids, age, gender):
        """Convert symptoms + demographics to feature vector"""
        # Mock feature vector (50 symptoms + age + gender)
        features = np.zeros(52)

        # One-hot encode symptoms
        for sid in symptom_ids:
            if sid < 50:
                features[sid] = 1

        # Age normalized
        features[50] = age / 100.0

        # Gender: 0=Nam, 1=Nữ
        features[51] = 1 if gender == 'Nữ' else 0

        return features.reshape(1, -1)

    def _mock_predict(self, model_name, symptom_ids):
        """Mock prediction - replace with real model.predict()"""
        # Simple rule-based mock
        diseases = [
            {'id': 1, 'name': 'Cảm cúm', 'icd10': 'J11'},
            {'id': 2, 'name': 'Viêm họng', 'icd10': 'J02'},
            {'id': 3, 'name': 'Viêm phế quản', 'icd10': 'J20'},
            {'id': 4, 'name': 'Cao huyết áp', 'icd10': 'I10'},
            {'id': 5, 'name': 'Đau dạ dày', 'icd10': 'K29'}
        ]

        # Mock logic based on symptom count
        idx = len(symptom_ids) % len(diseases)
        disease = diseases[idx]
        confidence = 0.65 + (len(symptom_ids) * 0.05)
        confidence = min(confidence, 0.95)

        return {
            'disease_id': disease['id'],
            'disease_name': disease['name'],
            'icd10_code': disease['icd10'],
            'confidence': round(confidence, 2),
            'model': model_name
        }

    def _ensemble_vote(self, predictions):
        """Majority voting from 3 models"""
        votes = {}
        for model_name, pred in predictions.items():
            disease_id = pred['disease_id']
            if disease_id not in votes:
                votes[disease_id] = {
                    'count': 0,
                    'confidence_sum': 0,
                    'disease_name': pred['disease_name'],
                    'icd10_code': pred['icd10_code']
                }
            votes[disease_id]['count'] += 1
            votes[disease_id]['confidence_sum'] += pred['confidence']

        # Pick disease with most votes
        winner = max(votes.items(), key=lambda x: (x[1]['count'], x[1]['confidence_sum']))
        disease_id, data = winner

        return {
            'disease_id': disease_id,
            'disease_name': data['disease_name'],
            'icd10_code': data['icd10_code'],
            'confidence': round(data['confidence_sum'] / data['count'], 2),
            'votes': data['count']
        }
