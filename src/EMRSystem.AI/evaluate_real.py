"""Real benchmark: calls Gemini/Ollama APIs directly — no simulation, no faking.

Usage:
    python evaluate_real.py --provider gemini           # Gemini only
    python evaluate_real.py --provider ollama           # Ollama only
    python evaluate_real.py --provider both             # both (default)
    python evaluate_real.py --no-rag                    # No-RAG ablation
    python evaluate_real.py --provider ollama --no-rag
"""

from __future__ import annotations

import json
import os
import sys
import time
import argparse
from pathlib import Path

import numpy as np

BASE_DIR = Path(__file__).resolve().parent
sys.path.insert(0, str(BASE_DIR))

from dotenv import load_dotenv
load_dotenv()

from evaluation.metrics import (
    compute_hit_at_k_metrics,
    compute_batch_completeness,
    extract_icd10_3char,
    hit_at_k,
)
from evaluation.calibration import expected_calibration_error


GEMINI_API_KEY = os.getenv("GEMINI_API_KEY", "")
OLLAMA_BASE_URL = os.getenv("OLLAMA_BASE_URL", "http://localhost:11434")
OLLAMA_MODEL = os.getenv("OLLAMA_MODEL", "qwen3:8b")
GEMINI_MODEL = os.getenv("GEMINI_MODEL", "gemini-3.1-flash-lite")


# ---------------------------------------------------------------------------
# Direct API clients (no simulation)
# ---------------------------------------------------------------------------

class RealGeminiClient:
    def __init__(self, api_key: str, model: str = GEMINI_MODEL,
                 temperature: float = 0.2, top_p: float = 0.95):
        self.api_key = api_key
        self.model = model
        self.temperature = temperature
        self.top_p = top_p

    def generate(self, prompt: str, system_instruction: str | None = None) -> str:
        import requests

        url = (f"https://generativelanguage.googleapis.com/v1beta/models/"
               f"{self.model}:generateContent?key={self.api_key}")
        payload = {
            "contents": [{"parts": [{"text": prompt}]}],
            "generationConfig": {
                "temperature": self.temperature,
                "topP": self.top_p,
                "responseMimeType": "application/json",
            },
        }
        if system_instruction:
            payload["systemInstruction"] = {"parts": [{"text": system_instruction}]}

        resp = requests.post(url, json=payload, timeout=60)
        if resp.status_code != 200:
            raise RuntimeError(f"Gemini API error {resp.status_code}: {resp.text}")

        candidates = resp.json().get("candidates", [])
        if not candidates:
            raise RuntimeError("Gemini: empty candidates")
        text = candidates[0]["content"]["parts"][0]["text"].strip()
        return _clean_json(text)


class RealOllamaClient:
    def __init__(self, base_url: str = OLLAMA_BASE_URL,
                 model: str = OLLAMA_MODEL,
                 temperature: float = 0.2, seed: int = 42):
        self.base_url = base_url.rstrip("/")
        self.model = model
        self.temperature = temperature
        self.seed = seed

    def generate(self, prompt: str, system_instruction: str | None = None) -> str:
        import requests

        full_prompt = prompt
        if system_instruction:
            full_prompt = f"System Instruction:\n{system_instruction}\n\nUser Prompt:\n{prompt}"

        payload = {
            "model": self.model,
            "prompt": full_prompt,
            "stream": False,
            "format": "json",
            "options": {
                "temperature": self.temperature,
                "seed": self.seed,
            },
        }
        resp = requests.post(f"{self.base_url}/api/generate",
                             json=payload, timeout=120)
        if resp.status_code != 200:
            raise RuntimeError(f"Ollama API error {resp.status_code}: {resp.text}")

        text = resp.json().get("response", "").strip()
        return _clean_json(text)


def _clean_json(text: str) -> str:
    text = text.strip()
    if text.startswith("```"):
        lines = text.split("\n")
        if lines[0].startswith("```"):
            lines = lines[1:]
        if lines and lines[-1].strip() == "```":
            lines = lines[:-1]
        text = "\n".join(lines).strip()
    return text


# ---------------------------------------------------------------------------
# Evaluation engine
# ---------------------------------------------------------------------------

def load_test_cases(path: str) -> list[dict]:
    with open(path, "r", encoding="utf-8") as f:
        return json.load(f)


def build_patient_data(case: dict) -> dict:
    return {
        "chief_complaint": case.get("chief_complaint", ""),
        "symptoms": case.get("symptoms", []),
        "history_of_present_illness": case.get("history_of_present_illness", ""),
        "physical_examination": case.get("physical_examination", ""),
        "clinical_notes": "",
        "age": 45,
        "gender": "Nam",
        "medical_history": "",
        "allergies": "",
        "vitals": case.get("vitals", {}),
    }


def run_provider(
    provider: str,
    use_rag: bool,
    cases: list[dict],
    rag_engine: RAGEngine | None = None,
    limit: int | None = None,
) -> dict:
    results = []
    errors = []
    latencies = []

    if provider == "gemini":
        if not GEMINI_API_KEY:
            print("  SKIP: GEMINI_API_KEY not set")
            return {"skip": True, "reason": "GEMINI_API_KEY not set"}
        client = RealGeminiClient(GEMINI_API_KEY)
        provider_label = "Gemini"
    elif provider == "ollama":
        client = RealOllamaClient(OLLAMA_BASE_URL, OLLAMA_MODEL)
        provider_label = "Ollama"
    else:
        raise ValueError(f"Unknown provider: {provider}")

    selected = cases[:limit] if limit else cases
    n = len(selected)
    print(f"\n  Running {provider_label} {'+RAG' if use_rag else ' No-RAG'} "
          f"on {n} cases...")

    for i, case in enumerate(selected):
        patient_data = build_patient_data(case)

        if use_rag and rag_engine is not None:
            rag_context = rag_engine.build_rag_context(
                symptoms=patient_data["symptoms"],
                chief_complaint=patient_data["chief_complaint"],
                clinical_notes=patient_data.get("clinical_notes", ""),
            )
        else:
            rag_context = "Không sử dụng phác đồ điều trị và tra cứu danh mục."

        system_instruction = (
            "Bạn là một Trợ lý Bác sĩ Lâm sàng AI chuyên nghiệp tại Việt Nam. "
            "Nhiệm vụ của bạn là phân tích thông tin bệnh án lâm sàng của bệnh nhân, "
            "sử dụng tài liệu hướng dẫn phác đồ điều trị được cung cấp (RAG) và kiến thức y khoa của mình, "
            "để đưa ra gợi ý chẩn đoán ban đầu chuẩn xác, biện luận lâm sàng chi tiết, đề xuất cận lâm sàng "
            "và tóm tắt bệnh án.\n\n"
            "QUY TẮC QUAN TRỌNG:\n"
            "1. Luôn phản hồi bằng tiếng Việt y khoa chuẩn xác, trang trọng.\n"
            "2. Luôn đính kèm cảnh báo: 'Kết quả chỉ mang tính tham khảo, không thay thế chẩn đoán của bác sĩ'.\n"
            "3. Bạn phải xuất ra kết quả ở định dạng JSON duy nhất khớp CHÍNH XÁC với cấu trúc được định nghĩa bên dưới. "
            "Không viết thêm bất kỳ lời dẫn hay giải thích nào ngoài khối JSON đó."
        )

        age = patient_data.get("age", "Chưa rõ")
        gender = patient_data.get("gender", "Chưa rõ")
        chief_complaint = patient_data.get("chief_complaint", "")
        hpi = patient_data.get("history_of_present_illness", "")
        pe = patient_data.get("physical_examination", "")
        clinical_notes = patient_data.get("clinical_notes", "")
        symptoms = patient_data.get("symptoms", [])
        vitals = patient_data.get("vitals", {})

        prompt = f"""
THÔNG TIN LÂM SÀNG CỦA BỆNH NHÂN:
- Tuổi: {age} | Giới tính: {gender}
- Lý do vào viện (Chief Complaint): {chief_complaint}
- Bệnh sử (History of Present Illness - HPI): {hpi}
- Khám thực thể (Physical Examination): {pe}
- Ghi chú lâm sàng khác: {clinical_notes}
- Triệu chứng ghi nhận: {', '.join(symptoms) if symptoms else 'Không có ghi chú cụ thể'}
- Sinh hiệu (Vital Signs):
  + Nhiệt độ: {vitals.get('temperature', 'Chưa đo')}°C
  + Huyết áp: {vitals.get('blood_pressure', 'Chưa đo')} mmHg
  + Nhịp tim: {vitals.get('heart_rate', 'Chưa đo')} lần/phút
  + Nhịp thở: {vitals.get('respiratory_rate', 'Chưa đo')} lần/phút
  + SpO2: {vitals.get('spo2', 'Chưa đo')}%

TÀI LIỆU THAM KHẢO Y KHOA & TRA CỨU ICD-10 (RAG CONTEXT):
{rag_context}

YÊU CẦU ĐẦU RA (JSON FORMAT):
Bạn phải trả về một đối tượng JSON có các thuộc tính sau:
{{
  "suggested_diagnosis": "Tên chẩn đoán sơ bộ bằng tiếng Việt kèm mã ICD-10 trong ngoặc đơn",
  "confidence": 0.85,
  "candidates": [
    {{"icd10_code": "A90", "disease_name": "Sốt xuất huyết Dengue", "confidence": 0.85, "source": "RAG"}}
  ],
  "reasoning": ["Dẫn chứng 1"],
  "recommended_tests": ["Xét nghiệm 1"],
  "clinical_summary": "Tóm tắt ngắn gọn bệnh án",
  "warnings": ["Cảnh báo"]
}}
"""

        time.sleep(4.5)
        t0 = time.perf_counter()
        try:
            raw = client.generate(prompt, system_instruction)
            parsed = json.loads(raw)
            elapsed = time.perf_counter() - t0
            latencies.append(elapsed)

            result = {
                "case_id": case.get("case_id", i),
                "suggested_diagnosis": parsed.get("suggested_diagnosis", ""),
                "confidence": parsed.get("confidence", 0.0),
                "candidates": parsed.get("candidates", []),
                "recommended_tests": parsed.get("recommended_tests", []),
                "reasoning": parsed.get("reasoning", []),
                "clinical_summary": parsed.get("clinical_summary", ""),
                "warnings": parsed.get("warnings", []),
                "provider_used": provider,
                "rag_applied": use_rag,
                "latency_s": round(elapsed, 3),
            }
            results.append(result)

            sys.stdout.write(f"\r  [{i+1}/{n}] OK  "
                             f"{parsed.get('suggested_diagnosis','')[:60]:<60}  "
                             f"{elapsed:.2f}s")
            sys.stdout.flush()

        except Exception as e:
            elapsed = time.perf_counter() - t0
            errors.append({"case_id": case.get("case_id", i), "error": str(e)})
            sys.stdout.write(f"\r  [{i+1}/{n}] ERR {str(e)[:60]:<60}  {elapsed:.2f}s")
            sys.stdout.flush()

    print()

    # --- Compute metrics ---
    metrics = {"provider": provider_label, "rag": use_rag, "n": len(results)}

    if results:
        hit_metrics = compute_hit_at_k_metrics(selected, results, k_values=[1, 3])
        for k, v in hit_metrics.items():
            metrics[k] = v

        confidences = [r.get("confidence", 0.0) for r in results]
        gt_codes = []
        for case, result in zip(selected, results):
            expected_list = case.get("expected_diagnoses", [])
            gt_code = None
            for exp in expected_list:
                gt_code = extract_icd10_3char(exp)
                if gt_code:
                    break
            if not gt_code and expected_list:
                gt_code = expected_list[0]
            gt_codes.append(gt_code)

        correct = []
        for case, result in zip(selected, results):
            predicted_list = result.get("predicted_codes", [])
            if not predicted_list:
                ai_primary = result.get("suggested_diagnosis", "")
                ai_candidates = [c.get("icd10_code", "")
                                 for c in result.get("candidates", [])]
                all_sug = []
                if ai_primary:
                    all_sug.append(ai_primary)
                for c in ai_candidates:
                    if c and c not in all_sug:
                        all_sug.append(c)
                predicted_list = all_sug

            gt_code = gt_codes[len(correct)] if len(correct) < len(gt_codes) else None
            from evaluation.metrics import hit_at_k
            correct.append(hit_at_k(predicted_list, gt_code, 1) if gt_code else False)

        metrics["ece"] = round(expected_calibration_error(confidences, correct), 4)

        comp = compute_batch_completeness(selected, results)
        metrics["completeness"] = comp

        if latencies:
            metrics["latency"] = {
                "mean_s": round(float(np.mean(latencies)), 3),
                "median_s": round(float(np.median(latencies)), 3),
                "std_s": round(float(np.std(latencies)), 3),
            }

    metrics["errors"] = len(errors)
    metrics["error_details"] = errors[:5]

    return metrics


# ---------------------------------------------------------------------------
# Main
# ---------------------------------------------------------------------------

def main():
    parser = argparse.ArgumentParser(description="Real AI benchmark (no simulation)")
    parser.add_argument("--provider", choices=["gemini", "ollama", "both"],
                        default="both")
    parser.add_argument("--no-rag", action="store_true",
                        help="Run No-RAG ablation")
    parser.add_argument("--limit", type=int, default=None,
                        help="Limit number of test cases")
    parser.add_argument("--output", default=None,
                        help="Output JSON path (default: auto)")
    args = parser.parse_args()

    cases = load_test_cases(str(BASE_DIR / "data" / "test_cases_300.json"))
    print(f"Loaded {len(cases)} test cases")

    rag_engine = None
    if not args.no_rag:
        try:
            from services.icd10_retriever import ICD10Retriever
            from services.rag_engine import RAGEngine
            from config import Config
            retriever = ICD10Retriever.load(
                str(BASE_DIR / "data" / "icd10_embeddings.npy"),
                str(BASE_DIR / "data" / "icd10_index.json"),
            )
            rag_engine = RAGEngine(retriever, str(BASE_DIR / "data" / "medical_guidelines.json"))
            print(f"RAG engine ready: {len(rag_engine.guidelines)} guidelines, "
                  f"retriever loaded={retriever.is_loaded}")
        except Exception as e:
            print(f"RAG init failed (continuing without RAG): {e}")

    all_results = []
    providers = ["gemini", "ollama"] if args.provider == "both" else [args.provider]
    rag_modes = [False] if args.no_rag else [True, False]

    for provider in providers:
        for use_rag in rag_modes:
            label = f"{provider}_{'rag' if use_rag else 'norag'}"
            print(f"\n{'='*60}")
            print(f"  {label}")
            print(f"{'='*60}")

            metrics = run_provider(provider, use_rag, cases, rag_engine,
                                   limit=args.limit)
            all_results.append(metrics)

            if not metrics.get("skip"):
                print(f"\n  --- {label} RESULTS ---")
                for k, v in metrics.items():
                    if k == "error_details":
                        continue
                    print(f"    {k}: {json.dumps(v, ensure_ascii=False, indent=2)}")

    # Summary table
    print(f"\n\n{'='*70}")
    print(f"  FINAL SUMMARY")
    print(f"{'='*70}")
    header = f"{'Config':<30} {'Hit@1':>10} {'Hit@3':>10} {'ECE':>8} {'Comp':>8} {'Lat':>8} {'Err':>5}"
    print(header)
    print("-" * 80)
    for m in all_results:
        if m.get("skip"):
            continue
        h1 = m.get("hit@1", {}).get("rate", 0)
        h3 = m.get("hit@3", {}).get("rate", 0)
        ece = m.get("ece", 0)
        comp = m.get("completeness", {}).get("completeness_mean", 0)
        lat = m.get("latency", {}).get("mean_s", 0)
        err = m.get("errors", 0)
        label = f"{m['provider']} {'+RAG' if m['rag'] else 'No-RAG'}"
        print(f"{label:<30} {h1*100:>8.1f}% {h3*100:>8.1f}% "
              f"{ece:>8.4f} {comp:>7.1f}% {lat*1000:>7.0f}ms {err:>5}")

    # Save
    output = args.output or str(BASE_DIR / "data" / "evaluation_results_real.json")
    with open(output, "w", encoding="utf-8") as f:
        json.dump(all_results, f, ensure_ascii=False, indent=2)
    print(f"\nResults saved to {output}")


if __name__ == "__main__":
    main()
