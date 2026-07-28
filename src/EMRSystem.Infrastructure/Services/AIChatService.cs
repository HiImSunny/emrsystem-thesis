using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class AIChatService : IAIChatService
{
    private readonly ApplicationDbContext _context;
    private readonly IAISettingsService _aiSettingsService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AIChatService> _logger;
    private readonly string _aiServiceUrl;

    public AIChatService(
        ApplicationDbContext context,
        IAISettingsService aiSettingsService,
        IHttpClientFactory httpClientFactory,
        ILogger<AIChatService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _aiSettingsService = aiSettingsService;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _aiServiceUrl = configuration["AIService:BaseUrl"] ?? "http://localhost:5000";
    }

    public async Task<AIChatSessionDto?> CreateChatSessionAsync(CreateChatSessionRequestDto dto, int doctorId)
    {
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId);
        if (doctor == null) return null;

        var session = new AIChatSession
        {
            RecordId = dto.RecordId,
            DoctorId = doctorId,
            SessionTitle = string.IsNullOrWhiteSpace(dto.SessionTitle) ? "Phiên tư vấn mới" : dto.SessionTitle,
            ProviderUsed = "gemini", // Default, will update upon reply
            CreatedAt = DateTime.UtcNow,
            LastMessageAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.AIChatSessions.Add(session);
        await _context.SaveChangesAsync();

        return new AIChatSessionDto
        {
            SessionId = session.SessionId,
            RecordId = session.RecordId,
            DoctorId = session.DoctorId,
            DoctorName = doctor.User?.FullName ?? "Bác sĩ",
            SessionTitle = session.SessionTitle,
            ProviderUsed = session.ProviderUsed,
            CreatedAt = session.CreatedAt,
            LastMessageAt = session.LastMessageAt,
            IsActive = session.IsActive
        };
    }

    public async Task<List<AIChatSessionDto>> GetDoctorChatSessionsAsync(int doctorId, int? recordId = null)
    {
        var query = _context.AIChatSessions
            .Include(s => s.Doctor).ThenInclude(d => d.User)
            .Where(s => s.DoctorId == doctorId);

        if (recordId.HasValue)
        {
            query = query.Where(s => s.RecordId == recordId.Value);
        }

        var sessions = await query
            .OrderByDescending(s => s.LastMessageAt)
            .ToListAsync();

        return sessions.Select(s => new AIChatSessionDto
        {
            SessionId = s.SessionId,
            RecordId = s.RecordId,
            DoctorId = s.DoctorId,
            DoctorName = s.Doctor.User?.FullName ?? "Bác sĩ",
            SessionTitle = s.SessionTitle,
            ProviderUsed = s.ProviderUsed,
            CreatedAt = s.CreatedAt,
            LastMessageAt = s.LastMessageAt,
            IsActive = s.IsActive
        }).ToList();
    }

    public async Task<List<AIChatMessageDto>?> GetSessionMessagesAsync(int sessionId, int doctorId)
    {
        var session = await _context.AIChatSessions
            .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.DoctorId == doctorId);

        if (session == null) return null;

        var messages = await _context.AIChatMessages
            .Where(m => m.SessionId == sessionId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        return messages.Select(m => new AIChatMessageDto
        {
            MessageId = m.MessageId,
            SessionId = m.SessionId,
            Role = m.Role,
            Content = m.Content,
            ContextJson = m.ContextJson,
            CreatedAt = m.CreatedAt
        }).ToList();
    }

    public async Task<bool> CloseChatSessionAsync(int sessionId, int doctorId)
    {
        var session = await _context.AIChatSessions
            .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.DoctorId == doctorId);

        if (session == null) return false;

        session.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<AIChatMessageDto?> SendChatMessageAsync(int sessionId, SendChatMessageRequestDto dto, int doctorId)
    {
        var session = await _context.AIChatSessions
            .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.DoctorId == doctorId);

        if (session == null || !session.IsActive) return null;

        // 1. Save user message to database
        var userMessage = new AIChatMessage
        {
            SessionId = sessionId,
            Role = "user",
            Content = dto.Content,
            ContextJson = dto.ContextJson,
            CreatedAt = DateTime.UtcNow
        };
        _context.AIChatMessages.Add(userMessage);
        await _context.SaveChangesAsync();

        // 2. Load all message history (including the one just added) for LLM
        var historyMessages = await _context.AIChatMessages
            .Where(m => m.SessionId == sessionId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        var historyPayload = historyMessages.Select(m => new
        {
            role = m.Role == "user" ? "user" : "model",
            content = m.Content
        }).ToList();

        // 3. Compile clinical record context if linked to a medical record
        string recordContext = string.Empty;
        if (session.RecordId.HasValue)
        {
            var record = await _context.MedicalRecords
                .Include(r => r.Patient)
                .Include(r => r.RecordSymptoms).ThenInclude(rs => rs.Symptom)
                .FirstOrDefaultAsync(r => r.RecordId == session.RecordId.Value);

            if (record != null)
            {
                var symptomList = record.RecordSymptoms
                    .Where(rs => rs.Symptom != null)
                    .Select(rs => rs.Symptom.SymptomName)
                    .ToList();

                recordContext = $"=== THÔNG TIN BỆNH ÁN HIỆN TẠI ===\n" +
                                $"- Mã hồ sơ: {record.RecordCode}\n" +
                                $"- Bệnh nhân: {record.Patient.FullName} ({DateTime.UtcNow.Year - record.Patient.DateOfBirth.Year} tuổi, Giới tính: {record.Patient.Gender})\n" +
                                $"- Lý do khám: {record.ChiefComplaint}\n" +
                                $"- Triệu chứng: {string.Join(", ", symptomList)}\n" +
                                $"- Ghi chú lâm sàng: {record.ClinicalNotes ?? "Chưa ghi nhận"}\n" +
                                $"- Bệnh sử (HPI): {record.HistoryOfPresentIllness ?? "Chưa ghi nhận"}\n" +
                                $"- Khám thực thể: {record.PhysicalExamination ?? "Chưa ghi nhận"}\n" +
                                $"- Chẩn đoán hiện tại: {record.DiagnosisText ?? "Chưa ghi nhận"}\n" +
                                $"- Hướng xử trí: {record.TreatmentPlan ?? "Chưa ghi nhận"}\n" +
                                $"- Chẩn đoán phân biệt: {record.DifferentialDiagnoses ?? "Chưa ghi nhận"}\n" +
                                $"- Kế hoạch theo dõi: {record.FollowUpPlan ?? "Chưa ghi nhận"}\n" +
                                $"- Tiền sử bệnh án: {record.Patient.MedicalHistory ?? "Không có"}\n" +
                                $"- Tiền sử dị ứng: {record.Patient.Allergies ?? "Không có"}";
            }
        }

        // 4. Fetch raw AI settings for LLM clients
        var rawSettings = await _aiSettingsService.GetAISettingsRawAsync();

        var pipeline = string.IsNullOrWhiteSpace(dto.Pipeline) || dto.Pipeline == "rag_llm" || dto.Pipeline == "rag_vihealthbert_llm"
            ? (string.IsNullOrWhiteSpace(dto.Pipeline) ? rawSettings.ChatPipeline : dto.Pipeline)
            : rawSettings.ChatPipeline;

        var payload = new
        {
            history = historyPayload,
            context = recordContext,
            pipeline = pipeline,
            disable_rag = dto.DisableRag,
            ai_settings = new
            {
                gemini_api_key = rawSettings.GeminiApiKey,
                gemini_model = rawSettings.GeminiModel,
                gemini_base_url = rawSettings.GeminiBaseUrl,
                ollama_base_url = rawSettings.OllamaBaseUrl,
                ollama_model = rawSettings.OllamaModel,
                provider_priority = rawSettings.ProviderPriority
            }
        };

        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(60);

            var response = await httpClient.PostAsJsonAsync($"{_aiServiceUrl}/api/chat", payload);
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                _logger.LogError("Flask chat API failed: {StatusCode} - {Error}", response.StatusCode, errorText);
                return await CreateSystemErrorMessageAsync(sessionId, "AI service tạm thời không phản hồi. Vui lòng kiểm tra cấu hình hoặc thử lại sau.");
            }

            var result = await response.Content.ReadFromJsonAsync<FlaskChatResponse>();
            if (result == null || !result.Success || string.IsNullOrEmpty(result.Content))
            {
                return await CreateSystemErrorMessageAsync(sessionId, "Lỗi định dạng phản hồi từ AI service.");
            }

            // 5. Save assistant message and update session metadata
            var assistantMessage = new AIChatMessage
            {
                SessionId = sessionId,
                Role = "model",
                Content = result.Content,
                CreatedAt = DateTime.UtcNow
            };
            _context.AIChatMessages.Add(assistantMessage);

            session.LastMessageAt = DateTime.UtcNow;
            session.ProviderUsed = result.Provider_Used ?? rawSettings.ProviderPriority.Split('_')[0];
            await _context.SaveChangesAsync();

            return new AIChatMessageDto
            {
                MessageId = assistantMessage.MessageId,
                SessionId = assistantMessage.SessionId,
                Role = assistantMessage.Role,
                Content = assistantMessage.Content,
                ContextJson = assistantMessage.ContextJson,
                CreatedAt = assistantMessage.CreatedAt
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while sending chat message for session {SessionId}", sessionId);
            return await CreateSystemErrorMessageAsync(sessionId, $"Có lỗi xảy ra: {ex.Message}");
        }
    }

    private async Task<AIChatMessageDto> CreateSystemErrorMessageAsync(int sessionId, string errorMessage)
    {
        var sysMessage = new AIChatMessage
        {
            SessionId = sessionId,
            Role = "model",
            Content = $"⚠️ [LỖI HỆ THỐNG] {errorMessage}",
            CreatedAt = DateTime.UtcNow
        };
        _context.AIChatMessages.Add(sysMessage);
        await _context.SaveChangesAsync();

        return new AIChatMessageDto
        {
            MessageId = sysMessage.MessageId,
            SessionId = sysMessage.SessionId,
            Role = sysMessage.Role,
            Content = sysMessage.Content,
            CreatedAt = sysMessage.CreatedAt
        };
    }

    // Helper classes for JSON deserialization
    private class FlaskChatResponse
    {
        public bool Success { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? Provider_Used { get; set; }
    }
}
