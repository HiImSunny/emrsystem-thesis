using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/medical-records")]
[Authorize]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _medicalRecordService;
    private readonly ILogger<MedicalRecordsController> _logger;

    public MedicalRecordsController(IMedicalRecordService medicalRecordService, ILogger<MedicalRecordsController> logger)
    {
        _medicalRecordService = medicalRecordService;
        _logger = logger;
    }

    [HttpPost]
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<IActionResult> Create([FromBody] CreateMedicalRecordDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Invalid request data"
                }
            });
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "UNAUTHORIZED",
                    Details = "User not authenticated"
                }
            });
        }

        var result = await _medicalRecordService.CreateAsync(dto, userId, GetCurrentRoleName());
        if (result == null)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "CREATE_FAILED",
                    Details = "Failed to create medical record. Patient or Doctor not found."
                }
            });
        }

        return Ok(new ApiResponse<MedicalRecordDto>
        {
            Success = true,
            Data = result,
            Message = "Medical record created successfully"
        });
    }

    [HttpGet("by-patient/{patientId}")]
    [Authorize(Roles = "Doctor,Receptionist,Admin")]
    public async Task<IActionResult> GetByPatient(int patientId)
    {
        var (userId, roleName) = GetCurrentUserContext();
        _logger.LogInformation("GET /api/medical-records/by-patient/{PatientId} role={Role}, userId={UserId}",
            patientId, roleName, userId);
        var result = await _medicalRecordService.GetByPatientAsync(patientId, userId, roleName);
        _logger.LogInformation("GET /api/medical-records/by-patient/{PatientId} returned {Count} records",
            patientId, result.Count);

        return Ok(new ApiResponse<IReadOnlyList<MedicalRecordListDto>>
        {
            Success = true,
            Data = result
        });
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Doctor,Receptionist,Admin")]
    public async Task<IActionResult> GetById(int id)
    {
        var (userId, roleName) = GetCurrentUserContext();
        var result = await _medicalRecordService.GetByIdAsync(id, userId, roleName);
        if (result == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Medical record not found"
                }
            });
        }

        return Ok(new ApiResponse<MedicalRecordDto>
        {
            Success = true,
            Data = result
        });
    }

    [HttpPatch("{id}/vital-signs")]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<IActionResult> UpdateVitalSigns(int id, [FromBody] UpdateVitalSignsDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Invalid vital signs data"
                }
            });
        }

        var (userId, roleName) = GetCurrentUserContext(required: true);
        var success = await _medicalRecordService.UpdateVitalSignsAsync(id, dto, userId.Value, roleName!);
        if (!success)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Medical record not found"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Vital signs updated successfully"
        });
    }

    [HttpPatch("{id}/symptoms")]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<IActionResult> UpdateSymptoms(int id, [FromBody] UpdateSymptomsDto dto)
    {
        var (userId, roleName) = GetCurrentUserContext(required: true);
        var success = await _medicalRecordService.UpdateSymptomsAsync(id, dto, userId.Value, roleName!);
        if (!success)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Medical record not found"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Symptoms updated successfully"
        });
    }

    [HttpPatch("{id}/diagnosis")]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<IActionResult> UpdateDiagnosis(int id, [FromBody] UpdateDiagnosisDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Invalid diagnosis data"
                }
            });
        }

        var (userId, roleName) = GetCurrentUserContext(required: true);
        var success = await _medicalRecordService.UpdateDiagnosisAsync(id, dto, userId.Value, roleName!);
        if (!success)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Medical record not found"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Diagnosis updated successfully"
        });
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateMedicalRecordStatusDto dto)
    {
        var (userId, roleName) = GetCurrentUserContext(required: true);
        var success = await _medicalRecordService.UpdateStatusAsync(id, dto, userId.Value, roleName!);
        if (!success)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND_OR_FORBIDDEN",
                    Details = "Medical record not found or status transition is not allowed"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Medical record status updated successfully"
        });
    }

    [HttpGet("{id}/print")]
    [Authorize(Roles = "Doctor,Receptionist,Admin")]
    public async Task<IActionResult> GetPrintData(int id)
    {
        var (userId, roleName) = GetCurrentUserContext(required: true);
        var result = await _medicalRecordService.GetPrintDataAsync(id, userId.Value, roleName!);
        if (result == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Medical record not found"
                }
            });
        }

        return Ok(new ApiResponse<MedicalRecordPrintDto>
        {
            Success = true,
            Data = result
        });
    }

    [HttpPost("{id}/ai-diagnose-v5")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> RequestAIDiagnosisV5(int id)
    {
        var (userId, roleName) = GetCurrentUserContext(required: true);
        var result = await _medicalRecordService.RequestAIDiagnosisV5Async(id, userId.Value, roleName!);
        if (result == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Medical record not found"
                }
            });
        }

        return Ok(new ApiResponse<AISuggestionDto>
        {
            Success = true,
            Data = result,
            Message = result.IsAvailable
                ? $"ICD-10 candidates retrieved by V5 (Prototype ICD model)"
                : result.StatusMessage ?? "V5 unavailable"
        });
    }

    [HttpPost("{id}/ai-summary")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> GenerateClinicalSummary(int id, [FromBody] UpdateDiagnosisDto? dto = null)
    {
        var (userId, roleName) = GetCurrentUserContext(required: true);
        var result = await _medicalRecordService.GenerateClinicalSummaryAsync(id, userId.Value, roleName!, dto);
        if (result == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Medical record not found"
                }
            });
        }

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Data = result,
            Message = "Đã tạo tóm tắt bệnh án lâm sàng thành công"
        });
    }

    [HttpPost("{id}/ai-clinical-support")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> RequestClinicalSupport(int id, [FromBody] ClinicalSupportRequestDto dto)
    {
        var (userId, roleName) = GetCurrentUserContext(required: true);
        if (!userId.HasValue)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Error = new ErrorDetail { Code = "UNAUTHORIZED", Details = "User not authenticated" }
            });
        }

        var result = await _medicalRecordService.RequestClinicalSupportAsync(id, userId.Value, roleName!, dto);
        if (result == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail { Code = "NOT_FOUND", Details = "Medical record not found" }
            });
        }

        return Ok(new ApiResponse<ClinicalSupportResponseDto>
        {
            Success = true,
            Data = result,
            Message = result.Success
                ? $"Phân tích hỗ trợ AI (provider: {result.ProviderUsed})"
                : result.Error ?? "Advisory service unavailable"
        });
    }

    [HttpGet("{id}/clinical-routing")]
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<IActionResult> GetClinicalRouting(int id)
    {
        var (userId, roleName) = GetCurrentUserContext(required: true);
        if (!userId.HasValue)
            return Unauthorized(new ApiErrorResponse { Error = new ErrorDetail { Code = "UNAUTHORIZED", Details = "User not authenticated" } });

        var result = await _medicalRecordService.GetClinicalRoutingAsync(id, userId.Value, roleName!);
        if (result == null)
            return NotFound(new ApiErrorResponse { Error = new ErrorDetail { Code = "NOT_FOUND", Details = "Medical record not found or insufficient symptoms" } });

        return Ok(new ApiResponse<ClinicalRoutingResponseDto>
        {
            Success = true,
            Data = result,
            Message = "Phân luồng lâm sàng gợi ý từ mô hình AI"
        });
    }

    [HttpPost("{id}/ai-feedback")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> SubmitAIFeedback(int id, [FromBody] AIFeedbackRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Invalid feedback data"
                }
            });
        }

        var (userId, roleName) = GetCurrentUserContext(required: true);
        if (!userId.HasValue)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "UNAUTHORIZED",
                    Details = "User not authenticated"
                }
            });
        }

        var record = await _medicalRecordService.GetByIdAsync(id, userId, roleName);
        if (record == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Medical record not found"
                }
            });
        }

        var success = await _medicalRecordService.SubmitAIFeedbackAsync(id, record.DoctorId, dto);
        if (!success)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "FEEDBACK_FAILED",
                    Details = "Failed to submit feedback. AI suggestion not found."
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "AI feedback submitted successfully"
        });
    }

    private (int? UserId, string? RoleName) GetCurrentUserContext(bool required = false)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int? userId = int.TryParse(userIdClaim, out var parsedUserId) ? parsedUserId : null;
        var roleName = GetCurrentRoleName();

        if (required && (!userId.HasValue || string.IsNullOrWhiteSpace(roleName)))
        {
            return (null, null);
        }

        return (userId, roleName);
    }

    private string? GetCurrentRoleName()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value;
    }
}
