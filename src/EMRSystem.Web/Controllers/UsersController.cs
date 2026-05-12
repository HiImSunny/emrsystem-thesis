using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();

        return Ok(new ApiResponse<IEnumerable<UserDto>>
        {
            Success = true,
            Data = users,
            Message = "Users retrieved successfully"
        });
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);

        if (user == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "USER_NOT_FOUND",
                    Details = $"User with ID {id} not found"
                }
            });
        }

        return Ok(new ApiResponse<UserDto>
        {
            Success = true,
            Data = user,
            Message = "User retrieved successfully"
        });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_USER",
                    Details = "Invalid user credentials"
                }
            });
        }

        var user = await _userService.GetUserByIdAsync(userId.Value);
        if (user == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "USER_NOT_FOUND",
                    Details = $"User with ID {userId.Value} not found"
                }
            });
        }

        return Ok(new ApiResponse<UserDto>
        {
            Success = true,
            Data = user,
            Message = "Current user retrieved successfully"
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Invalid user data"
                }
            });
        }

        try
        {
            var user = await _userService.CreateUserAsync(dto);

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = user.UserId },
                new ApiResponse<UserDto>
                {
                    Success = true,
                    Data = user,
                    Message = "User created successfully"
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "USER_CREATION_FAILED",
                    Details = ex.Message
                }
            });
        }
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
    {
        try
        {
            var user = await _userService.UpdateUserAsync(id, dto);

            if (user == null)
            {
                return NotFound(new ApiErrorResponse
                {
                    Error = new ErrorDetail
                    {
                        Code = "USER_NOT_FOUND",
                        Details = $"User with ID {id} not found"
                    }
                });
            }

            return Ok(new ApiResponse<UserDto>
            {
                Success = true,
                Data = user,
                Message = "User updated successfully"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "USER_UPDATE_FAILED",
                    Details = ex.Message
                }
            });
        }
    }

    [HttpPatch("me")]
    public async Task<IActionResult> UpdateCurrentUser([FromBody] UpdateUserDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_USER",
                    Details = "Invalid user credentials"
                }
            });
        }

        dto.RoleId = null;

        try
        {
            var user = await _userService.UpdateUserAsync(userId.Value, dto);

            if (user == null)
            {
                return NotFound(new ApiErrorResponse
                {
                    Error = new ErrorDetail
                    {
                        Code = "USER_NOT_FOUND",
                        Details = $"User with ID {userId.Value} not found"
                    }
                });
            }

            return Ok(new ApiResponse<UserDto>
            {
                Success = true,
                Data = user,
                Message = "Profile updated successfully"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "PROFILE_UPDATE_FAILED",
                    Details = ex.Message
                }
            });
        }
    }

    [HttpPatch("{id}/password")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "New password is required"
                }
            });
        }

        var success = await _userService.ResetPasswordAsync(id, dto.NewPassword);

        if (!success)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "USER_NOT_FOUND",
                    Details = $"User with ID {id} not found"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = "Password reset successfully"
        });
    }

    [HttpPatch("me/password")]
    public async Task<IActionResult> ResetCurrentUserPassword([FromBody] ChangePasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CurrentPassword))
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Current password is required"
                }
            });
        }

        if (string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "New password is required"
                }
            });
        }

        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_USER",
                    Details = "Invalid user credentials"
                }
            });
        }

        try
        {
            var success = await _userService.ChangePasswordAsync(userId.Value, dto.CurrentPassword, dto.NewPassword);
            if (!success)
            {
                return NotFound(new ApiErrorResponse
                {
                    Error = new ErrorDetail
                    {
                        Code = "USER_NOT_FOUND",
                        Details = $"User with ID {userId.Value} not found"
                    }
                });
            }
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "PASSWORD_UPDATE_FAILED",
                    Details = ex.Message
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = "Password updated successfully"
        });
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateUserStatus(int id, [FromBody] UpdateUserStatusDto dto)
    {
        var success = await _userService.UpdateUserStatusAsync(id, dto.IsActive);

        if (!success)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "USER_NOT_FOUND",
                    Details = $"User with ID {id} not found"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = $"User {(dto.IsActive ? "activated" : "deactivated")} successfully"
        });
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
