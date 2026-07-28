using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class AISettingsService : IAISettingsService
{
    private readonly ApplicationDbContext _context;
    private readonly IEncryptionService _encryptionService;

    public AISettingsService(ApplicationDbContext context, IEncryptionService encryptionService)
    {
        _context = context;
        _encryptionService = encryptionService;
    }

    public async Task<AISettingsSummaryDto> GetAISettingsSummaryAsync()
    {
        var settings = await _context.AISettings.ToListAsync();
        
        var geminiModel = settings.FirstOrDefault(s => s.SettingKey == "gemini_model")?.SettingValue ?? "gemini-3.1-flash-lite";
        var geminiKey = settings.FirstOrDefault(s => s.SettingKey == "gemini_api_key")?.SettingValue ?? string.Empty;
        var geminiBaseUrl = settings.FirstOrDefault(s => s.SettingKey == "gemini_base_url")?.SettingValue;
        var ollamaUrl = settings.FirstOrDefault(s => s.SettingKey == "ollama_base_url")?.SettingValue ?? "http://localhost:11434";
        var ollamaModel = settings.FirstOrDefault(s => s.SettingKey == "ollama_model")?.SettingValue ?? "qwen3:8b";
        var priority = settings.FirstOrDefault(s => s.SettingKey == "provider_priority")?.SettingValue ?? "gemini_first";
        var chatPipeline = settings.FirstOrDefault(s => s.SettingKey == "chat_pipeline")?.SettingValue ?? "rag_vihealthbert_llm";
        var disclaimer = settings.FirstOrDefault(s => s.SettingKey == "ai_disclaimer")?.SettingValue ?? "Kết quả chỉ mang tính tham khảo";

        return new AISettingsSummaryDto
        {
            GeminiModel = geminiModel,
            HasGeminiApiKey = !string.IsNullOrWhiteSpace(geminiKey),
            GeminiBaseUrl = geminiBaseUrl,
            OllamaBaseUrl = ollamaUrl,
            OllamaModel = ollamaModel,
            ProviderPriority = priority,
            ChatPipeline = chatPipeline,
            Disclaimer = disclaimer
        };
    }

    public async Task<UpdateAISettingsRequestDto> GetAISettingsRawAsync()
    {
        var settings = await _context.AISettings.ToListAsync();
        
        var geminiModel = settings.FirstOrDefault(s => s.SettingKey == "gemini_model")?.SettingValue ?? "gemini-3.1-flash-lite";
        var geminiKeyEncrypted = settings.FirstOrDefault(s => s.SettingKey == "gemini_api_key")?.SettingValue ?? string.Empty;
        var geminiBaseUrl = settings.FirstOrDefault(s => s.SettingKey == "gemini_base_url")?.SettingValue;
        var ollamaUrl = settings.FirstOrDefault(s => s.SettingKey == "ollama_base_url")?.SettingValue ?? "http://localhost:11434";
        var ollamaModel = settings.FirstOrDefault(s => s.SettingKey == "ollama_model")?.SettingValue ?? "qwen3:8b";
        var priority = settings.FirstOrDefault(s => s.SettingKey == "provider_priority")?.SettingValue ?? "gemini_first";
        var chatPipeline = settings.FirstOrDefault(s => s.SettingKey == "chat_pipeline")?.SettingValue ?? "rag_vihealthbert_llm";

        var geminiKey = string.Empty;
        if (!string.IsNullOrWhiteSpace(geminiKeyEncrypted))
        {
            try
            {
                geminiKey = _encryptionService.Decrypt(geminiKeyEncrypted);
            }
            catch
            {
                // If decryption fails, keep it empty or return original (encrypted)
                geminiKey = string.Empty;
            }
        }

        return new UpdateAISettingsRequestDto
        {
            GeminiApiKey = geminiKey,
            GeminiModel = geminiModel,
            GeminiBaseUrl = geminiBaseUrl,
            OllamaBaseUrl = ollamaUrl,
            OllamaModel = ollamaModel,
            ProviderPriority = priority,
            ChatPipeline = chatPipeline
        };
    }

    public async Task<bool> UpdateAISettingsAsync(UpdateAISettingsRequestDto dto, int updatedByUserId)
    {
        var settings = await _context.AISettings.ToListAsync();
        var utcNow = DateTime.UtcNow;

        async Task UpsertSetting(string key, string value, bool isEncrypted)
        {
            var setting = settings.FirstOrDefault(s => s.SettingKey == key);
            if (setting == null)
            {
                setting = new AISetting
                {
                    SettingKey = key,
                    IsEncrypted = isEncrypted,
                    Description = key switch
                    {
                        "gemini_api_key" => "Google Gemini API Key",
                        "gemini_model" => "Gemini model ID",
                        "gemini_base_url" => "Gemini proxy URL (OpenAI-compatible)",
                        "ollama_base_url" => "Ollama server URL",
                        "ollama_model" => "Ollama model name",
                        "provider_priority" => "Provider priority mode",
                        "chat_pipeline" => "Chat AI pipeline mode",
                        _ => null
                    }
                };
                _context.AISettings.Add(setting);
            }

            setting.SettingValue = value;
            setting.IsEncrypted = isEncrypted;
            setting.UpdatedAt = utcNow;
            setting.UpdatedBy = updatedByUserId;
        }

        var encryptedKey = string.IsNullOrWhiteSpace(dto.GeminiApiKey) 
            ? string.Empty 
            : _encryptionService.Encrypt(dto.GeminiApiKey);

        await UpsertSetting("gemini_api_key", encryptedKey, true);
        await UpsertSetting("gemini_model", dto.GeminiModel, false);
        await UpsertSetting("gemini_base_url", dto.GeminiBaseUrl ?? "", false);
        await UpsertSetting("ollama_base_url", dto.OllamaBaseUrl, false);
        await UpsertSetting("ollama_model", dto.OllamaModel, false);
        await UpsertSetting("provider_priority", dto.ProviderPriority, false);
        await UpsertSetting("chat_pipeline", dto.ChatPipeline, false);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<string> GetSettingValueAsync(string key)
    {
        var setting = await _context.AISettings.FirstOrDefaultAsync(s => s.SettingKey == key);
        if (setting == null) return string.Empty;

        if (setting.IsEncrypted && !string.IsNullOrWhiteSpace(setting.SettingValue))
        {
            try
            {
                return _encryptionService.Decrypt(setting.SettingValue);
            }
            catch
            {
                return string.Empty;
            }
        }

        return setting.SettingValue;
    }
}
