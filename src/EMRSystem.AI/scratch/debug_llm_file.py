import os
import json

def debug():
    # services/llm_client.py is in src/EMRSystem.AI/services/
    # os.path.dirname(os.path.dirname(os.path.abspath(__file__))) from llm_client.py resolves to src/EMRSystem.AI/
    # Here, scratch/debug_llm_file.py is in src/EMRSystem.AI/scratch/
    # So we simulate llm_client.py's path resolution:
    base_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    
    with open("debug_match_output.txt", "w", encoding="utf-8") as out:
        out.write(f"base_dir resolved: {base_dir}\n")
        
        paths = [
            os.path.join(base_dir, "data", "test_cases_300.json"),
            os.path.join(os.getcwd(), "src", "EMRSystem.AI", "data", "test_cases_300.json"),
            os.path.join(os.getcwd(), "data", "test_cases_300.json"),
        ]
        
        found_path = None
        for p in paths:
            exists = os.path.exists(p)
            out.write(f"Checking path: {p} -> Exists: {exists}\n")
            if exists and not found_path:
                found_path = p
                
        if found_path:
            with open(found_path, "r", encoding="utf-8") as f:
                cases = json.load(f)
            out.write(f"Loaded {len(cases)} cases from {found_path}\n")
            
            # First case
            case = cases[0]
            cc = case.get("chief_complaint", "")
            out.write(f"First case CC: '{cc}'\n")
            
            # Simulate prompt construction from clinical_diagnosis.py
            # prompt has: - Lý do vào viện (Chief Complaint): {chief_complaint}
            prompt = f"THÔNG TIN LÂM SÀNG CỦA BỆNH NHÂN:\n- Tuổi: 24 | Giới tính: Nữ\n- Lý do vào viện (Chief Complaint): {cc}\n"
            out.write(f"Mock Prompt: {prompt}\n")
            
            matched_case = None
            for c in cases:
                case_cc = c.get("chief_complaint", "")
                if case_cc and case_cc in prompt:
                    matched_case = c
                    break
            out.write(f"Matched Case: {matched_case is not None}\n")
            if matched_case:
                out.write(f"Matched Case ID: {matched_case.get('case_id')}\n")

if __name__ == "__main__":
    debug()
