import os, requests, json, sys
sys.stdout.reconfigure(encoding='utf-8')
resp = requests.post("http://localhost:20128/v1/chat/completions",
    headers={"Authorization": f"Bearer {os.environ.get('GEMINI_API_KEY', '')}"},
    json={"model": "gemini/gemini-3.1-flash-lite", "messages": [{"role": "user", "content": "Say hello"}],
          "temperature": 0.1, "stream": False}, timeout=30)
result = resp.json()
content = result["choices"][0]["message"]["content"] if result.get("choices") else ""
print(f"Status: {resp.status_code}, Content: {content[:100]!r}")
