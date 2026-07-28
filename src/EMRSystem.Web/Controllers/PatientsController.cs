using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;
    private readonly ILogger<PatientsController> _logger;

    public PatientsController(IPatientService patientService, ILogger<PatientsController> logger)
    {
        _patientService = patientService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Roles = "Doctor,Receptionist,Admin")]
    public async Task<IActionResult> GetPatients([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? gender = null, [FromQuery] bool? isActive = null, [FromQuery] DateTime? dateFrom = null, [FromQuery] DateTime? dateTo = null)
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
        _logger.LogInformation("GET /api/patients role={Role}, userId={UserId}, search={Search}, gender={Gender}, isActive={IsActive}, dateFrom={DateFrom}, dateTo={DateTo}, page={Page}, pageSize={PageSize}",
            roleName, userId, search, gender, isActive, dateFrom, dateTo, page, pageSize);
        var (patients, totalCount) = await _patientService.GetPatientsAsync(page, pageSize, search, gender, isActive, dateFrom, dateTo, userId, roleName);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = new
            {
                Patients = patients,
                Pagination = new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            },
            Message = "Patients retrieved successfully"
        });
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Doctor,Receptionist,Admin")]
    public async Task<IActionResult> GetPatient(int id)
    {
        var (userId, roleName) = GetCurrentUserContext();
        _logger.LogInformation("GET /api/patients/{PatientId} role={Role}, userId={UserId}", id, roleName, userId);
        var patient = await _patientService.GetPatientByIdAsync(id, userId, roleName);

        if (patient == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "PATIENT_NOT_FOUND",
                    Details = "Patient not found"
                }
            });
        }

        return Ok(new ApiResponse<PatientDto>
        {
            Success = true,
            Data = patient,
            Message = "Patient retrieved successfully"
        });
    }

    [HttpPost]
    [Authorize(Roles = "Doctor,Receptionist,Admin")]
    public async Task<IActionResult> CreatePatient([FromBody] CreatePatientDto dto)
    {
        try
        {
            var patient = await _patientService.CreatePatientAsync(dto);

            return CreatedAtAction(
                nameof(GetPatient),
                new { id = patient.PatientId },
                new ApiResponse<PatientDto>
                {
                    Success = true,
                    Data = patient,
                    Message = "Patient created successfully"
                });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "CREATE_FAILED",
                    Details = ex.Message
                }
            });
        }
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "Doctor,Receptionist,Admin")]
    public async Task<IActionResult> UpdatePatient(int id, [FromBody] UpdatePatientDto dto)
    {
        var (userId, roleName) = GetCurrentUserContext();
        var patient = await _patientService.UpdatePatientAsync(id, dto, userId, roleName);

        if (patient == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "PATIENT_NOT_FOUND",
                    Details = "Patient not found"
                }
            });
        }

        return Ok(new ApiResponse<PatientDto>
        {
            Success = true,
            Data = patient,
            Message = "Patient updated successfully"
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        var result = await _patientService.DeletePatientAsync(id);

        if (!result)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "PATIENT_NOT_FOUND",
                    Details = "Patient not found"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = "Patient deleted successfully"
        });
    }

    private (int? UserId, string? RoleName) GetCurrentUserContext()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int? userId = int.TryParse(userIdClaim, out var parsedUserId) ? parsedUserId : null;
        var roleName = User.FindFirst(ClaimTypes.Role)?.Value;
        return (userId, roleName);
    }
}
