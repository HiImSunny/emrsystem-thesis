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
        // Check if maintenance mode is enabled
        var maintenanceStatus = _maintenanceModeService.GetStatus();
        if (!maintenanceStatus.IsEnabled)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "MAINTENANCE_REQUIRED",
                    Details = "Backup requires maintenance mode to be enabled"
                }
            });
        }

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

    [HttpPost("maintenance/enable")]
    public IActionResult EnableMaintenance([FromBody] EnableMaintenanceRequestDto request)
    {
        _maintenanceModeService.Enable(request.Reason);

        return Ok(new ApiResponse<MaintenanceStatusDto>
        {
            Success = true,
            Data = _maintenanceModeService.GetStatus(),
            Message = "Maintenance mode enabled"
        });
    }

    [HttpPost("maintenance/disable")]
    public IActionResult DisableMaintenance()
    {
        _maintenanceModeService.Disable();

        return Ok(new ApiResponse<MaintenanceStatusDto>
        {
            Success = true,
            Data = _maintenanceModeService.GetStatus(),
            Message = "Maintenance mode disabled"
        });
    }

    [HttpPost("maintenance/schedule")]
    public IActionResult ScheduleMaintenance([FromBody] ScheduleMaintenanceRequestDto request)
    {
        if (request.ScheduledAt <= DateTime.UtcNow)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_SCHEDULE_TIME",
                    Details = "Scheduled time must be in the future"
                }
            });
        }

        _maintenanceModeService.ScheduleEnable(request.ScheduledAt, request.Reason);

        return Ok(new ApiResponse<MaintenanceScheduleDto>
        {
            Success = true,
            Data = _maintenanceModeService.GetSchedule(),
            Message = "Maintenance scheduled successfully"
        });
    }

    [HttpDelete("maintenance/schedule")]
    public IActionResult CancelScheduledMaintenance()
    {
        _maintenanceModeService.CancelSchedule();

        return Ok(new ApiResponse<MaintenanceScheduleDto>
        {
            Success = true,
            Data = _maintenanceModeService.GetSchedule(),
            Message = "Scheduled maintenance cancelled"
        });
    }

    [HttpGet("maintenance/schedule")]
    public IActionResult GetMaintenanceSchedule()
    {
        return Ok(new ApiResponse<MaintenanceScheduleDto>
        {
            Success = true,
            Data = _maintenanceModeService.GetSchedule()
        });
    }

    [HttpGet("backup/schedule")]
    public async Task<IActionResult> GetBackupSchedule()
    {
        var schedule = await _systemService.GetBackupScheduleAsync();

        return Ok(new ApiResponse<BackupScheduleConfigDto>
        {
            Success = true,
            Data = schedule
        });
    }

    [HttpPost("backup/schedule")]
    public async Task<IActionResult> SetBackupSchedule([FromBody] SetBackupScheduleRequestDto request)
    {
        if (request.Enabled && request.IntervalHours < 1)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_INTERVAL",
                    Details = "Interval must be at least 1 hour"
                }
            });
        }

        await _systemService.SetBackupScheduleAsync(request.Enabled, request.IntervalHours);

        var schedule = await _systemService.GetBackupScheduleAsync();

        return Ok(new ApiResponse<BackupScheduleConfigDto>
        {
            Success = true,
            Data = schedule,
            Message = request.Enabled ? "Auto-backup enabled" : "Auto-backup disabled"
        });
    }

    [HttpGet("settings")]
    public async Task<IActionResult> GetSystemSettings()
    {
        var settings = await _systemService.GetSystemSettingsAsync();

        return Ok(new ApiResponse<SystemSettingsDto>
        {
            Success = true,
            Data = settings
        });
    }

    [HttpPut("settings")]
    public async Task<IActionResult> UpdateSystemSettings([FromBody] UpdateSystemSettingsDto request)
    {
        if (string.IsNullOrWhiteSpace(request.FacilityName) || string.IsNullOrWhiteSpace(request.FacilityAddress))
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_SETTINGS",
                    Details = "Facility name and address are required"
                }
            });
        }

        if (string.IsNullOrWhiteSpace(request.SigningProviderMode))
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_SETTINGS",
                    Details = "Signing provider mode is required"
                }
            });
        }

        var settings = await _systemService.UpdateSystemSettingsAsync(request);

        return Ok(new ApiResponse<SystemSettingsDto>
        {
            Success = true,
            Data = settings,
            Message = "System settings updated successfully"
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
