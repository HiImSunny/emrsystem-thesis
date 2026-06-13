namespace EMRSystem.Core.DTOs;

public class PrescriptionDto
{
    public int PrescriptionId { get; set; }
    public string PrescriptionCode { get; set; } = string.Empty;
    public int RecordId { get; set; }
    public string? RecordCode { get; set; }
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string? PatientName { get; set; }
    public string? Diagnosis { get; set; }
    public string? AiSuggestedDiagnosis { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<PrescriptionDetailDto> Details { get; set; } = new();
}

public class PrescriptionListDto
{
    public int PrescriptionId { get; set; }
    public string PrescriptionCode { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? Diagnosis { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PrescriptionDetailDto
{
    public int DetailId { get; set; }
    public int MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string? ActiveIngredient { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public int Duration { get; set; }
    public string? Instructions { get; set; }
}

public class CreatePrescriptionDto
{
    public int RecordId { get; set; }
    public int DoctorId { get; set; }
    public string? Notes { get; set; }
    public List<CreatePrescriptionDetailDto> Details { get; set; } = new();
}

public class CreatePrescriptionDetailDto
{
    public int MedicineId { get; set; }
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public int Duration { get; set; }
    public string? Instructions { get; set; }
}

public class PrescriptionPrintDto
{
    public string PrescriptionCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string? DoctorLicenseNumber { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientGender { get; set; } = string.Empty;
    public int PatientAge { get; set; }
    public string? Diagnosis { get; set; }
    public string? AiSuggestedDiagnosis { get; set; }
    public string? Notes { get; set; }
    public List<PrescriptionDetailDto> Details { get; set; } = new();
}
