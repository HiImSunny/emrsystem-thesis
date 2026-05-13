using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRoles()
    {
        var roles = await _roleService.GetAllRolesAsync();

        return Ok(new ApiResponse<IEnumerable<RoleDto>>
        {
            Success = true,
            Data = roles,
            Message = "Roles retrieved successfully"
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoleById(int id)
    {
        var role = await _roleService.GetRoleByIdAsync(id);

        if (role == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "ROLE_NOT_FOUND",
                    Details = $"Role with ID {id} not found"
                }
            });
        }

        return Ok(new ApiResponse<RoleDto>
        {
            Success = true,
            Data = role,
            Message = "Role retrieved successfully"
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Invalid role data"
                }
            });
        }

        try
        {
            var role = await _roleService.CreateRoleAsync(dto);

            return CreatedAtAction(
                nameof(GetRoleById),
                new { id = role.RoleId },
                new ApiResponse<RoleDto>
                {
                    Success = true,
                    Data = role,
                    Message = "Role created successfully"
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "ROLE_CREATION_FAILED",
                    Details = ex.Message
                }
            });
        }
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleDto dto)
    {
        try
        {
            var role = await _roleService.UpdateRoleAsync(id, dto);

            if (role == null)
            {
                return NotFound(new ApiErrorResponse
                {
                    Error = new ErrorDetail
                    {
                        Code = "ROLE_NOT_FOUND",
                        Details = $"Role with ID {id} not found"
                    }
                });
            }

            return Ok(new ApiResponse<RoleDto>
            {
                Success = true,
                Data = role,
                Message = "Role updated successfully"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "ROLE_UPDATE_FAILED",
                    Details = ex.Message
                }
            });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRole(int id)
    {
        try
        {
            var success = await _roleService.DeleteRoleAsync(id);

            if (!success)
            {
                return NotFound(new ApiErrorResponse
                {
                    Error = new ErrorDetail
                    {
                        Code = "ROLE_NOT_FOUND",
                        Details = $"Role with ID {id} not found"
                    }
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = null,
                Message = "Role deleted successfully"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "ROLE_DELETE_FAILED",
                    Details = ex.Message
                }
            });
        }
    }
}
