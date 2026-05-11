using Microsoft.AspNetCore.Mvc;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Username and password are required"
                }
            });
        }

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        var result = await _authService.LoginAsync(request, ipAddress);

        if (result == null)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_CREDENTIALS",
                    Details = "Invalid username or password"
                }
            });
        }

        return Ok(new ApiResponse<LoginResponseDto>
        {
            Success = true,
            Data = result,
            Message = "Login successful"
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        if (string.IsNullOrEmpty(request.RefreshToken))
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Refresh token is required"
                }
            });
        }

        var result = await _authService.RefreshTokenAsync(request.RefreshToken);

        if (result == null)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_TOKEN",
                    Details = "Invalid or expired refresh token"
                }
            });
        }

        return Ok(new ApiResponse<LoginResponseDto>
        {
            Success = true,
            Data = result,
            Message = "Token refreshed successfully"
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto request)
    {
        if (string.IsNullOrEmpty(request.RefreshToken))
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "INVALID_REQUEST",
                    Details = "Refresh token is required"
                }
            });
        }

        var result = await _authService.LogoutAsync(request.RefreshToken);

        if (!result)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "LOGOUT_FAILED",
                    Details = "Invalid refresh token"
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Logout successful"
        });
    }
}
