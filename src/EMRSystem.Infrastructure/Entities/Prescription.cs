using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("Prescriptions")]
public class Prescription
{
    [Key]
    public int PrescriptionId { get; set; }

    [Required]
    [MaxLength(20)]
    public string PrescriptionCode { get; set; } = string.Empty;

    [Required]
    public int RecordId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [Required]
    [MaxLength(200)]
    public string FacilityName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string FacilityAddress { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string PrescriberName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? PrescriberLicenseNumber { get; set; }

    [Required]
    [MaxLength(100)]
    public string PatientName { get; set; } = string.Empty;

    public DateTime PatientDateOfBirth { get; set; }

    [Required]
    [MaxLength(10)]
    public string PatientGender { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? PatientAddress { get; set; }

    public string? Notes { get; set; }

    [Required]
    [MaxLength(30)]
    public string SignatureStatus { get; set; } = "UNSIGNED";

    [Required]
    [MaxLength(30)]
    public string PrescriptionStatus { get; set; } = "READY_FOR_SIGN";

    [MaxLength(100)]
    public string? SignatureAlgorithm { get; set; }

    [MaxLength(500)]
    public string? DigitalSignature { get; set; }

    public DateTime? SignedAt { get; set; }

    public DateTime? IssuedAt { get; set; }

    [MaxLength(50)]
    public string? NationalPrescriptionCode { get; set; }

    [MaxLength(30)]
    public string? NationalSyncStatus { get; set; }

    public DateTime? NationalSyncedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("RecordId")]
    public virtual MedicalRecord MedicalRecord { get; set; } = null!;

    [ForeignKey("DoctorId")]
    public virtual Doctor Doctor { get; set; } = null!;

    public virtual ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = new List<PrescriptionDetail>();
}
