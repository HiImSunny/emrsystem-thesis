using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("AIChatSessions")]
public class AIChatSession
{
    [Key]
    public int SessionId { get; set; }

    public int? RecordId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [Required]
    [MaxLength(200)]
    public string SessionTitle { get; set; } = "Phiên tư vấn mới";

    [Required]
    [MaxLength(50)]
    public string ProviderUsed { get; set; } = "gemini";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    // Navigation properties
    [ForeignKey("RecordId")]
    public virtual MedicalRecord? MedicalRecord { get; set; }

    [ForeignKey("DoctorId")]
    public virtual Doctor Doctor { get; set; } = null!;

    public virtual ICollection<AIChatMessage> ChatMessages { get; set; } = new List<AIChatMessage>();
}
