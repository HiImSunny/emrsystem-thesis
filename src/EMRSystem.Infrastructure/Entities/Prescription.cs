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

    public string? Notes { get; set; }

    [MaxLength(100)]
    public string? SignatureAlgorithm { get; set; }

    [MaxLength(500)]
    public string? DigitalSignature { get; set; }

    public DateTime? SignedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("RecordId")]
    public virtual MedicalRecord MedicalRecord { get; set; } = null!;

    [ForeignKey("DoctorId")]
    public virtual Doctor Doctor { get; set; } = null!;

    public virtual ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = new List<PrescriptionDetail>();
}
