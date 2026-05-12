using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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

        // Create authentication cookie for MVC views
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, result.User.UserId.ToString()),
            new Claim(ClaimTypes.Name, result.User.Username),
            new Claim(ClaimTypes.Role, result.User.Role),
            new Claim("FullName", result.User.FullName ?? string.Empty)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = result.ExpiresAt
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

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

        // Sign out from cookie authentication
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Logout successful"
        });
    }
}
