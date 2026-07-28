using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("stats")]
    [Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> GetStats()
    {
        int? doctorId = null;
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
                   ?? User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

        if (role == "Doctor")
        {
            var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out var uid))
                doctorId = await _dashboardService.GetDoctorIdByUserIdAsync(uid);
        }

        var stats = await _dashboardService.GetDashboardStatsAsync(doctorId);

        return Ok(new ApiResponse<DashboardStatsDto>
        {
            Success = true,
            Data = stats,
            Message = "Dashboard stats retrieved successfully"
        });
    }

    [AllowAnonymous]
    [HttpGet("health")]
    public async Task<IActionResult> GetHealth()
    {
        var health = await _dashboardService.GetSystemHealthAsync();

        return Ok(new ApiResponse<SystemHealthDto>
        {
            Success = true,
            Data = health,
            Message = "System health retrieved successfully"
        });
    }
    [HttpGet("top-diseases")]
    [Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> GetTopDiseases([FromQuery] string range = "all")
    {
        int? doctorId = null;
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
                   ?? User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

        if (role == "Doctor")
        {
            var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out var uid))
                doctorId = await _dashboardService.GetDoctorIdByUserIdAsync(uid);
        }

        var diseases = await _dashboardService.GetTopDiseasesAsync(range, doctorId);

        return Ok(new ApiResponse<List<DashboardDiseaseStatDto>>
        {
            Success = true,
            Data = diseases,
            Message = "Top diseases retrieved successfully"
        });
    }
}
