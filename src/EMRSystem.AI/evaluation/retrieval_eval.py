import json
from pathlib import Path
from typing import List, Dict, Any


def load_guidelines(path: str) -> List[Dict[str, Any]]:
    with open(path, encoding="utf-8") as f:
        data = json.load(f)
    if isinstance(data, list):
        return data
    if isinstance(data, dict):
        # Handle dict format where key is disease name/code and value is guideline text/info
        results = []
        for k, v in data.items():
            if isinstance(v, dict):
                v["id"] = k
                results.append(v)
            else:
                results.append({"id": k, "content": str(v)})
        return results
    return []


def keyword_recall(
    query_symptoms: List[str],
    guidelines: List[Dict[str, Any]],
    relevant_keywords: List[str],
    content_key: str = "guideline_text", # Adjust based on guidelines file schema
) -> float:
    retrieved = []
    for g in guidelines:
        # Check standard fields for guideline content
        text_parts = []
        for key in [content_key, "content", "guidelines", "description", "diagnosis_criteria", "treatment_principles", "disease"]:
            if key in g:
                text_parts.append(str(g[key]))
        text = " ".join(text_parts).lower()
        
        # If no symptoms match, skip
        if any(s.lower() in text for s in query_symptoms):
            retrieved.append(g)
            
    if not relevant_keywords:
        return 0.0
        
    retrieved_text_parts = []
    for g in retrieved:
        text_parts = []
        for key in [content_key, "content", "guidelines", "description", "diagnosis_criteria", "treatment_principles", "disease"]:
            if key in g:
                text_parts.append(str(g[key]))
        retrieved_text_parts.append(" ".join(text_parts))
        
    retrieved_text = " ".join(retrieved_text_parts).lower()
    hits = sum(1 for kw in relevant_keywords if kw.lower() in retrieved_text)
    return hits / len(relevant_keywords)


def measure_retrieval_ablation(
    test_cases: List[Dict[str, Any]],
    guidelines_path: str,
) -> Dict[str, Any]:
    guidelines = load_guidelines(guidelines_path)
    recalls = []
    for case in test_cases:
        symptoms = case.get("symptoms", [])
        # Fallback to symptoms[:3] if expected_keywords is not in test case
        keywords = case.get("expected_keywords", symptoms[:3] if len(symptoms) >= 3 else symptoms)
        if not keywords:
            keywords = ["sốt"] # fallback
        recall = keyword_recall(symptoms, guidelines, keywords)
        recalls.append(recall)
        
    import numpy as np
    arr = np.array(recalls)
    return {
        "mean_recall": float(arr.mean()) * 100,
        "std_recall": float(arr.std()) * 100,
        "n": len(recalls),
    }
