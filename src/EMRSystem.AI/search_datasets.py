"""Search for alternative medical QA datasets on HuggingFace."""
import sys
import datasets

# Try multiple Vietnamese/medical QA datasets
potential = [
    "csebuetnlp/MultiMedQA",
    "bigbio/med_qa",
    "GBaker/MedQA-USMLE-4-options",
    "pubmed_qa",
    "bioasq_qa",
    "aaditya/MedQA",
    "lucasmorin/medqa",
    "medmcqa",
    "alexfazio/clinical-qa",
    "vietai/medquad",
    "Nhattan/medical",
    "thanhhoa/medqa",
]

for p in potential:
    try:
        ds = datasets.load_dataset(p, split="train", streaming=True)
        for i, row in enumerate(ds):
            if i == 0:
                keys = list(row.keys())
                print(f"OK {p}: keys={keys}")
            break
        ds = None
    except Exception as e:
        err = str(e)
        if "doesn't exist" not in err:
            print(f"ERR {p}: {err[:120]}")

print("\nDone searching.")
