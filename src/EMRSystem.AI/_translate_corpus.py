"""Machine-translate ICD10Data clinical descriptions to Vietnamese using Gemini proxy.

Uses a medical-aware prompt to preserve ICD codes, numbers, units, and negations.
"""
import json, sys, os, time, re
sys.stdout.reconfigure(encoding="utf-8")

BASE = os.path.dirname(os.path.abspath(__file__))

# ── 1. Load corpus ─────────────────────────────────────────────────────────
with open("research/icd_corpus_poc/corpus_for_translation.json", encoding="utf-8") as f:
    corpus = json.load(f)

# ── 2. Medical-aware translation prompt ─────────────────────────────────────
SYSTEM_PROMPT = """Bạn là chuyên gia dịch thuật y tế Anh-Việt. Dịch mô tả lâm sàng ICD-10-CM từ tiếng Anh sang tiếng Việt.

QUY TẮC NGHIÊM NGẶT:
1. Giữ NGUYÊN mã ICD, tên bệnh, số liệu, đơn vị đo (mg, g, kg, mL, ngày, tuần, v.v.)
2. Giữ NGUYÊN các từ phủ định (no, not, without, never, absence of)
3. Thuật ngữ y tế nhạy cảm: giữ nguyên tiếng Anh trong ngoặc đơn sau lần đầu xuất hiện, VD: "polyuria (tiểu nhiều)"
4. Không thêm giải thích không có trong bản gốc
5. Không bỏ sót bất kỳ thông tin nào
6. Dịch sát nghĩa, đúng chuyên môn y tế

Định dạng đầu ra:
{
  "clinical_description_vi_mt": "(bản dịch tiếng Việt)",
  "key_symptoms_vi_mt": ["triệu chứng 1", "triệu chứng 2"],
  "tests_vi_mt": ["xét nghiệm 1", "xét nghiệm 2"],
  "red_flags_vi_mt": ["dấu hiệu nguy hiểm 1"]
}"""

# ── 3. Translate using Gemini proxy ──────────────────────────────────────
def translate_concept(code: str, title_en: str, title_vi: str, en_desc: str) -> dict:
    import requests

    user_prompt = f"""ICD Code: {code}
English title: {title_en}
Vietnamese title: {title_vi}

English clinical description:
{en_desc}

Please translate the clinical description to Vietnamese following the rules. Return ONLY valid JSON."""

    response = requests.post(
        "http://localhost:20128/v1/chat/completions",
        headers={
            "Authorization": f"Bearer {os.environ.get('GEMINI_API_KEY', '')}",
            "Content-Type": "application/json",
        },
        json={
            "model": "gemini/gemini-3.1-flash-lite",
            "messages": [
                {"role": "system", "content": SYSTEM_PROMPT},
                {"role": "user", "content": user_prompt},
            ],
            "temperature": 0.1,
            "max_tokens": 2048,
            "stream": False,
        },
        timeout=60,
    )

    if response.status_code != 200:
        print(f"  ERROR {response.status_code}: {response.text[:200]}")
        return None

    data = response.json()
    content = data["choices"][0]["message"]["content"]

    # Extract JSON from response
    json_match = re.search(r"\{.*\}", content, re.DOTALL)
    if not json_match:
        print(f"  WARNING: No JSON found in response for {code}")
        return {"raw": content}

    try:
        return json.loads(json_match.group(0))
    except json.JSONDecodeError as e:
        print(f"  WARNING: JSON parse error for {code}: {e}")
        return {"raw": content}


# ── 4. Translate all concepts ──────────────────────────────────────────────
print("=" * 60)
print("Machine translating ICD10Data descriptions (Gemini proxy)")
print("=" * 60)

batch_log = []
for i, concept in enumerate(corpus):
    code = concept["icd_code_vi"]
    print(f"\n[{i+1}/{len(corpus)}] {code}: {concept['title_en'][:50]}")

    # Skip if already translated
    if concept.get("clinical_description_vi_mt") and concept["clinical_description_vi_mt"].strip():
        print(f"  Already translated, skipping")
        continue

    en_desc = concept["clinical_description_en"]
    if not en_desc:
        print(f"  No English description, skipping")
        continue

    result = translate_concept(
        code,
        concept["title_en"],
        concept["title_vi"],
        en_desc,
    )

    if result is None:
        print(f"  FAILED, retrying once after 5s...")
        time.sleep(5)
        result = translate_concept(
            code,
            concept["title_en"],
            concept["title_vi"],
            en_desc,
        )
        if result is None:
            print(f"  FAILED twice, skipping")
            batch_log.append({"code": code, "status": "failed"})
            continue

    if "clinical_description_vi_mt" in result:
        concept["clinical_description_vi_mt"] = result["clinical_description_vi_mt"]
        print(f"  Description: {result['clinical_description_vi_mt'][:80]}...")
    elif "raw" in result:
        concept["clinical_description_vi_mt"] = result["raw"]
        print(f"  Raw fallback: {result['raw'][:80]}...")

    if "key_symptoms_vi_mt" in result:
        concept["key_symptoms_vi_mt"] = result["key_symptoms_vi_mt"]
        print(f"  Symptoms ({len(result['key_symptoms_vi_mt'])}): {result['key_symptoms_vi_mt'][:3]}")

    if "tests_vi_mt" in result:
        concept["tests_vi_mt"] = result["tests_vi_mt"]
        print(f"  Tests: {len(result['tests_vi_mt'])}")

    if "red_flags_vi_mt" in result:
        concept["red_flags_vi_mt"] = result["red_flags_vi_mt"]
        print(f"  Red flags: {len(result['red_flags_vi_mt'])}")

    concept["translation_provider"] = "Gemini (proxy)"
    concept["translation_model"] = "gemini/gemini-3.1-flash-lite"
    concept["translation_date"] = time.strftime("%Y-%m-%d")
    concept["human_review_status"] = "unreviewed"

    batch_log.append({"code": code, "status": "ok"})

    # Save after every 10 concepts
    if (i + 1) % 10 == 0:
        with open("research/icd_corpus_poc/corpus_for_translation.json", "w", encoding="utf-8") as f:
            json.dump(corpus, f, ensure_ascii=False, indent=2)
        print(f"\n[CHECKPOINT] Saved after {i+1} concepts")

    time.sleep(0.5)  # Rate limiting

# ── 5. Final save ──────────────────────────────────────────────────────────
with open("research/icd_corpus_poc/corpus_for_translation.json", "w", encoding="utf-8") as f:
    json.dump(corpus, f, ensure_ascii=False, indent=2)

translated = sum(1 for c in corpus if c.get("clinical_description_vi_mt") and c["clinical_description_vi_mt"].strip())
total = len(corpus)
print(f"\n{'=' * 60}")
print(f"Translation complete: {translated}/{total} concepts translated")
print(f"{'=' * 60}")

# Save translation log
with open("research/icd_corpus_poc/translation_log.json", "w", encoding="utf-8") as f:
    json.dump(batch_log, f, ensure_ascii=False, indent=2)
