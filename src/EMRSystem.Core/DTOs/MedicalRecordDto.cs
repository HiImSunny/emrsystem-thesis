namespace EMRSystem.Core.DTOs;

public class CreateMedicalRecordDto
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public string ChiefComplaint { get; set; } = string.Empty;
    public VitalSignsDto? VitalSigns { get; set; }
    public string? ClinicalNotes { get; set; }
    public string? PhysicalExamination { get; set; }
    public string? HistoryOfPresentIllness { get; set; }
    public string? DifferentialDiagnoses { get; set; }
    public string? FollowUpPlan { get; set; }
    public List<int>? SymptomIds { get; set; }
    public List<string>? CustomSymptoms { get; set; }
}

public class MedicalRecordDto
{
    public int RecordId { get; set; }
    public string RecordCode { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public DateTime PatientDateOfBirth { get; set; }
    public string PatientGender { get; set; } = string.Empty;
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public string ChiefComplaint { get; set; } = string.Empty;
    public VitalSignsDto? VitalSigns { get; set; }
    public string? ClinicalNotes { get; set; }
    public string? PhysicalExamination { get; set; }
    public string? HistoryOfPresentIllness { get; set; }
    public string? DifferentialDiagnoses { get; set; }
    public string? FollowUpPlan { get; set; }
    public int? DiseaseId { get; set; }
    public string? DiseaseName { get; set; }
    public string? DiseaseIcd10Code { get; set; }
    public string? DiagnosisText { get; set; }
    public string? TreatmentPlan { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public List<SymptomDto> Symptoms { get; set; } = new();
    public AISuggestionDto? AISuggestion { get; set; }
    public PrescriptionSummaryDto? Prescription { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class MedicalRecordListDto
{
    public int RecordId { get; set; }
    public string RecordCode { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public string ChiefComplaint { get; set; } = string.Empty;
    public string? DiagnosisText { get; set; }
}

public class VitalSignsDto
{
    public decimal? Temperature { get; set; }
    public string? BloodPressure { get; set; }
    public int? HeartRate { get; set; }
    public int? RespiratoryRate { get; set; }
    public decimal? Weight { get; set; }
    public decimal? Height { get; set; }
    public int? SpO2 { get; set; }
}

public class UpdateVitalSignsDto
{
    public VitalSignsDto VitalSigns { get; set; } = new();
    public string? ClinicalNotes { get; set; }
    public string? HistoryOfPresentIllness { get; set; }
    public string? PhysicalExamination { get; set; }
}

public class UpdateDiagnosisDto
{
    public int? DiseaseId { get; set; }
    public string? DiagnosisText { get; set; }
    public string? TreatmentPlan { get; set; }
    public string? ClinicalNotes { get; set; }
    public string? PhysicalExamination { get; set; }
    public string? HistoryOfPresentIllness { get; set; }
    public string? DifferentialDiagnoses { get; set; }
    public string? FollowUpPlan { get; set; }
}

public class UpdateMedicalRecordStatusDto
{
    public string StatusCode { get; set; } = string.Empty;
    public int? StatusId { get; set; }
}

public class SymptomDto
{
    public int SymptomId { get; set; }
    public string SymptomName { get; set; } = string.Empty;
    public string? SymptomCode { get; set; }
    public string? Note { get; set; }
}

public class AISuggestionDto
{
    public int SuggestionId { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string? StatusMessage { get; set; }
    public string SuggestedDiagnosis { get; set; } = string.Empty;
    public int? DiseaseId { get; set; }
    public string? DiseaseName { get; set; }
    public string? Icd10Code { get; set; }
    public double? Confidence { get; set; }
    public string ModelVersion { get; set; } = string.Empty;
    public string? ReasoningJson { get; set; }
    public string? RecommendedTests { get; set; }
    public string? ClinicalSummary { get; set; }
    public string? Warnings { get; set; }
    public string? ProviderUsed { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<AIDiagnosisCandidateDto> Candidates { get; set; } = new();
    public AIFeedbackDto? Feedback { get; set; }
}

public class AIDiagnosisCandidateDto
{
    public string Source { get; set; } = string.Empty;
    public int? DiseaseId { get; set; }
    public string DiseaseName { get; set; } = string.Empty;
    public string Icd10Code { get; set; } = string.Empty;
    public double Confidence { get; set; }
}

public class AIFeedbackDto
{
    public int FeedbackId { get; set; }
    public bool? IsAccepted { get; set; }
    public int? ActualDiseaseId { get; set; }
    public string? ActualDiseaseName { get; set; }
    public string? Comment { get; set; }
    public DateTime FeedbackAt { get; set; }
}

public class AIPredictRequestDto
{
    public List<int> SymptomIds { get; set; } = new();
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
    public decimal? Temperature { get; set; }
    public string? BloodPressure { get; set; }
    public int? HeartRate { get; set; }
    public int? RespiratoryRate { get; set; }
    public decimal? Weight { get; set; }
    public decimal? Height { get; set; }
    public string? ClinicalNotes { get; set; }
}

public class AIPredictResponseDto
{
    public string SuggestedDiagnosis { get; set; } = string.Empty;
    public string ModelVersion { get; set; } = string.Empty;
}

public class AIFeedbackRequestDto
{
    public bool IsAccepted { get; set; }
    public int? ActualDiseaseId { get; set; }
    public string? Comment { get; set; }
}

public class UpdateSymptomsDto
{
    public List<int> SymptomIds { get; set; } = new();
    public List<string> CustomSymptoms { get; set; } = new();
}

public class PrescriptionSummaryDto
{
    public int PrescriptionId { get; set; }
    public string PrescriptionCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class ClinicalSupportRequestDto
{
    public string? SelectedIcd { get; set; }
    public List<AIDiagnosisCandidateDto>? TopCandidates { get; set; }
}

public class ClinicalSupportResponseDto
{
    public bool Success { get; set; } = true;
    public string? Reasoning { get; set; }
    public List<string>? RecommendedTests { get; set; }
    public List<string>? Warnings { get; set; }
    public string? ProviderUsed { get; set; }
    public string? Error { get; set; }
}

public class ClinicalRoutingResponseDto
{
    public string Group { get; set; } = string.Empty;
    public double? Confidence { get; set; }
    public string ConfidenceLevel { get; set; } = "low";
    public bool ShowSuggestion { get; set; }
    public string Disclaimer { get; set; } = string.Empty;
    public string RoutingSource { get; set; } = "vihealthbert";
    public string DisplayMode { get; set; } = "high_confidence";
    public int? RetrievedIcdCount { get; set; }
    public string? AggregatedGroupScores { get; set; }
}

public class ClinicalRoutingRequestDto
{
    public string ClinicalText { get; set; } = string.Empty;
}

public class MedicalRecordPrintDto
{
    public string RecordCode { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public string FacilityName { get; set; } = string.Empty;
    public string FacilityAddress { get; set; } = string.Empty;
    public string FacilityCode { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public DateTime PatientDateOfBirth { get; set; }
    public string PatientGender { get; set; } = string.Empty;
    public string? PatientAddress { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string? DoctorLicenseNumber { get; set; }
    public string ChiefComplaint { get; set; } = string.Empty;
    public VitalSignsDto? VitalSigns { get; set; }
    public List<SymptomDto> Symptoms { get; set; } = new();
    public string? ClinicalNotes { get; set; }
    public string? PhysicalExamination { get; set; }
    public string? HistoryOfPresentIllness { get; set; }
    public string? DifferentialDiagnoses { get; set; }
    public string? FollowUpPlan { get; set; }
    public string? DiagnosisText { get; set; }
    public string? DiseaseName { get; set; }
    public string? DiseaseIcd10Code { get; set; }
    public string? TreatmentPlan { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public AISuggestionDto? AISuggestion { get; set; }
}
