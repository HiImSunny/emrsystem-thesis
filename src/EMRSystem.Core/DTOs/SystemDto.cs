namespace EMRSystem.Core.DTOs;

public class BackupRequestDto
{
    public string? Description { get; set; }
}

public class BackupResponseDto
{
    public string BackupFileName { get; set; } = string.Empty;
    public string BackupPath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RestoreRequestDto
{
    public string BackupFileName { get; set; } = string.Empty;
}

public class BackupListDto
{
    public string FileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class MaintenanceStatusDto
{
    public bool IsEnabled { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime? StartedAt { get; set; }
}

public class EnableMaintenanceRequestDto
{
    public string Reason { get; set; } = string.Empty;
}

public class ScheduleMaintenanceRequestDto
{
    public DateTime ScheduledAt { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class MaintenanceScheduleDto
{
    public bool IsScheduled { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public string? Reason { get; set; }
}

public class BackupScheduleConfigDto
{
    public bool Enabled { get; set; }
    public int IntervalHours { get; set; }
    public DateTime? NextBackupAt { get; set; }
}

public class SetBackupScheduleRequestDto
{
    public bool Enabled { get; set; }
    public int IntervalHours { get; set; }
}

public class SystemSettingsDto
{
    public string FacilityName { get; set; } = string.Empty;
    public string FacilityAddress { get; set; } = string.Empty;
    public string FacilityCode { get; set; } = string.Empty;
    public string SigningProviderMode { get; set; } = string.Empty;
    public string? SigningCertificateName { get; set; }
    public string? NationalPrescriptionApiBaseUrl { get; set; }
    public string? PrescriptionPrintFooter { get; set; }
}

public class UpdateSystemSettingsDto
{
    public string FacilityName { get; set; } = string.Empty;
    public string FacilityAddress { get; set; } = string.Empty;
    public string FacilityCode { get; set; } = string.Empty;
    public string SigningProviderMode { get; set; } = string.Empty;
    public string? SigningCertificateName { get; set; }
    public string? NationalPrescriptionApiBaseUrl { get; set; }
    public string? PrescriptionPrintFooter { get; set; }
}
