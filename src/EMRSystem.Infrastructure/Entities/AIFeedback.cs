using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("AIFeedbacks")]
public class AIFeedback
{
    [Key]
    public int FeedbackId { get; set; }

    [Required]
    public int SuggestionId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    public bool? IsAccepted { get; set; }

    public int? ActualDiseaseId { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }

    public DateTime FeedbackAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("SuggestionId")]
    public virtual AISuggestion AISuggestion { get; set; } = null!;

    [ForeignKey("DoctorId")]
    public virtual Doctor Doctor { get; set; } = null!;

    [ForeignKey("ActualDiseaseId")]
    public virtual Disease? ActualDisease { get; set; }
}
