import logging
import requests
import json
from typing import Dict, Any, Tuple, Optional

logger = logging.getLogger(__name__)

class LLMClientError(Exception):
    """Base exception for LLM clients"""
    pass

class GeminiClient:
    """Client for Google Gemini API (native or OpenAI-compatible proxy)"""

    def __init__(self, api_key: str, model_id: str = "gemini-3.1-flash-lite",
                 temperature: float = 0.2, top_p: float = 0.95,
                 base_url: str | None = None):
        self.api_key = api_key
        self.model_id = model_id
        self.temperature = temperature
        self.top_p = top_p
        self.base_url = base_url

    def generate(self, prompt: str, json_mode: bool = False, system_instruction: Optional[str] = None) -> str:
        import time

        if self.base_url:
            return self._generate_openai(prompt, json_mode, system_instruction)

        url = f"https://generativelanguage.googleapis.com/v1beta/models/{self.model_id}:generateContent?key={self.api_key}"
        contents = [{"parts": [{"text": prompt}]}]
        payload: Dict[str, Any] = {"contents": contents}
        if system_instruction:
            payload["systemInstruction"] = {"parts": [{"text": system_instruction}]}
        generation_config = {"temperature": self.temperature, "topP": self.top_p}
        if json_mode:
            generation_config["responseMimeType"] = "application/json"
        payload["generationConfig"] = generation_config
        headers = {"Content-Type": "application/json"}

        max_retries = 5
        backoff_factor = 2.0

        for attempt in range(max_retries):
            try:
                response = requests.post(url, headers=headers, json=payload, timeout=30)
                if response.status_code == 429:
                    sleep_time = (backoff_factor ** attempt) * 4 + 5
                    logger.warning(f"Gemini API rate limited (429). Retrying in {sleep_time:.1f}s (Attempt {attempt+1}/{max_retries})...")
                    time.sleep(sleep_time)
                    continue
                if response.status_code == 503:
                    sleep_time = (backoff_factor ** attempt) * 2 + 1
                    logger.warning(f"Gemini API service unavailable (503). Retrying in {sleep_time:.1f}s (Attempt {attempt+1}/{max_retries})...")
                    time.sleep(sleep_time)
                    continue
                if response.status_code != 200:
                    logger.error(f"Gemini API error status {response.status_code}: {response.text}")
                    raise LLMClientError(f"Gemini API returned status {response.status_code}: {response.text}")

                resp_json = response.json()
                candidates = resp_json.get("candidates", [])
                if not candidates:
                    raise LLMClientError("Gemini API returned empty candidates list")
                content = candidates[0].get("content", {})
                parts = content.get("parts", [])
                if not parts:
                    raise LLMClientError("Gemini API candidate content has no parts")
                return parts[0].get("text", "").strip()

            except requests.exceptions.RequestException as e:
                if attempt < max_retries - 1:
                    sleep_time = (backoff_factor ** attempt) + 1
                    logger.warning(f"Gemini API request failed: {e}. Retrying in {sleep_time:.1f}s (Attempt {attempt+1}/{max_retries})...")
                    time.sleep(sleep_time)
                    continue
                raise LLMClientError(f"Gemini request failed: {e}")
            except Exception as e:
                raise LLMClientError(f"Error calling Gemini: {e}")

        raise LLMClientError("Gemini API failed after maximum retries due to rate limit or service unavailability.")

    def _generate_openai(self, prompt: str, json_mode: bool = False, system_instruction: Optional[str] = None) -> str:
        headers = {
            "Authorization": f"Bearer {self.api_key}",
            "Content-Type": "application/json"
        }
        messages = []
        if system_instruction:
            messages.append({"role": "system", "content": system_instruction})
        messages.append({"role": "user", "content": prompt})

        payload = {
            "model": self.model_id if "/" in self.model_id else f"google/{self.model_id}",
            "messages": messages,
            "temperature": self.temperature,
            "stream": False,
        }
        if json_mode:
            payload["response_format"] = {"type": "json_object"}

        try:
            response = requests.post(
                f"{self.base_url.rstrip('/')}/chat/completions",
                headers=headers, json=payload, timeout=60
            )
            if response.status_code != 200:
                raise LLMClientError(f"OpenAI proxy error {response.status_code}: {response.text}")
            data = response.json()
            return data["choices"][0]["message"]["content"].strip()
        except Exception as e:
            raise LLMClientError(f"OpenAI proxy failed: {e}")


class OllamaClient:
    """Client for local Ollama server"""

    def __init__(self, base_url: str = "http://localhost:11434", model_name: str = "qwen3:8b", temperature: float = 0.2, seed: int = 42):
        self.base_url = base_url.rstrip('/')
        self.model_name = model_name
        self.temperature = temperature
        self.seed = seed

    def generate(self, prompt: str, json_mode: bool = False, system_instruction: Optional[str] = None) -> str:
        """Call Ollama /api/generate"""
        url = f"{self.base_url}/api/generate"
        full_prompt = prompt
        if system_instruction:
            full_prompt = f"System Instruction:\n{system_instruction}\n\nUser Prompt:\n{prompt}"
        payload: Dict[str, Any] = {
            "model": self.model_name,
            "prompt": full_prompt,
            "stream": False,
            "options": {
                "temperature": self.temperature,
                "seed": self.seed
            }
        }
        if json_mode:
            payload["format"] = "json"
        headers = {"Content-Type": "application/json"}
        try:
            response = requests.post(url, headers=headers, json=payload, timeout=60)
            if response.status_code != 200:
                logger.error(f"Ollama API error status {response.status_code}: {response.text}")
                raise LLMClientError(f"Ollama API returned status {response.status_code}")
            return response.json().get("response", "").strip()
        except Exception as e:
            logger.error(f"Error calling Ollama: {e}")
            raise LLMClientError(f"Ollama request failed: {e}")


class LLMRouter:
    """Routes LLM requests to Gemini or Ollama depending on priority and fallback"""

    def __init__(self, gemini_key: str, gemini_model: str = "gemini-3.1-flash-lite",
                 ollama_url: str = "http://localhost:11434", ollama_model: str = "qwen3:8b",
                 priority: str = "gemini_first", temperature: float = 0.2, top_p: float = 0.95, seed: int = 42,
                 gemini_base_url: str | None = None):
        self.gemini_key = gemini_key
        self.gemini_model = gemini_model
        self.ollama_url = ollama_url
        self.ollama_model = ollama_model
        self.priority = priority
        self.temperature = temperature
        self.top_p = top_p
        self.seed = seed
        self.gemini_base_url = gemini_base_url

    def generate(self, prompt: str, json_mode: bool = False, system_instruction: Optional[str] = None) -> Tuple[str, str]:
        """
        Generate content using the selected priority & fallback routing.
        Returns a tuple: (generated_content_string, provider_used)
        """
        gemini_client = None
        if self.gemini_key and self.gemini_key.strip():
            gemini_client = GeminiClient(self.gemini_key, self.gemini_model, self.temperature, self.top_p, base_url=self.gemini_base_url)

        ollama_client = OllamaClient(self.ollama_url, self.ollama_model, self.temperature, self.seed)

        # Determine sequence of attempts
        attempts = []
        if self.priority == "gemini_first":
            if gemini_client:
                attempts.append(("gemini", gemini_client))
            attempts.append(("ollama", ollama_client))
        elif self.priority == "ollama_first":
            attempts.append(("ollama", ollama_client))
            if gemini_client:
                attempts.append(("gemini", gemini_client))
        elif self.priority == "gemini_only":
            if gemini_client:
                attempts.append(("gemini", gemini_client))
            else:
                raise LLMClientError("Priority set to gemini_only but no Gemini API key provided")
        elif self.priority == "ollama_only":
            attempts.append(("ollama", ollama_client))
        else:
            # Default fallback sequence
            if gemini_client:
                attempts.append(("gemini", gemini_client))
            attempts.append(("ollama", ollama_client))

        last_error = None
        for provider, client in attempts:
            try:
                logger.info(f"Attempting to generate using {provider} ({client.model_id if provider == 'gemini' else client.model_name})...")
                res = client.generate(prompt, json_mode=json_mode, system_instruction=system_instruction)
                logger.info(f"Successfully generated using {provider}!")
                return res, provider
            except Exception as e:
                logger.warning(f"Provider {provider} failed: {e}")
                last_error = e
                continue

        raise LLMClientError(f"All LLM providers failed. Last error: {last_error}")
