using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("AISuggestions")]
public class AISuggestion
{
    [Key]
    public int SuggestionId { get; set; }

    [Required]
    public int RecordId { get; set; }

    [Required]
    public string SuggestedDiagnosis { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string ModelVersion { get; set; } = string.Empty;

    public double? Confidence { get; set; }

    public string? CandidatesJson { get; set; }

    public string? ReasoningJson { get; set; }

    public string? RecommendedTests { get; set; }

    public string? ClinicalSummary { get; set; }

    public string? Warnings { get; set; }

    [MaxLength(50)]
    public string? ProviderUsed { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("RecordId")]
    public virtual MedicalRecord MedicalRecord { get; set; } = null!;

    public virtual AIFeedback? AIFeedback { get; set; }
}