namespace EMRSystem.Core.DTOs;

public class AISettingDto
{
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public bool IsEncrypted { get; set; }
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpdateAISettingsRequestDto
{
    public string GeminiApiKey { get; set; } = string.Empty;
    public string GeminiModel { get; set; } = "gemini-3.1-flash-lite";
    public string? GeminiBaseUrl { get; set; }
    public string OllamaBaseUrl { get; set; } = "http://localhost:11434";
    public string OllamaModel { get; set; } = "qwen3:8b";
    public string ProviderPriority { get; set; } = "gemini_first";
    public string ChatPipeline { get; set; } = "rag_vihealthbert_llm";
}

public class AISettingsSummaryDto
{
    public string GeminiModel { get; set; } = string.Empty;
    public bool HasGeminiApiKey { get; set; }
    public string? GeminiBaseUrl { get; set; }
    public string OllamaBaseUrl { get; set; } = string.Empty;
    public string OllamaModel { get; set; } = string.Empty;
    public string ProviderPriority { get; set; } = string.Empty;
    public string ChatPipeline { get; set; } = "rag_vihealthbert_llm";
    public string Disclaimer { get; set; } = string.Empty;
}
