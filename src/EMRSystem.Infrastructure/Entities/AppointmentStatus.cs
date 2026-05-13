using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("AppointmentStatuses")]
public class AppointmentStatus
{
    [Key]
    public int StatusId { get; set; }

    [Required]
    [MaxLength(30)]
    public string StatusCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string StatusName { get; set; } = string.Empty;

    public int SortOrder { get; set; } = 0;

    // Navigation properties
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
