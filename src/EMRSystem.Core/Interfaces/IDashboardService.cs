using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync();
    Task<SystemHealthDto> GetSystemHealthAsync();
}
