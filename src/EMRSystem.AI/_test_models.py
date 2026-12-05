import os, requests, json, sys
sys.stdout.reconfigure(encoding='utf-8')

models_to_test = [
    "oc/deepseek-v4-flash-free",
    "ts/ram/deepseek-v4-flash",
    "ag/gemini-3-flash-agent",
]

prompts = [
    "Say hello in Vietnamese",
    "Translate: The patient has hypertension.",
    "What is 2+2?",
]

results = []
for model in models_to_test:
    for prompt in prompts:
        resp = requests.post("http://localhost:20128/v1/chat/completions",
            headers={"Authorization": f"Bearer {os.environ.get('GEMINI_API_KEY', '')}"},
            json={"model": model, "messages": [
                {"role": "user", "content": prompt}
            ], "temperature": 0.1, "stream": False},
            timeout=30)
        result = resp.json()
        content = result["choices"][0]["message"]["content"] if result.get("choices") else ""
        finish = result["choices"][0].get("finish_reason", "?") if result.get("choices") else "?"
        results.append(f"{model:30s} | {prompt:40s} | {finish:10s} | {content[:80]!r}")

with open("_test_models_result.txt", "w", encoding="utf-8") as f:
    for r in results:
        f.write(r + "\n")
print("Done")
