using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IMaintenanceModeService
{
    MaintenanceStatusDto GetStatus();
    void Enable(string reason);
    void Disable();
}
