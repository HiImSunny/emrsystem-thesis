"""Evaluate V4 pipeline on ViMedical test set (2412 real cases).

Usage:
    python evaluate_v4_full.py --gemini-key "sk-xxx" --gemini-base-url "https://llm.chiasegpu.vn/v1"
    python evaluate_v4_full.py --provider ollama --ollama-model qwen3:8b
    python evaluate_v4_full.py --provider both --gemini-key "sk-xxx" --gemini-base-url "https://llm.chiasegpu.vn/v1"
"""

import os, sys, json, time, argparse, re
sys.path.append(os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.pipeline_v3 import V3Pipeline
from services.pipeline_v4 import V4Pipeline
from evaluation.metrics import compute_hit_at_k_metrics
from evaluation.calibration import expected_calibration_error


def clean_icd10(text: str) -> str:
    if not text:
        return ""
    m = re.search(r'\b([A-Z]\d{2}(?:\.\d)?)\b', text.upper())
    return m.group(1) if m else text.strip().upper()


def load_vimedical_test(path: str) -> list[dict]:
    """Load ViMedical test set and convert to unified case format."""
    import random
    lines = []
    with open(path, "r", encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if line:
                lines.append(json.loads(line))

    cases = []
    for item in lines:
        question = item.get("question", "").strip()
        disease = item.get("disease", "").strip()
        group = item.get("group", "")

        case = {
            "case_id": len(cases) + 1,
            "chief_complaint": question,
            "symptoms": [],
            "vitals": {},
            "history_of_present_illness": "",
            "physical_examination": "",
            "expected_diagnoses": [disease],
            "expected_tests": [],
            "_question": question,
            "_disease": disease,
            "_group": group,
        }
        cases.append(case)

    # Filter to only cases where disease has a parseable ICD-10 code
    valid = []
    for c in cases:
        code = clean_icd10(c["_disease"])
        if code:
            valid.append(c)

    print(f"  Loaded {len(lines)} total, {len(valid)} with parseable ICD-10 codes")
    return valid


def run_evaluation(cases, v4_pipeline, ai_settings, use_prior=True, batch_size=50):
    results = []
    total = len(cases)

    for idx, case in enumerate(cases):
        t0 = time.perf_counter()

        clinical_text = case["_question"]

        try:
            result = v4_pipeline.diagnose(clinical_text, {}, ai_settings)
        except Exception as e:
            result = {"suggested_diagnosis": "", "confidence": 0, "candidates": [],
                      "reasoning": [], "recommended_tests": [], "warnings": []}

        elapsed = time.perf_counter() - t0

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
            "confidence": result.get("confidence", 0.5),
            "candidates": result.get("candidates", []),
            "predicted_codes": predicted_codes,
            "reasoning": result.get("reasoning", []),
            "recommended_tests": result.get("recommended_tests", []),
            "execution_time": elapsed,
        })

        if (idx + 1) % 50 == 0:
            print(f"  Progress: {idx+1}/{total}")

    return results


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--provider", default="both", choices=["gemini", "ollama", "both"])
    parser.add_argument("--gemini-key", default="")
    parser.add_argument("--gemini-model", default="ts/gemini-3.1-flash-lite")
    parser.add_argument("--gemini-base-url", default="https://llm.chiasegpu.vn/v1")
    parser.add_argument("--ollama-url", default="http://localhost:11434")
    parser.add_argument("--ollama-model", default="qwen3:8b")
    parser.add_argument("--output", default="data/evaluation_v4_full.json")
    parser.add_argument("--no-ablation", action="store_true")
    args = parser.parse_args()

    base_dir = os.path.dirname(os.path.abspath(__file__))
    test_path = os.path.join(base_dir, "data", "vimedical_test.jsonl")

    if not os.path.exists(test_path):
        print(f"ERROR: test file not found at {test_path}")
        sys.exit(1)

    cases = load_vimedical_test(test_path)
    print(f"Loaded {len(cases)} test cases.")

    # Init V3 + V4
    emb_path = os.path.join(base_dir, Config.ICD10_EMBEDDINGS_PATH)
    idx_path = os.path.join(base_dir, Config.ICD10_INDEX_PATH)
    if not os.path.exists(emb_path) or not os.path.exists(idx_path):
        print("ERROR: embeddings not found. Run precompute_embeddings.py first.")
        sys.exit(1)

    print("Loading V3 pipeline (ViHealthBERT + ICD-10 retriever)...")
    retriever = ICD10Retriever.load(emb_path, idx_path)
    v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, retriever)
    v4 = V4Pipeline(v3, retriever)
    print("V4 pipeline loaded.")

    gems = args.gemini_key or os.environ.get("GEMINI_API_KEY", "")
    run_ablation = not args.no_ablation
    all_results = {}

    for provider in (["gemini", "ollama"] if args.provider == "both" else [args.provider]):
        for use_prior in [True, False] if run_ablation else [True]:
            label = f"{provider}_{'prior' if use_prior else 'noprior'}"
            print(f"\n{'='*60}")
            print(f"Evaluating {label}...")
            print(f"{'='*60}")

            ai_settings = {
                "gemini_api_key": gems,
                "gemini_model": args.gemini_model,
                "ollama_base_url": args.ollama_url,
                "ollama_model": args.ollama_model,
                "provider_priority": "gemini_first" if provider == "gemini" else "ollama_only",
                "gemini_base_url": args.gemini_base_url if provider == "gemini" else None,
            }

            results = run_evaluation(cases, v4, ai_settings, use_prior)

            hit_metrics = compute_hit_at_k_metrics(cases, results, k_values=[1, 3, 5])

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
                "n_cases": len(cases),
                "hit_1": hit_metrics["hit@1"]["rate"] * 100,
                "hit_1_low": hit_metrics["hit@1"]["ci_low"] * 100,
                "hit_1_high": hit_metrics["hit@1"]["ci_high"] * 100,
                "hit_3": hit_metrics["hit@3"]["rate"] * 100,
                "hit_3_low": hit_metrics["hit@3"]["ci_low"] * 100,
                "hit_3_high": hit_metrics["hit@3"]["ci_high"] * 100,
                "ece": ece,
                "avg_time": avg_time,
            }

            print(f"  Hit@1: {all_results[label]['hit_1']:.1f}% (CI: {all_results[label]['hit_1_low']:.1f}%-{all_results[label]['hit_1_high']:.1f}%)")
            print(f"  Hit@3: {all_results[label]['hit_3']:.1f}%")
            print(f"  ECE: {all_results[label]['ece']:.3f}")
            print(f"  Avg Latency: {all_results[label]['avg_time']:.2f}s")

    output = {
        "n_cases": len(cases),
        "dataset": "vimedical_test",
        "pipeline": "v4",
        "metrics": all_results,
    }
    out_path = os.path.join(base_dir, args.output)
    with open(out_path, "w", encoding="utf-8") as f:
        json.dump(output, f, ensure_ascii=False, indent=2)
    print(f"\nResults saved to {out_path}")


if __name__ == "__main__":
    main()
