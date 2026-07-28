import re
from typing import List, Optional, Tuple, Dict, Any
import numpy as np
from scipy import stats
from functools import lru_cache

def extract_icd10_3char(code: Optional[str]) -> Optional[str]:
    """
    Extract the 3-character ICD-10 code (e.g. 'A90' from 'A90.1' or 'A90 - Sốt xuất huyết')
    """
    if not code:
        return None
    match = re.search(r'\b([A-Z]\d{2})', str(code).upper())
    return match.group(1) if match else None

def hit_at_k(predicted: List[str], ground_truth: str, k: int) -> bool:
    """
    Check if the ground truth 3-character code is in the top-k predicted codes.
    """
    gt_code = extract_icd10_3char(ground_truth)
    if not gt_code:
        gt_code = ground_truth.strip().upper()
        
    for pred in predicted[:k]:
        pred_code = extract_icd10_3char(pred)
        if not pred_code:
            pred_code = pred.strip().upper()
        if pred_code == gt_code:
            return True
    return False

def wilson_ci(successes: int, total: int, confidence: float = 0.95) -> Tuple[float, float]:
    """
    Calculate Wilson score interval for binomial proportion.
    """
    if total == 0:
        return (0.0, 0.0)
    z = stats.norm.ppf(1 - (1 - confidence) / 2)
    p = successes / total
    denominator = 1 + z**2 / total
    centre = (p + z**2 / (2 * total)) / denominator
    margin = z * np.sqrt(p * (1 - p) / total + z**2 / (4 * total**2)) / denominator
    return (max(0.0, centre - margin), min(1.0, centre + margin))

@lru_cache(maxsize=1)
def _get_model():
    """
    Load the sentence-transformers model.
    """
    try:
        from sentence_transformers import SentenceTransformer
        return SentenceTransformer("paraphrase-multilingual-MiniLM-L12-v2")
    except Exception as e:
        print(f"[WARN] Failed to load SentenceTransformer: {e}. Semantic completeness will fall back to Jaccard similarity.")
        return None

def compute_completeness_semantic(generated: str, expected: str) -> float:
    """
    Compute semantic completeness score between generated recommendations and expected recommendations.
    Uses cosine similarity of multilingual embeddings. Falls back to Jaccard similarity if unavailable.
    """
    if not generated or not expected:
        return 0.0
    
    # Preprocess strings: remove list punctuation if present
    gen_clean = re.sub(r'^[-\*\d\.\s\)\(]+', '', str(generated).strip(), flags=re.MULTILINE)
    exp_clean = re.sub(r'^[-\*\d\.\s\)\(]+', '', str(expected).strip(), flags=re.MULTILINE)
    
    model = _get_model()
    if model is not None:
        try:
            embs = model.encode([gen_clean, exp_clean], normalize_embeddings=True)
            similarity = float(np.dot(embs[0], embs[1]))
            # Bound to [0, 1]
            return max(0.0, min(1.0, similarity))
        except Exception as e:
            print(f"[WARN] Embedding encoding failed: {e}. Falling back to Jaccard.")
            
    # Fallback: Jaccard word overlap
    words_gen = set(gen_clean.lower().split())
    words_exp = set(exp_clean.lower().split())
    if not words_gen or not words_exp:
        return 0.0
    return len(words_gen & words_exp) / len(words_gen | words_exp)

@lru_cache(maxsize=1)
def _get_bertscore():
    """Load BERTScore evaluator (lazy, cached)."""
    try:
        from evaluate import load
        return load("bertscore")
    except Exception as e:
        print(f"[WARN] Failed to load BERTScore: {e}.")
        return None

def semantic_completeness(
    suggested_lists: list[list[str]],
    expected_lists: list[list[str]],
) -> float:
    """Mean BERTScore F1 across test recommendation pairs (multilingual).

    Uses bert-base-multilingual-cased for cross-lingual Vietnamese-English
    semantic matching as described in Section 4.2 of the paper.
    """
    if not suggested_lists or not expected_lists:
        return 0.0
    suggested_flat = [" ".join(s) for s in suggested_lists]
    expected_flat = [" ".join(e) for e in expected_lists]
    bertscore = _get_bertscore()
    if bertscore is None:
        # Fall back to existing sentence-transformers approach
        from evaluation.metrics import compute_completeness_semantic
        scores = [
            compute_completeness_semantic(s, e)
            for s, e in zip(suggested_flat, expected_flat)
        ]
        return float(sum(scores) / len(scores)) if scores else 0.0
    results = bertscore.compute(
        predictions=suggested_flat,
        references=expected_flat,
        model_type="bert-base-multilingual-cased",
        lang="vi",
    )
    return float(sum(results["f1"]) / len(results["f1"]))

def compute_hit_at_k_metrics(
    cases: List[Dict[str, Any]],
    results: List[Dict[str, Any]],
    k_values: List[int] = (1, 3, 5),
) -> Dict[str, Dict[str, float]]:
    """
    Compute Hit@k rate and Wilson CI for a list of cases and results.
    """
    metrics = {}
    for k in k_values:
        hits = []
        for case, result in zip(cases, results):
            # Resolve expected codes from expected_diagnoses or expected_diagnoses list
            expected_list = case.get("expected_diagnoses", [])
            if not expected_list and "icd10_code" in case:
                expected_list = [case["icd10_code"]]
                
            gt_code = None
            for exp in expected_list:
                gt_code = extract_icd10_3char(exp)
                if gt_code:
                    break
            if not gt_code and expected_list:
                gt_code = expected_list[0]
            
            # Resolve predicted codes
            predicted_list = result.get("predicted_codes", [])
            if not predicted_list:
                # Fallback to parsing suggested_diagnosis and candidates
                ai_primary = result.get("suggested_diagnosis", "")
                ai_candidates = [c.get("icd10_code", "") for c in result.get("candidates", [])]
                all_sug = []
                if ai_primary:
                    all_sug.append(ai_primary)
                for c in ai_candidates:
                    if c and c not in all_sug:
                        all_sug.append(c)
                predicted_list = all_sug
                
            if gt_code:
                hits.append(hit_at_k(predicted_list, gt_code, k))
            else:
                hits.append(False)
                
        n = len(hits)
        s = sum(hits)
        low, high = wilson_ci(s, n)
        metrics[f"hit@{k}"] = {
            "rate": s / n if n > 0 else 0.0,
            "ci_low": low,
            "ci_high": high,
            "successes": float(s),
            "total": float(n)
        }
    return metrics

def compute_batch_completeness(
    cases: List[Dict[str, Any]],
    results: List[Dict[str, Any]],
) -> Dict[str, float]:
    """
    Compute mean, std, and median completeness across all cases.
    """
    scores = []
    for case, result in zip(cases, results):
        # We compare expected_tests with recommended_tests
        expected_tests = case.get("expected_tests", [])
        recommended_tests = result.get("recommended_tests", [])
        
        # Join into a single string for semantic similarity
        expected_str = " ".join(expected_tests)
        recommended_str = " ".join(recommended_tests)
        
        if not expected_tests:
            scores.append(1.0 if not recommended_tests else 0.5)
        else:
            scores.append(compute_completeness_semantic(recommended_str, expected_str))
            
    arr = np.array(scores)
    return {
        "completeness_mean": float(arr.mean()) * 100,
        "completeness_std": float(arr.std()) * 100,
        "completeness_median": float(np.median(arr)) * 100
    }
