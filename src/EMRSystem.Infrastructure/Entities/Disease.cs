using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("Diseases")]
public class Disease
{
    [Key]
    public int DiseaseId { get; set; }

    [Required]
    [MaxLength(10)]
    public string Icd10Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string DiseaseName { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? DiseaseNameEn { get; set; }

    [MaxLength(250)]
    public string? Category { get; set; }

    public string? Description { get; set; }

    // Navigation properties
    public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    public virtual ICollection<AIFeedback> AIFeedbacks { get; set; } = new List<AIFeedback>();
}
