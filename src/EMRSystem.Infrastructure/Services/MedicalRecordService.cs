using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _aiServiceUrl;

    public MedicalRecordService(
        ApplicationDbContext context,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _aiServiceUrl = configuration["AIService:BaseUrl"] ?? "http://localhost:5000";
    }

    public async Task<MedicalRecordDto?> CreateAsync(CreateMedicalRecordDto dto, int userId)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == dto.PatientId && p.IsActive);
        if (patient == null)
        {
            return null;
        }

        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.DoctorId == dto.DoctorId && d.IsActive);
        if (doctor == null)
        {
            return null;
        }

        var record = new MedicalRecord
        {
            RecordCode = await GenerateRecordCodeAsync(),
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            UserId = userId,
            VisitDate = DateTime.Today,
            ChiefComplaint = dto.ChiefComplaint,
            VitalSigns = dto.VitalSigns == null ? null : JsonSerializer.Serialize(dto.VitalSigns),
            ClinicalNotes = dto.ClinicalNotes,
            StatusId = 1,
            CreatedAt = DateTime.UtcNow
        };

        _context.MedicalRecords.Add(record);
        await _context.SaveChangesAsync();

        await SyncSymptomsAsync(record.RecordId, dto.SymptomIds, dto.CustomSymptoms);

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
                    .ThenInclude(f => f!.ActualDisease)
            .Include(r => r.Prescription)
            .FirstOrDefaultAsync(r => r.RecordId == recordId);

        if (record == null)
        {
            return null;
        }

        return await MapToMedicalRecordDtoAsync(record);
    }

    public async Task<IReadOnlyList<MedicalRecordListDto>> GetByPatientAsync(int patientId)
    {
        return await _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.Status)
            .Where(r => r.PatientId == patientId)
            .OrderByDescending(r => r.VisitDate)
            .ThenByDescending(r => r.CreatedAt)
            .Select(r => new MedicalRecordListDto
            {
                RecordId = r.RecordId,
                RecordCode = r.RecordCode,
                PatientId = r.PatientId,
                PatientName = r.Patient.FullName,
                DoctorName = r.Doctor.FullName,
                VisitDate = r.VisitDate,
                StatusCode = r.Status.StatusCode,
                StatusName = r.Status.StatusName,
                ChiefComplaint = r.ChiefComplaint,
                DiagnosisText = r.DiagnosisText
            })
            .ToListAsync();
    }

    public async Task<bool> UpdateVitalSignsAsync(int recordId, UpdateVitalSignsDto dto)
    {
        var record = await _context.MedicalRecords.FindAsync(recordId);
        if (record == null)
        {
            return false;
        }

        record.VitalSigns = JsonSerializer.Serialize(dto.VitalSigns);
        record.ClinicalNotes = dto.ClinicalNotes;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateSymptomsAsync(int recordId, UpdateSymptomsDto dto)
    {
        var recordExists = await _context.MedicalRecords.AnyAsync(r => r.RecordId == recordId);
        if (!recordExists)
        {
            return false;
        }

        await SyncSymptomsAsync(recordId, dto.SymptomIds, dto.CustomSymptoms);
        return true;
    }

    public async Task<bool> UpdateDiagnosisAsync(int recordId, UpdateDiagnosisDto dto)
    {
        var record = await _context.MedicalRecords.FindAsync(recordId);
        if (record == null)
        {
            return false;
        }

        record.DiseaseId = dto.DiseaseId;
        record.DiagnosisText = dto.DiagnosisText;
        record.TreatmentPlan = dto.TreatmentPlan;
        record.ClinicalNotes = dto.ClinicalNotes;
        record.StatusId = 3;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<AISuggestionDto?> RequestAIPredictionAsync(int recordId, AIPredictRequestDto dto)
    {
        var record = await _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.RecordSymptoms)
            .Include(r => r.AISuggestion)
            .FirstOrDefaultAsync(r => r.RecordId == recordId);

        if (record == null)
        {
            return null;
        }

        var predictionRequest = BuildPredictionRequest(record, dto);
        var prediction = await TryGetPredictionAsync(predictionRequest);

        if (prediction == null)
        {
            return await CreateMockSuggestionAsync(record);
        }

        var suggestion = record.AISuggestion ?? new AISuggestion
        {
            RecordId = recordId
        };

        suggestion.SuggestedDiagnosis = prediction.SuggestedDiagnosis;
        suggestion.ModelVersion = prediction.ModelVersion;
        suggestion.CreatedAt = DateTime.UtcNow;

        if (record.AISuggestion == null)
        {
            _context.AISuggestions.Add(suggestion);
        }

        await _context.SaveChangesAsync();

        return new AISuggestionDto
        {
            SuggestionId = suggestion.SuggestionId,
            SuggestedDiagnosis = suggestion.SuggestedDiagnosis,
            DiseaseId = prediction.DiseaseId,
            DiseaseName = prediction.DiseaseName,
            Icd10Code = prediction.Icd10Code,
            Confidence = prediction.Confidence,
            ModelVersion = suggestion.ModelVersion,
            CreatedAt = suggestion.CreatedAt,
            Candidates = prediction.Candidates
        };
    }

    public async Task<bool> SubmitAIFeedbackAsync(int recordId, int doctorId, AIFeedbackRequestDto dto)
    {
        var suggestion = await _context.AISuggestions
            .Include(s => s.AIFeedback)
            .FirstOrDefaultAsync(s => s.RecordId == recordId);

        if (suggestion == null)
        {
            return false;
        }

        if (suggestion.AIFeedback != null)
        {
            suggestion.AIFeedback.IsAccepted = dto.IsAccepted;
            suggestion.AIFeedback.ActualDiseaseId = dto.ActualDiseaseId;
            suggestion.AIFeedback.Comment = dto.Comment;
            suggestion.AIFeedback.FeedbackAt = DateTime.UtcNow;
        }
        else
        {
            _context.AIFeedbacks.Add(new AIFeedback
            {
                SuggestionId = suggestion.SuggestionId,
                DoctorId = doctorId,
                IsAccepted = dto.IsAccepted,
                ActualDiseaseId = dto.ActualDiseaseId,
                Comment = dto.Comment,
                FeedbackAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<MedicalRecordDto> MapToMedicalRecordDtoAsync(MedicalRecord record)
    {
        var dto = new MedicalRecordDto
        {
            RecordId = record.RecordId,
            RecordCode = record.RecordCode,
            PatientId = record.PatientId,
            PatientName = record.Patient.FullName,
            PatientDateOfBirth = record.Patient.DateOfBirth,
            PatientGender = record.Patient.Gender,
            DoctorId = record.DoctorId,
            DoctorName = record.Doctor.FullName,
            VisitDate = record.VisitDate,
            ChiefComplaint = record.ChiefComplaint,
            VitalSigns = DeserializeVitalSigns(record.VitalSigns),
            ClinicalNotes = record.ClinicalNotes,
            DiseaseId = record.DiseaseId,
            DiseaseName = record.Disease?.DiseaseName,
            DiseaseIcd10Code = record.Disease?.Icd10Code,
            DiagnosisText = record.DiagnosisText,
            TreatmentPlan = record.TreatmentPlan,
            StatusCode = record.Status.StatusCode,
            StatusName = record.Status.StatusName,
            Symptoms = record.RecordSymptoms
                .OrderBy(rs => rs.Symptom.SymptomName)
                .Select(rs => new SymptomDto
                {
                    SymptomId = rs.SymptomId,
                    SymptomName = rs.Symptom.SymptomName,
                    SymptomCode = rs.Symptom.SymptomCode,
                    Note = rs.Note
                })
                .ToList(),
            Prescription = record.Prescription == null
                ? null
                : new PrescriptionSummaryDto
                {
                    PrescriptionId = record.Prescription.PrescriptionId,
                    PrescriptionCode = record.Prescription.PrescriptionCode,
                    CreatedAt = record.Prescription.CreatedAt
                },
            CreatedAt = record.CreatedAt
        };

        if (record.AISuggestion != null)
        {
            dto.AISuggestion = new AISuggestionDto
            {
                SuggestionId = record.AISuggestion.SuggestionId,
                SuggestedDiagnosis = record.AISuggestion.SuggestedDiagnosis,
                ModelVersion = record.AISuggestion.ModelVersion,
                CreatedAt = record.AISuggestion.CreatedAt,
                Feedback = record.AISuggestion.AIFeedback == null
                    ? null
                    : new AIFeedbackDto
                    {
                        FeedbackId = record.AISuggestion.AIFeedback.FeedbackId,
                        IsAccepted = record.AISuggestion.AIFeedback.IsAccepted,
                        ActualDiseaseId = record.AISuggestion.AIFeedback.ActualDiseaseId,
                        ActualDiseaseName = record.AISuggestion.AIFeedback.ActualDisease?.DiseaseName,
                        Comment = record.AISuggestion.AIFeedback.Comment,
                        FeedbackAt = record.AISuggestion.AIFeedback.FeedbackAt
                    }
            };

            var enriched = await TryGetPredictionAsync(new AIPredictRequestDto
            {
                SymptomIds = record.RecordSymptoms.Select(rs => rs.SymptomId).ToList(),
                Age = CalculateAge(record.Patient.DateOfBirth),
                Gender = record.Patient.Gender
            });

            if (enriched != null)
            {
                dto.AISuggestion.DiseaseId = enriched.DiseaseId;
                dto.AISuggestion.DiseaseName = enriched.DiseaseName;
                dto.AISuggestion.Icd10Code = enriched.Icd10Code;
                dto.AISuggestion.Confidence = enriched.Confidence;
                dto.AISuggestion.Candidates = enriched.Candidates;
            }
        }

        return dto;
    }

    private async Task SyncSymptomsAsync(int recordId, IEnumerable<int>? symptomIds, IEnumerable<string>? customSymptoms)
    {
        var existing = await _context.RecordSymptoms
            .Where(rs => rs.RecordId == recordId)
            .ToListAsync();

        if (existing.Count > 0)
        {
            _context.RecordSymptoms.RemoveRange(existing);
        }

        var resolvedIds = new HashSet<int>();

        if (symptomIds != null)
        {
            var validIds = await _context.Symptoms
                .Where(s => symptomIds.Contains(s.SymptomId))
                .Select(s => s.SymptomId)
                .ToListAsync();

            foreach (var symptomId in validIds)
            {
                resolvedIds.Add(symptomId);
            }
        }

        if (customSymptoms != null)
        {
            foreach (var rawName in customSymptoms)
            {
                var symptomName = rawName?.Trim();
                if (string.IsNullOrWhiteSpace(symptomName))
                {
                    continue;
                }

                var symptom = await _context.Symptoms
                    .FirstOrDefaultAsync(s => s.SymptomName.ToLower() == symptomName.ToLower());

                if (symptom == null)
                {
                    symptom = new Symptom
                    {
                        SymptomName = symptomName,
                        SymptomCode = $"CUS-{Guid.NewGuid():N}"[..12].ToUpperInvariant(),
                        Description = "Custom symptom created from medical record workflow."
                    };

                    _context.Symptoms.Add(symptom);
                    await _context.SaveChangesAsync();
                }

                resolvedIds.Add(symptom.SymptomId);
            }
        }

        foreach (var symptomId in resolvedIds)
        {
            _context.RecordSymptoms.Add(new RecordSymptom
            {
                RecordId = recordId,
                SymptomId = symptomId,
                AddedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
    }

    private async Task<AISuggestionDto> CreateMockSuggestionAsync(MedicalRecord record)
    {
        var suggestion = record.AISuggestion ?? new AISuggestion
        {
            RecordId = record.RecordId
        };

        suggestion.SuggestedDiagnosis = "AI prediction unavailable";
        suggestion.ModelVersion = "fallback";
        suggestion.CreatedAt = DateTime.UtcNow;

        if (record.AISuggestion == null)
        {
            _context.AISuggestions.Add(suggestion);
        }

        await _context.SaveChangesAsync();

        return new AISuggestionDto
        {
            SuggestionId = suggestion.SuggestionId,
            SuggestedDiagnosis = suggestion.SuggestedDiagnosis,
            ModelVersion = suggestion.ModelVersion,
            CreatedAt = suggestion.CreatedAt
        };
    }

    private AIPredictRequestDto BuildPredictionRequest(MedicalRecord record, AIPredictRequestDto dto)
    {
        return new AIPredictRequestDto
        {
            SymptomIds = dto.SymptomIds.Count > 0
                ? dto.SymptomIds
                : record.RecordSymptoms.Select(rs => rs.SymptomId).ToList(),
            Age = dto.Age > 0 ? dto.Age : CalculateAge(record.Patient.DateOfBirth),
            Gender = string.IsNullOrWhiteSpace(dto.Gender) ? record.Patient.Gender : dto.Gender
        };
    }

    private async Task<PredictionResult?> TryGetPredictionAsync(AIPredictRequestDto dto)
    {
        if (dto.SymptomIds.Count == 0)
        {
            return null;
        }

        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(5);

            var response = await httpClient.PostAsJsonAsync(
                $"{_aiServiceUrl}/api/predict",
                new
                {
                    symptom_ids = dto.SymptomIds,
                    age = dto.Age,
                    gender = dto.Gender
                });

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<FlaskPredictionResponse>();
            if (result?.Success != true || result.Data == null)
            {
                return null;
            }

            return new PredictionResult
            {
                SuggestedDiagnosis = result.Data.SuggestedDiagnosis,
                DiseaseId = result.Data.DiseaseId,
                DiseaseName = result.Data.DiseaseName,
                Icd10Code = result.Data.Icd10Code,
                Confidence = result.Data.Confidence,
                ModelVersion = result.Data.ModelVersion,
                Candidates = BuildCandidates(result.Data.Details)
            };
        }
        catch
        {
            return null;
        }
    }

    private static List<AIDiagnosisCandidateDto> BuildCandidates(FlaskPredictionDetails? details)
    {
        if (details == null)
        {
            return new List<AIDiagnosisCandidateDto>();
        }

        var candidates = new[]
        {
            MapCandidate("Random Forest", details.RandomForest),
            MapCandidate("SVM", details.Svm),
            MapCandidate("Logistic Regression", details.LogisticRegression)
        }
        .Where(candidate => candidate != null)
        .Cast<AIDiagnosisCandidateDto>()
        .OrderByDescending(candidate => candidate.Confidence)
        .ToList();

        return candidates;
    }

    private static AIDiagnosisCandidateDto? MapCandidate(string source, FlaskPredictionCandidate? candidate)
    {
        if (candidate == null)
        {
            return null;
        }

        return new AIDiagnosisCandidateDto
        {
            Source = source,
            DiseaseId = candidate.DiseaseId,
            DiseaseName = candidate.DiseaseName,
            Icd10Code = candidate.Icd10Code,
            Confidence = candidate.Confidence
        };
    }

    private static VitalSignsDto? DeserializeVitalSigns(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<VitalSignsDto>(json);
        }
        catch
        {
            return null;
        }
    }

    private static int CalculateAge(DateTime dateOfBirth)
    {
        var today = DateTime.Today;
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth.Date > today.AddYears(-age))
        {
            age--;
        }

        return age;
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

        var lastNumber = int.Parse(lastRecord.RecordCode[prefix.Length..]);
        return $"{prefix}{lastNumber + 1:D4}";
    }
}

internal sealed class PredictionResult
{
    public string SuggestedDiagnosis { get; set; } = string.Empty;
    public int DiseaseId { get; set; }
    public string DiseaseName { get; set; } = string.Empty;
    public string Icd10Code { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public string ModelVersion { get; set; } = string.Empty;
    public List<AIDiagnosisCandidateDto> Candidates { get; set; } = new();
}

internal sealed class FlaskPredictionResponse
{
    public bool Success { get; set; }
    public FlaskPredictionData? Data { get; set; }
}

internal sealed class FlaskPredictionData
{
    [JsonPropertyName("suggested_diagnosis")]
    public string SuggestedDiagnosis { get; set; } = string.Empty;

    [JsonPropertyName("disease_id")]
    public int DiseaseId { get; set; }

    [JsonPropertyName("disease_name")]
    public string DiseaseName { get; set; } = string.Empty;

    [JsonPropertyName("icd10_code")]
    public string Icd10Code { get; set; } = string.Empty;

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    [JsonPropertyName("model_version")]
    public string ModelVersion { get; set; } = string.Empty;

    [JsonPropertyName("details")]
    public FlaskPredictionDetails? Details { get; set; }
}

internal sealed class FlaskPredictionDetails
{
    [JsonPropertyName("random_forest")]
    public FlaskPredictionCandidate? RandomForest { get; set; }

    [JsonPropertyName("svm")]
    public FlaskPredictionCandidate? Svm { get; set; }

    [JsonPropertyName("logistic_regression")]
    public FlaskPredictionCandidate? LogisticRegression { get; set; }
}

internal sealed class FlaskPredictionCandidate
{
    [JsonPropertyName("disease_id")]
    public int DiseaseId { get; set; }

    [JsonPropertyName("disease_name")]
    public string DiseaseName { get; set; } = string.Empty;

    [JsonPropertyName("icd10_code")]
    public string Icd10Code { get; set; } = string.Empty;

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }
}
