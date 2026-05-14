using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface ISystemService
{
    Task<BackupResponseDto> BackupDatabaseAsync(string? description);
    Task<bool> RestoreDatabaseAsync(string backupFileName);
    Task<IEnumerable<BackupListDto>> GetBackupListAsync();
    Task<BackupScheduleConfigDto> GetBackupScheduleAsync();
    Task SetBackupScheduleAsync(bool enabled, int intervalHours);
    Task<SystemSettingsDto> GetSystemSettingsAsync();
    Task<SystemSettingsDto> UpdateSystemSettingsAsync(UpdateSystemSettingsDto dto);
}
