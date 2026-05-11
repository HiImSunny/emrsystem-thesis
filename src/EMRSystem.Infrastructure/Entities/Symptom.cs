using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("Symptoms")]
public class Symptom
{
    [Key]
    public int SymptomId { get; set; }

    [Required]
    [MaxLength(200)]
    public string SymptomName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? SymptomCode { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    // Navigation properties
    public virtual ICollection<RecordSymptom> RecordSymptoms { get; set; } = new List<RecordSymptom>();
}
