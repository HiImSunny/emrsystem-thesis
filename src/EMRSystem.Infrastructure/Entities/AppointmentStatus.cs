using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("AppointmentStatuses")]
public class AppointmentStatus
{
    [Key]
    public int StatusId { get; set; }

    [Required]
    [MaxLength(50)]
    public string StatusCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string StatusName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(20)]
    public string? ColorCode { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
