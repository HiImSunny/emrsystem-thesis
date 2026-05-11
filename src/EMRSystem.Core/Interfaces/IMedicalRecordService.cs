using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IMedicalRecordService
{
    Task<MedicalRecordDto?> CreateAsync(CreateMedicalRecordDto dto, int userId);
    Task<MedicalRecordDto?> GetByIdAsync(int recordId);
    Task<bool> UpdateVitalSignsAsync(int recordId, UpdateVitalSignsDto dto);
    Task<bool> UpdateDiagnosisAsync(int recordId, UpdateDiagnosisDto dto);
    Task<AISuggestionDto?> RequestAIPredictionAsync(int recordId, AIPredictRequestDto dto);
    Task<bool> SubmitAIFeedbackAsync(int recordId, int doctorId, AIFeedbackRequestDto dto);
}
