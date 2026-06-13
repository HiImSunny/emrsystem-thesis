using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("LogActions")]
public class LogAction
{
    [Key]
    public int ActionId { get; set; }

    [Required]
    [MaxLength(50)]
    public string ActionCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ActionName { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }

    // Navigation
    public virtual ICollection<SystemLog> SystemLogs { get; set; } = new List<SystemLog>();
}
