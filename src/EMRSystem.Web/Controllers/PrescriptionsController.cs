using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionService _prescriptionService;

    public PrescriptionsController(IPrescriptionService prescriptionService)
    {
        _prescriptionService = prescriptionService;
    }

    [HttpGet]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<IActionResult> GetPrescriptions([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_PARAMETERS",
                    Details = "Page must be >= 1, pageSize must be between 1 and 100"
                }
            });
        }

        var (userId, roleName) = GetCurrentUserContext();
        var (prescriptions, totalCount) = await _prescriptionService.GetPrescriptionsAsync(page, pageSize, search, userId, roleName);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = new
            {
                Prescriptions = prescriptions,
                Pagination = new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            }
        });
    }

    [HttpPost]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> CreatePrescription([FromBody] CreatePrescriptionDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Invalid prescription data"
                }
            });
        }

        try
        {
            var (userId, roleName) = GetCurrentUserContext(required: true);
            var prescription = await _prescriptionService.CreatePrescriptionAsync(dto, userId!.Value, roleName!);

            return CreatedAtAction(
                nameof(GetPrescriptionById),
                new { id = prescription.PrescriptionId },
                new ApiResponse<PrescriptionDto>
                {
                    Success = true,
                    Data = prescription,
                    Message = "Prescription created successfully"
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "PRESCRIPTION_CREATION_FAILED",
                    Details = ex.Message
                }
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "FORBIDDEN",
                    Details = ex.Message
                }
            });
        }
    }

    [HttpGet("by-record/{recordId}")]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<IActionResult> GetPrescriptionByRecordId(int recordId)
    {
        var (userId, roleName) = GetCurrentUserContext();
        var prescription = await _prescriptionService.GetPrescriptionByRecordIdAsync(recordId, userId, roleName);

        if (prescription == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "PRESCRIPTION_NOT_FOUND",
                    Details = $"Prescription for record {recordId} not found"
                }
            });
        }

        return Ok(new ApiResponse<PrescriptionDto>
        {
            Success = true,
            Data = prescription,
            Message = "Prescription retrieved successfully"
        });
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<IActionResult> GetPrescriptionById(int id)
    {
        var (userId, roleName) = GetCurrentUserContext();
        var prescription = await _prescriptionService.GetPrescriptionByIdAsync(id, userId, roleName);

        if (prescription == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "PRESCRIPTION_NOT_FOUND",
                    Details = $"Prescription with ID {id} not found"
                }
            });
        }

        return Ok(new ApiResponse<PrescriptionDto>
        {
            Success = true,
            Data = prescription,
            Message = "Prescription retrieved successfully"
        });
    }

    [HttpGet("{id}/print")]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<IActionResult> GetPrescriptionForPrint(int id)
    {
        var (userId, roleName) = GetCurrentUserContext();
        var prescription = await _prescriptionService.GetPrescriptionForPrintAsync(id, userId, roleName);

        if (prescription == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "PRESCRIPTION_NOT_FOUND",
                    Details = $"Prescription with ID {id} not found"
                }
            });
        }

        return Ok(new ApiResponse<PrescriptionPrintDto>
        {
            Success = true,
            Data = prescription,
            Message = "Prescription print data retrieved successfully"
        });
    }

    [HttpPost("{id}/sign")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> SignPrescription(int id)
    {
        try
        {
            var (userId, roleName) = GetCurrentUserContext(required: true);
            var result = await _prescriptionService.SignPrescriptionAsync(id, userId!.Value, roleName!);
            if (result == null)
            {
                return NotFound(new ApiErrorResponse
                {
                    Error = new ErrorDetail
                    {
                        Code = "PRESCRIPTION_NOT_FOUND",
                        Details = $"Prescription with ID {id} not found"
                    }
                });
            }

            return Ok(new ApiResponse<SignPrescriptionResultDto>
            {
                Success = result.Success,
                Data = result,
                Message = result.Message ?? "Prescription signing completed"
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "FORBIDDEN",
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
                    Code = "PRESCRIPTION_SIGN_FAILED",
                    Details = ex.Message
                }
            });
        }
    }

    private (int? UserId, string? RoleName) GetCurrentUserContext(bool required = false)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int? userId = int.TryParse(userIdClaim, out var parsedUserId) ? parsedUserId : null;
        var roleName = User.FindFirst(ClaimTypes.Role)?.Value;

        if (required && (!userId.HasValue || string.IsNullOrWhiteSpace(roleName)))
        {
            throw new UnauthorizedAccessException("User not authenticated");
        }

        return (userId, roleName);
    }
}
