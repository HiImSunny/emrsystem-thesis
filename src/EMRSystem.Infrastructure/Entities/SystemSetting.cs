using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("SystemSettings")]
public class SystemSetting
{
    [Key]
    [MaxLength(100)]
    public string SettingKey { get; set; } = string.Empty;

    public string? SettingValue { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
