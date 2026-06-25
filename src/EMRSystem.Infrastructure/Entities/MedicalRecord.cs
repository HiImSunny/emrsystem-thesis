using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMRSystem.Infrastructure.Entities;

[Table("MedicalRecords")]
public class MedicalRecord
{
    [Key]
    public int RecordId { get; set; }

    [Required]
    [MaxLength(20)]
    public string RecordCode { get; set; } = string.Empty;

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public DateTime VisitDate { get; set; } = DateTime.Today;

    [Required]
    [MaxLength(500)]
    public string ChiefComplaint { get; set; } = string.Empty;

    public string? VitalSigns { get; set; }

    public string? ClinicalNotes { get; set; }

    public int? DiseaseId { get; set; }

    [MaxLength(500)]
    public string? DiagnosisText { get; set; }

    public string? TreatmentPlan { get; set; }

    public string? PhysicalExamination { get; set; }

    public string? HistoryOfPresentIllness { get; set; }

    public string? DifferentialDiagnoses { get; set; }

    public string? FollowUpPlan { get; set; }

    [Required]
    public int StatusId { get; set; } = 1;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("PatientId")]
    public virtual Patient Patient { get; set; } = null!;

    [ForeignKey("DoctorId")]
    public virtual Doctor Doctor { get; set; } = null!;

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("DiseaseId")]
    public virtual Disease? Disease { get; set; }

    [ForeignKey("StatusId")]
    public virtual MedicalRecordStatus Status { get; set; } = null!;

    public virtual ICollection<RecordSymptom> RecordSymptoms { get; set; } = new List<RecordSymptom>();
    public virtual AISuggestion? AISuggestion { get; set; }
    public virtual Prescription? Prescription { get; set; }
}
