using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
            var prescription = await _prescriptionService.CreatePrescriptionAsync(dto);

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
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<IActionResult> GetPrescriptionById(int id)
    {
        var prescription = await _prescriptionService.GetPrescriptionByIdAsync(id);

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
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<IActionResult> GetPrescriptionForPrint(int id)
    {
        var prescription = await _prescriptionService.GetPrescriptionForPrintAsync(id);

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
}
