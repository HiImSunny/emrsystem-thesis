using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class SystemController : ControllerBase
{
    private readonly ISystemService _systemService;

    public SystemController(ISystemService systemService)
    {
        _systemService = systemService;
    }

    [HttpPost("backup")]
    public async Task<IActionResult> BackupDatabase([FromBody] BackupRequestDto? request)
    {
        try
        {
            var result = await _systemService.BackupDatabaseAsync(request?.Description);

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
            var success = await _systemService.RestoreDatabaseAsync(request.BackupFileName);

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
}
