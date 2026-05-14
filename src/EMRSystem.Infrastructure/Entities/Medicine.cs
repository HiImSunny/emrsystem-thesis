using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("Medicines")]
public class Medicine
{
    [Key]
    public int MedicineId { get; set; }

    [Required]
    [MaxLength(20)]
    public string MedicineCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string MedicineName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ActiveIngredient { get; set; }

    [MaxLength(100)]
    public string? Strength { get; set; }

    [MaxLength(100)]
    public string? DosageForm { get; set; }

    [Required]
    [MaxLength(50)]
    public string Unit { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Manufacturer { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = new List<PrescriptionDetail>();
}
