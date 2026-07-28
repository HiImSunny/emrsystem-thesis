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

    // Legacy methods removed: RequestAIPredictionAsync, RequestAIDiagnosisAsync, RequestAIDiagnosisV4Async.
    // V5 prototype retrieval is the ONLY ICD candidate engine.

    public async Task<AISuggestionDto?> RequestAIDiagnosisV5Async(int recordId, int requesterUserId, string requesterRole)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var query = _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.RecordSymptoms).ThenInclude(rs => rs.Symptom)
            .Include(r => r.AISuggestion).ThenInclude(s => s!.AIFeedback)
            .AsQueryable();

        query = ApplyMedicalRecordAccessScope(query, requesterRole, scopedDoctorId);
        var record = await query.FirstOrDefaultAsync(r => r.RecordId == recordId);
        if (record == null) return null;

        var patient = record.Patient;
        var age = CalculateAge(patient.DateOfBirth);
        var gender = patient.Gender;

        VitalSignsDto? vitalSigns = null;
        if (!string.IsNullOrWhiteSpace(record.VitalSigns))
        {
            try { vitalSigns = JsonSerializer.Deserialize<VitalSignsDto>(record.VitalSigns); } catch { }
        }

        var symptomNames = record.RecordSymptoms
            .Where(rs => rs.Symptom != null)
            .Select(rs => rs.Symptom.SymptomName)
            .ToList();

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
            }
        };

        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(60);

            var response = await httpClient.PostAsJsonAsync($"{_aiServiceUrl}/api/diagnose-v5", payload);
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                _logger.LogError("Flask V5 API failed: {StatusCode} - {Error}", response.StatusCode, errorText);
                return await CreateUnavailableSuggestionAsync(record, $"V5 AI Service error: {response.StatusCode}");
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<FlaskDiagnoseV5Response>();
            if (apiResponse == null || !apiResponse.Success || apiResponse.Data == null)
            {
                return await CreateUnavailableSuggestionAsync(record, "V5 AI Service returned an invalid response.");
            }

            var diagData = apiResponse.Data;

            if (record.AISuggestion != null && record.AISuggestion.AIFeedback != null)
            {
                _context.AIFeedbacks.Remove(record.AISuggestion.AIFeedback);
            }

            var suggestion = record.AISuggestion ?? new AISuggestion { RecordId = recordId };

            // V5 suggested_diagnosis is the retriever Top-1 ICD code (deterministic, NO Gemini)
            var cleanIcdCode = diagData.Suggested_Diagnosis ?? string.Empty;
            string? cleanDiseaseName = null;
            int? matchedDiseaseId = null;

            if (!string.IsNullOrEmpty(cleanIcdCode))
            {
                var dbDisease = await _context.Diseases
                    .FirstOrDefaultAsync(d => d.Icd10Code == cleanIcdCode);
                if (dbDisease != null)
                {
                    matchedDiseaseId = dbDisease.DiseaseId;
                    cleanDiseaseName = dbDisease.DiseaseName;
                }
            }

            // Map V5 candidates (from prototype retrieval only)
            var mappedCandidates = new List<AIDiagnosisCandidateDto>();
            var v5Candidates = diagData.Candidates ?? new List<FlaskV5Candidate>();
            foreach (var c in v5Candidates)
            {
                int? candidateDiseaseId = null;
                string candidateName = c.Icd10_Code;
                if (!string.IsNullOrEmpty(c.Icd10_Code))
                {
                    var dbDisease = await _context.Diseases
                        .FirstOrDefaultAsync(d => d.Icd10Code == c.Icd10_Code.Trim());
                    if (dbDisease != null)
                    {
                        candidateDiseaseId = dbDisease.DiseaseId;
                        candidateName = dbDisease.DiseaseName;
                    }
                }
                mappedCandidates.Add(new AIDiagnosisCandidateDto
                {
                    Icd10Code = c.Icd10_Code,
                    DiseaseName = candidateName,
                    Confidence = c.Similarity,
                    Source = "prototype_v5",
                    DiseaseId = candidateDiseaseId
                });
            }

            suggestion.SuggestedDiagnosis = $"{cleanDiseaseName ?? cleanIcdCode} ({cleanIcdCode})";
            suggestion.ModelVersion = "prototype_icd_v5";
            suggestion.Confidence = diagData.Retriever_Top1_Similarity;
            suggestion.CandidatesJson = mappedCandidates.Count > 0 ? JsonSerializer.Serialize(mappedCandidates) : null;
            suggestion.ProviderUsed = "v5_prototype_retriever";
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
                DiseaseName = cleanDiseaseName ?? cleanIcdCode,
                Icd10Code = cleanIcdCode,
                Confidence = suggestion.Confidence,
                ModelVersion = suggestion.ModelVersion,
                ProviderUsed = suggestion.ProviderUsed,
                CreatedAt = suggestion.CreatedAt,
                Candidates = mappedCandidates
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during V5 AI diagnosis for RecordId {RecordId}", recordId);
            return await CreateUnavailableSuggestionAsync(record, $"Lỗi kết nối V5 AI: {ex.Message}");
        }
    }

    public async Task<ClinicalSupportResponseDto?> RequestClinicalSupportAsync(int recordId, int requesterUserId, string requesterRole, ClinicalSupportRequestDto dto)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var query = _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.RecordSymptoms).ThenInclude(rs => rs.Symptom)
            .AsQueryable();

        query = ApplyMedicalRecordAccessScope(query, requesterRole, scopedDoctorId);
        var record = await query.FirstOrDefaultAsync(r => r.RecordId == recordId);
        if (record == null) return null;

        var patient = record.Patient;
        var age = CalculateAge(patient.DateOfBirth);
        var gender = patient.Gender;

        VitalSignsDto? vitalSigns = null;
        if (!string.IsNullOrWhiteSpace(record.VitalSigns))
        {
            try { vitalSigns = JsonSerializer.Deserialize<VitalSignsDto>(record.VitalSigns); } catch { }
        }

        var symptomNames = record.RecordSymptoms
            .Where(rs => rs.Symptom != null)
            .Select(rs => rs.Symptom.SymptomName)
            .ToList();

        // Build clinical text
        var clinicalParts = new List<string>();
        if (!string.IsNullOrWhiteSpace(record.ChiefComplaint))
            clinicalParts.Add($"Lý do: {record.ChiefComplaint}");
        if (symptomNames.Count > 0)
            clinicalParts.Add($"Triệu chứng: {string.Join(", ", symptomNames)}");
        if (!string.IsNullOrWhiteSpace(record.HistoryOfPresentIllness))
            clinicalParts.Add($"Bệnh sử: {record.HistoryOfPresentIllness}");
        if (!string.IsNullOrWhiteSpace(record.PhysicalExamination))
            clinicalParts.Add($"Khám: {record.PhysicalExamination}");
        if (vitalSigns != null)
        {
            var vs = new List<string>();
            if (vitalSigns.Temperature.HasValue) vs.Add($"Nhiệt độ={vitalSigns.Temperature}°C");
            if (!string.IsNullOrEmpty(vitalSigns.BloodPressure)) vs.Add($"HA={vitalSigns.BloodPressure}");
            if (vitalSigns.HeartRate.HasValue) vs.Add($"Mạch={vitalSigns.HeartRate}");
            if (vitalSigns.SpO2.HasValue) vs.Add($"SpO2={vitalSigns.SpO2}%");
            if (vs.Count > 0) clinicalParts.Add($"Sinh hiệu: {string.Join(", ", vs)}");
        }
        if (!string.IsNullOrWhiteSpace(record.ClinicalNotes))
            clinicalParts.Add($"Ghi chú: {record.ClinicalNotes}");
        var clinicalText = string.Join(". ", clinicalParts);

        if (string.IsNullOrWhiteSpace(clinicalText))
            clinicalText = "Không có dữ liệu lâm sàng";

        var rawSettings = await _aiSettingsService.GetAISettingsRawAsync();

        var payload = new
        {
            clinical_text = clinicalText,
            v5_candidates = (dto.TopCandidates ?? new List<AIDiagnosisCandidateDto>()).Select(c => new
            {
                icd10_code = c.Icd10Code,
                similarity = c.Confidence,
            }).ToList(),
            selected_icd = dto.SelectedIcd,
            ai_settings = new
            {
                gemini_api_key = rawSettings.GeminiApiKey,
                gemini_model = rawSettings.GeminiModel,
                ollama_base_url = rawSettings.OllamaBaseUrl,
                ollama_model = rawSettings.OllamaModel,
                provider_priority = rawSettings.ProviderPriority,
            }
        };

        try
        {
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(45);

            var response = await httpClient.PostAsJsonAsync($"{_aiServiceUrl}/api/clinical-support", payload);
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Clinical support API failed: {StatusCode} - {Error}", response.StatusCode, errorText);
                return new ClinicalSupportResponseDto
                {
                    Success = false,
                    Error = $"Advisory service error: {response.StatusCode}"
                };
            }

            var apiResponse = await response.Content.ReadFromJsonAsync<FlaskClinicalSupportResponse>();
            if (apiResponse == null)
            {
                return new ClinicalSupportResponseDto { Success = false, Error = "Invalid response from advisory service." };
            }

            // Store advisory fields on the AISuggestion for persistence
            var existingSuggestion = await _context.AISuggestions
                .FirstOrDefaultAsync(s => s.RecordId == recordId);

            if (existingSuggestion != null)
            {
                existingSuggestion.ReasoningJson = apiResponse.Reasoning != null ? JsonSerializer.Serialize(apiResponse.Reasoning) : null;
                existingSuggestion.RecommendedTests = apiResponse.Recommended_Tests != null ? JsonSerializer.Serialize(apiResponse.Recommended_Tests) : null;
                existingSuggestion.Warnings = apiResponse.Warnings != null ? JsonSerializer.Serialize(apiResponse.Warnings) : null;
                await _context.SaveChangesAsync();
            }

            var supportReasoningCount = apiResponse.Reasoning?.Count ?? 0;
            var supportTestsCount = apiResponse.Recommended_Tests?.Count ?? 0;
            var supportWarningsCount = apiResponse.Warnings?.Count ?? 0;
            var supportProvider = apiResponse.Provider_Used ?? "none";
            _logger.LogInformation(
                "CLINICAL SUPPORT: Reasoning={Count} Tests={TestsCount} Warnings={WarningsCount} Provider={Provider} NO ICD codes generated or modified. ICD source: V5 prototype only.",
                supportReasoningCount, supportTestsCount, supportWarningsCount, supportProvider);

            return new ClinicalSupportResponseDto
            {
                Success = apiResponse.Success,
                Reasoning = apiResponse.Reasoning != null ? string.Join("\n", apiResponse.Reasoning) : null,
                RecommendedTests = apiResponse.Recommended_Tests,
                Warnings = apiResponse.Warnings,
                ProviderUsed = apiResponse.Provider_Used,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during clinical support request for RecordId {RecordId}", recordId);
            return new ClinicalSupportResponseDto { Success = false, Error = ex.Message };
        }
    }

    public async Task<ClinicalRoutingResponseDto?> GetClinicalRoutingAsync(int recordId, int requesterUserId, string requesterRole)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        if (scopedDoctorId == null) return null;

        var record = await _context.MedicalRecords
            .Include(r => r.RecordSymptoms)
                .ThenInclude(rs => rs.Symptom)
            .FirstOrDefaultAsync(r => r.RecordId == recordId);
        if (record == null) return null;

        var symptomText = record.RecordSymptoms?
            .Where(s => s.Symptom != null && !string.IsNullOrWhiteSpace(s.Symptom.SymptomName))
            .Select(s => s.Symptom.SymptomName + (string.IsNullOrWhiteSpace(s.Note) ? "" : ": " + s.Note))
            .ToList();

        var symptomNames = record.RecordSymptoms?
            .Where(rs => rs.Symptom != null)
            .Select(rs => rs.Symptom.SymptomName)
            .ToList() ?? new List<string>();

        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(record.ChiefComplaint))
            parts.Add("Lý do khám: " + record.ChiefComplaint.Trim());

        if (symptomText != null && symptomText.Any())
            parts.Add("Triệu chứng: " + string.Join(", ", symptomText));

        if (!string.IsNullOrWhiteSpace(record.ClinicalNotes))
            parts.Add("Ghi chú lâm sàng: " + record.ClinicalNotes.Trim());

        if (!string.IsNullOrWhiteSpace(record.HistoryOfPresentIllness))
            parts.Add("Bệnh sử hiện tại: " + record.HistoryOfPresentIllness.Trim());

        if (!string.IsNullOrWhiteSpace(record.PhysicalExamination))
            parts.Add("Khám lâm sàng: " + record.PhysicalExamination.Trim());

        var vitalParts = new List<string>();
        var vitalSigns = DeserializeVitalSigns(record.VitalSigns);
        if (vitalSigns?.Temperature.HasValue == true)
            vitalParts.Add("Nhiệt độ " + vitalSigns.Temperature.Value.ToString("F1") + "°C");
        if (!string.IsNullOrWhiteSpace(vitalSigns?.BloodPressure))
            vitalParts.Add("Huyết áp " + vitalSigns.BloodPressure.Trim());
        if (vitalSigns?.HeartRate.HasValue == true)
            vitalParts.Add("Nhịp tim " + vitalSigns.HeartRate.Value + " l/p");
        if (vitalSigns?.RespiratoryRate.HasValue == true)
            vitalParts.Add("Nhịp thở " + vitalSigns.RespiratoryRate.Value + " l/p");
        if (vitalSigns?.SpO2.HasValue == true)
            vitalParts.Add("SpO2 " + vitalSigns.SpO2.Value + "%");
        if (vitalParts.Any())
            parts.Add("Sinh hiệu: " + string.Join(", ", vitalParts));

        var clinicalText = string.Join(". ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));

        if (string.IsNullOrWhiteSpace(clinicalText)) return null;

        _logger.LogInformation(
            "Clinical routing record={RecordId} clinical_text_len={TextLen} fields={Fields}",
            recordId, clinicalText.Length,
            string.Join(",", new[] {
                !string.IsNullOrWhiteSpace(record.ChiefComplaint) ? "complaint" : null,
                symptomText?.Any() == true ? "symptoms" : null,
                !string.IsNullOrWhiteSpace(record.ClinicalNotes) ? "notes" : null,
                !string.IsNullOrWhiteSpace(record.HistoryOfPresentIllness) ? "hpi" : null,
                !string.IsNullOrWhiteSpace(record.PhysicalExamination) ? "exam" : null,
                vitalParts.Any() ? "vitals" : null,
            }.Where(f => f != null))
        );

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            var payload = new { clinical_text = clinicalText };
            var response = await client.PostAsJsonAsync($"{_aiServiceUrl}/api/clinical-routing", payload);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<FlaskRoutingResponse>();
            if (result?.Data == null) return null;

            var routingResult = result.Data;

            _logger.LogInformation(
                "Clinical routing result record={RecordId} group={Group} confidence={Confidence} level={Level} show={Show}",
                recordId, routingResult.Group, routingResult.Confidence,
                routingResult.ConfidenceLevel, routingResult.ShowSuggestion
            );

            var routingDto = new ClinicalRoutingResponseDto
            {
                Group = routingResult.Group,
                Confidence = routingResult.Confidence,
                ConfidenceLevel = routingResult.ConfidenceLevel,
                ShowSuggestion = routingResult.ShowSuggestion,
                Disclaimer = routingResult.Disclaimer,
                RoutingSource = "vihealthbert",
                DisplayMode = routingResult.ShowSuggestion ? "high_confidence" : "reference_only",
            };

            // If primary model is below threshold, attempt ICD retrieval fallback
            if (!routingResult.ShowSuggestion)
            {
                routingDto = await TryIcdRetrievalFallbackAsync(
                    record, symptomNames, clinicalText, recordId, routingDto, routingResult
                ) ?? routingDto;
            }

            return routingDto;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Clinical routing failed for record {RecordId}", recordId);
            return null;
        }
    }

    private async Task<ClinicalRoutingResponseDto?> TryIcdRetrievalFallbackAsync(
        MedicalRecord record,
        List<string> symptomNames,
        string clinicalText,
        int recordId,
        ClinicalRoutingResponseDto primaryResult,
        FlaskRoutingData routingResult)
    {
        try
        {
            // Build V5 payload identical to diagnose-v5 endpoint
            VitalSignsDto? vitalSigns = null;
            if (!string.IsNullOrWhiteSpace(record.VitalSigns))
            {
                try { vitalSigns = JsonSerializer.Deserialize<VitalSignsDto>(record.VitalSigns); } catch { }
            }

            var v5Payload = new
            {
                patient_data = new
                {
                    chief_complaint = record.ChiefComplaint,
                    symptoms = symptomNames,
                    clinical_notes = record.ClinicalNotes,
                    history_of_present_illness = record.HistoryOfPresentIllness,
                    physical_examination = record.PhysicalExamination,
                    vitals = new
                    {
                        temperature = vitalSigns?.Temperature,
                        blood_pressure = vitalSigns?.BloodPressure,
                        heart_rate = vitalSigns?.HeartRate,
                        respiratory_rate = vitalSigns?.RespiratoryRate,
                    }
                }
            };

            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(60);
            var v5Response = await client.PostAsJsonAsync($"{_aiServiceUrl}/api/diagnose-v5", v5Payload);

            if (!v5Response.IsSuccessStatusCode) return null;

            var v5Result = await v5Response.Content.ReadFromJsonAsync<FlaskDiagnoseV5Response>();
            if (v5Result?.Data?.Candidates == null || v5Result.Data.Candidates.Count == 0) return null;

            // ICD chapter-first-char → clinical group mapping
            var icdToGroup = MapIcdCodeToGroup(v5Result.Data.Candidates);

            // Log V5 candidates and their group mappings
            var groupScores = icdToGroup
                .GroupBy(x => x.Group)
                .Select(g => new { Group = g.Key, Score = g.Sum(x => x.Score), Count = g.Count() })
                .OrderByDescending(g => g.Score)
                .ToList();

            if (groupScores.Count == 0) return null;

            var bestGroup = groupScores.First();

            _logger.LogInformation(
                "Clinical routing ICD fallback record={RecordId} primaryGroup={PrimaryGroup} primaryConf={PrimaryConf} " +
                "v5TopCodes={V5Codes} fallbackGroup={FallbackGroup} fallbackScore={FallbackScore} icdCount={IcdCount}",
                recordId, routingResult.Group, routingResult.Confidence,
                string.Join(",", v5Result.Data.Candidates.Take(5).Select(c => c.Icd10_Code)),
                bestGroup.Group, bestGroup.Score, v5Result.Data.Candidates.Count
            );

            return new ClinicalRoutingResponseDto
            {
                Group = bestGroup.Group,
                Confidence = null,
                ConfidenceLevel = "reference",
                ShowSuggestion = true,
                Disclaimer = "Duoc tong hop tu cac ma ICD-10 lien quan, khong phai chan doan. Can bac si danh gia them.",
                RoutingSource = "icd_retrieval_fallback",
                DisplayMode = "reference_only",
                RetrievedIcdCount = v5Result.Data.Candidates.Count,
                AggregatedGroupScores = JsonSerializer.Serialize(
                    groupScores.Select(g => new { g.Group, g.Score, g.Count })
                ),
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "ICD retrieval fallback failed for record {RecordId}", recordId);
            return null;
        }
    }

    private static List<(string IcdCode, string Group, double Score)> MapIcdCodeToGroup(List<FlaskV5Candidate> candidates)
    {
        // ICD-10 chapter → 15-group clinical routing mapping
        // Based on ICD-10 first character chapter classification
        var chapterToGroup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // A00-B99: Certain infectious and parasitic diseases
            ["A"] = "Nhiem trung", ["B"] = "Nhiem trung",
            // C00-D49: Neoplasms
            ["C"] = "Ung buou", ["D"] = "Ung buou",
            // E00-E89: Endocrine, nutritional and metabolic diseases
            ["E"] = "Noi tiet",
            // F01-F99: Mental and behavioural disorders
            ["F"] = "Tam than",
            // G00-G99: Nervous system
            ["G"] = "Than kinh",
            // H00-H59: Eye and adnexa; H60-H95: Ear and mastoid
            ["H"] = "Mat Tai",
            // I00-I99: Circulatory system
            ["I"] = "Tim mach",
            // J00-J99: Respiratory system
            ["J"] = "Ho hap",
            // K00-K93: Digestive system
            ["K"] = "Tieu hoa",
            // L00-L99: Skin and subcutaneous tissue
            ["L"] = "Da lieu",
            // M00-M99: Musculoskeletal system
            ["M"] = "Co xuong khop",
            // N00-N99: Genitourinary system
            ["N"] = "Tiet nieu Sinh duc",
            // O00-O9A: Pregnancy, childbirth
            ["O"] = "San phu",
            // P00-P96: Perinatal period → Khac
            ["P"] = "Khac",
            // Q00-Q99: Congenital malformations → Khac
            ["Q"] = "Khac",
            // R00-R99: Symptoms, signs
            ["R"] = "Trieu chung",
            // S00-T88: Injury, poisoning → Co xuong khop (trauma)
            ["S"] = "Co xuong khop", ["T"] = "Co xuong khop",
            // U00-U85: Codes for special purposes → Khac
            ["U"] = "Khac",
            // V01-Y98: External causes → Khac
            ["V"] = "Khac", ["W"] = "Khac", ["X"] = "Khac", ["Y"] = "Khac",
            // Z00-Z99: Factors influencing health status → Khac
            ["Z"] = "Khac",
        };

        var results = new List<(string, string, double)>();
        foreach (var candidate in candidates)
        {
            var code = candidate.Icd10_Code?.Trim();
            if (string.IsNullOrEmpty(code) || code.Length == 0) continue;

            var firstChar = code[0].ToString();
            var group = chapterToGroup.TryGetValue(firstChar, out var g) ? g : "Khac";
            results.Add((code, group, candidate.Similarity));
        }
        return results;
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

internal sealed class FlaskDiagnoseV5Response
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("data")]
    public FlaskDiagnoseV5Data? Data { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

internal sealed class FlaskDiagnoseV5Data
{
    [JsonPropertyName("pipeline_version")]
    public string Pipeline_Version { get; set; } = "v5-prototype";

    [JsonPropertyName("suggested_diagnosis")]
    public string? Suggested_Diagnosis { get; set; }

    [JsonPropertyName("retriever_top1_similarity")]
    public double Retriever_Top1_Similarity { get; set; }

    [JsonPropertyName("candidate_count")]
    public int Candidate_Count { get; set; }

    [JsonPropertyName("candidates")]
    public List<FlaskV5Candidate>? Candidates { get; set; }

    [JsonPropertyName("provider_used")]
    public string? Provider_Used { get; set; }

    [JsonPropertyName("model_version")]
    public string? Model_Version { get; set; }
}

internal sealed class FlaskV5Candidate
{
    [JsonPropertyName("icd10_code")]
    public string Icd10_Code { get; set; } = string.Empty;

    [JsonPropertyName("similarity")]
    public double Similarity { get; set; }

    [JsonPropertyName("prototype_size")]
    public int Prototype_Size { get; set; }
}

internal sealed class FlaskClinicalSupportResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("reasoning")]
    public List<string>? Reasoning { get; set; }

    [JsonPropertyName("recommended_tests")]
    public List<string>? Recommended_Tests { get; set; }

    [JsonPropertyName("warnings")]
    public List<string>? Warnings { get; set; }

    [JsonPropertyName("provider_used")]
    public string? Provider_Used { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

internal sealed class FlaskRoutingData
{
    [JsonPropertyName("group")]
    public string Group { get; set; } = "";
    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }
    [JsonPropertyName("confidence_level")]
    public string ConfidenceLevel { get; set; } = "low";
    [JsonPropertyName("show_suggestion")]
    public bool ShowSuggestion { get; set; }
    [JsonPropertyName("disclaimer")]
    public string Disclaimer { get; set; } = "";
}

internal sealed class FlaskRoutingResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    [JsonPropertyName("data")]
    public FlaskRoutingData? Data { get; set; }
}
