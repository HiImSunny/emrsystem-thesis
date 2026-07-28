using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;

namespace EMRSystem.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public DashboardService(
        ApplicationDbContext context,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync(int? doctorId = null)
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        return new DashboardStatsDto
        {
            TotalPatients = await _context.Patients.CountAsync(p => p.IsActive),
            TotalActiveUsers = await _context.Users.CountAsync(u => u.IsActive),
            TotalAppointmentsToday = await _context.Appointments
                .Where(a => doctorId == null || a.DoctorId == doctorId)
                .CountAsync(a => a.AppointmentDate >= today && a.AppointmentDate < tomorrow),
            TotalMedicalRecordsToday = await _context.MedicalRecords
                .Where(m => doctorId == null || m.DoctorId == doctorId)
                .CountAsync(m => m.VisitDate >= today && m.VisitDate < tomorrow),
            PendingAppointments = await _context.Appointments
                .Where(a => doctorId == null || a.DoctorId == doctorId)
                .CountAsync(a => a.StatusId == 1),
            CompletedAppointmentsToday = await _context.Appointments
                .Where(a => doctorId == null || a.DoctorId == doctorId)
                .CountAsync(a => a.AppointmentDate >= today && a.AppointmentDate < tomorrow && a.StatusId == 3),
            DailyVisits = await BuildDailyTrendAsync(today, doctorId),
            WeeklyVisits = await BuildWeeklyTrendAsync(today, doctorId),
            MonthlyVisits = await BuildMonthlyTrendAsync(today, doctorId),
            TopDiseases = await _context.MedicalRecords
                .Where(m => m.DiseaseId != null)
                .GroupBy(m => new { m.Disease!.DiseaseName, m.Disease.Icd10Code })
                .Select(group => new DashboardDiseaseStatDto
                {
                    DiseaseName = group.Key.DiseaseName,
                    Icd10Code = group.Key.Icd10Code,
                    Count = group.Count()
                })
                .OrderByDescending(item => item.Count)
                .Take(5)
                .ToListAsync(),
            AiAccuracy = await BuildAiAccuracyAsync()
        };
    }

    public async Task<SystemHealthDto> GetSystemHealthAsync()
    {
        var aiServiceOnlineTask = CheckAiServiceAsync();
        var databaseOnline = await CheckDatabaseAsync();
        var databaseVersion = await GetDatabaseVersionAsync();

        return new SystemHealthDto
        {
            WebServerOnline = true,
            DatabaseOnline = databaseOnline,
            AiServiceOnline = await aiServiceOnlineTask,
            DatabaseVersion = databaseVersion
        };
    }

    private async Task<List<DashboardTrendPointDto>> BuildDailyTrendAsync(DateTime today, int? doctorId = null)
    {
        var start = today.AddDays(-6);
        var dailyCounts = await _context.MedicalRecords
            .Where(m => m.VisitDate >= start && m.VisitDate < today.AddDays(1) && (doctorId == null || m.DoctorId == doctorId))
            .GroupBy(m => m.VisitDate.Date)
            .Select(group => new
            {
                Date = group.Key,
                Count = group.Count()
            })
            .ToListAsync();

        return Enumerable.Range(0, 7)
            .Select(offset =>
            {
                var date = start.AddDays(offset);
                var match = dailyCounts.FirstOrDefault(item => item.Date == date);
                return new DashboardTrendPointDto
                {
                    Label = date.ToString("dd/MM"),
                    Value = match?.Count ?? 0
                };
            })
            .ToList();
    }

    private async Task<List<DashboardTrendPointDto>> BuildWeeklyTrendAsync(DateTime today, int? doctorId = null)
    {
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
        if (today.DayOfWeek == DayOfWeek.Sunday)
        {
            startOfWeek = today.AddDays(-6);
        }

        var points = new List<DashboardTrendPointDto>();
        for (var offset = 0; offset < 4; offset++)
        {
            var weekStart = startOfWeek.AddDays(offset * -7);
            var weekEnd = weekStart.AddDays(7);
            var count = await _context.MedicalRecords
                .CountAsync(m => m.VisitDate >= weekStart && m.VisitDate < weekEnd && (doctorId == null || m.DoctorId == doctorId));

            points.Add(new DashboardTrendPointDto
            {
                Label = $"{weekStart:dd/MM}",
                Value = count
            });
        }

        points.Reverse();
        return points;
    }

    private async Task<List<DashboardTrendPointDto>> BuildMonthlyTrendAsync(DateTime today, int? doctorId = null)
    {
        var monthStarts = Enumerable.Range(0, 6)
            .Select(offset =>
            {
                var date = new DateTime(today.Year, today.Month, 1).AddMonths(-offset);
                return date;
            })
            .Reverse()
            .ToList();

        var points = new List<DashboardTrendPointDto>();
        foreach (var monthStart in monthStarts)
        {
            var nextMonth = monthStart.AddMonths(1);
            var count = await _context.MedicalRecords
                .CountAsync(m => m.VisitDate >= monthStart && m.VisitDate < nextMonth && (doctorId == null || m.DoctorId == doctorId));

            points.Add(new DashboardTrendPointDto
            {
                Label = monthStart.ToString("MM/yyyy"),
                Value = count
            });
        }

        return points;
    }

    private async Task<DashboardAiAccuracyDto> BuildAiAccuracyAsync()
    {
        var totalFeedbacks = await _context.AIFeedbacks.CountAsync();
        var acceptedCount = await _context.AIFeedbacks.CountAsync(f => f.IsAccepted == true);
        var rejectedCount = await _context.AIFeedbacks.CountAsync(f => f.IsAccepted == false);

        return new DashboardAiAccuracyDto
        {
            TotalFeedbacks = totalFeedbacks,
            AcceptedCount = acceptedCount,
            RejectedCount = rejectedCount,
            AcceptanceRate = totalFeedbacks == 0 ? 0 : Math.Round((double)acceptedCount * 100 / totalFeedbacks, 1)
        };
    }


    public async Task<int?> GetDoctorIdByUserIdAsync(int userId)
    {
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        return doctor?.DoctorId;
    }

    public async Task<List<DashboardDiseaseStatDto>> GetTopDiseasesAsync(string range, int? doctorId = null)
    {
        var today = DateTime.Today;
        DateTime? startDate = range switch
        {
            "week" => today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday),
            "month" => new DateTime(today.Year, today.Month, 1),
            "year" => new DateTime(today.Year, 1, 1),
            _ => null
        };

        var todayAdjusted = startDate ?? DateTime.MinValue;

        return await _context.MedicalRecords
            .Where(m => m.DiseaseId != null
                && (doctorId == null || m.DoctorId == doctorId)
                && (startDate == null || m.VisitDate >= todayAdjusted))
            .GroupBy(m => new { m.Disease!.DiseaseName, m.Disease.Icd10Code })
            .Select(group => new DashboardDiseaseStatDto
            {
                DiseaseName = group.Key.DiseaseName,
                Icd10Code = group.Key.Icd10Code,
                Count = group.Count()
            })
            .OrderByDescending(item => item.Count)
            .Take(5)
            .ToListAsync();
    }

    private async Task<bool> CheckDatabaseAsync()
    {
        try
        {
            await _context.Database.ExecuteSqlRawAsync("SELECT 1");
            return true;
        }
        catch
        {
            return false;
        }
    }

    private async Task<bool> CheckAiServiceAsync()
    {
        try
        {
            var aiServiceUrl = _configuration["AIService:BaseUrl"] ?? "http://localhost:5000";
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromMilliseconds(1500);

            var response = await client.GetAsync(
                $"{aiServiceUrl}/health",
                HttpCompletionOption.ResponseHeadersRead);

            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private async Task<string> GetDatabaseVersionAsync()
    {
        try
        {
            var version = await _context.Database
                .SqlQueryRaw<string>(
                    """
                    SELECT CONCAT(
                        'SQL Server ',
                        CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(128)),
                        ' ',
                        CAST(SERVERPROPERTY('ProductLevel') AS nvarchar(128))
                    ) AS [Value]
                    """)
                .FirstOrDefaultAsync();

            return string.IsNullOrWhiteSpace(version) ? "SQL Server (unknown version)" : version;
        }
        catch
        {
            return "SQL Server (version unavailable)";
        }
    }
}
