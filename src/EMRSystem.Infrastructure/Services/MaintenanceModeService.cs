using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;

namespace EMRSystem.Infrastructure.Services;

public class MaintenanceModeService : IMaintenanceModeService
{
    private readonly object _syncRoot = new();
    private MaintenanceStatusDto _status = new();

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
}
