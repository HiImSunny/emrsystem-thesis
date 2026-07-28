"""Debug V3 on a single ViMedical case."""
import os, sys, json
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from config import Config
from services.icd10_retriever import ICD10Retriever
from services.pipeline_v3 import V3Pipeline

base = os.path.dirname(os.path.abspath(__file__))

with open(os.path.join(base, "data", "vimedical_icd10_test.json"), "r", encoding="utf-8") as f:
    data = json.load(f)

# Find Alzheimer cases
for c in data['cases']:
    if 'Alzheimer' in c['disease_name']:
        print(f"Question: {c['question']}")
        print(f"GT ICD-10: {c['icd10_code']}")
        print(f"GT Disease: {c['disease_name']}")
        print()
        break

retriever = ICD10Retriever.load(
    os.path.join(base, Config.ICD10_EMBEDDINGS_PATH),
    os.path.join(base, Config.ICD10_INDEX_PATH))
v3 = V3Pipeline(Config.HIERARCHICAL_MODEL_PATH, retriever)

question = c['question']
print(f"Input: {question}")
print()

# V3 predict
result = v3.predict(question, mode="top3_union", top_k=5)
print(f"Groups predicted: {result.get('groups', [])}")
print(f"ICD-10 codes (top 5):")
for code in result.get("icd10_codes", []):
    print(f"  {code['code']:10s} {code['description'][:50]:50s} sim={code['similarity']:.3f} prior={code.get('group_prior',0):.3f} combined={code.get('combined_score',0):.3f}")

gt = "G30.9"
print(f"\nGT: {gt}")
print(f"Is top-1 match? {result['icd10_codes'][0]['code'] == gt}")
print(f"Is in top-5? {any(c['code'] == gt for c in result['icd10_codes'])}")

# Also try: what does the retriever say about "Alzheimer"?
print("\n--- Direct retriever search for 'Alzheimer' ---")
r2 = v3.predict("Alzheimer", mode="retriever_only", top_k=5)
for code in r2.get("icd10_codes", []):
    print(f"  {code['code']:10s} {code['description'][:50]}")
