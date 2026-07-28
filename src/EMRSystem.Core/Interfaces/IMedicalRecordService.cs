using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IMedicalRecordService
{
    Task<MedicalRecordDto?> CreateAsync(CreateMedicalRecordDto dto, int userId, string requesterRole);
    Task<MedicalRecordDto?> GetByIdAsync(int recordId, int? requesterUserId = null, string? requesterRole = null);
    Task<IReadOnlyList<MedicalRecordListDto>> GetByPatientAsync(int patientId, int? requesterUserId = null, string? requesterRole = null);
    Task<bool> UpdateVitalSignsAsync(int recordId, UpdateVitalSignsDto dto, int requesterUserId, string requesterRole);
    Task<bool> UpdateSymptomsAsync(int recordId, UpdateSymptomsDto dto, int requesterUserId, string requesterRole);
    Task<bool> UpdateDiagnosisAsync(int recordId, UpdateDiagnosisDto dto, int requesterUserId, string requesterRole);
    Task<bool> UpdateStatusAsync(int recordId, UpdateMedicalRecordStatusDto dto, int requesterUserId, string requesterRole);
    Task<MedicalRecordPrintDto?> GetPrintDataAsync(int recordId, int requesterUserId, string requesterRole);
    Task<AISuggestionDto?> RequestAIDiagnosisV5Async(int recordId, int requesterUserId, string requesterRole);
    Task<ClinicalSupportResponseDto?> RequestClinicalSupportAsync(int recordId, int requesterUserId, string requesterRole, ClinicalSupportRequestDto dto);
    Task<ClinicalRoutingResponseDto?> GetClinicalRoutingAsync(int recordId, int requesterUserId, string requesterRole);
    Task<bool> SubmitAIFeedbackAsync(int recordId, int doctorId, AIFeedbackRequestDto dto);
    Task<string?> GenerateClinicalSummaryAsync(int recordId, int requesterUserId, string requesterRole, UpdateDiagnosisDto? draftDto = null);
}
