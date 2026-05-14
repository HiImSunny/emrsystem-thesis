using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("PrescriptionDetails")]
public class PrescriptionDetail
{
    [Key]
    public int DetailId { get; set; }

    [Required]
    public int PrescriptionId { get; set; }

    [Required]
    public int MedicineId { get; set; }

    [Required]
    public int Quantity { get; set; } = 1;

    [Required]
    [MaxLength(200)]
    public string MedicineNameSnapshot { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ActiveIngredientSnapshot { get; set; }

    [MaxLength(100)]
    public string? StrengthSnapshot { get; set; }

    [MaxLength(100)]
    public string? DosageFormSnapshot { get; set; }

    [Required]
    [MaxLength(50)]
    public string UnitSnapshot { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Dosage { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Frequency { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Duration { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Note { get; set; }

    // Navigation properties
    [ForeignKey("PrescriptionId")]
    public virtual Prescription Prescription { get; set; } = null!;

    [ForeignKey("MedicineId")]
    public virtual Medicine Medicine { get; set; } = null!;
}
