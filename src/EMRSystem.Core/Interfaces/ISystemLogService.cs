using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface ISystemLogService
{
    Task<PagedResult<SystemLogDto>> GetLogsAsync(SystemLogQueryDto query);
    Task LogActionAsync(int userId, int actionId, string? tableName, int? recordId, string? oldValue, string? newValue, string ipAddress);
}
