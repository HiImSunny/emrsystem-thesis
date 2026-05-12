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

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        var stats = new DashboardStatsDto
        {
            TotalPatients = await _context.Patients.CountAsync(),
            TotalActiveUsers = await _context.Users.CountAsync(u => u.IsActive),
            TotalAppointmentsToday = await _context.Appointments
                .CountAsync(a => a.AppointmentDate >= today && a.AppointmentDate < tomorrow),
            TotalMedicalRecordsToday = await _context.MedicalRecords
                .CountAsync(m => m.CreatedAt >= today && m.CreatedAt < tomorrow),
            PendingAppointments = await _context.Appointments
                .CountAsync(a => a.StatusId == 1), // Pending
            CompletedAppointmentsToday = await _context.Appointments
                .CountAsync(a => a.AppointmentDate >= today && a.AppointmentDate < tomorrow && a.StatusId == 3) // Completed
        };

        return stats;
    }

    public async Task<SystemHealthDto> GetSystemHealthAsync()
    {
        var aiServiceOnlineTask = CheckAiServiceAsync();
        var databaseOnline = await CheckDatabaseAsync();
        var databaseVersion = await GetDatabaseVersionAsync();

        var health = new SystemHealthDto
        {
            WebServerOnline = true, // If this runs, web server is online
            DatabaseOnline = databaseOnline,
            AiServiceOnline = await aiServiceOnlineTask,
            DatabaseVersion = databaseVersion
        };

        return health;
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
            var aiServiceUrl = _configuration["AiService:BaseUrl"] ?? "http://localhost:5000";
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
