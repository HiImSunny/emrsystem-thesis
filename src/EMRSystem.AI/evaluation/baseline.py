from typing import List
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.metrics.pairwise import cosine_similarity
import numpy as np


class TFIDFBaseline:
    def __init__(self) -> None:
        self._vectorizer = TfidfVectorizer(
            analyzer="char_wb",
            ngram_range=(2, 4),
            max_features=50_000,
        )
        self._train_matrix = None
        self._train_codes: List[str] = []

    def fit(self, symptom_texts: List[str], icd10_codes: List[str]) -> "TFIDFBaseline":
        self._train_matrix = self._vectorizer.fit_transform(symptom_texts)
        self._train_codes = list(icd10_codes)
        return self

    def predict(self, symptom_texts: List[str], k: int = 5) -> List[List[str]]:
        if self._train_matrix is None or not self._train_codes:
            # Not fitted, return empty lists
            return [[] for _ in symptom_texts]
        query_matrix = self._vectorizer.transform(symptom_texts)
        sims = cosine_similarity(query_matrix, self._train_matrix)
        results = []
        for sim_row in sims:
            top_idx = np.argsort(sim_row)[::-1][:k]
            results.append([self._train_codes[i] for i in top_idx])
        return results

    def evaluate(
        self,
        symptom_texts: List[str],
        ground_truth_codes: List[str],
        k_values: List[int] = (1, 3, 5),
    ) -> dict:
        from evaluation.metrics import hit_at_k, wilson_ci
        predictions = self.predict(symptom_texts, k=max(k_values))
        metrics = {}
        for k in k_values:
            hits = [
                hit_at_k(preds, gt, k)
                for preds, gt in zip(predictions, ground_truth_codes)
            ]
            s, n = sum(hits), len(hits)
            low, high = wilson_ci(s, n)
            metrics[f"hit@{k}"] = {
                "rate": s / n if n > 0 else 0.0,
                "ci_low": low,
                "ci_high": high,
                "successes": float(s),
                "total": float(n)
            }
        return metrics
