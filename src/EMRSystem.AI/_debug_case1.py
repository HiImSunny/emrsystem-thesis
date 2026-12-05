import requests, json, sys, os
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.pipeline_v3 import V3Pipeline
from services.pipeline_v4 import V4Pipeline

base = os.path.dirname(os.path.abspath(__file__))

# Load case 1
with open(os.path.join(base, "data", "codiesp_test_vi.json"), "r", encoding="utf-8") as f:
    data = json.load(f)
case = data["cases"][1]
clinical_text = case["history_of_present_illness"]
gt = case["icd10_codes"]
print(f"Case: {clinical_text[:400]}...")
print(f"GT ICD-10: {gt[:5]}")
print()

# Init V3+V4
retriever = ICD10Retriever.load(
    os.path.join(base, Config.ICD10_EMBEDDINGS_PATH),
    os.path.join(base, Config.ICD10_INDEX_PATH))
v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, retriever)
v4 = V4Pipeline(v3, retriever)



# Flash agent
print("=== V4 with ag/gemini-3-flash-agent ===")
v4_result_agent = v4.diagnose(clinical_text, {}, {
    "gemini_api_key": os.environ.get("GEMINI_API_KEY", ""),
    "gemini_model": "ag/gemini-3-flash-agent",
    "gemini_base_url": "http://localhost:20128/v1",
    "provider_priority": "gemini_first",
})
print(f"Top: {v4_result_agent.get('suggested_diagnosis', 'N/A')}")
print(f"Candidates: {[c.get('icd10_code','')+' '+c.get('disease_name_vi','')[:40] for c in v4_result_agent.get('candidates',[])]}")
print(f"Conf: {v4_result_agent.get('confidence', 0):.3f}")
print()

# Flash lite
print("=== V4 with gemini/gemini-3.1-flash-lite ===")
v4_result_lite = v4.diagnose(clinical_text, {}, {
    "gemini_api_key": os.environ.get("GEMINI_API_KEY", ""),
    "gemini_model": "gemini/gemini-3.1-flash-lite",
    "gemini_base_url": "http://localhost:20128/v1",
    "provider_priority": "gemini_first",
})
print(f"Top: {v4_result_lite.get('suggested_diagnosis', 'N/A')}")
print(f"Candidates: {[c.get('icd10_code','')+' '+c.get('disease_name_vi','')[:40] for c in v4_result_lite.get('candidates',[])]}")
print(f"Conf: {v4_result_lite.get('confidence', 0):.3f}")
