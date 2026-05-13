using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Infrastructure.Services;

public class BackgroundTaskService : BackgroundService
{
    private readonly ILogger<BackgroundTaskService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IMaintenanceModeService _maintenanceModeService;

    public BackgroundTaskService(
        ILogger<BackgroundTaskService> logger,
        IServiceProvider serviceProvider,
        IMaintenanceModeService maintenanceModeService)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _maintenanceModeService = maintenanceModeService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("BackgroundTaskService started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

                // Check scheduled maintenance
                await CheckScheduledMaintenanceAsync();

                // Check scheduled backup
                await CheckScheduledBackupAsync();
            }
            catch (OperationCanceledException)
            {
                // Expected when stopping
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in BackgroundTaskService");
            }
        }

        _logger.LogInformation("BackgroundTaskService stopped");
    }

    private async Task CheckScheduledMaintenanceAsync()
    {
        try
        {
            var schedule = _maintenanceModeService.GetSchedule();
            if (schedule.IsScheduled && schedule.ScheduledAt.HasValue)
            {
                if (DateTime.UtcNow >= schedule.ScheduledAt.Value)
                {
                    _logger.LogInformation("Scheduled maintenance triggered at {Time}", DateTime.UtcNow);
                    _maintenanceModeService.Enable(schedule.Reason ?? "Scheduled maintenance");
                    _maintenanceModeService.CancelSchedule();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking scheduled maintenance");
        }
    }

    private async Task CheckScheduledBackupAsync()
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var systemService = scope.ServiceProvider.GetRequiredService<ISystemService>();

            var schedule = await systemService.GetBackupScheduleAsync();
            if (schedule.Enabled && schedule.NextBackupAt.HasValue)
            {
                if (DateTime.UtcNow >= schedule.NextBackupAt.Value)
                {
                    // Check if maintenance mode is ON
                    var maintenanceStatus = _maintenanceModeService.GetStatus();
                    if (!maintenanceStatus.IsEnabled)
                    {
                        _logger.LogWarning("Auto-backup skipped: maintenance mode is OFF");
                        // Reschedule for next interval
                        await systemService.SetBackupScheduleAsync(schedule.Enabled, schedule.IntervalHours);
                        return;
                    }

                    _logger.LogInformation("Scheduled backup triggered at {Time}", DateTime.UtcNow);
                    await systemService.BackupDatabaseAsync("Scheduled auto-backup");

                    // Reschedule next backup
                    await systemService.SetBackupScheduleAsync(schedule.Enabled, schedule.IntervalHours);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking scheduled backup");
        }
    }
}
