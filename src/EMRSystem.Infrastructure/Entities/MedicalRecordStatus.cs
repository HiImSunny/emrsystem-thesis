using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("MedicalRecordStatuses")]
public class MedicalRecordStatus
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
    public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
}
