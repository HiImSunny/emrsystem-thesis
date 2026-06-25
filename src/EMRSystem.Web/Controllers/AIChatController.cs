using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/ai-chat")]
[Authorize(Roles = "Doctor")]
public class AIChatController : ControllerBase
{
    private readonly IAIChatService _aiChatService;

    public AIChatController(IAIChatService aiChatService)
    {
        _aiChatService = aiChatService;
    }

    [HttpPost("sessions")]
    public async Task<IActionResult> CreateSession([FromBody] CreateChatSessionRequestDto dto)
    {
        var (userId, _) = GetCurrentUserContext(required: true);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _aiChatService.CreateChatSessionAsync(dto, userId.Value);
        if (result == null)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "BAD_REQUEST",
                    Details = "Không thể tạo phiên chat. Có thể thông tin bác sĩ không hợp lệ."
                }
            });
        }

        return Ok(new ApiResponse<AIChatSessionDto>
        {
            Success = true,
            Data = result
        });
    }

    [HttpGet("sessions")]
    public async Task<IActionResult> GetSessions([FromQuery] int? recordId)
    {
        var (userId, _) = GetCurrentUserContext(required: true);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _aiChatService.GetDoctorChatSessionsAsync(userId.Value, recordId);
        return Ok(new ApiResponse<List<AIChatSessionDto>>
        {
            Success = true,
            Data = result
        });
    }

    [HttpGet("sessions/{sessionId}/messages")]
    public async Task<IActionResult> GetMessages(int sessionId)
    {
        var (userId, _) = GetCurrentUserContext(required: true);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _aiChatService.GetSessionMessagesAsync(sessionId, userId.Value);
        if (result == null)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Không tìm thấy phiên chat hoặc bạn không có quyền truy cập."
                }
            });
        }

        return Ok(new ApiResponse<List<AIChatMessageDto>>
        {
            Success = true,
            Data = result
        });
    }

    [HttpPost("sessions/{sessionId}/messages")]
    public async Task<IActionResult> SendMessage(int sessionId, [FromBody] SendChatMessageRequestDto dto)
    {
        var (userId, _) = GetCurrentUserContext(required: true);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var result = await _aiChatService.SendChatMessageAsync(sessionId, dto, userId.Value);
        if (result == null)
        {
            return BadRequest(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "BAD_REQUEST",
                    Details = "Không thể gửi tin nhắn. Phiên chat có thể đã đóng hoặc không thuộc về bạn."
                }
            });
        }

        return Ok(new ApiResponse<AIChatMessageDto>
        {
            Success = true,
            Data = result
        });
    }

    [HttpPost("sessions/{sessionId}/close")]
    public async Task<IActionResult> CloseSession(int sessionId)
    {
        var (userId, _) = GetCurrentUserContext(required: true);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var success = await _aiChatService.CloseChatSessionAsync(sessionId, userId.Value);
        if (!success)
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "NOT_FOUND",
                    Details = "Không thể đóng phiên chat. Phiên chat có thể không tồn tại hoặc không thuộc về bạn."
                }
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Đã đóng phiên chat thành công."
        });
    }

    private (int? UserId, string? RoleName) GetCurrentUserContext(bool required = false)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int? userId = int.TryParse(userIdClaim, out var parsedUserId) ? parsedUserId : null;
        var roleName = User.FindFirst(ClaimTypes.Role)?.Value;

        if (required && (!userId.HasValue || string.IsNullOrWhiteSpace(roleName)))
        {
            return (null, null);
        }

        return (userId, roleName);
    }
}
