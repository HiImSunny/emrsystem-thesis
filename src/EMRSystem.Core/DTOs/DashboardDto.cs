namespace EMRSystem.Core.DTOs;

public class DashboardStatsDto
{
    public int TotalPatients { get; set; }
    public int TotalAppointmentsToday { get; set; }
    public int TotalActiveUsers { get; set; }
    public int TotalMedicalRecordsToday { get; set; }
    public int PendingAppointments { get; set; }
    public int CompletedAppointmentsToday { get; set; }
    public SystemHealthDto SystemHealth { get; set; } = new();
}

public class SystemHealthDto
{
    public bool WebServerOnline { get; set; }
    public bool DatabaseOnline { get; set; }
    public bool AiServiceOnline { get; set; }
    public string DatabaseVersion { get; set; } = string.Empty;
}
