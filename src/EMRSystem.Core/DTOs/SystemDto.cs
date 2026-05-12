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
