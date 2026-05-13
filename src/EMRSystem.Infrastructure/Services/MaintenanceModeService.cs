using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Infrastructure.Services;

public class MaintenanceModeService : IMaintenanceModeService
{
    private readonly object _syncRoot = new();
    private MaintenanceStatusDto _status = new();
    private MaintenanceScheduleDto _schedule = new();

    public MaintenanceStatusDto GetStatus()
    {
        lock (_syncRoot)
        {
            return new MaintenanceStatusDto
            {
                IsEnabled = _status.IsEnabled,
                Reason = _status.Reason,
                StartedAt = _status.StartedAt
            };
        }
    }

    public void Enable(string reason)
    {
        lock (_syncRoot)
        {
            _status = new MaintenanceStatusDto
            {
                IsEnabled = true,
                Reason = string.IsNullOrWhiteSpace(reason) ? "System maintenance in progress." : reason,
                StartedAt = DateTime.UtcNow
            };
        }
    }

    public void Disable()
    {
        lock (_syncRoot)
        {
            _status = new MaintenanceStatusDto();
        }
    }

    public void ScheduleEnable(DateTime scheduledAt, string reason)
    {
        lock (_syncRoot)
        {
            _schedule = new MaintenanceScheduleDto
            {
                IsScheduled = true,
                ScheduledAt = scheduledAt,
                Reason = reason
            };
        }
    }

    public void CancelSchedule()
    {
        lock (_syncRoot)
        {
            _schedule = new MaintenanceScheduleDto();
        }
    }

    public MaintenanceScheduleDto GetSchedule()
    {
        lock (_syncRoot)
        {
            return new MaintenanceScheduleDto
            {
                IsScheduled = _schedule.IsScheduled,
                ScheduledAt = _schedule.ScheduledAt,
                Reason = _schedule.Reason
            };
        }
    }
}
