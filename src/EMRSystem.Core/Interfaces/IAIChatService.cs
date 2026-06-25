using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IAIChatService
{
    Task<AIChatSessionDto?> CreateChatSessionAsync(CreateChatSessionRequestDto dto, int doctorId);
    Task<AIChatMessageDto?> SendChatMessageAsync(int sessionId, SendChatMessageRequestDto dto, int doctorId);
    Task<List<AIChatSessionDto>> GetDoctorChatSessionsAsync(int doctorId, int? recordId = null);
    Task<List<AIChatMessageDto>?> GetSessionMessagesAsync(int sessionId, int doctorId);
    Task<bool> CloseChatSessionAsync(int sessionId, int doctorId);
}
