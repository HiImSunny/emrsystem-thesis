namespace EMRSystem.Core.DTOs;

public class AIChatSessionDto
{
    public int SessionId { get; set; }
    public int? RecordId { get; set; }
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string SessionTitle { get; set; } = string.Empty;
    public string ProviderUsed { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime LastMessageAt { get; set; }
    public bool IsActive { get; set; }
}

public class AIChatMessageDto
{
    public int MessageId { get; set; }
    public int SessionId { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ContextJson { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateChatSessionRequestDto
{
    public int? RecordId { get; set; }
    public string SessionTitle { get; set; } = "Phiên tư vấn mới";
}

public class SendChatMessageRequestDto
{
    public string Content { get; set; } = string.Empty;
    public string? ContextJson { get; set; }
    public string Pipeline { get; set; } = "rag_llm";
    public bool DisableRag { get; set; } = false;
}
