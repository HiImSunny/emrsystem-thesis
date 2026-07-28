"""Test chatbot response quality — Gemini-only, thesis-report ready.

Dataset: hungsvdut2k2/vietnamese-medical-chat-data (46.5K VN medical chats, HuggingFace)
Provider: Gemini (gemini_only, no Ollama fallback)
Compare:  rag_llm (standard)  vs  rag_vihealthbert_llm (ViHealthBERT analysis)

Usage:
    python scripts/test_chatbot_pipelines.py --count 30
    GEMINI_API_KEY="xxx" python scripts/test_chatbot_pipelines.py --count 50

Output:
    results/chatbot_comparison_YYYYMMDD_HHMMSS.json     # Side-by-side QA
    results/chatbot_comparison_YYYYMMDD_HHMMSS.csv      # Report-ready table
    results/chatbot_comparison_YYYYMMDD_HHMMSS.md       # Report-ready markdown
"""

import argparse
import csv
import json
import logging
import os
import re
import sys
import time
from pathlib import Path
from typing import Any

import requests

if sys.platform == "win32":
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")

logging.basicConfig(level=logging.INFO, format="%(asctime)s [%(levelname)s] %(message)s")
logger = logging.getLogger(__name__)

AI_SERVICE_URL = os.environ.get("AI_SERVICE_URL", "http://localhost:5000")
OUTPUT_DIR = Path(__file__).resolve().parent.parent / "results"


def load_dataset(sample_size: int, max_scan: int = 300) -> list[dict[str, Any]]:
    """Load VN medical chat data from HuggingFace, extract clean test questions."""
    from datasets import load_dataset

    logger.info("Loading hungsvdut2k2/vietnamese-medical-chat-data from HuggingFace...")
    ds = load_dataset("hungsvdut2k2/vietnamese-medical-chat-data", split="train", streaming=True)

    questions: list[dict[str, Any]] = []
    seen: set[str] = set()

    for idx, row in enumerate(ds):
        if len(questions) >= sample_size or idx >= max_scan:
            break

        conv = row.get("conversation", [])
        if not conv or len(conv) < 2:
            continue

        text = conv[0].get("content", "").strip()
        if not text or len(text) < 15 or len(text) > 600:
            continue
        if text in seen:
            continue
        seen.add(text)

        questions.append({
            "id": f"Q{len(questions)+1:02d}",
            "question_vi": text,
            "source_dataset": "hungsvdut2k2/vietnamese-medical-chat-data",
            "source_idx": idx,
        })

    logger.info(f"Selected {len(questions)} questions from HuggingFace dataset")
    return questions


def load_local_dataset(sample_size: int) -> list[dict[str, Any]]:
    """Fallback: load from project's eval_dataset_100.json if HuggingFace unavailable."""
    local_path = OUTPUT_DIR.parent / "docs" / "evaluation" / "eval_dataset_100.json"
    if not local_path.exists():
        logger.error("No dataset available (HuggingFace offline + no local eval dataset)")
        return []

    with open(local_path, "r", encoding="utf-8") as f:
        data = json.load(f)

    items = data if isinstance(data, list) else data.get("items", data.get("questions", []))
    items = items[:sample_size]

    questions = []
    for i, item in enumerate(items):
        questions.append({
            "id": f"Q{i+1:02d}",
            "question_vi": item.get("question_vi", item.get("question", "")),
            "source_dataset": "eval_dataset_100.json (local)",
            "source_idx": i,
        })

    logger.info(f"Selected {len(questions)} questions from local eval_dataset_100.json")
    return questions


def test_pipeline(
    questions: list[dict[str, Any]],
    pipeline: str,
    gemini_key: str,
    gemini_model: str,
    gemini_base_url: str,
    api_url: str,
) -> list[dict[str, Any]]:
    """Run all questions through a pipeline using Gemini only."""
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


def compute_metrics(results: list[dict[str, Any]], pipeline: str) -> dict[str, Any]:
    """Compute aggregate metrics for report."""
    ok = [r for r in results if r.get("success")]
    if not ok:
        return {
            "pipeline": pipeline,
            "total_count": len(results),
            "success_count": 0,
            "success_rate": 0.0,
            "avg_time_ms": 0.0,
            "min_time_ms": 0.0,
            "max_time_ms": 0.0,
            "avg_response_length": 0.0,
            "contains_medical_terms_pct": 0.0,
            "contains_disclaimer_pct": 0.0,
        }

    times = [r["inference_time_ms"] for r in ok]
    lengths = [r.get("response_length", 0) for r in ok if r.get("response_length")]

    # Count responses containing medical keywords
    med_terms = re.compile(
        r"bệnh|triệu chứng|điều trị|chẩn đoán|thuốc|liều|bác sĩ|bệnh nhân|"
        r"khám|lâm sàng|phác đồ|kháng sinh|ICD|mã bệnh",
        re.IGNORECASE,
    )

    with_medical = sum(1 for r in ok if med_terms.search(r.get("response", "")))
    with_disclaimer = sum(1 for r in ok if "tham khảo" in r.get("response", "").lower())

    return {
        "pipeline": pipeline,
        "total_count": len(results),
        "success_count": len(ok),
        "success_rate": round(len(ok) / len(results) * 100, 1),
        "avg_time_ms": round(sum(times) / len(times), 1),
        "min_time_ms": round(min(times), 1),
        "max_time_ms": round(max(times), 1),
        "avg_response_length": round(sum(lengths) / len(lengths), 1) if lengths else 0,
        "contains_medical_terms_pct": round(with_medical / len(ok) * 100, 1),
        "contains_disclaimer_pct": round(with_disclaimer / len(ok) * 100, 1),
    }


def export_to_emini_xlsx(results: list[dict[str, Any]], filepath: Path):
    """Export results to standard E-Mini xlsx format.

    Columns: question, contexts, answer, ground_truth
    """
    import openpyxl

    wb = openpyxl.Workbook()
    ws = wb.active
    ws.title = "Evaluation"

    # Standard columns expected by E-Mini / RAGAS
    headers = ["question", "contexts", "answer", "ground_truth"]
    ws.append(headers)

    for r in results:
        if not r.get("success"):
            continue

        question = r.get("question_vi", "")
        answer = r.get("response", "")
        ground_truth = r.get("expected_focus", "")

        # Build contexts list
        contexts_list = []

        # Extract from rag_context (standard pipeline)
        if r.get("rag_context"):
            contexts_list = [c.strip() for c in r["rag_context"].split("\n") if c.strip()]

        # Extract from analysis (ViHealthBERT pipeline)
        elif r.get("analysis"):
            analysis = r["analysis"]

            # Clinical group
            if analysis.get("clinical_group"):
                contexts_list.append(
                    f"Nhóm lâm sàng: {analysis['clinical_group']} "
                    f"(Độ tin cậy: {analysis.get('group_confidence', 0):.4f})"
                )

            # ICD candidates
            icds = []
            for c in analysis.get("icd_candidates", []):
                icds.append(f"{c['icd10_code']} (Độ tương đồng: {c['similarity']:.4f})")
            if icds:
                contexts_list.append("Mã ICD-10 gợi ý: " + ", ".join(icds))

            # RAG matches
            rag_icds = []
            for c in analysis.get("rag_icd_matches", []):
                rag_icds.append(
                    f"{c['icd10_code']} - {c['disease_name_vi']} ({c['similarity']:.4f})"
                )
            if rag_icds:
                contexts_list.append("Mã ICD-10 liên quan (RAG): " + ", ".join(rag_icds))

            # RAG guidelines
            for g in analysis.get("rag_guidelines", []):
                guideline_text = (
                    f"Hướng dẫn lâm sàng cho {g['disease']} ({g['icd10']}): "
                    f"Tiêu chuẩn chẩn đoán: {g['diagnosis_criteria']}. "
                    f"Nguyên tắc điều trị: {g['treatment_principles']}."
                )
                contexts_list.append(guideline_text)

        # Fallback if no context found
        if not contexts_list:
            contexts_list = ["Không có ngữ cảnh bổ sung"]

        # Serialize as JSON array to match RAGAS expectation
        contexts_json = json.dumps(contexts_list, ensure_ascii=False)

        ws.append([question, contexts_json, answer, ground_truth])

    wb.save(filepath)
    logger.info(f"Saved E-Mini xlsx export to {filepath}")


def save_results(
    questions: list[dict[str, Any]],
    ra: list[dict[str, Any]],
    rb: list[dict[str, Any]],
    output_dir: Path,
):
    """Save JSON, CSV, and Markdown report."""
    output_dir.mkdir(parents=True, exist_ok=True)
    ts = time.strftime("%Y%m%d_%H%M%S")

    # --- JSON: raw side-by-side ---
    comparison = []
    for q, a, b in zip(questions, ra, rb):
        comparison.append({
            "id": q["id"],
            "question_vi": q["question_vi"],
            "rag_llm_response": a.get("response", ""),
            "rag_llm_time_ms": a.get("inference_time_ms", 0),
            "rag_llm_provider": a.get("provider_used", ""),
            "rag_llm_len": a.get("response_length", 0),
            "vihealthbert_response": b.get("response", ""),
            "vihealthbert_time_ms": b.get("inference_time_ms", 0),
            "vihealthbert_provider": b.get("provider_used", ""),
            "vihealthbert_analysis_ms": b.get("analysis_inference_ms"),
            "vihealthbert_len": b.get("response_length", 0),
        })

    json_path = output_dir / f"chatbot_comparison_{ts}.json"
    with open(json_path, "w", encoding="utf-8") as f:
        json.dump(comparison, f, ensure_ascii=False, indent=2)
    logger.info(f"Saved JSON: {json_path}")

    # --- Excel: export for E-Mini Framework evaluation ---
    xlsx_a_path = output_dir / f"emini_eval_rag_llm_{ts}.xlsx"
    xlsx_b_path = output_dir / f"emini_eval_rag_vihealthbert_llm_{ts}.xlsx"
    export_to_emini_xlsx(ra, xlsx_a_path)
    export_to_emini_xlsx(rb, xlsx_b_path)

    # --- CSV: metrics only (report-ready) ---
    csv_path = output_dir / f"chatbot_comparison_{ts}.csv"
    with open(csv_path, "w", newline="", encoding="utf-8-sig") as f:
        writer = csv.writer(f)
        writer.writerow([
            "ID", "Câu hỏi",
            "TG RAG+LLM (ms)", "TG ViHealthBERT (ms)",
            "Độ dài RAG+LLM", "Độ dài ViHealthBERT",
        ])
        for row in comparison:
            writer.writerow([
                row["id"], row["question_vi"],
                row["rag_llm_time_ms"], row["vihealthbert_time_ms"],
                row["rag_llm_len"], row["vihealthbert_len"],
            ])
    logger.info(f"Saved CSV: {csv_path}")

    # --- Metrics ---
    m_a = compute_metrics(ra, "rag_llm")
    m_b = compute_metrics(rb, "rag_vihealthbert_llm")

    # --- Markdown report ---
    md_path = output_dir / f"chatbot_comparison_{ts}.md"
    lines = [
        "# Kết quả Đánh giá Chatbot AI - So sánh Pipeline",
        "",
        f"**Ngày:** {time.strftime('%d/%m/%Y %H:%M')}",
        f"**Dataset:** hungsvdut2k2/vietnamese-medical-chat-data (HuggingFace)",
        f"**Provider:** Gemini (gemini-3.1-flash-lite, gemini_only)",
        f"**Số câu hỏi:** {len(questions)}",
        "",
        "## Bảng So sánh",
        "",
        "| Chỉ số | RAG + LLM (Tiêu chuẩn) | RAG + ViHealthBERT + LLM (Mới) |",
        "|--------|------------------------|-------------------------------|",
        f"| Tỉ lệ thành công | {m_a['success_rate']}% | {m_b['success_rate']}% |",
        f"| Thời gian TB (ms) | {m_a['avg_time_ms']} | {m_b['avg_time_ms']} |",
        f"| Thời gian nhanh nhất (ms) | {m_a['min_time_ms']} | {m_b['min_time_ms']} |",
        f"| Thời gian chậm nhất (ms) | {m_a['max_time_ms']} | {m_b['max_time_ms']} |",
        f"| Độ dài TB phản hồi (ký tự) | {m_a['avg_response_length']} | {m_b['avg_response_length']} |",
        f"| Chứa thuật ngữ y khoa | {m_a['contains_medical_terms_pct']}% | {m_b['contains_medical_terms_pct']}% |",
        f"| Chứa disclaimer | {m_a['contains_disclaimer_pct']}% | {m_b['contains_disclaimer_pct']}% |",
        "",
        "## Câu hỏi Mẫu & Phản hồi",
        "",
    ]

    for row in comparison[:5]:
        lines.append(f"### {row['id']}: {row['question_vi'][:100]}")
        lines.append("")
        lines.append(f"**RAG + LLM:** {row['rag_llm_response'][:500]}")
        lines.append("")
        lines.append(f"**ViHealthBERT + LLM:** {row['vihealthbert_response'][:500]}")
        lines.append("")
        lines.append("---")
        lines.append("")

    md_text = "\n".join(lines)
    with open(md_path, "w", encoding="utf-8") as f:
        f.write(md_text)
    logger.info(f"Saved Markdown report: {md_path}")

    # --- Console summary ---
    print("\n" + "=" * 65)
    print("  KẾT QUẢ ĐÁNH GIÁ CHATBOT — Gemini only")
    print("=" * 65)
    print(f"  Dataset:    hungsvdut2k2/vietnamese-medical-chat-data")
    print(f"  Số câu hỏi: {len(questions)}")
    print("-" * 65)
    print(f"  {'Chỉ số':<35} {'RAG+LLM':>12} {'ViHealthBERT':>15}")
    print(f"  {'Tỉ lệ thành công':<35} {m_a['success_rate']:>11}% {m_b['success_rate']:>14}%")
    print(f"  {'Thời gian trung bình (ms)':<35} {m_a['avg_time_ms']:>11.1f} {m_b['avg_time_ms']:>14.1f}")
    print(f"  {'Độ dài TB phản hồi (ký tự)':<35} {m_a['avg_response_length']:>11.0f} {m_b['avg_response_length']:>14.0f}")
    print(f"  {'Chứa thuật ngữ y khoa':<35} {m_a['contains_medical_terms_pct']:>10}% {m_b['contains_medical_terms_pct']:>13}%")
    print(f"  {'Chứa disclaimer':<35} {m_a['contains_disclaimer_pct']:>10}% {m_b['contains_disclaimer_pct']:>13}%")
    print("=" * 65)
    print(f"\n  JSON:  {json_path}")
    print(f"  CSV:   {csv_path}")
    print(f"  Báo cáo: {md_path}")
    print(f"  E-Mini xlsx (RAG+LLM): {xlsx_a_path}")
    print(f"  E-Mini xlsx (ViHealthBERT): {xlsx_b_path}\n")
    print(f"  👉 Bạn có thể tải trực tiếp 2 file .xlsx trên lên giao diện E-Mini Framework")
    print(f"     để tính toán tự động BLEU, ROUGE, Cosine Similarity và các chỉ số RAGAS.\n")


def main():
    parser = argparse.ArgumentParser(description="Test chatbot pipelines for thesis report")
    parser.add_argument("--count", type=int, default=30, help="Number of test questions (default: 30)")
    parser.add_argument("--api-url", default=AI_SERVICE_URL, help="Flask AI service URL")
    parser.add_argument("--gemini-key", default=os.environ.get("GEMINI_API_KEY", ""),
                        help="Gemini API key (or set GEMINI_API_KEY env)")
    parser.add_argument("--gemini-model", default=os.environ.get("GEMINI_MODEL", "gemini/gemini-3.1-flash-lite"),
                        help="Gemini model ID")
    parser.add_argument("--gemini-base-url", default=os.environ.get("GEMINI_BASE_URL", ""),
                        help="OpenAI-compatible proxy URL (e.g. http://localhost:20128/v1)")
    parser.add_argument("--dry-run", action="store_true", help="Only download dataset, don't call API")
    args = parser.parse_args()

    if not args.gemini_key and not args.dry_run:
        logger.error("GEMINI_API_KEY not set. Use --gemini-key or set environment variable.")
        logger.error("Or use --dry-run to only preview the dataset.")
        sys.exit(1)

    print("=" * 65)
    print("  EMR System — Chatbot Pipeline Evaluation")
    print(f"  Provider: Gemini (gemini_only)")
    print(f"  Questions: {args.count}")
    print("=" * 65)

    # Load dataset
    logger.info("STEP 1: Loading dataset...")
    try:
        questions = load_dataset(args.count)
    except Exception as e:
        logger.warning(f"HuggingFace load failed: {e}")
        logger.info("Falling back to local eval_dataset_100.json...")
        questions = load_local_dataset(args.count)

    if not questions:
        logger.error("No questions loaded. Aborting.")
        return

    args.count = len(questions)
    logger.info(f"Loaded {len(questions)} questions")

    if args.dry_run:
        print("\n=== DRY RUN — Dataset Preview ===\n")
        for q in questions:
            print(f"  [{q['id']}] {q['question_vi'][:120]}")
        print(f"\n  Total: {len(questions)} questions ready for testing.")
        print(f"  Run without --dry-run to execute the full test.\n")
        return

    # Check API
    logger.info("STEP 2: Checking AI service...")
    try:
        r = requests.get(f"{args.api_url}/health", timeout=5)
        h = r.json()
        logger.info(f"  Status: {h.get('status')}")
    except Exception:
        logger.warning("  AI service not reachable — continuing anyway")

    # Test both pipelines
    logger.info(f"STEP 3: Testing rag_llm (standard) — {len(questions)} questions...")
    results_a = test_pipeline(questions, "rag_llm", args.gemini_key, args.gemini_model, args.gemini_base_url, args.api_url)

    logger.info(f"STEP 4: Testing rag_vihealthbert_llm (new) — {len(questions)} questions...")
    results_b = test_pipeline(questions, "rag_vihealthbert_llm", args.gemini_key, args.gemini_model, args.gemini_base_url, args.api_url)

    # Save
    logger.info("STEP 5: Computing metrics & saving...")
    save_results(questions, results_a, results_b, OUTPUT_DIR)


if __name__ == "__main__":
    main()
