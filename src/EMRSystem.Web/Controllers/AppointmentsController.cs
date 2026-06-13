using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAppointments(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] int? patientId = null,
        [FromQuery] int? doctorId = null,
        [FromQuery] int? statusId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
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
        var (appointments, totalCount) = await _appointmentService.GetAppointmentsAsync(
            page, pageSize, userId, roleName, search, patientId, doctorId, statusId, startDate, endDate);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = new
            {
                Appointments = appointments,
                Pagination = new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            },
            Message = "Appointments retrieved successfully"
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAppointment(int id)
    {
        var (userId, roleName) = GetCurrentUserContext();
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id, userId, roleName);

        if (appointment == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "APPOINTMENT_NOT_FOUND",
                    Details = "Appointment not found"
                }
            });
        }

        return Ok(new ApiResponse<AppointmentDto>
        {
            Success = true,
            Data = appointment,
            Message = "Appointment retrieved successfully"
        });
    }

    [HttpPost]
    // Per business requirements: Only Doctor and Receptionist manage appointments
    // Admin can view for audit but cannot create/modify/delete
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto dto)
    {
        try
        {
            var appointment = await _appointmentService.CreateAppointmentAsync(dto);

            return CreatedAtAction(
                nameof(GetAppointment),
                new { id = appointment.AppointmentId },
                new ApiResponse<AppointmentDto>
                {
                    Success = true,
                    Data = appointment,
                    Message = "Appointment created successfully"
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
    // Per business requirements: Only Doctor and Receptionist manage appointments
    // Admin can view for audit but cannot create/modify/delete
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<IActionResult> UpdateAppointment(int id, [FromBody] UpdateAppointmentDto dto)
    {
        AppointmentDto? appointment;
        try
        {
            appointment = await _appointmentService.UpdateAppointmentAsync(id, dto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_APPOINTMENT_STATUS",
                    Details = ex.Message
                }
            });
        }

        if (appointment == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "APPOINTMENT_NOT_FOUND",
                    Details = "Appointment not found"
                }
            });
        }

        return Ok(new ApiResponse<AppointmentDto>
        {
            Success = true,
            Data = appointment,
            Message = "Appointment updated successfully"
        });
    }

    [HttpDelete("{id}")]
    // Per business requirements: Only Doctor and Receptionist manage appointments
    // Admin can view for audit but cannot create/modify/delete
    [Authorize(Roles = "Doctor,Receptionist")]
    public async Task<IActionResult> DeleteAppointment(int id)
    {
        var result = await _appointmentService.DeleteAppointmentAsync(id);

        if (!result)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "APPOINTMENT_NOT_FOUND",
                    Details = "Appointment not found"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = "Appointment deleted successfully"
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
