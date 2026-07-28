using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDoctors([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] int? departmentId = null, [FromQuery] string? search = null, [FromQuery] bool? isActive = null)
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

        var (doctors, totalCount) = await _doctorService.GetDoctorsAsync(page, pageSize, departmentId, search, isActive);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = new
            {
                Doctors = doctors,
                Pagination = new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            },
            Message = "Doctors retrieved successfully"
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDoctor(int id)
    {
        var doctor = await _doctorService.GetDoctorByIdAsync(id);

        if (doctor == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "DOCTOR_NOT_FOUND",
                    Details = "Doctor not found"
                }
            });
        }

        return Ok(new ApiResponse<DoctorDto>
        {
            Success = true,
            Data = doctor,
            Message = "Doctor retrieved successfully"
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateDoctor([FromBody] CreateDoctorDto dto)
    {
        try
        {
            var doctor = await _doctorService.CreateDoctorAsync(dto);

            return CreatedAtAction(
                nameof(GetDoctor),
                new { id = doctor.DoctorId },
                new ApiResponse<DoctorDto>
                {
                    Success = true,
                    Data = doctor,
                    Message = "Doctor created successfully"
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
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateDoctor(int id, [FromBody] UpdateDoctorDto dto)
    {
        var doctor = await _doctorService.UpdateDoctorAsync(id, dto);

        if (doctor == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "DOCTOR_NOT_FOUND",
                    Details = "Doctor not found"
                }
            });
        }

        return Ok(new ApiResponse<DoctorDto>
        {
            Success = true,
            Data = doctor,
            Message = "Doctor updated successfully"
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDoctor(int id)
    {
        var result = await _doctorService.DeleteDoctorAsync(id);

        if (!result)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "DOCTOR_NOT_FOUND",
                    Details = "Doctor not found"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = "Doctor deleted successfully"
        });
    }
}
