import os, requests, json
english_text = "Translate to Vietnamese: The patient has hypertension."
resp = requests.post("http://localhost:20128/v1/chat/completions",
    headers={"Authorization": f"Bearer {os.environ.get('GEMINI_API_KEY', '')}"},
    json={"model": "ts/ram/deepseek-v4-flash", "messages": [
        {"role": "user", "content": english_text}
    ], "temperature": 0.1, "max_tokens": 2048, "stream": False},
    timeout=120)
with open("_test_translate_result.txt", "w", encoding="utf-8") as f:
    f.write(json.dumps(resp.json(), ensure_ascii=False, indent=2))
print(f"Status: {resp.status_code}")
