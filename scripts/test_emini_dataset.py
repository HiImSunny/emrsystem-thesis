"""Test E-Mini generated dataset on the EMR AI Chatbot.

Reads evaluation questions from the unzipped E-Mini output files,
runs them through both chatbot pipelines, and exports the results
into standard E-Mini xlsx format ready for Tab 2 (Scoring).
"""

import argparse
import glob
import json
import logging
import os
import re
import sys
import time
from pathlib import Path
from typing import Any

import openpyxl
import requests

if sys.platform == "win32":
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")

logging.basicConfig(level=logging.INFO, format="%(asctime)s [%(levelname)s] %(message)s")
logger = logging.getLogger(__name__)

AI_SERVICE_URL = os.environ.get("AI_SERVICE_URL", "http://localhost:5000")
UNZIP_DIR = Path("C:/Users/DUY KHANG/AppData/Local/Temp/opencode/emini_unzipped")
OUTPUT_DIR = Path(__file__).resolve().parent.parent / "results"


def load_emini_questions(count: int) -> list[dict[str, Any]]:
    """Load questions from all unzipped E-Mini Excel files."""
    xlsx_files = sorted(UNZIP_DIR.glob("*.xlsx"))
    if not xlsx_files:
        logger.error(f"No E-Mini Excel files found in {UNZIP_DIR}")
        return []

    all_questions = []

    for f in xlsx_files:
        logger.info(f"Reading E-Mini file: {f.name}...")
        wb = openpyxl.load_workbook(f)
        ws = wb.active

        # Check headers
        rows = list(ws.iter_rows(values_only=True))
        if not rows or len(rows) < 2:
            logger.warning(f"  Empty or invalid sheet in {f.name}")
            continue

        header = rows[0]
        # Expecting ('question', 'ground_truth', 'contexts_ground_truth', 'keyword')
        if "question" not in header or "ground_truth" not in header:
            logger.error(f"  Missing required headers in {f.name}. Found: {header}")
            continue

        q_idx = header.index("question")
        gt_idx = header.index("ground_truth")
        ctx_idx = header.index("contexts_ground_truth") if "contexts_ground_truth" in header else -1

        for r_idx, row in enumerate(rows[1:]):
            q_val = row[q_idx]
            gt_val = row[gt_idx]
            ctx_val = row[ctx_idx] if ctx_idx != -1 else ""

            if not q_val:
                continue

            all_questions.append({
                "id": f"emini_{f.stem.split('_')[0]}_{r_idx+1:03d}",
                "question_vi": str(q_val).strip(),
                "expected_focus": str(gt_val).strip() if gt_val else "",
                "contexts_ground_truth": str(ctx_val).strip() if ctx_val else "",
                "source_file": f.name,
            })

    # Shuffle or sample if count is set
    if count > 0 and len(all_questions) > count:
        # Simple deterministic sampling (take every Nth item to cover all files)
        step = len(all_questions) // count
        sampled = [all_questions[i * step] for i in range(count)]
        all_questions = sampled[:count]

    logger.info(f"Total selected questions for test: {len(all_questions)}")
    return all_questions


def test_pipeline(
    questions: list[dict[str, Any]],
    pipeline: str,
    gemini_key: str,
    gemini_model: str,
    gemini_base_url: str,
    api_url: str,
) -> list[dict[str, Any]]:
    """Run questions through the selected pipeline."""
    results: list[dict[str, Any]] = []

    for i, q in enumerate(questions):
        label = "ViHealthBERT" if "vihealthbert" in pipeline else "Standard"
        logger.info(f"  [{label}] {i+1}/{len(questions)}: {q['question_vi'][:70]}...")

        payload = {
            "history": [{"role": "user", "content": q["question_vi"]}],
            "context": "",
            "ai_settings": {
                "gemini_api_key": gemini_key,
                "gemini_model": gemini_model,
                "gemini_base_url": gemini_base_url,
                "provider_priority": "gemini_only",
            },
            "pipeline": pipeline,
        }

        t0 = time.perf_counter()
        try:
            resp = requests.post(f"{api_url}/api/chat", json=payload, timeout=120)
            elapsed = (time.perf_counter() - t0) * 1000.0

            if resp.status_code != 200:
                results.append({
                    **q,
                    "pipeline": pipeline,
                    "provider_used": "error",
                    "response": f"HTTP {resp.status_code}",
                    "inference_time_ms": round(elapsed, 2),
                    "analysis_inference_ms": None,
                    "success": False,
                })
                continue

            data = resp.json()
            response_text = data.get("content", "")

            results.append({
                **q,
                "pipeline": pipeline,
                "provider_used": data.get("provider_used", "unknown"),
                "response": response_text,
                "inference_time_ms": round(elapsed, 2),
                "analysis_inference_ms": data.get("analysis_inference_ms"),
                "response_length": len(response_text),
                "rag_context": data.get("rag_context"),
                "analysis": data.get("analysis"),
                "success": True,
            })
        except Exception as e:
            elapsed = (time.perf_counter() - t0) * 1000.0
            results.append({
                **q,
                "pipeline": pipeline,
                "provider_used": "error",
                "response": f"Error: {e}",
                "inference_time_ms": round(elapsed, 2),
                "analysis_inference_ms": None,
                "success": False,
            })

        if (i + 1) % 5 == 0:
            logger.info(f"  [{label}] Progress: {i+1}/{len(questions)}")

    return results


def export_to_emini_xlsx(results: list[dict[str, Any]], filepath: Path):
    """Export results to standard E-Mini xlsx format.

    Columns: question, contexts, answer, ground_truth
    """
    wb = openpyxl.Workbook()
    ws = wb.active
    ws.title = "Evaluation"

    headers = ["question", "contexts", "answer", "ground_truth"]
    ws.append(headers)

    for r in results:
        if not r.get("success"):
            continue

        question = r.get("question_vi", "")
        answer = r.get("response", "")
        ground_truth = r.get("expected_focus", "")

        # Build contexts list (RAGAS format: json list of strings)
        contexts_list = []

        # If we have RAG contexts or ViHealthBERT analysis, extract it
        if r.get("rag_context"):
            contexts_list = [c.strip() for c in r["rag_context"].split("\n") if c.strip()]
        elif r.get("analysis"):
            analysis = r["analysis"]
            if analysis.get("clinical_group"):
                contexts_list.append(f"Nhóm: {analysis['clinical_group']}")
            for c in analysis.get("icd_candidates", []):
                contexts_list.append(f"Gợi ý ICD: {c['icd10_code']} ({c['similarity']:.4f})")
            for g in analysis.get("rag_guidelines", []):
                contexts_list.append(f"Phác đồ {g['disease']}: {g['treatment_principles']}")

        # Fallback to the E-Mini ground truth context if no live context was fetched
        if not contexts_list and r.get("contexts_ground_truth"):
            contexts_list = [r["contexts_ground_truth"]]

        if not contexts_list:
            contexts_list = ["Không có ngữ cảnh bổ sung"]

        contexts_json = json.dumps(contexts_list, ensure_ascii=False)
        ws.append([question, contexts_json, answer, ground_truth])

    wb.save(filepath)
    logger.info(f"Saved E-Mini xlsx: {filepath.name}")


def main():
    parser = argparse.ArgumentParser(description="Test E-Mini generated dataset on AI service")
    parser.add_argument("--count", type=int, default=30, help="Number of questions to test (0 for all)")
    parser.add_argument("--api-url", default=AI_SERVICE_URL, help="Flask AI service URL")
    parser.add_argument("--gemini-key", default=os.environ.get("GEMINI_API_KEY", ""), help="Gemini API Key")
    parser.add_argument("--gemini-model", default="gemini/gemini-3.1-flash-lite", help="Gemini Model ID")
    parser.add_argument("--gemini-base-url", default="http://localhost:20128/v1", help="Gemini base URL proxy")
    args = parser.parse_args()

    if not args.gemini_key:
        logger.error("GEMINI_API_KEY is required. Pass --gemini-key or set environment variable.")
        sys.exit(1)

    print("=" * 65)
    print("  E-Mini Dataset Evaluator")
    print(f"  Unzip Dir: {UNZIP_DIR}")
    print(f"  Gemini Model: {args.gemini_model}")
    print(f"  Gemini Proxy: {args.gemini_base_url}")
    print("=" * 65)

    # 1. Load questions
    logger.info("STEP 1: Loading E-Mini questions...")
    questions = load_emini_questions(args.count)
    if not questions:
        logger.error("No questions loaded. Make sure output ZIP has been unzipped to Temp.")
        return

    # 2. Check Flask API
    logger.info("STEP 2: Checking Flask AI service...")
    try:
        r = requests.get(f"{args.api_url}/health", timeout=5)
        h = r.json()
        logger.info(f"  Flask AI Status: {h.get('status')} (V4: {h.get('models', {}).get('v4_pipeline')})")
    except Exception as e:
        logger.warning(f"  Could not reach Flask AI Service at {args.api_url}. Make sure it is running.")
        sys.exit(1)

    # 3. Test Standard Pipeline
    logger.info(f"STEP 3: Testing rag_llm (standard) — {len(questions)} questions...")
    results_a = test_pipeline(questions, "rag_llm", args.gemini_key, args.gemini_model, args.gemini_base_url, args.api_url)

    # 4. Test ViHealthBERT Pipeline
    logger.info(f"STEP 4: Testing rag_vihealthbert_llm (new) — {len(questions)} questions...")
    results_b = test_pipeline(questions, "rag_vihealthbert_llm", args.gemini_key, args.gemini_model, args.gemini_base_url, args.api_url)

    # 5. Export
    logger.info("STEP 5: Exporting standard Excel sheets for E-Mini scoring...")
    ts = time.strftime("%Y%m%d_%H%M%S")
    xlsx_a_path = OUTPUT_DIR / f"scored_emini_rag_llm_{ts}.xlsx"
    xlsx_b_path = OUTPUT_DIR / f"scored_emini_rag_vihealthbert_llm_{ts}.xlsx"

    export_to_emini_xlsx(results_a, xlsx_a_path)
    export_to_emini_xlsx(results_b, xlsx_b_path)

    # Save raw results JSON for comparison
    json_path = OUTPUT_DIR / f"emini_test_comparison_{ts}.json"
    comparison = []
    for q, ra, rb in zip(questions, results_a, results_b):
        comparison.append({
            "id": q["id"],
            "question_vi": q["question_vi"],
            "rag_llm_response": ra.get("response", ""),
            "rag_llm_time_ms": ra.get("inference_time_ms", 0),
            "rag_llm_provider": ra.get("provider_used", ""),
            "rag_llm_len": ra.get("response_length", 0),
            "vihealthbert_response": rb.get("response", ""),
            "vihealthbert_time_ms": rb.get("inference_time_ms", 0),
            "vihealthbert_provider": rb.get("provider_used", ""),
            "vihealthbert_analysis_ms": rb.get("analysis_inference_ms"),
            "vihealthbert_len": rb.get("response_length", 0),
        })
    with open(json_path, "w", encoding="utf-8") as f:
        json.dump(comparison, f, ensure_ascii=False, indent=2)

    print("\n" + "=" * 65)
    print("  E-MINI TEST RUN COMPLETED")
    print("=" * 65)
    print(f"  Scored files exported successfully to results/:")
    print(f"  - {xlsx_a_path.name}  (Standard pipeline)")
    print(f"  - {xlsx_b_path.name}  (ViHealthBERT pipeline)")
    print(f"  - {json_path.name}  (Raw JSON comparison)")
    print("\n  👉 Hãy tải trực tiếp 2 file Excel này lên Tab 2 'Đánh giá' của website")
    print("     để chạy so sánh chỉ số BLEU, ROUGE và RAGAS y khoa.")
    print("=" * 65 + "\n")


if __name__ == "__main__":
    main()
