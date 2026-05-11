using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("RecordSymptoms")]
public class RecordSymptom
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int RecordId { get; set; }

    [Required]
    public int SymptomId { get; set; }

    [MaxLength(255)]
    public string? Note { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("RecordId")]
    public virtual MedicalRecord MedicalRecord { get; set; } = null!;

    [ForeignKey("SymptomId")]
    public virtual Symptom Symptom { get; set; } = null!;
}
