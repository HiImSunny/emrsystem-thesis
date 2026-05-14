using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    public MedicalRecordsController(IMedicalRecordService medicalRecordService)
    {
        _medicalRecordService = medicalRecordService;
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

        var result = await _medicalRecordService.CreateAsync(dto, userId);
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
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<IActionResult> GetByPatient(int patientId)
    {
        var result = await _medicalRecordService.GetByPatientAsync(patientId);

        return Ok(new ApiResponse<IReadOnlyList<MedicalRecordListDto>>
        {
            Success = true,
            Data = result
        });
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _medicalRecordService.GetByIdAsync(id);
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
    [Authorize(Roles = "Doctor")]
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

        var success = await _medicalRecordService.UpdateVitalSignsAsync(id, dto);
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
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> UpdateSymptoms(int id, [FromBody] UpdateSymptomsDto dto)
    {
        var success = await _medicalRecordService.UpdateSymptomsAsync(id, dto);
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
    [Authorize(Roles = "Doctor")]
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

        var success = await _medicalRecordService.UpdateDiagnosisAsync(id, dto);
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

    [HttpPost("{id}/ai-predict")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> RequestAIPrediction(int id, [FromBody] AIPredictRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Invalid prediction request data"
                }
            });
        }

        var result = await _medicalRecordService.RequestAIPredictionAsync(id, dto);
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
                ? "AI prediction generated successfully"
                : result.StatusMessage ?? "AI prediction unavailable"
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

        var doctor = await _medicalRecordService.GetByIdAsync(id);
        if (doctor == null)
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

        var success = await _medicalRecordService.SubmitAIFeedbackAsync(id, doctor.DoctorId, dto);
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
}
