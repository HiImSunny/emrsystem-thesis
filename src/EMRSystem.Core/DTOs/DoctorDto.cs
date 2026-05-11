namespace EMRSystem.Core.DTOs;

public class DoctorDto
{
    public int DoctorId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string? Qualifications { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateDoctorDto
{
    public int UserId { get; set; }
    public int DepartmentId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string? Qualifications { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class UpdateDoctorDto
{
    public int? DepartmentId { get; set; }
    public string? Specialization { get; set; }
    public string? Qualifications { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class DoctorListDto
{
    public int DoctorId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsActive { get; set; }
}
