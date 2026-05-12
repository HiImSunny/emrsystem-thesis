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
        var stats = await _dashboardService.GetDashboardStatsAsync();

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
}
