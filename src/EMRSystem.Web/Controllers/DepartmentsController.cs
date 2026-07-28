using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDepartments([FromQuery] string? search = null, [FromQuery] bool? isActive = null)
    {
        var departments = await _departmentService.GetDepartmentsAsync(search, isActive);

        return Ok(new ApiResponse<IEnumerable<DepartmentDto>>
        {
            Success = true,
            Data = departments,
            Message = "Departments retrieved successfully"
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDepartment(int id)
    {
        var department = await _departmentService.GetDepartmentByIdAsync(id);

        if (department == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "DEPARTMENT_NOT_FOUND",
                    Details = "Department not found"
                }
            });
        }

        return Ok(new ApiResponse<DepartmentDto>
        {
            Success = true,
            Data = department,
            Message = "Department retrieved successfully"
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentDto dto)
    {
        try
        {
            var department = await _departmentService.CreateDepartmentAsync(dto);

            return CreatedAtAction(
                nameof(GetDepartment),
                new { id = department.DepartmentId },
                new ApiResponse<DepartmentDto>
                {
                    Success = true,
                    Data = department,
                    Message = "Department created successfully"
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
    public async Task<IActionResult> UpdateDepartment(int id, [FromBody] UpdateDepartmentDto dto)
    {
        var department = await _departmentService.UpdateDepartmentAsync(id, dto);

        if (department == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "DEPARTMENT_NOT_FOUND",
                    Details = "Department not found"
                }
            });
        }

        return Ok(new ApiResponse<DepartmentDto>
        {
            Success = true,
            Data = department,
            Message = "Department updated successfully"
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var result = await _departmentService.DeleteDepartmentAsync(id);

        if (!result)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "DEPARTMENT_NOT_FOUND",
                    Details = "Department not found"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = "Department deleted successfully"
        });
    }
}
