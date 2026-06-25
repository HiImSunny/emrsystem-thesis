using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IAISettingsService
{
    Task<AISettingsSummaryDto> GetAISettingsSummaryAsync();
    Task<UpdateAISettingsRequestDto> GetAISettingsRawAsync();
    Task<bool> UpdateAISettingsAsync(UpdateAISettingsRequestDto dto, int updatedByUserId);
    Task<string> GetSettingValueAsync(string key);
}
