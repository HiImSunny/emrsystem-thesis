"""Evaluate V4 pipeline (V3 + LLM) on test cases.

Usage:
    python evaluate_v4.py --provider both
    python evaluate_v4.py --provider ollama --ollama-model qwen3:8b
"""

import os, sys, json, time, argparse, re
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.pipeline_v3 import V3Pipeline
from services.pipeline_v4 import V4Pipeline
from services.llm_client import LLMRouter
from evaluation.metrics import compute_hit_at_k_metrics, compute_batch_completeness
from evaluation.calibration import expected_calibration_error


def clean_icd10(text: str) -> str:
    if not text:
        return ""
    m = re.search(r'\b([A-Z]\d{2}(?:\.\d)?)\b', text.upper())
    return m.group(1) if m else text.strip().upper()


def run_evaluation(cases, v4_pipeline, ai_settings, use_rag=True):
    results = []
    for case in cases:
        t0 = time.perf_counter()
        patient_data = {
            "age": case.get("age", 30),
            "gender": case.get("gender", "Nam"),
            "chief_complaint": case.get("chief_complaint", ""),
            "symptoms": case.get("symptoms", []),
            "vitals": case.get("vitals", {}),
            "history_of_present_illness": case.get("history_of_present_illness", ""),
            "physical_examination": case.get("physical_examination", ""),
            "medical_history": case.get("medical_history", ""),
            "allergies": case.get("allergies", ""),
            "clinical_notes": case.get("clinical_notes", ""),
        }
        symptoms = patient_data.get("symptoms", [])
        clinical_text = "; ".join(
            [f"Trieu chung: {', '.join(symptoms)}"] +
            ([f"Tuoi: {patient_data['age']}"] if patient_data.get("age") else []) +
            ([f"Gioi tinh: {patient_data['gender']}"] if patient_data.get("gender") else [])
        )

        try:
            result = v4_pipeline.diagnose(clinical_text, patient_data, ai_settings)
        except Exception as e:
            result = {"suggested_diagnosis": "", "confidence": 0, "candidates": [],
                      "reasoning": [], "recommended_tests": [], "warnings": []}

        elapsed = time.perf_counter() - t0

        # Collect predicted ICD-10 codes
        predicted_codes = []
        ai_primary = result.get("suggested_diagnosis", "")
        if ai_primary:
            predicted_codes.append(ai_primary)
        for c in result.get("candidates", []):
            code = c.get("icd10_code", "")
            if code and code not in predicted_codes:
                predicted_codes.append(code)

        results.append({
            "suggested_diagnosis": ai_primary,
            "confidence": result.get("confidence", 0),
            "candidates": result.get("candidates", []),
            "predicted_codes": predicted_codes,
            "reasoning": result.get("reasoning", []),
            "recommended_tests": result.get("recommended_tests", []),
            "execution_time": elapsed,
        })
    return results


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--provider", default="both", choices=["gemini", "ollama", "both"])
    parser.add_argument("--gemini-key", default="", help="Gemini API key")
    parser.add_argument("--gemini-model", default="ts/gemini-3.1-flash-lite")
    parser.add_argument("--gemini-base-url", default="https://llm.chiasegpu.vn/v1")
    parser.add_argument("--ollama-url", default="http://localhost:11434")
    parser.add_argument("--ollama-model", default="qwen3:8b")
    parser.add_argument("--cases", default="data/test_cases.json")
    parser.add_argument("--output", default="data/evaluation_v4_results.json")
    parser.add_argument("--no-ablation", action="store_true")
    args = parser.parse_args()

    base_dir = os.path.dirname(os.path.abspath(__file__))
    cases_path = os.path.join(base_dir, args.cases)
    with open(cases_path, "r", encoding="utf-8") as f:
        cases = json.load(f)
    print(f"Loaded {len(cases)} test cases.")

    gems = args.gemini_key or os.environ.get("GEMINI_API_KEY", "")

    # Init V3 + V4
    emb_path = os.path.join(base_dir, Config.ICD10_EMBEDDINGS_PATH)
    idx_path = os.path.join(base_dir, Config.ICD10_INDEX_PATH)
    if not os.path.exists(emb_path) or not os.path.exists(idx_path):
        print("ERROR: embeddings not found. Run precompute_embeddings.py first.")
        sys.exit(1)

    retriever = ICD10Retriever.load(emb_path, idx_path)
    v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, retriever)
    v4 = V4Pipeline(v3, retriever)
    print("V4 pipeline loaded (V3 + LLM).")

    run_ablation = not args.no_ablation

    all_results = {}

    for provider in (["gemini", "ollama"] if args.provider == "both" else [args.provider]):
        for use_rag in [True, False] if run_ablation else [True]:
            label = f"{provider}_{'rag' if use_rag else 'norag'}"
            print(f"\nEvaluating {label}...")

            ai_settings = {
                "gemini_api_key": gems,
                "gemini_model": args.gemini_model,
                "gemini_base_url": args.gemini_base_url if provider == "gemini" else None,
                "ollama_base_url": args.ollama_url,
                "ollama_model": args.ollama_model,
                "provider_priority": "ollama_only" if provider == "ollama" else "gemini_first",
            }

            results = run_evaluation(cases, v4, ai_settings, use_rag)
            hit_metrics = compute_hit_at_k_metrics(cases, results, k_values=[1, 3, 5])
            completeness = compute_batch_completeness(cases, results)

            confs = [r.get("confidence", 0.5) for r in results]
            correct = []
            for case, r in zip(cases, results):
                expected = case.get("expected_diagnoses", [])
                gt = ""
                for e in expected:
                    gt = clean_icd10(e)
                    if gt:
                        break
                preds = r.get("predicted_codes", [])
                top = clean_icd10(preds[0]) if preds else ""
                correct.append(gt == top)

            ece = expected_calibration_error(confs, correct, n_bins=10)

            avg_time = sum(r["execution_time"] for r in results) / len(results)

            all_results[label] = {
                "hit_1": hit_metrics["hit@1"]["rate"] * 100,
                "hit_1_low": hit_metrics["hit@1"]["ci_low"] * 100,
                "hit_1_high": hit_metrics["hit@1"]["ci_high"] * 100,
                "hit_3": hit_metrics["hit@3"]["rate"] * 100,
                "hit_3_low": hit_metrics["hit@3"]["ci_low"] * 100,
                "hit_3_high": hit_metrics["hit@3"]["ci_high"] * 100,
                "completeness": completeness["completeness_mean"],
                "completeness_std": completeness["completeness_std"],
                "ece": ece,
                "avg_time": avg_time,
            }

            print(f"  Hit@1: {all_results[label]['hit_1']:.1f}%")
            print(f"  Hit@3: {all_results[label]['hit_3']:.1f}%")
            print(f"  Completeness: {all_results[label]['completeness']:.1f}%")
            print(f"  Avg Latency: {all_results[label]['avg_time']:.2f}s")
            print(f"  ECE: {all_results[label]['ece']:.3f}")

    output = {
        "n_cases": len(cases),
        "pipeline": "v4",
        "metrics": all_results,
    }
    out_path = os.path.join(base_dir, args.output)
    with open(out_path, "w", encoding="utf-8") as f:
        json.dump(output, f, ensure_ascii=False, indent=2)
    print(f"\nResults saved to {out_path}")


if __name__ == "__main__":
    main()
