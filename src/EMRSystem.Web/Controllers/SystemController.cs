using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class SystemController : ControllerBase
{
    private readonly ISystemService _systemService;
    private readonly ISystemLogService _systemLogService;
    private readonly IMaintenanceModeService _maintenanceModeService;

    public SystemController(
        ISystemService systemService,
        ISystemLogService systemLogService,
        IMaintenanceModeService maintenanceModeService)
    {
        _systemService = systemService;
        _systemLogService = systemLogService;
        _maintenanceModeService = maintenanceModeService;
    }

    [HttpPost("backup")]
    public async Task<IActionResult> BackupDatabase([FromBody] BackupRequestDto? request)
    {
        try
        {
            var result = await _systemService.BackupDatabaseAsync(request?.Description);
            await LogSystemActionAsync(5, "System", null, null, result.BackupFileName);

            return Ok(new ApiResponse<BackupResponseDto>
            {
                Success = true,
                Data = result,
                Message = "Database backup completed successfully"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "BACKUP_FAILED",
                    Details = ex.Message
                }
            });
        }
    }

    [HttpPost("restore")]
    public async Task<IActionResult> RestoreDatabase([FromBody] RestoreRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.BackupFileName))
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Backup file name is required"
                }
            });
        }

        try
        {
            _maintenanceModeService.Enable($"Database restore in progress from {request.BackupFileName}");
            var success = await _systemService.RestoreDatabaseAsync(request.BackupFileName);
            await LogSystemActionAsync(6, "System", null, null, request.BackupFileName);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = null,
                Message = "Database restored successfully"
            });
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "BACKUP_FILE_NOT_FOUND",
                    Details = ex.Message
                }
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "RESTORE_FAILED",
                    Details = ex.Message
                }
            });
        }
        finally
        {
            _maintenanceModeService.Disable();
        }
    }

    [HttpGet("backups")]
    public async Task<IActionResult> GetBackupList()
    {
        var backups = await _systemService.GetBackupListAsync();

        return Ok(new ApiResponse<IEnumerable<BackupListDto>>
        {
            Success = true,
            Data = backups,
            Message = "Backup list retrieved successfully"
        });
    }

    [AllowAnonymous]
    [HttpGet("maintenance-status")]
    public IActionResult GetMaintenanceStatus()
    {
        return Ok(new ApiResponse<MaintenanceStatusDto>
        {
            Success = true,
            Data = _maintenanceModeService.GetStatus()
        });
    }

    private async Task LogSystemActionAsync(int actionId, string? tableName, int? recordId, string? oldValue, string? newValue)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return;
        }

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        await _systemLogService.LogActionAsync(userId, actionId, tableName, recordId, oldValue, newValue, ipAddress);
    }
}
