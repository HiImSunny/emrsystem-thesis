using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;
using System.Net.Http.Json;

namespace EMRSystem.Infrastructure.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _aiServiceUrl;

    public MedicalRecordService(ApplicationDbContext context, IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _aiServiceUrl = configuration["AIService:BaseUrl"] ?? "http://localhost:5000";
    }

    public async Task<MedicalRecordDto?> CreateAsync(CreateMedicalRecordDto dto, int userId)
    {
        var patient = await _context.Patients.FindAsync(dto.PatientId);
        if (patient == null) return null;

        var doctor = await _context.Doctors.FindAsync(dto.DoctorId);
        if (doctor == null) return null;

        var recordCode = await GenerateRecordCodeAsync();

        var record = new MedicalRecord
        {
            RecordCode = recordCode,
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            UserId = userId,
            VisitDate = DateTime.Today,
            ChiefComplaint = dto.ChiefComplaint,
            StatusId = 1, // DRAFT
            CreatedAt = DateTime.UtcNow
        };

        _context.MedicalRecords.Add(record);
        await _context.SaveChangesAsync();

        if (dto.SymptomIds != null && dto.SymptomIds.Any())
        {
            foreach (var symptomId in dto.SymptomIds)
            {
                var recordSymptom = new RecordSymptom
                {
                    RecordId = record.RecordId,
                    SymptomId = symptomId,
                    AddedAt = DateTime.UtcNow
                };
                _context.RecordSymptoms.Add(recordSymptom);
            }
            await _context.SaveChangesAsync();
        }

        return await GetByIdAsync(record.RecordId);
    }

    public async Task<MedicalRecordDto?> GetByIdAsync(int recordId)
    {
        var record = await _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.Disease)
            .Include(r => r.Status)
            .Include(r => r.RecordSymptoms)
                .ThenInclude(rs => rs.Symptom)
            .Include(r => r.AISuggestion)
                .ThenInclude(s => s!.AIFeedback)
            .FirstOrDefaultAsync(r => r.RecordId == recordId);

        if (record == null) return null;

        VitalSignsDto? vitalSigns = null;
        if (!string.IsNullOrEmpty(record.VitalSigns))
        {
            try
            {
                vitalSigns = JsonSerializer.Deserialize<VitalSignsDto>(record.VitalSigns);
            }
            catch { }
        }

        return new MedicalRecordDto
        {
            RecordId = record.RecordId,
            RecordCode = record.RecordCode,
            PatientId = record.PatientId,
            PatientName = record.Patient.FullName,
            DoctorId = record.DoctorId,
            DoctorName = record.Doctor.FullName,
            VisitDate = record.VisitDate,
            ChiefComplaint = record.ChiefComplaint,
            VitalSigns = vitalSigns,
            ClinicalNotes = record.ClinicalNotes,
            DiseaseId = record.DiseaseId,
            DiseaseName = record.Disease?.DiseaseName,
            DiagnosisText = record.DiagnosisText,
            TreatmentPlan = record.TreatmentPlan,
            StatusCode = record.Status.StatusCode,
            StatusName = record.Status.StatusName,
            Symptoms = record.RecordSymptoms.Select(rs => new SymptomDto
            {
                SymptomId = rs.SymptomId,
                SymptomName = rs.Symptom.SymptomName,
                Note = rs.Note
            }).ToList(),
            AISuggestion = record.AISuggestion == null ? null : new AISuggestionDto
            {
                SuggestionId = record.AISuggestion.SuggestionId,
                SuggestedDiagnosis = record.AISuggestion.SuggestedDiagnosis,
                ModelVersion = record.AISuggestion.ModelVersion,
                CreatedAt = record.AISuggestion.CreatedAt,
                Feedback = record.AISuggestion.AIFeedback == null ? null : new AIFeedbackDto
                {
                    FeedbackId = record.AISuggestion.AIFeedback.FeedbackId,
                    IsAccepted = record.AISuggestion.AIFeedback.IsAccepted,
                    ActualDiseaseId = record.AISuggestion.AIFeedback.ActualDiseaseId,
                    Comment = record.AISuggestion.AIFeedback.Comment,
                    FeedbackAt = record.AISuggestion.AIFeedback.FeedbackAt
                }
            },
            CreatedAt = record.CreatedAt
        };
    }

    public async Task<bool> UpdateVitalSignsAsync(int recordId, UpdateVitalSignsDto dto)
    {
        var record = await _context.MedicalRecords.FindAsync(recordId);
        if (record == null) return false;

        record.VitalSigns = JsonSerializer.Serialize(dto.VitalSigns);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateDiagnosisAsync(int recordId, UpdateDiagnosisDto dto)
    {
        var record = await _context.MedicalRecords.FindAsync(recordId);
        if (record == null) return false;

        record.DiseaseId = dto.DiseaseId;
        record.DiagnosisText = dto.DiagnosisText;
        record.TreatmentPlan = dto.TreatmentPlan;
        record.ClinicalNotes = dto.ClinicalNotes;
        record.StatusId = 3; // COMPLETED

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<AISuggestionDto?> RequestAIPredictionAsync(int recordId, AIPredictRequestDto dto)
    {
        var record = await _context.MedicalRecords.FindAsync(recordId);
        if (record == null) return null;

        try
        {
            // Call Flask AI service
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            var requestBody = new
            {
                symptom_ids = dto.SymptomIds,
                age = dto.Age,
                gender = dto.Gender
            };

            var response = await httpClient.PostAsJsonAsync(
                $"{_aiServiceUrl}/api/predict",
                requestBody
            );

            if (!response.IsSuccessStatusCode)
            {
                // Fallback to mock if AI service fails
                return await CreateMockSuggestion(recordId);
            }

            var result = await response.Content.ReadFromJsonAsync<FlaskPredictionResponse>();
            if (result?.Success != true || result.Data == null)
            {
                return await CreateMockSuggestion(recordId);
            }

            var suggestion = new AISuggestion
            {
                RecordId = recordId,
                SuggestedDiagnosis = result.Data.SuggestedDiagnosis,
                ModelVersion = result.Data.ModelVersion,
                CreatedAt = DateTime.UtcNow
            };

            _context.AISuggestions.Add(suggestion);
            await _context.SaveChangesAsync();

            return new AISuggestionDto
            {
                SuggestionId = suggestion.SuggestionId,
                SuggestedDiagnosis = suggestion.SuggestedDiagnosis,
                ModelVersion = suggestion.ModelVersion,
                CreatedAt = suggestion.CreatedAt
            };
        }
        catch (Exception)
        {
            // Fallback to mock on error
            return await CreateMockSuggestion(recordId);
        }
    }

    private async Task<AISuggestionDto> CreateMockSuggestion(int recordId)
    {
        var mockDiagnosis = "AI prediction: Service unavailable - mock response";

        var suggestion = new AISuggestion
        {
            RecordId = recordId,
            SuggestedDiagnosis = mockDiagnosis,
            ModelVersion = "v1.0.0-fallback",
            CreatedAt = DateTime.UtcNow
        };

        _context.AISuggestions.Add(suggestion);
        await _context.SaveChangesAsync();

        return new AISuggestionDto
        {
            SuggestionId = suggestion.SuggestionId,
            SuggestedDiagnosis = suggestion.SuggestedDiagnosis,
            ModelVersion = suggestion.ModelVersion,
            CreatedAt = suggestion.CreatedAt
        };
    }

    public async Task<bool> SubmitAIFeedbackAsync(int recordId, int doctorId, AIFeedbackRequestDto dto)
    {
        var suggestion = await _context.AISuggestions
            .FirstOrDefaultAsync(s => s.RecordId == recordId);

        if (suggestion == null) return false;

        var feedback = new AIFeedback
        {
            SuggestionId = suggestion.SuggestionId,
            DoctorId = doctorId,
            IsAccepted = dto.IsAccepted,
            ActualDiseaseId = dto.ActualDiseaseId,
            Comment = dto.Comment,
            FeedbackAt = DateTime.UtcNow
        };

        _context.AIFeedbacks.Add(feedback);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<string> GenerateRecordCodeAsync()
    {
        var today = DateTime.Today;
        var prefix = $"MR{today:yyyyMMdd}";

        var lastRecord = await _context.MedicalRecords
            .Where(r => r.RecordCode.StartsWith(prefix))
            .OrderByDescending(r => r.RecordCode)
            .FirstOrDefaultAsync();

        if (lastRecord == null)
        {
            return $"{prefix}0001";
        }

        var lastNumber = int.Parse(lastRecord.RecordCode.Substring(prefix.Length));
        return $"{prefix}{(lastNumber + 1):D4}";
    }
}

// Flask API response models
internal class FlaskPredictionResponse
{
    public bool Success { get; set; }
    public FlaskPredictionData? Data { get; set; }
}

internal class FlaskPredictionData
{
    public string SuggestedDiagnosis { get; set; } = string.Empty;
    public int DiseaseId { get; set; }
    public string DiseaseName { get; set; } = string.Empty;
    public string Icd10Code { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public string ModelVersion { get; set; } = string.Empty;
}

