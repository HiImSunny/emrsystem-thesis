using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("Doctors")]
public class Doctor
{
    [Key]
    public int DoctorId { get; set; }

    [Required]
    [MaxLength(10)]
    public string DoctorCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    public int? UserId { get; set; }

    [Required]
    public int DepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Specialty { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? LicenseNumber { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual User? User { get; set; }
    public virtual Department Department { get; set; } = null!;
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
}
