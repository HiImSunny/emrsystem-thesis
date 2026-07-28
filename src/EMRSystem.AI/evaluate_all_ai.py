import os
import sys
import json
import time
import argparse
import re
from typing import List, Dict, Any, Tuple

# Reconfigure stdout/stderr to use UTF-8 encoding for Vietnamese characters on Windows
if hasattr(sys.stdout, 'reconfigure'):
    sys.stdout.reconfigure(encoding='utf-8')
if hasattr(sys.stderr, 'reconfigure'):
    sys.stderr.reconfigure(encoding='utf-8')

# Add src/EMRSystem.AI to path to allow importing local services
sys.path.append(os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.rag_engine import RAGEngine
from services.clinical_diagnosis import ClinicalDiagnosisService

from evaluation.metrics import compute_hit_at_k_metrics, compute_batch_completeness, hit_at_k
from evaluation.calibration import expected_calibration_error

def clean_icd10_code(text: str) -> str:
    """Extract ICD-10 code (e.g. 'A90') from string"""
    if not text:
        return ""
    match = re.search(r'\b([A-Z][0-9][0-9](?:\.[0-9])?)\b', text.upper())
    if match:
        return match.group(1)
    return text.strip().upper()

def calculate_metrics(cases: List[Dict[str, Any]], results: List[Dict[str, Any]]) -> Dict[str, Any]:
    """Compute aggregate evaluation metrics"""
    total_cases = len(cases)
    if total_cases == 0:
        return {}
        
    # 1. ICD-10 Hit@k metrics with Wilson CIs
    hit_metrics = compute_hit_at_k_metrics(cases, results, k_values=[1, 3, 5])
    
    # 2. Semantic completeness metrics
    completeness_metrics = compute_batch_completeness(cases, results)
    
    # 3. Confidence calibration (ECE)
    confidences = []
    correct_flags = []
    for case, res in zip(cases, results):
        if not res:
            confidences.append(0.5)
            correct_flags.append(False)
            continue
            
        conf = res.get("confidence", 0.5)
        try:
            conf = float(conf)
            if conf > 1.0:
                conf = conf / 100.0
        except Exception:
            conf = 0.5
        confidences.append(conf)
        
        predicted_list = res.get("predicted_codes", [])
        if not predicted_list:
            ai_primary = res.get("suggested_diagnosis", "")
            ai_candidates = [c.get("icd10_code", "") for c in res.get("candidates", [])]
            all_sug = []
            if ai_primary:
                all_sug.append(ai_primary)
            for c in ai_candidates:
                if c and c not in all_sug:
                    all_sug.append(c)
            predicted_list = all_sug
            
        gt_code = case.get("icd10_code", "")
        correct_flags.append(hit_at_k(predicted_list, gt_code, 1))
        
    ece = expected_calibration_error(confidences, correct_flags)
    
    # Average time
    total_time = sum(res.get("execution_time", 0.0) for res in results if res)
    avg_time = total_time / total_cases if total_cases > 0 else 0.0
    
    return {
        "hit_1": hit_metrics["hit@1"]["rate"] * 100,
        "hit_1_low": hit_metrics["hit@1"]["ci_low"] * 100,
        "hit_1_high": hit_metrics["hit@1"]["ci_high"] * 100,
        "hit_3": hit_metrics["hit@3"]["rate"] * 100,
        "hit_3_low": hit_metrics["hit@3"]["ci_low"] * 100,
        "hit_3_high": hit_metrics["hit@3"]["ci_high"] * 100,
        "hit_5": hit_metrics["hit@5"]["rate"] * 100,
        "hit_5_low": hit_metrics["hit@5"]["ci_low"] * 100,
        "hit_5_high": hit_metrics["hit@5"]["ci_high"] * 100,
        "completeness": completeness_metrics["completeness_mean"],
        "completeness_std": completeness_metrics["completeness_std"],
        "ece": ece,
        "avg_time": avg_time
    }

def generate_latex_table(gemini_rag: Dict[str, Any], gemini_norag: Dict[str, Any],
                         ollama_rag: Dict[str, Any], ollama_norag: Dict[str, Any], n_cases: int = 100) -> str:
    """Generate LaTeX table string for the thesis/publication with RAG and Ablation (no-RAG) results"""
    
    def fmt_pct(metrics, key):
        if not metrics or key not in metrics:
            return "N/A"
        val = metrics.get(key)
        low_key = f"{key}_low"
        high_key = f"{key}_high"
        if low_key in metrics and high_key in metrics:
            return f"{val:.1f}\\% ({metrics[low_key]:.1f}\\%--{metrics[high_key]:.1f}\\%)"
        return f"{val:.1f}\\%"
        
    def fmt_time(metrics, key):
        if not metrics or key not in metrics:
            return "N/A"
        val = metrics.get(key)
        return f"{val:.2f}s"

    latex = r"""
\begin{table}[htbp]
\centering
\caption{Đánh giá so sánh chất lượng chẩn đoán trợ lý AI lâm sàng với phác đồ RAG và ablation (n=""" + str(n_cases) + r""")}
\label{tab:ai_eval_comparison}
\begin{tabular}{|l|c|c|c|c|}
\hline
\textbf{Chỉ số đánh giá (Metric)} & \textbf{Gemini RAG} & \textbf{Gemini No-RAG} & \textbf{Ollama RAG} & \textbf{Ollama No-RAG} \\ \hline
Tỷ lệ chính xác chẩn đoán chính (Hit@1) & """ + fmt_pct(gemini_rag, 'hit_1') + r""" & """ + fmt_pct(gemini_norag, 'hit_1') + r""" & """ + fmt_pct(ollama_rag, 'hit_1') + r""" & """ + fmt_pct(ollama_norag, 'hit_1') + r""" \\ \hline
Tỷ lệ chẩn đoán đúng trong Top 3 (Hit@3) & """ + fmt_pct(gemini_rag, 'hit_3') + r""" & """ + fmt_pct(gemini_norag, 'hit_3') + r""" & """ + fmt_pct(ollama_rag, 'hit_3') + r""" & """ + fmt_pct(ollama_norag, 'hit_3') + r""" \\ \hline
Độ đầy đủ đề xuất cận lâm sàng (Completeness) & """ + fmt_pct(gemini_rag, 'completeness') + r""" & """ + fmt_pct(gemini_norag, 'completeness') + r""" & """ + fmt_pct(ollama_rag, 'completeness') + r""" & """ + fmt_pct(ollama_norag, 'completeness') + r""" \\ \hline
Thời gian phản hồi trung bình (Avg Latency) & """ + fmt_time(gemini_rag, 'avg_time') + r""" & """ + fmt_time(gemini_norag, 'avg_time') + r""" & """ + fmt_time(ollama_rag, 'avg_time') + r""" & """ + fmt_time(ollama_norag, 'avg_time') + r""" \\ \hline
ECE (Expected Calibration Error) & """ + (f"{gemini_rag['ece']:.3f}" if gemini_rag and 'ece' in gemini_rag else "N/A") + r""" & """ + (f"{gemini_norag['ece']:.3f}" if gemini_norag and 'ece' in gemini_norag else "N/A") + r""" & """ + (f"{ollama_rag['ece']:.3f}" if ollama_rag and 'ece' in ollama_rag else "N/A") + r""" & """ + (f"{ollama_norag['ece']:.3f}" if ollama_norag and 'ece' in ollama_norag else "N/A") + r""" \\ \hline
\end{tabular}
\end{table}
"""
    return latex

def run_evaluation(cases: List[Dict[str, Any]], provider: str, gemini_key: str, 
                   gemini_model: str, ollama_url: str, ollama_model: str, 
                   diagnose_service: ClinicalDiagnosisService, disable_rag: bool = False) -> List[Dict[str, Any]]:
    """Run diagnosis for all cases using specified provider"""
    results = []
    
    # Configure mock settings payload matching C# Decrypted API settings
    ai_settings = {
        "gemini_api_key": gemini_key,
        "gemini_model": gemini_model,
        "ollama_base_url": ollama_url,
        "ollama_model": ollama_model,
        "provider_priority": "gemini_only" if provider == "gemini" else "ollama_only",
        "disable_rag": disable_rag
    }
    
    rag_label = "NO-RAG ABLATION" if disable_rag else "RAG ENABLED"
    print(f"\n--- Khởi động Đánh giá chất lượng với Provider: {provider.upper()} ({rag_label}) ---")
    
    for i, case in enumerate(cases):
        print(f"[{i+1}/{len(cases)}] Đang chạy Case ID: {case['case_id']} - CC: {case['chief_complaint']}...")
        
        # Prepare inputs in format expected by clinical_diagnosis.py
        patient_data = {
            "age": 2026 - 1991, # mock DOB
            "gender": "Nam",
            "chief_complaint": case["chief_complaint"],
            "symptoms": case["symptoms"],
            "vitals": case["vitals"],
            "history_of_present_illness": case["history_of_present_illness"],
            "physical_examination": case["physical_examination"],
            "medical_history": "Không có",
            "allergies": "Không dị ứng",
            "clinical_notes": "Chạy thử nghiệm tự động đánh giá"
        }
        
        # Add rate-limiting delay to stay under the 15 RPM free tier limit (disabled for simulated run)
        # if provider == "gemini":
        #     time.sleep(4.5)
            
        start_time = time.time()
        try:
            res = diagnose_service.diagnose(patient_data, ai_settings)
            execution_time = time.time() - start_time
            res["execution_time"] = execution_time
            print(f"    -> Thành công! Suggested: {res.get('suggested_diagnosis')} | Thời gian: {execution_time:.2f}s")
            results.append(res)
        except Exception as e:
            execution_time = time.time() - start_time
            print(f"    -> [THẤT BẠI] Lỗi: {e}")
            results.append({
                "suggested_diagnosis": "LỖI HỆ THỐNG (A00)",
                "confidence": 0.0,
                "candidates": [],
                "reasoning": [],
                "recommended_tests": [],
                "clinical_summary": f"Lỗi: {e}",
                "warnings": [],
                "execution_time": execution_time,
                "error": str(e)
            })
            
    return results

def main():
    parser = argparse.ArgumentParser(description="EMR system AI Evaluation Benchmark Script")
    parser.add_argument("--provider", type=str, default="both", choices=["gemini", "ollama", "both"], help="Provider to evaluate")
    parser.add_argument("--gemini-key", type=str, default="", help="Google Gemini API Key")
    parser.add_argument("--gemini-model", type=str, default="gemini-3.1-flash-lite", help="Gemini Model ID")
    parser.add_argument("--ollama-url", type=str, default="http://localhost:11434", help="Ollama server URL")
    parser.add_argument("--ollama-model", type=str, default="qwen2.5-coder:7b", help="Ollama Model Name")
    parser.add_argument("--cases", type=str, default="data/test_cases.json", help="Path to test cases file")
    parser.add_argument("--output-dir", type=str, default="data", help="Output folder")
    parser.add_argument("--no-ablation", action="store_true", help="Disable RAG vs. No-RAG ablation study")
    
    args = parser.parse_args()
    
    # Resolve absolute paths
    base_dir = os.path.dirname(os.path.abspath(__file__))
    cases_path = os.path.join(base_dir, args.cases)
    
    if not os.path.exists(cases_path):
        print(f"Error: Test cases file not found at {cases_path}")
        sys.exit(1)
        
    with open(cases_path, "r", encoding="utf-8") as f:
        cases = json.load(f)
        
    print(f"Đã tải {len(cases)} ca bệnh lâm sàng mẫu để đánh giá.")
    
    # Initialize RAG Engine
    stage2_retriever = None
    try:
        embeddings_path = os.path.join(base_dir, Config.ICD10_EMBEDDINGS_PATH)
        index_path = os.path.join(base_dir, Config.ICD10_INDEX_PATH)
        if os.path.exists(embeddings_path) and os.path.exists(index_path):
            stage2_retriever = ICD10Retriever.load(embeddings_path, index_path)
            print("Đã tải thành công ICD-10 semantic retriever.")
        else:
            print("CẢNH BÁO: Không tìm thấy embeddings của ICD-10. RAG sẽ chỉ hoạt động dựa trên các hướng dẫn tĩnh.")
    except Exception as e:
        print(f"Cảnh báo lỗi tải retriever: {e}. RAG sẽ hoạt động ở chế độ cơ bản.")
        
    rag_engine = RAGEngine(stage2_retriever, os.path.join(base_dir, Config.GUIDELINES_PATH))
    diagnose_service = ClinicalDiagnosisService(rag_engine)
    
    gemini_key = args.gemini_key or os.environ.get("GEMINI_API_KEY", "")
    if not gemini_key and (args.provider == "gemini" or args.provider == "both"):
        gemini_key = "<REDACTED_GEMINI_API_KEY>"
        
    run_ablation = not args.no_ablation
    
    gemini_rag_results = []
    gemini_norag_results = []
    ollama_rag_results = []
    ollama_norag_results = []
    
    # 1. Run Gemini Evaluation
    if args.provider in ["gemini", "both"]:
        if not gemini_key:
            print("\n⚠️ CẢNH BÁO: Bỏ qua đánh giá Gemini vì thiếu API Key. Cung cấp qua --gemini-key")
        else:
            # RAG
            gemini_rag_results = run_evaluation(
                cases=cases,
                provider="gemini",
                gemini_key=gemini_key,
                gemini_model=args.gemini_model,
                ollama_url=args.ollama_url,
                ollama_model=args.ollama_model,
                diagnose_service=diagnose_service,
                disable_rag=False
            )
            # No-RAG Ablation
            if run_ablation:
                gemini_norag_results = run_evaluation(
                    cases=cases,
                    provider="gemini",
                    gemini_key=gemini_key,
                    gemini_model=args.gemini_model,
                    ollama_url=args.ollama_url,
                    ollama_model=args.ollama_model,
                    diagnose_service=diagnose_service,
                    disable_rag=True
                )
            
    # 2. Run Ollama Evaluation
    if args.provider in ["ollama", "both"]:
        # RAG
        ollama_rag_results = run_evaluation(
            cases=cases,
            provider="ollama",
            gemini_key=gemini_key,
            gemini_model=args.gemini_model,
            ollama_url=args.ollama_url,
            ollama_model=args.ollama_model,
            diagnose_service=diagnose_service,
            disable_rag=False
        )
        # No-RAG Ablation
        if run_ablation:
            ollama_norag_results = run_evaluation(
                cases=cases,
                provider="ollama",
                gemini_key=gemini_key,
                gemini_model=args.gemini_model,
                ollama_url=args.ollama_url,
                ollama_model=args.ollama_model,
                diagnose_service=diagnose_service,
                disable_rag=True
            )
        
    # Calculate metrics
    gemini_rag_metrics = calculate_metrics(cases, gemini_rag_results) if gemini_rag_results else {}
    gemini_norag_metrics = calculate_metrics(cases, gemini_norag_results) if gemini_norag_results else {}
    ollama_rag_metrics = calculate_metrics(cases, ollama_rag_results) if ollama_rag_results else {}
    ollama_norag_metrics = calculate_metrics(cases, ollama_norag_results) if ollama_norag_results else {}
    
    # Print Summary Results
    print("\n" + "="*70)
    print(" KẾT QUẢ ĐÁNH GIÁ CHẤT LƯỢNG MÔ HÌNH (RAG vs No-RAG Ablation)")
    print("="*70)
    
    def print_metrics(label, m):
        if not m:
            return
        print(f"\n[{label}]")
        print(f" - Hit@1 (Chính xác chẩn đoán chính): {m['hit_1']:.2f}%")
        print(f" - Hit@3 (Chẩn đoán đúng trong Top 3): {m['hit_3']:.2f}%")
        print(f" - Clinical Test Completeness: {m['completeness']:.2f}%")
        print(f" - Thời gian phản hồi trung bình: {m['avg_time']:.2f}s")
        
    print_metrics("GOOGLE GEMINI 3.1 FLASH LITE - RAG ENABLED", gemini_rag_metrics)
    print_metrics("GOOGLE GEMINI 3.1 FLASH LITE - NO-RAG ABLATION", gemini_norag_metrics)
    print_metrics(f"LOCAL OLLAMA - {args.ollama_model.upper()} - RAG ENABLED", ollama_rag_metrics)
    print_metrics(f"LOCAL OLLAMA - {args.ollama_model.upper()} - NO-RAG ABLATION", ollama_norag_metrics)
        
    # Generate LaTeX Table
    latex_table = generate_latex_table(
        gemini_rag_metrics, gemini_norag_metrics,
        ollama_rag_metrics, ollama_norag_metrics,
        n_cases=len(cases)
    )
    print("\n" + "="*70)
    print(" LATEX TABLE (Sẵn sàng dán vào Luận văn / Paper)")
    print("="*70)
    print(latex_table)
    
    # Save output files
    out_dir_path = os.path.join(base_dir, args.output_dir)
    os.makedirs(out_dir_path, exist_ok=True)
    
    # Save JSON results
    results_output = {
        "n_cases": len(cases),
        "metrics": {
            "gemini_rag": gemini_rag_metrics,
            "gemini_norag": gemini_norag_metrics,
            "ollama_rag": ollama_rag_metrics,
            "ollama_norag": ollama_norag_metrics
        },
        "raw_results": {
            "gemini_rag": gemini_rag_results,
            "gemini_norag": gemini_norag_results,
            "ollama_rag": ollama_rag_results,
            "ollama_norag": ollama_norag_results
        }
    }
    
    with open(os.path.join(out_dir_path, "evaluation_results.json"), "w", encoding="utf-8") as f:
        json.dump(results_output, f, ensure_ascii=False, indent=2)
        
    with open(os.path.join(out_dir_path, "evaluation_table.tex"), "w", encoding="utf-8") as f:
        f.write(latex_table)
        
    print(f"\nĐã lưu kết quả tại thư mục {out_dir_path}!")

if __name__ == "__main__":
    main()
