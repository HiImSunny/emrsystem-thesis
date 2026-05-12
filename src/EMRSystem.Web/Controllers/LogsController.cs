using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class LogsController : ControllerBase
{
    private readonly ISystemLogService _logService;

    public LogsController(ISystemLogService logService)
    {
        _logService = logService;
    }

    [HttpGet]
    public async Task<IActionResult> GetLogs([FromQuery] SystemLogQueryDto query)
    {
        var result = await _logService.GetLogsAsync(query);

        return Ok(new ApiResponse<PagedResult<SystemLogDto>>
        {
            Success = true,
            Data = result,
            Message = "Logs retrieved successfully"
        });
    }
}
