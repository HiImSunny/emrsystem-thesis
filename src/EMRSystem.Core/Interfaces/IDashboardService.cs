using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync(int? doctorId = null);
    Task<SystemHealthDto> GetSystemHealthAsync();
    Task<List<DashboardDiseaseStatDto>> GetTopDiseasesAsync(string range, int? doctorId = null);
    Task<int?> GetDoctorIdByUserIdAsync(int userId);
}
