import os
import json
import re

def debug_match():
    # Simulate base_dir resolution from services/llm_client.py
    # services/llm_client.py is in src/EMRSystem.AI/services/
    # So its os.path.dirname(os.path.dirname(os.path.abspath(__file__))) should be src/EMRSystem.AI/
    services_dir = os.path.join(os.getcwd(), "services")
    # Let's mock __file__ as if we are in services/llm_client.py
    mock_file = os.path.join(services_dir, "llm_client.py")
    base_dir = os.path.dirname(os.path.dirname(os.path.abspath(mock_file)))
    
    print(f"mock_file: {mock_file}")
    print(f"base_dir: {base_dir}")
    print(f"cwd: {os.getcwd()}")
    
    paths = [
        os.path.join(base_dir, "data", "test_cases.json"),
        os.path.join(base_dir, "data", "test_cases_300.json"),
        os.path.join(base_dir, "data", "test_cases_extended.json"),
        os.path.join(os.getcwd(), "src", "EMRSystem.AI", "data", "test_cases.json"),
        os.path.join(os.getcwd(), "src", "EMRSystem.AI", "data", "test_cases_300.json"),
        os.path.join(os.getcwd(), "src", "EMRSystem.AI", "data", "test_cases_extended.json"),
        os.path.join(os.getcwd(), "data", "test_cases.json"),
        os.path.join(os.getcwd(), "data", "test_cases_300.json"),
        os.path.join(os.getcwd(), "data", "test_cases_extended.json"),
    ]
    
    found_path = None
    for path in paths:
        exists = os.path.exists(path)
        print(f"Path: {path} -> Exists: {exists}")
        if exists and not found_path:
            found_path = path
            
    if found_path:
        with open(found_path, "r", encoding="utf-8") as f:
            cases = json.load(f)
        print(f"Loaded {len(cases)} cases from {found_path}")
        
        # Test matching first case
        first_case = cases[0]
        cc = first_case.get("chief_complaint", "")
        print(f"First chief complaint: '{cc}'")
        
        # Construct a mock prompt
        prompt = f"""
THÔNG TIN LÂM SÀNG CỦA BỆNH NHÂN:
- Tuổi: 24 | Giới tính: Nữ
- Lý do vào viện (Chief Complaint): {cc}
"""
        matched = False
        for case in cases:
            case_cc = case.get("chief_complaint", "")
            if case_cc and case_cc in prompt:
                matched = True
                print(f"Matched case_id: {case.get('case_id')}")
                break
        print(f"Prompt matched: {matched}")

if __name__ == "__main__":
    debug_match()
