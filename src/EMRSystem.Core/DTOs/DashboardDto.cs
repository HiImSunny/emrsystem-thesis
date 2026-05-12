namespace EMRSystem.Core.DTOs;

public class DashboardStatsDto
{
    public int TotalPatients { get; set; }
    public int TotalAppointmentsToday { get; set; }
    public int TotalActiveUsers { get; set; }
    public int TotalMedicalRecordsToday { get; set; }
    public int PendingAppointments { get; set; }
    public int CompletedAppointmentsToday { get; set; }
    public List<DashboardTrendPointDto> DailyVisits { get; set; } = new();
    public List<DashboardTrendPointDto> WeeklyVisits { get; set; } = new();
    public List<DashboardTrendPointDto> MonthlyVisits { get; set; } = new();
    public List<DashboardDiseaseStatDto> TopDiseases { get; set; } = new();
    public DashboardAiAccuracyDto AiAccuracy { get; set; } = new();
    public SystemHealthDto SystemHealth { get; set; } = new();
}

public class DashboardTrendPointDto
{
    public string Label { get; set; } = string.Empty;
    public int Value { get; set; }
}

public class DashboardDiseaseStatDto
{
    public string DiseaseName { get; set; } = string.Empty;
    public string? Icd10Code { get; set; }
    public int Count { get; set; }
}

public class DashboardAiAccuracyDto
{
    public int TotalFeedbacks { get; set; }
    public int AcceptedCount { get; set; }
    public int RejectedCount { get; set; }
    public double AcceptanceRate { get; set; }
}

public class SystemHealthDto
{
    public bool WebServerOnline { get; set; }
    public bool DatabaseOnline { get; set; }
    public bool AiServiceOnline { get; set; }
    public string DatabaseVersion { get; set; } = string.Empty;
}
