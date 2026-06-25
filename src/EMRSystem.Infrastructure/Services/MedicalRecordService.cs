using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Configuration;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<MedicalRecordService> _logger;
    private readonly SystemSettingsStore _systemSettingsStore;
    private readonly IAISettingsService _aiSettingsService;
    private readonly string _aiServiceUrl;

    public MedicalRecordService(
        ApplicationDbContext context,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<MedicalRecordService> logger,
        SystemSettingsStore systemSettingsStore,
        IAISettingsService aiSettingsService)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _systemSettingsStore = systemSettingsStore;
        _aiSettingsService = aiSettingsService;
        _aiServiceUrl = configuration["AIService:BaseUrl"] ?? "http://localhost:5000";
    }

    public async Task<MedicalRecordDto?> CreateAsync(CreateMedicalRecordDto dto, int userId, string requesterRole)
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

        var scopedDoctorId = await ResolveScopedDoctorIdAsync(userId, requesterRole);
        if (IsDoctorRole(requesterRole) && scopedDoctorId != dto.DoctorId)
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
        await TryCompleteMatchingAppointmentAsync(record.PatientId, record.DoctorId, record.VisitDate);

        return await GetByIdAsync(record.RecordId, userId, requesterRole);
    }

    public async Task<MedicalRecordDto?> GetByIdAsync(int recordId, int? requesterUserId = null, string? requesterRole = null)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var query = _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
                .ThenInclude(d => d.User)
            .Include(r => r.Disease)
            .Include(r => r.Status)
            .Include(r => r.RecordSymptoms)
                .ThenInclude(rs => rs.Symptom)
            .Include(r => r.AISuggestion)
                .ThenInclude(s => s!.AIFeedback)
                    .ThenInclude(f => f!.ActualDisease)
            .Include(r => r.Prescription)
            .AsQueryable();

        query = ApplyMedicalRecordAccessScope(query, requesterRole, scopedDoctorId);
        var record = await query.FirstOrDefaultAsync(r => r.RecordId == recordId);

        if (record == null)
        {
            return null;
        }

        return await MapToMedicalRecordDtoAsync(record);
    }

    public async Task<IReadOnlyList<MedicalRecordListDto>> GetByPatientAsync(int patientId, int? requesterUserId = null, string? requesterRole = null)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        _logger.LogInformation("GetByPatientAsync: patientId={PatientId}, role={Role}, requesterUserId={RequesterUserId}, scopedDoctorId={ScopedDoctorId}",
            patientId, requesterRole, requesterUserId, scopedDoctorId);
        var query = _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
                .ThenInclude(d => d.User)
            .Include(r => r.Status)
            .Where(r => r.PatientId == patientId);

        query = ApplyMedicalRecordAccessScope(query, requesterRole, scopedDoctorId);

        var records = await query
            .OrderByDescending(r => r.VisitDate)
            .ThenByDescending(r => r.CreatedAt)
            .Select(r => new MedicalRecordListDto
            {
                RecordId = r.RecordId,
                RecordCode = r.RecordCode,
                PatientId = r.PatientId,
                PatientName = r.Patient.FullName,
                DoctorName = r.Doctor.User != null ? r.Doctor.User.FullName : string.Empty,
                VisitDate = r.VisitDate,
                StatusCode = r.Status.StatusCode,
                StatusName = r.Status.StatusName,
                ChiefComplaint = r.ChiefComplaint,
                DiagnosisText = r.DiagnosisText
            })
            .ToListAsync();

        _logger.LogInformation("GetByPatientAsync result: patientId={PatientId}, returnedCount={ReturnedCount}",
            patientId, records.Count);

        return records;
    }

    public async Task<bool> UpdateVitalSignsAsync(int recordId, UpdateVitalSignsDto dto, int requesterUserId, string requesterRole)
    {
        var record = await GetAccessibleRecordForWriteAsync(recordId, requesterUserId, requesterRole);
        if (record == null)
        {
            return false;
        }

        record.VitalSigns = JsonSerializer.Serialize(dto.VitalSigns);
        record.ClinicalNotes = dto.ClinicalNotes;
        record.HistoryOfPresentIllness = dto.HistoryOfPresentIllness;
        record.PhysicalExamination = dto.PhysicalExamination;
        if (record.StatusId == 1)
        {
            record.StatusId = 2;
        }
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateSymptomsAsync(int recordId, UpdateSymptomsDto dto, int requesterUserId, string requesterRole)
    {
        var record = await GetAccessibleRecordForWriteAsync(recordId, requesterUserId, requesterRole);
        if (record == null)
        {
            return false;
        }

        await SyncSymptomsAsync(recordId, dto.SymptomIds, dto.CustomSymptoms);
        if (record.StatusId == 1)
        {
            record.StatusId = 2;
            await _context.SaveChangesAsync();
        }
        return true;
    }

    public async Task<bool> UpdateDiagnosisAsync(int recordId, UpdateDiagnosisDto dto, int requesterUserId, string requesterRole)
    {
        var record = await GetAccessibleRecordForWriteAsync(recordId, requesterUserId, requesterRole);
        if (record == null)
        {
            return false;
        }

        record.DiseaseId = dto.DiseaseId;
        record.DiagnosisText = dto.DiagnosisText;
        record.TreatmentPlan = dto.TreatmentPlan;
        record.ClinicalNotes = dto.ClinicalNotes;
        record.PhysicalExamination = dto.PhysicalExamination;
        record.HistoryOfPresentIllness = dto.HistoryOfPresentIllness;
        record.DifferentialDiagnoses = dto.DifferentialDiagnoses;
        record.FollowUpPlan = dto.FollowUpPlan;
        record.StatusId = 3;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateStatusAsync(int recordId, UpdateMedicalRecordStatusDto dto, int requesterUserId, string requesterRole)
    {
        var record = await GetAccessibleRecordForWriteAsync(recordId, requesterUserId, requesterRole, allowAdminArchive: true);
        if (record == null)
        {
            return false;
        }

        MedicalRecordStatus? status = null;
        if (dto.StatusId.HasValue)
        {
            status = await _context.MedicalRecordStatuses
                .FirstOrDefaultAsync(item => item.StatusId == dto.StatusId.Value);
        }
        else if (!string.IsNullOrEmpty(dto.StatusCode))
        {
            status = await _context.MedicalRecordStatuses
                .FirstOrDefaultAsync(item => item.StatusCode == dto.StatusCode);
        }

        if (status == null)
        {
            return false;
        }

        if (!IsAdminRole(requesterRole) && string.Equals(status.StatusCode, "ARCHIVED", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        record.StatusId = status.StatusId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<MedicalRecordPrintDto?> GetPrintDataAsync(int recordId, int requesterUserId, string requesterRole)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var query = _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
                .ThenInclude(d => d.User)
            .Include(r => r.Disease)
            .Include(r => r.Status)
            .Include(r => r.RecordSymptoms)
                .ThenInclude(rs => rs.Symptom)
            .Include(r => r.AISuggestion)
            .AsQueryable();

        query = ApplyMedicalRecordAccessScope(query, requesterRole, scopedDoctorId);
        var record = await query.FirstOrDefaultAsync(r => r.RecordId == recordId);
        if (record == null)
        {
            return null;
        }

        var settings = await GetSystemSettingsSnapshotAsync();
        return new MedicalRecordPrintDto
        {
            RecordCode = record.RecordCode,
            VisitDate = record.VisitDate,
            FacilityName = settings.FacilityName,
            FacilityAddress = settings.FacilityAddress,
            FacilityCode = settings.FacilityCode,
            PatientName = record.Patient.FullName,
            PatientDateOfBirth = record.Patient.DateOfBirth,
            PatientGender = record.Patient.Gender,
            PatientAddress = record.Patient.Address,
            DoctorName = record.Doctor.User != null ? record.Doctor.User.FullName : string.Empty,
            DoctorLicenseNumber = record.Doctor.LicenseNumber,
            ChiefComplaint = record.ChiefComplaint,
            VitalSigns = DeserializeVitalSigns(record.VitalSigns),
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
            ClinicalNotes = record.ClinicalNotes,
            PhysicalExamination = record.PhysicalExamination,
            HistoryOfPresentIllness = record.HistoryOfPresentIllness,
            DifferentialDiagnoses = record.DifferentialDiagnoses,
            FollowUpPlan = record.FollowUpPlan,
            DiagnosisText = record.DiagnosisText,
            DiseaseName = record.Disease?.DiseaseName,
            DiseaseIcd10Code = record.Disease?.Icd10Code,
            TreatmentPlan = record.TreatmentPlan,
            StatusName = record.Status.StatusName,
            AISuggestion = record.AISuggestion == null
                ? null
                : new AISuggestionDto
                {
                    SuggestedDiagnosis = record.AISuggestion.SuggestedDiagnosis,
                    ModelVersion = record.AISuggestion.ModelVersion,
                Confidence = record.AISuggestion.Confidence,
                Candidates = DeserializeCandidates(record.AISuggestion.CandidatesJson),
                CreatedAt = record.AISuggestion.CreatedAt
                }
        };
    }

    public async Task<AISuggestionDto?> RequestAIPredictionAsync(int recordId, AIPredictRequestDto dto, int requesterUserId, string requesterRole)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var query = _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.RecordSymptoms)
            .Include(r => r.AISuggestion)
            .AsQueryable();

        query = ApplyMedicalRecordAccessScope(query, requesterRole, scopedDoctorId);
        var record = await query.FirstOrDefaultAsync(r => r.RecordId == recordId);

        if (record == null)
        {
            return null;
        }

        var predictionRequest = BuildPredictionRequest(record, dto);
        var prediction = await TryGetPredictionAsync(predictionRequest);

        if (prediction == null)
        {
            return await CreateUnavailableSuggestionAsync(
                record,
                "AI cần ít nhất một triệu chứng nằm trong bộ từ vựng huấn luyện để phân tích.");
        }

        var suggestion = record.AISuggestion ?? new AISuggestion
        {
            RecordId = recordId
        };

        suggestion.SuggestedDiagnosis = prediction.SuggestedDiagnosis;
        suggestion.ModelVersion = prediction.ModelVersion;
        suggestion.Confidence = prediction.Confidence;
        suggestion.CandidatesJson = prediction.Candidates.Count > 0
            ? JsonSerializer.Serialize(prediction.Candidates)
            : null;
        suggestion.CreatedAt = DateTime.UtcNow;

        if (record.AISuggestion == null)
        {
            _context.AISuggestions.Add(suggestion);
        }

        await _context.SaveChangesAsync();

        return new AISuggestionDto
        {
            SuggestionId = suggestion.SuggestionId,
            IsAvailable = prediction.IsAvailable,
            StatusMessage = prediction.StatusMessage,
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

    public async Task<AISuggestionDto?> RequestAIDiagnosisAsync(int recordId, int requesterUserId, string requesterRole)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var query = _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.RecordSymptoms).ThenInclude(rs => rs.Symptom)
            .Include(r => r.AISuggestion).ThenInclude(s => s!.AIFeedback)
            .AsQueryable();

        query = ApplyMedicalRecordAccessScope(query, requesterRole, scopedDoctorId);
        var record = await query.FirstOrDefaultAsync(r => r.RecordId == recordId);

        if (record == null)
        {
            return null;
        }

        var patient = record.Patient;
        var age = CalculateAge(patient.DateOfBirth);
        var gender = patient.Gender;
        
        VitalSignsDto? vitalSigns = null;
        if (!string.IsNullOrWhiteSpace(record.VitalSigns))
        {
            try
            {
                vitalSigns = JsonSerializer.Deserialize<VitalSignsDto>(record.VitalSigns);
            }
            catch {}
        }

        var symptomNames = record.RecordSymptoms
            .Where(rs => rs.Symptom != null)
            .Select(rs => rs.Symptom.SymptomName)
            .ToList();

        var rawSettings = await _aiSettingsService.GetAISettingsRawAsync();

        var payload = new
        {
            patient_data = new
            {
                age = age,
                gender = gender,
                chief_complaint = record.ChiefComplaint,
                symptoms = symptomNames,
                vitals = new
                {
                    temperature = vitalSigns?.Temperature,
                    blood_pressure = vitalSigns?.BloodPressure,
                    heart_rate = vitalSigns?.HeartRate,
                    respiratory_rate = vitalSigns?.RespiratoryRate,
                    weight = vitalSigns?.Weight,
                    height = vitalSigns?.Height,
                    spo2 = vitalSigns?.SpO2
                },
                history_of_present_illness = record.HistoryOfPresentIllness,
                physical_examination = record.PhysicalExamination,
                medical_history = patient.MedicalHistory,
                allergies = patient.Allergies,
                clinical_notes = record.ClinicalNotes
            },
            ai_settings = new
            {
                gemini_api_key = rawSettings.GeminiApiKey,
                gemini_model = rawSettings.GeminiModel,
                ollama_base_url = rawSettings.OllamaBaseUrl,
                ollama_model = rawSettings.OllamaModel,
                provider_priority = rawSettings.ProviderPriority
            }
        };

        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(45);

            var response = await httpClient.PostAsJsonAsync($"{_aiServiceUrl}/api/diagnose", payload);
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                _logger.LogError("Flask diagnose API failed: {StatusCode} - {Error}", response.StatusCode, errorText);
                return await CreateUnavailableSuggestionAsync(record, $"AI Service returned error: {response.StatusCode}");
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<FlaskDiagnoseResponse>();
            if (apiResponse == null || !apiResponse.Success || apiResponse.Data == null)
            {
                return await CreateUnavailableSuggestionAsync(record, "AI Service returned an invalid response.");
            }

            var diagData = apiResponse.Data;
            
            if (record.AISuggestion != null && record.AISuggestion.AIFeedback != null)
            {
                _context.AIFeedbacks.Remove(record.AISuggestion.AIFeedback);
            }

            var suggestion = record.AISuggestion ?? new AISuggestion
            {
                RecordId = recordId
            };

            int? matchedDiseaseId = null;
            string? cleanIcdCode = null;
            string? cleanDiseaseName = null;

            var match = System.Text.RegularExpressions.Regex.Match(diagData.Suggested_Diagnosis ?? string.Empty, @"\(([^)]+)\)");
            if (match.Success)
            {
                cleanIcdCode = match.Groups[1].Value.Trim();
                cleanDiseaseName = (diagData.Suggested_Diagnosis ?? string.Empty).Replace(match.Value, "").Trim();

                var dbDisease = await _context.Diseases
                    .FirstOrDefaultAsync(d => d.Icd10Code == cleanIcdCode);
                if (dbDisease != null)
                {
                    matchedDiseaseId = dbDisease.DiseaseId;
                }
            }

            var candidates = diagData.Candidates ?? new List<FlaskDiagnoseCandidate>();
            var mappedCandidates = new List<AIDiagnosisCandidateDto>();
            foreach (var c in candidates)
            {
                int? candidateDiseaseId = null;
                if (!string.IsNullOrEmpty(c.Icd10_Code))
                {
                    var dbDisease = await _context.Diseases
                        .FirstOrDefaultAsync(d => d.Icd10Code == c.Icd10_Code.Trim());
                    if (dbDisease != null)
                    {
                        candidateDiseaseId = dbDisease.DiseaseId;
                    }
                }
                mappedCandidates.Add(new AIDiagnosisCandidateDto
                {
                    Icd10Code = c.Icd10_Code ?? string.Empty,
                    DiseaseName = c.Disease_Name ?? string.Empty,
                    Confidence = c.Confidence,
                    Source = c.Source ?? "LLM",
                    DiseaseId = candidateDiseaseId
                });
            }

            var rootConfidence = diagData.Confidence;
            var firstCandidate = mappedCandidates.FirstOrDefault();
            if (firstCandidate != null && (firstCandidate.Icd10Code == cleanIcdCode || firstCandidate.DiseaseName == cleanDiseaseName))
            {
                rootConfidence = Math.Max(rootConfidence, firstCandidate.Confidence);
            }

            suggestion.SuggestedDiagnosis = diagData.Suggested_Diagnosis ?? string.Empty;
            suggestion.ModelVersion = rawSettings.ProviderPriority.Contains("gemini") ? rawSettings.GeminiModel : rawSettings.OllamaModel;
            suggestion.Confidence = rootConfidence;
            suggestion.CandidatesJson = mappedCandidates.Count > 0 ? JsonSerializer.Serialize(mappedCandidates) : null;
            suggestion.ReasoningJson = diagData.Reasoning != null ? JsonSerializer.Serialize(diagData.Reasoning) : null;
            suggestion.RecommendedTests = diagData.Recommended_Tests != null ? JsonSerializer.Serialize(diagData.Recommended_Tests) : null;
            suggestion.ClinicalSummary = diagData.Clinical_Summary;
            suggestion.Warnings = diagData.Warnings != null ? JsonSerializer.Serialize(diagData.Warnings) : null;
            suggestion.ProviderUsed = diagData.Provider_Used;
            suggestion.CreatedAt = DateTime.UtcNow;

            if (record.AISuggestion == null)
            {
                _context.AISuggestions.Add(suggestion);
            }

            await _context.SaveChangesAsync();

            return new AISuggestionDto
            {
                SuggestionId = suggestion.SuggestionId,
                IsAvailable = true,
                StatusMessage = "Thành công",
                SuggestedDiagnosis = suggestion.SuggestedDiagnosis,
                DiseaseId = matchedDiseaseId,
                DiseaseName = cleanDiseaseName ?? suggestion.SuggestedDiagnosis,
                Icd10Code = cleanIcdCode,
                Confidence = suggestion.Confidence,
                ModelVersion = suggestion.ModelVersion,
                ReasoningJson = suggestion.ReasoningJson,
                RecommendedTests = suggestion.RecommendedTests,
                ClinicalSummary = suggestion.ClinicalSummary,
                Warnings = suggestion.Warnings,
                ProviderUsed = suggestion.ProviderUsed,
                CreatedAt = suggestion.CreatedAt,
                Candidates = mappedCandidates
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during AI clinical diagnosis request for RecordId {RecordId}", recordId);
            return await CreateUnavailableSuggestionAsync(record, $"Lỗi kết nối AI Service: {ex.Message}");
        }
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

    public async Task<string?> GenerateClinicalSummaryAsync(int recordId, int requesterUserId, string requesterRole, UpdateDiagnosisDto? draftDto = null)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var query = _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.RecordSymptoms).ThenInclude(rs => rs.Symptom)
            .AsQueryable();

        query = ApplyMedicalRecordAccessScope(query, requesterRole, scopedDoctorId);
        var record = await query.FirstOrDefaultAsync(r => r.RecordId == recordId);

        if (record == null)
        {
            return null;
        }

        var patient = record.Patient;
        var age = CalculateAge(patient.DateOfBirth);
        var gender = patient.Gender;

        VitalSignsDto? vitalSigns = null;
        if (!string.IsNullOrWhiteSpace(record.VitalSigns))
        {
            try
            {
                vitalSigns = JsonSerializer.Deserialize<VitalSignsDto>(record.VitalSigns);
            }
            catch {}
        }

        var symptomNames = record.RecordSymptoms
            .Where(rs => rs.Symptom != null)
            .Select(rs => rs.Symptom.SymptomName)
            .ToList();

        var prescriptions = await _context.Prescriptions
            .Include(p => p.PrescriptionDetails).ThenInclude(pd => pd.Medicine)
            .Where(p => p.RecordId == recordId)
            .ToListAsync();

        var prescriptionStrings = new List<string>();
        foreach (var p in prescriptions)
        {
            foreach (var item in p.PrescriptionDetails)
            {
                if (item.Medicine != null)
                {
                    prescriptionStrings.Add($"{item.Medicine.MedicineName} (Liều lượng: {item.Dosage}, Tần suất: {item.Frequency}, Thời gian: {item.Duration})");
                }
            }
        }

        var rawSettings = await _aiSettingsService.GetAISettingsRawAsync();

        // Resolve disease details based on draft or DB
        int? diseaseId = draftDto != null ? draftDto.DiseaseId : record.DiseaseId;
        string diseaseName = "";
        string icd10Code = "";
        if (diseaseId.HasValue)
        {
            var disease = _context.Diseases.FirstOrDefault(d => d.DiseaseId == diseaseId.Value);
            if (disease != null)
            {
                diseaseName = disease.DiseaseName;
                icd10Code = disease.Icd10Code;
            }
        }

        var payload = new
        {
            record_data = new
            {
                patient_name = patient.FullName,
                age = age,
                gender = gender,
                visit_date = record.VisitDate.ToString("yyyy-MM-dd"),
                chief_complaint = record.ChiefComplaint,
                symptoms = symptomNames,
                clinical_notes = draftDto != null ? draftDto.ClinicalNotes : record.ClinicalNotes,
                history_of_present_illness = draftDto != null ? draftDto.HistoryOfPresentIllness : record.HistoryOfPresentIllness,
                physical_examination = draftDto != null ? draftDto.PhysicalExamination : record.PhysicalExamination,
                vitals = new
                {
                    temperature = vitalSigns?.Temperature,
                    blood_pressure = vitalSigns?.BloodPressure,
                    heart_rate = vitalSigns?.HeartRate,
                    respiratory_rate = vitalSigns?.RespiratoryRate,
                    weight = vitalSigns?.Weight,
                    height = vitalSigns?.Height
                },
                diagnosis_text = draftDto != null ? draftDto.DiagnosisText : record.DiagnosisText,
                disease_name = diseaseName,
                icd10_code = icd10Code,
                differential_diagnoses = draftDto != null ? draftDto.DifferentialDiagnoses : record.DifferentialDiagnoses,
                treatment_plan = draftDto != null ? draftDto.TreatmentPlan : record.TreatmentPlan,
                follow_up_plan = draftDto != null ? draftDto.FollowUpPlan : record.FollowUpPlan,
                prescriptions = prescriptionStrings
            },
            ai_settings = new
            {
                gemini_api_key = rawSettings.GeminiApiKey,
                gemini_model = rawSettings.GeminiModel,
                ollama_base_url = rawSettings.OllamaBaseUrl,
                ollama_model = rawSettings.OllamaModel,
                provider_priority = rawSettings.ProviderPriority
            }
        };

        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(45);

            var response = await httpClient.PostAsJsonAsync($"{_aiServiceUrl}/api/summary", payload);
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                _logger.LogError("Flask summary API failed: {StatusCode} - {Error}", response.StatusCode, errorText);
                return "⚠️ Không thể kết nối với dịch vụ AI để tạo tóm tắt.";
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<FlaskSummaryResponse>();
            if (apiResponse == null || !apiResponse.Success)
            {
                return "⚠️ Dịch vụ AI phản hồi không hợp lệ.";
            }

            return apiResponse.Summary;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while generating clinical summary for record {RecordId}", recordId);
            return $"⚠️ Lỗi hệ thống: {ex.Message}";
        }
    }

    private class FlaskSummaryResponse
    {
        public bool Success { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string? Provider_Used { get; set; }
    }

    private async Task<MedicalRecordDto> MapToMedicalRecordDtoAsync(MedicalRecord record)
    {
        Disease? resolvedAiDisease = null;
        (string DiseaseName, string Icd10Code)? parsedSuggestion = null;

        if (record.AISuggestion != null && !IsUnavailableSuggestion(record.AISuggestion))
        {
            parsedSuggestion = TryParseSuggestion(record.AISuggestion.SuggestedDiagnosis);
            if (parsedSuggestion != null)
            {
                resolvedAiDisease = await FindDiseaseByIcd10CodeAsync(parsedSuggestion.Value.Icd10Code);
            }
        }

        var dto = new MedicalRecordDto
        {
            RecordId = record.RecordId,
            RecordCode = record.RecordCode,
            PatientId = record.PatientId,
            PatientName = record.Patient.FullName,
            PatientDateOfBirth = record.Patient.DateOfBirth,
            PatientGender = record.Patient.Gender,
            DoctorId = record.DoctorId,
            DoctorName = record.Doctor.User != null ? record.Doctor.User.FullName : string.Empty,
            VisitDate = record.VisitDate,
            ChiefComplaint = record.ChiefComplaint,
            VitalSigns = DeserializeVitalSigns(record.VitalSigns),
            ClinicalNotes = record.ClinicalNotes,
            PhysicalExamination = record.PhysicalExamination,
            HistoryOfPresentIllness = record.HistoryOfPresentIllness,
            DifferentialDiagnoses = record.DifferentialDiagnoses,
            FollowUpPlan = record.FollowUpPlan,
            DiseaseId = record.DiseaseId,
            DiseaseName = record.Disease?.DiseaseName,
            DiseaseIcd10Code = record.Disease?.Icd10Code,
            DiagnosisText = record.DiagnosisText,
            TreatmentPlan = record.TreatmentPlan,
            StatusId = record.StatusId,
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
            var storedSuggestionUnavailable = IsUnavailableSuggestion(record.AISuggestion);
            dto.AISuggestion = new AISuggestionDto
            {
                SuggestionId = record.AISuggestion.SuggestionId,
                IsAvailable = !storedSuggestionUnavailable,
                StatusMessage = storedSuggestionUnavailable ? record.AISuggestion.SuggestedDiagnosis : null,
                SuggestedDiagnosis = record.AISuggestion.SuggestedDiagnosis,
                ModelVersion = record.AISuggestion.ModelVersion,
                Confidence = record.AISuggestion.Confidence,
                Candidates = DeserializeCandidates(record.AISuggestion.CandidatesJson),
                ReasoningJson = record.AISuggestion.ReasoningJson,
                RecommendedTests = record.AISuggestion.RecommendedTests,
                ClinicalSummary = record.AISuggestion.ClinicalSummary,
                Warnings = record.AISuggestion.Warnings,
                ProviderUsed = record.AISuggestion.ProviderUsed,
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

            if (!storedSuggestionUnavailable)
            {
                if (resolvedAiDisease != null)
                {
                    dto.AISuggestion.DiseaseId = resolvedAiDisease.DiseaseId;
                    dto.AISuggestion.DiseaseName = resolvedAiDisease.DiseaseName;
                    dto.AISuggestion.Icd10Code = resolvedAiDisease.Icd10Code;
                }
                else if (parsedSuggestion != null)
                {
                    dto.AISuggestion.DiseaseName = parsedSuggestion.Value.DiseaseName;
                    dto.AISuggestion.Icd10Code = parsedSuggestion.Value.Icd10Code;
                }

                // Resolve DiseaseId for each candidate
                if (dto.AISuggestion.Candidates != null)
                {
                    foreach (var candidate in dto.AISuggestion.Candidates)
                    {
                        if (candidate.DiseaseId == null && !string.IsNullOrEmpty(candidate.Icd10Code))
                        {
                            var dbDisease = await _context.Diseases
                                .FirstOrDefaultAsync(d => d.Icd10Code == candidate.Icd10Code.Trim());
                            if (dbDisease != null)
                            {
                                candidate.DiseaseId = dbDisease.DiseaseId;
                            }
                        }
                    }

                    // Align suggested diagnosis confidence with matching first candidate
                    var firstCandidate = dto.AISuggestion.Candidates.FirstOrDefault();
                    if (firstCandidate != null && (firstCandidate.Icd10Code == dto.AISuggestion.Icd10Code || firstCandidate.DiseaseName == dto.AISuggestion.DiseaseName))
                    {
                        dto.AISuggestion.Confidence = Math.Max(dto.AISuggestion.Confidence ?? 0, firstCandidate.Confidence);
                    }
                }
            }
        }

        return dto;
    }

    private Task<Disease?> FindDiseaseByIcd10CodeAsync(string icd10Code)
    {
        return _context.Diseases
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Icd10Code == icd10Code);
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

    private async Task<AISuggestionDto> CreateUnavailableSuggestionAsync(MedicalRecord record, string statusMessage)
    {
        var suggestion = record.AISuggestion ?? new AISuggestion
        {
            RecordId = record.RecordId
        };

        suggestion.SuggestedDiagnosis = statusMessage;
        suggestion.ModelVersion = "unavailable";
        suggestion.CreatedAt = DateTime.UtcNow;

        if (record.AISuggestion == null)
        {
            _context.AISuggestions.Add(suggestion);
        }

        await _context.SaveChangesAsync();

        return new AISuggestionDto
        {
            SuggestionId = suggestion.SuggestionId,
            IsAvailable = false,
            StatusMessage = statusMessage,
            SuggestedDiagnosis = suggestion.SuggestedDiagnosis,
            ModelVersion = suggestion.ModelVersion,
            CreatedAt = suggestion.CreatedAt
        };
    }

    private AIPredictRequestDto BuildPredictionRequest(MedicalRecord record, AIPredictRequestDto dto)
    {
        var vitalSigns = DeserializeVitalSigns(record.VitalSigns);

        return new AIPredictRequestDto
        {
            SymptomIds = dto.SymptomIds.Count > 0
                ? dto.SymptomIds
                : record.RecordSymptoms.Select(rs => rs.SymptomId).ToList(),
            Age = dto.Age > 0 ? dto.Age : CalculateAge(record.Patient.DateOfBirth),
            Gender = string.IsNullOrWhiteSpace(dto.Gender) ? record.Patient.Gender : dto.Gender,
            Temperature = dto.Temperature ?? vitalSigns?.Temperature,
            BloodPressure = string.IsNullOrWhiteSpace(dto.BloodPressure) ? vitalSigns?.BloodPressure : dto.BloodPressure,
            HeartRate = dto.HeartRate ?? vitalSigns?.HeartRate,
            RespiratoryRate = dto.RespiratoryRate ?? vitalSigns?.RespiratoryRate,
            Weight = dto.Weight ?? vitalSigns?.Weight,
            Height = dto.Height ?? vitalSigns?.Height,
            ClinicalNotes = string.IsNullOrWhiteSpace(dto.ClinicalNotes) ? record.ClinicalNotes : dto.ClinicalNotes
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
                    gender = dto.Gender,
                    temperature = dto.Temperature,
                    blood_pressure = dto.BloodPressure,
                    heart_rate = dto.HeartRate,
                    respiratory_rate = dto.RespiratoryRate,
                    weight = dto.Weight,
                    height = dto.Height,
                    clinical_notes = dto.ClinicalNotes
                });

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadFromJsonAsync<FlaskPredictionErrorResponse>();
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    return null;
                }

                return PredictionResult.Unavailable(
                    error?.StatusMessage
                    ?? error?.Error
                    ?? "AI service hiện chưa sẵn sàng.");
            }

            var result = await response.Content.ReadFromJsonAsync<FlaskPredictionResponse>();
            if (result?.Success != true || result.Data == null)
            {
                return PredictionResult.Unavailable("AI service trả về dữ liệu không hợp lệ.");
            }

            if (!result.Data.IsAvailable)
            {
                return PredictionResult.Unavailable(
                    result.Data.StatusMessage
                    ?? "AI service hiện chưa sẵn sàng.");
            }

            var predictedCodes = CollectPredictionCodes(result.Data);
            var diseasesByCode = await _context.Diseases
                .AsNoTracking()
                .Where(d => predictedCodes.Contains(d.Icd10Code))
                .ToDictionaryAsync(d => d.Icd10Code, StringComparer.OrdinalIgnoreCase);

            if (string.Equals(result.Data.Icd10Code, "UNKNOWN", StringComparison.OrdinalIgnoreCase))
            {
                var candidates = BuildCandidates(result.Data.Details, diseasesByCode);
                var bestNonUnknown = candidates
                    .FirstOrDefault(c => !string.Equals(c.Icd10Code, "UNKNOWN", StringComparison.OrdinalIgnoreCase));

                if (bestNonUnknown != null && diseasesByCode.TryGetValue(bestNonUnknown.Icd10Code, out var fallbackDisease))
                {
                    return new PredictionResult
                    {
                        IsAvailable = true,
                        StatusMessage = "AI không đủ tự tin, đây là dự đoán gần nhất. Vui lòng tham khảo ý kiến bác sĩ chuyên khoa.",
                        SuggestedDiagnosis = $"{fallbackDisease.DiseaseName} ({fallbackDisease.Icd10Code})",
                        DiseaseId = fallbackDisease.DiseaseId,
                        DiseaseName = fallbackDisease.DiseaseName,
                        Icd10Code = fallbackDisease.Icd10Code,
                        Confidence = bestNonUnknown.Confidence,
                        ModelVersion = result.Data.ModelVersion,
                        Candidates = candidates
                    };
                }

                return new PredictionResult
                {
                    IsAvailable = true,
                    StatusMessage = "AI không thể xác định bệnh cụ thể từ các triệu chứng hiện tại.",
                    SuggestedDiagnosis = string.IsNullOrWhiteSpace(result.Data.SuggestedDiagnosis)
                        ? "Không thể xác định / Ngoài phạm vi chẩn đoán"
                        : result.Data.SuggestedDiagnosis,
                    DiseaseId = null,
                    DiseaseName = "Không thể xác định",
                    Icd10Code = null,
                    Confidence = result.Data.Confidence,
                    ModelVersion = result.Data.ModelVersion,
                    Candidates = candidates
                };
            }

            if (!diseasesByCode.TryGetValue(result.Data.Icd10Code, out var predictedDisease))
            {
                return PredictionResult.Unavailable(
                    $"Không tìm thấy mã ICD-10 {result.Data.Icd10Code} trong danh mục bệnh cục bộ.");
            }

            return new PredictionResult
            {
                IsAvailable = true,
                SuggestedDiagnosis = result.Data.SuggestedDiagnosis,
                DiseaseId = predictedDisease.DiseaseId,
                DiseaseName = predictedDisease.DiseaseName,
                Icd10Code = predictedDisease.Icd10Code,
                Confidence = result.Data.Confidence,
                ModelVersion = result.Data.ModelVersion,
                Candidates = BuildCandidates(result.Data.Details, diseasesByCode)
            };
        }
        catch
        {
            return PredictionResult.Unavailable("Không thể kết nối AI service.");
        }
    }

    private static (string DiseaseName, string Icd10Code)? TryParseSuggestion(string suggestedDiagnosis)
    {
        if (string.IsNullOrWhiteSpace(suggestedDiagnosis))
            return null;

        var lastParen = suggestedDiagnosis.LastIndexOf(" (", StringComparison.Ordinal);
        if (lastParen > 0 && suggestedDiagnosis.EndsWith(")") && lastParen < suggestedDiagnosis.Length - 2)
        {
            var diseaseName = suggestedDiagnosis[..lastParen].Trim();
            var icd10Code = suggestedDiagnosis[(lastParen + 2)..^1].Trim();
            if (!string.IsNullOrEmpty(diseaseName) && !string.IsNullOrEmpty(icd10Code))
            {
                return (diseaseName, icd10Code);
            }
        }
        return null;
    }

    private static List<AIDiagnosisCandidateDto> BuildCandidates(
        FlaskPredictionDetails? details,
        IReadOnlyDictionary<string, Disease> diseasesByCode)
    {
        if (details == null)
        {
            return new List<AIDiagnosisCandidateDto>();
        }

        if (details.EnsembleCandidates?.Count > 0)
        {
            return details.EnsembleCandidates
                .Select(candidate => MapCandidate("Ensemble", candidate, diseasesByCode))
                .Where(candidate => candidate != null)
                .Cast<AIDiagnosisCandidateDto>()
                .OrderByDescending(candidate => candidate.Confidence)
                .ToList();
        }

        var candidates = new[]
            {
                MapCandidate("Random Forest", details.RandomForest, diseasesByCode),
                MapCandidate("XGBoost", details.Xgboost, diseasesByCode),
                MapCandidate("LightGBM", details.Lightgbm, diseasesByCode)
            }
            .Where(candidate => candidate != null)
            .Cast<AIDiagnosisCandidateDto>()
            .GroupBy(candidate => candidate.Icd10Code, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderByDescending(candidate => candidate.Confidence).First())
            .OrderByDescending(candidate => candidate.Confidence)
            .ToList();

        return candidates;
    }

    private static AIDiagnosisCandidateDto? MapCandidate(
        string source,
        FlaskPredictionCandidate? candidate,
        IReadOnlyDictionary<string, Disease> diseasesByCode)
    {
        if (candidate == null)
        {
            return null;
        }

        diseasesByCode.TryGetValue(candidate.Icd10Code, out var disease);

        return new AIDiagnosisCandidateDto
        {
            Source = source,
            DiseaseId = disease?.DiseaseId,
            DiseaseName = disease?.DiseaseName ?? candidate.DiseaseName,
            Icd10Code = candidate.Icd10Code,
            Confidence = candidate.Confidence
        };
    }

    private static HashSet<string> CollectPredictionCodes(FlaskPredictionData data)
    {
        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            data.Icd10Code
        };

        foreach (var candidate in new[]
                 {
                     data.Details?.RandomForest,
                     data.Details?.Xgboost,
                     data.Details?.Lightgbm
                 })
        {
            if (!string.IsNullOrWhiteSpace(candidate?.Icd10Code))
            {
                codes.Add(candidate.Icd10Code);
            }
        }

        if (data.Details?.EnsembleCandidates != null)
        {
            foreach (var candidate in data.Details.EnsembleCandidates)
            {
                if (!string.IsNullOrWhiteSpace(candidate.Icd10Code))
                {
                    codes.Add(candidate.Icd10Code);
                }
            }
        }

        return codes;
    }

    private static bool IsUnavailableSuggestion(AISuggestion suggestion)
    {
        return string.Equals(suggestion.ModelVersion, "unavailable", StringComparison.OrdinalIgnoreCase)
            || string.Equals(suggestion.ModelVersion, "fallback", StringComparison.OrdinalIgnoreCase);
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

    private IQueryable<MedicalRecord> ApplyMedicalRecordAccessScope(IQueryable<MedicalRecord> query, string? requesterRole, int? scopedDoctorId)
    {
        if (!IsDoctorRole(requesterRole))
        {
            return query;
        }

        if (!scopedDoctorId.HasValue)
        {
            return query.Where(_ => false);
        }

        return query.Where(record => record.DoctorId == scopedDoctorId.Value);
    }

    private async Task<int?> ResolveScopedDoctorIdAsync(int? requesterUserId, string? requesterRole)
    {
        if (!IsDoctorRole(requesterRole) || !requesterUserId.HasValue)
        {
            return null;
        }

        return await _context.Doctors
            .Where(d => d.UserId == requesterUserId.Value && d.IsActive)
            .Select(d => (int?)d.DoctorId)
            .FirstOrDefaultAsync();
    }

    private async Task<MedicalRecord?> GetAccessibleRecordForWriteAsync(int recordId, int requesterUserId, string requesterRole, bool allowAdminArchive = false)
    {
        var record = await _context.MedicalRecords
            .FirstOrDefaultAsync(r => r.RecordId == recordId);

        if (record == null)
        {
            return null;
        }

        if (IsAdminRole(requesterRole))
        {
            return record;
        }

        if (!IsDoctorRole(requesterRole))
        {
            return null;
        }

        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        if (!scopedDoctorId.HasValue || record.DoctorId != scopedDoctorId.Value)
        {
            return null;
        }

        if (!allowAdminArchive && record.StatusId == 4)
        {
            return null;
        }

        return record;
    }

    private async Task TryCompleteMatchingAppointmentAsync(int patientId, int doctorId, DateTime visitDate)
    {
        var appointment = await _context.Appointments
            .Where(a => a.PatientId == patientId
                && a.DoctorId == doctorId
                && a.AppointmentDate.Date == visitDate.Date
                && (a.StatusId == 1 || a.StatusId == 2))
            .OrderBy(a => Math.Abs(EF.Functions.DateDiffMinute(a.AppointmentDate, visitDate)))
            .FirstOrDefaultAsync();

        if (appointment == null)
        {
            return;
        }

        appointment.StatusId = 3;
        await _context.SaveChangesAsync();
    }

    private async Task<SystemSettingsDto> GetSystemSettingsSnapshotAsync()
    {
        return await _systemSettingsStore.LoadAsync();
    }

    private static bool IsDoctorRole(string? requesterRole)
    {
        return string.Equals(requesterRole, "Doctor", StringComparison.OrdinalIgnoreCase);
    }
    private static List<AIDiagnosisCandidateDto> DeserializeCandidates(string? candidatesJson)
    {
        if (string.IsNullOrWhiteSpace(candidatesJson))
        {
            return new List<AIDiagnosisCandidateDto>();
        }

        try
        {
            return JsonSerializer.Deserialize<List<AIDiagnosisCandidateDto>>(candidatesJson) ?? new();
        }
        catch
        {
            return new List<AIDiagnosisCandidateDto>();
        }
    }

    private static bool IsAdminRole(string? requesterRole)
    {
        return string.Equals(requesterRole, "Admin", StringComparison.OrdinalIgnoreCase);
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
    public bool IsAvailable { get; set; }
    public string? StatusMessage { get; set; }
    public string SuggestedDiagnosis { get; set; } = string.Empty;
    public int? DiseaseId { get; set; }
    public string? DiseaseName { get; set; }
    public string? Icd10Code { get; set; }
    public double? Confidence { get; set; }
    public string ModelVersion { get; set; } = string.Empty;
    public List<AIDiagnosisCandidateDto> Candidates { get; set; } = new();

    public static PredictionResult Unavailable(string statusMessage)
    {
        return new PredictionResult
        {
            IsAvailable = false,
            StatusMessage = statusMessage,
            SuggestedDiagnosis = statusMessage,
            ModelVersion = "unavailable"
        };
    }
}

internal sealed class FlaskPredictionResponse
{
    public bool Success { get; set; }
    public FlaskPredictionData? Data { get; set; }
}

internal sealed class FlaskPredictionData
{
    [JsonPropertyName("is_available")]
    public bool IsAvailable { get; set; } = true;

    [JsonPropertyName("status_message")]
    public string? StatusMessage { get; set; }

    [JsonPropertyName("suggested_diagnosis")]
    public string SuggestedDiagnosis { get; set; } = string.Empty;

    [JsonPropertyName("disease_id")]
    public int? DiseaseId { get; set; }

    [JsonPropertyName("disease_name")]
    public string DiseaseName { get; set; } = string.Empty;

    [JsonPropertyName("icd10_code")]
    public string Icd10Code { get; set; } = string.Empty;

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    [JsonPropertyName("model_version")]
    public string ModelVersion { get; set; } = string.Empty;

    [JsonPropertyName("low_confidence_warning")]
    public bool LowConfidenceWarning { get; set; }

    [JsonPropertyName("details")]
    public FlaskPredictionDetails? Details { get; set; }
}

internal sealed class FlaskPredictionDetails
{
    [JsonPropertyName("random_forest")]
    public FlaskPredictionCandidate? RandomForest { get; set; }

    [JsonPropertyName("xgboost")]
    public FlaskPredictionCandidate? Xgboost { get; set; }

    [JsonPropertyName("lightgbm")]
    public FlaskPredictionCandidate? Lightgbm { get; set; }

    [JsonPropertyName("ensemble_candidates")]
    public List<FlaskPredictionCandidate>? EnsembleCandidates { get; set; }
}

internal sealed class FlaskPredictionCandidate
{
    [JsonPropertyName("disease_id")]
    public int? DiseaseId { get; set; }

    [JsonPropertyName("disease_name")]
    public string DiseaseName { get; set; } = string.Empty;

    [JsonPropertyName("icd10_code")]
    public string Icd10Code { get; set; } = string.Empty;

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }
}

internal sealed class FlaskPredictionErrorResponse
{
    [JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonPropertyName("status_message")]
    public string? StatusMessage { get; set; }
}

internal sealed class FlaskDiagnoseResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    
    [JsonPropertyName("data")]
    public FlaskDiagnoseResponseData? Data { get; set; }
    
    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

internal sealed class FlaskDiagnoseResponseData
{
    [JsonPropertyName("suggested_diagnosis")]
    public string? Suggested_Diagnosis { get; set; }

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    [JsonPropertyName("candidates")]
    public List<FlaskDiagnoseCandidate>? Candidates { get; set; }

    [JsonPropertyName("reasoning")]
    public List<string>? Reasoning { get; set; }

    [JsonPropertyName("recommended_tests")]
    public List<string>? Recommended_Tests { get; set; }

    [JsonPropertyName("clinical_summary")]
    public string? Clinical_Summary { get; set; }

    [JsonPropertyName("warnings")]
    public List<string>? Warnings { get; set; }

    [JsonPropertyName("provider_used")]
    public string? Provider_Used { get; set; }

    [JsonPropertyName("rag_applied")]
    public bool Rag_Applied { get; set; }
}

internal sealed class FlaskDiagnoseCandidate
{
    [JsonPropertyName("icd10_code")]
    public string Icd10_Code { get; set; } = string.Empty;

    [JsonPropertyName("disease_name")]
    public string Disease_Name { get; set; } = string.Empty;

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    [JsonPropertyName("source")]
    public string? Source { get; set; }
}
