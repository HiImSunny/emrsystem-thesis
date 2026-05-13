namespace EMRSystem.Core.DTOs;

public class PatientDto
{
    public int PatientId { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? IdCard { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? MedicalHistory { get; set; }
    public string? Allergies { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreatePatientDto
{
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? IdCard { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? MedicalHistory { get; set; }
    public string? Allergies { get; set; }
}

public class UpdatePatientDto
{
    public string? FullName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? IdCard { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? MedicalHistory { get; set; }
    public string? Allergies { get; set; }
}

public class PatientListDto
{
    public int PatientId { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
