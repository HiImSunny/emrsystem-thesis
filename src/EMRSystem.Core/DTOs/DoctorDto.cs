namespace EMRSystem.Core.DTOs;

public class DoctorDto
{
    public int DoctorId { get; set; }
    public string DoctorCode { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
    public bool IsActive { get; set; }
}

public class CreateDoctorDto
{
    public int? UserId { get; set; }
    public int DepartmentId { get; set; }
    public string Specialty { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
}

public class UpdateDoctorDto
{
    public int? UserId { get; set; }
    public int? DepartmentId { get; set; }
    public string? Specialty { get; set; }
    public string? LicenseNumber { get; set; }
}

public class DoctorListDto
{
    public int DoctorId { get; set; }
    public string DoctorCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
    public bool IsActive { get; set; }
}
