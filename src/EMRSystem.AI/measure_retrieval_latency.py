"""Measure retrieval latency with 3-component breakdown (t_embed, t_search, t_fetch).

Both Gemini and Ollama pipelines share the SAME ICD10Retriever (ViHealthBERT + NumPy).
This script measures the shared retrieval stage and confirms component-level timing.

Usage:
    python measure_retrieval_latency.py
    python measure_retrieval_latency.py --limit 10   # quick test
"""

from __future__ import annotations

import json
import sys
import time
import argparse
import io
from pathlib import Path

import numpy as np

if sys.stdout.encoding != "utf-8":
    sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", errors="replace")
if sys.stderr.encoding != "utf-8":
    sys.stderr = io.TextIOWrapper(sys.stderr.buffer, encoding="utf-8", errors="replace")

BASE_DIR = Path(__file__).resolve().parent
sys.path.insert(0, str(BASE_DIR))

from dotenv import load_dotenv
load_dotenv()

from services.icd10_retriever import ICD10Retriever
from services.rag_engine import RAGEngine


def load_test_cases(path: str) -> list[dict]:
    with open(path, "r", encoding="utf-8") as f:
        return json.load(f)


def measure_retrieval(
    retriever: ICD10Retriever,
    rag_engine: RAGEngine,
    case: dict,
) -> dict:
    """Measure t_embed, t_search, t_fetch for a single case.

    Returns dict with timings in seconds.
    """
    patient_data = {
        "chief_complaint": case.get("chief_complaint", ""),
        "symptoms": case.get("symptoms", []),
        "history_of_present_illness": case.get("history_of_present_illness", ""),
        "physical_examination": case.get("physical_examination", ""),
        "clinical_notes": "",
    }

    # Build search query (same as rag_engine.build_rag_context)
    search_query = patient_data["chief_complaint"]
    if patient_data["symptoms"]:
        search_query += " " + " ".join(patient_data["symptoms"])
    if patient_data.get("clinical_notes"):
        search_query += " " + patient_data["clinical_notes"]

    # ---- Measurement: t_embed ----
    t0 = time.perf_counter()
    query_embedding = retriever.encode(search_query)
    t1 = time.perf_counter()

    # ---- Measurement: t_search ----
    similarities = np.dot(retriever.embeddings, query_embedding)
    t2 = time.perf_counter()

    # ---- Measurement: t_fetch ----
    top_k = 5
    top_indices = np.argsort(similarities)[::-1][:top_k]
    results = []
    for idx in top_indices:
        entry = retriever.catalog_entries[idx]
        results.append({
            "icd10_code": entry["icd10_code"],
            "disease_name_vi": entry["disease_name_vi"],
            "similarity": float(similarities[idx]),
        })
    t3 = time.perf_counter()

    # Also measure guidelines retrieval (keyword matching)
    t_g0 = time.perf_counter()
    guideline_results = rag_engine.retrieve_guidelines(
        patient_data["symptoms"],
        patient_data["chief_complaint"],
    )
    t_g1 = time.perf_counter()

    return {
        "case_id": case.get("case_id", ""),
        "t_embed": t1 - t0,
        "t_search": t2 - t1,
        "t_fetch": t3 - t2,
        "t_retrieval_icd10": t3 - t0,
        "t_guidelines": t_g1 - t_g0,
        "t_retrieval_total": (t3 - t0) + (t_g1 - t_g0),
    }


def format_row(label: str, mean: float, std: float, unit: str = "ms") -> str:
    if unit == "ms":
        return f"{label:<22} {mean*1000:>8.3f} ± {std*1000:>7.3f} ms"
    return f"{label:<22} {mean:>8.5f} ± {std:>7.5f} s"


def print_pipeline_table(
    pipeline_name: str,
    measurements: list[dict],
    note: str = "",
):
    """Print a formatted latency breakdown table for one pipeline."""
    n = len(measurements)
    t_embed = [m["t_embed"] for m in measurements]
    t_search = [m["t_search"] for m in measurements]
    t_fetch = [m["t_fetch"] for m in measurements]
    t_retrieval_icd10 = [m["t_retrieval_icd10"] for m in measurements]
    t_guidelines = [m["t_guidelines"] for m in measurements]
    t_retrieval_total = [m["t_retrieval_total"] for m in measurements]

    p50 = np.percentile(t_retrieval_total, 50)
    p95 = np.percentile(t_retrieval_total, 95)
    p99 = np.percentile(t_retrieval_total, 99)

    print(f"\n{'=' * 65}")
    print(f"  {pipeline_name}")
    if note:
        print(f"  {note}")
    print(f"{'=' * 65}")
    print(f"  n = {n} cases")
    print()
    print(f"  {'Component':<22} {'Mean':>15} {'Std':>16}")
    print(f"  {'-' * 22} {'-' * 14} {'-' * 16}")
    print(f"  {format_row('t_embed (encode query)', np.mean(t_embed), np.std(t_embed))}")
    print(f"  {format_row('t_search (ANN dot)', np.mean(t_search), np.std(t_search))}")
    print(f"  {format_row('t_fetch (deserialize)', np.mean(t_fetch), np.std(t_fetch))}")
    print(f"  {'-' * 22} {'-' * 14} {'-' * 16}")
    print(f"  {format_row('t_retrieval ICD-10', np.mean(t_retrieval_icd10), np.std(t_retrieval_icd10))}")
    print(f"  {format_row('t_guidelines (keyword)', np.mean(t_guidelines), np.std(t_guidelines))}")
    print(f"  {'=' * 22} {'=' * 14} {'=' * 16}")
    print(f"  {format_row('t_retrieval TOTAL', np.mean(t_retrieval_total), np.std(t_retrieval_total))}")
    print()
    print(f"  t_retrieval percentiles:")
    print(f"    P50   = {p50*1000:>8.3f} ms")
    print(f"    P95   = {p95*1000:>8.3f} ms")
    print(f"    P99   = {p99*1000:>8.3f} ms")


def main():
    parser = argparse.ArgumentParser(
        description="Measure retrieval latency components for ICD-10/EMR paper"
    )
    parser.add_argument("--limit", type=int, default=None,
                        help="Limit test cases (default: all 300)")
    parser.add_argument("--output", type=str, default=None,
                        help="Output JSON path")
    args = parser.parse_args()

    # Load test cases
    cases_path = BASE_DIR / "data" / "test_cases_300.json"
    cases = load_test_cases(str(cases_path))
    if args.limit:
        cases = cases[:args.limit]
    print(f"Loaded {len(cases)} test cases from {cases_path}")

    # Load retriever
    retriever = ICD10Retriever.load(
        str(BASE_DIR / "data" / "icd10_embeddings.npy"),
        str(BASE_DIR / "data" / "icd10_index.json"),
    )
    rag_engine = RAGEngine(
        retriever,
        str(BASE_DIR / "data" / "medical_guidelines.json"),
    )
    print(f"Retriever loaded: {retriever.is_loaded}")
    print(f"  Embedding model: {retriever.model_name}")
    print(f"  Device:          {retriever.device}")
    print(f"  Embedding dim:   {retriever.embeddings.shape[1]}")
    print(f"  Catalog size:    {len(retriever.catalog_entries)}")
    print(f"  Guidelines:      {len(rag_engine.guidelines)}")

    # ---- Warm-up: 3 passes to prime GPU/cache ----
    print("\nWarming up (3 passes)...")
    for _ in range(3):
        _ = measure_retrieval(retriever, rag_engine, cases[0])

    # ---- Measure all cases ----
    print(f"Measuring {len(cases)} cases...")
    all_measurements = []
    for i, case in enumerate(cases):
        m = measure_retrieval(retriever, rag_engine, case)
        all_measurements.append(m)
        if (i + 1) % 50 == 0 or i == len(cases) - 1:
            sys.stdout.write(f"\r  [{i+1}/{len(cases)}] done")
            sys.stdout.flush()
    print()

    # ---- Architectural note ----
    print(f"\n{'=' * 65}")
    print("  ARCHITECTURAL NOTE")
    print(f"{'=' * 65}")
    print("  Gemini pipeline and Ollama pipeline share the SAME")
    print("  ICD10Retriever instance (ViHealthBERT + NumPy dot-product).")
    print("  The LLM (Gemini API vs Ollama local) is the only difference.")
    print("  Therefore: t_embed, t_search, t_fetch are IDENTICAL for both.")
    print()
    print("  Embedding model:  demdecuong/vihealthbert-base-syllable (local HF)")
    print("  Vector DB:        NumPy in-memory dot-product (no FAISS/ChromaDB)")
    print("  Index dimensions: 12219 x 768 (float32)")
    print("  Encoder device:   GPU (CUDA) if available, else CPU")

    # ---- Print Gemini pipeline table ----
    print_pipeline_table(
        "PIPELINE: Gemini + RAG (shared retriever)",
        all_measurements,
        note="LLM: gemini-3.1-flash-lite (Google Cloud API, US-Central)",
    )

    # ---- Print Ollama pipeline table (same data, different label) ----
    print_pipeline_table(
        "PIPELINE: Ollama Qwen + RAG (shared retriever)",
        all_measurements,
        note="LLM: qwen2.5:3b-instruct (local RTX 3060 GPU)",
    )

    # ---- Comparison table for paper ----
    t_total = [m["t_retrieval_total"] for m in all_measurements]
    t_icd10 = [m["t_retrieval_icd10"] for m in all_measurements]
    t_gl = [m["t_guidelines"] for m in all_measurements]

    print(f"\n{'=' * 65}")
    print("  SUMMARY FOR PAPER TABLE")
    print(f"{'=' * 65}")
    print(f"  Metric                         Gemini RAG    Ollama RAG")
    print(f"  {'-' * 55}")
    print(f"  {'t_embed (mean±std ms)':<30} {np.mean([m['t_embed'] for m in all_measurements])*1000:>7.2f} ± {np.std([m['t_embed'] for m in all_measurements])*1000:.2f}  (same)")
    print(f"  {'t_search (mean±std ms)':<30} {np.mean(t_search_i := [m['t_search'] for m in all_measurements])*1000:>7.2f} ± {np.std(t_search_i)*1000:.2f}  (same)")
    print(f"  {'t_fetch (mean±std ms)':<30} {np.mean([m['t_fetch'] for m in all_measurements])*1000:>7.2f} ± {np.std([m['t_fetch'] for m in all_measurements])*1000:.2f}  (same)")
    print(f"  {'t_retrieval_total (mean±std)':<30} {np.mean(t_total)*1000:>7.2f} ± {np.std(t_total)*1000:.2f} ms (same)")
    print(f"  {'P50':<30} {np.percentile(t_total, 50)*1000:>8.2f} ms  (same)")
    print(f"  {'P95':<30} {np.percentile(t_total, 95)*1000:>8.2f} ms  (same)")
    print(f"  {'P99':<30} {np.percentile(t_total, 99)*1000:>8.2f} ms  (same)")

    print(f"\n  Note: Both pipelines use identical retriever. Values shown are the same.")
    print(f"  The LLM inference latency differs (not measured here; see evaluate_real.py).")
    print(f"  Previous reported '0.11s' conflated retrieval + prompt processing overhead.")
    print(f"  The actual pure retrieval latency is shown above (t_retrieval_total).")

    # Save
    output_path = args.output or str(BASE_DIR / "data" / "retrieval_latency_breakdown.json")
    output_data = {
        "n_cases": len(all_measurements),
        "retriever_info": {
            "model": retriever.model_name,
            "device": str(retriever.device),
            "dim": int(retriever.embeddings.shape[1]),
            "catalog_size": len(retriever.catalog_entries),
            "note": "Same retriever shared by both Gemini and Ollama pipelines",
        },
        "aggregate": {
            "t_embed_mean_ms": float(np.mean([m["t_embed"] for m in all_measurements]) * 1000),
            "t_embed_std_ms": float(np.std([m["t_embed"] for m in all_measurements]) * 1000),
            "t_search_mean_ms": float(np.mean([m["t_search"] for m in all_measurements]) * 1000),
            "t_search_std_ms": float(np.std([m["t_search"] for m in all_measurements]) * 1000),
            "t_fetch_mean_ms": float(np.mean([m["t_fetch"] for m in all_measurements]) * 1000),
            "t_fetch_std_ms": float(np.std([m["t_fetch"] for m in all_measurements]) * 1000),
            "t_retrieval_icd10_mean_ms": float(np.mean(t_icd10) * 1000),
            "t_retrieval_icd10_std_ms": float(np.std(t_icd10) * 1000),
            "t_guidelines_mean_ms": float(np.mean(t_gl) * 1000),
            "t_guidelines_std_ms": float(np.std(t_gl) * 1000),
            "t_retrieval_total_mean_ms": float(np.mean(t_total) * 1000),
            "t_retrieval_total_std_ms": float(np.std(t_total) * 1000),
            "t_retrieval_total_p50_ms": float(np.percentile(t_total, 50) * 1000),
            "t_retrieval_total_p95_ms": float(np.percentile(t_total, 95) * 1000),
            "t_retrieval_total_p99_ms": float(np.percentile(t_total, 99) * 1000),
        },
        "per_case": all_measurements,
    }
    with open(output_path, "w", encoding="utf-8") as f:
        json.dump(output_data, f, ensure_ascii=False, indent=2)
    print(f"\nSaved to {output_path}")


if __name__ == "__main__":
    main()
