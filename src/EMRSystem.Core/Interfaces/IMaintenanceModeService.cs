using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IMaintenanceModeService
{
    MaintenanceStatusDto GetStatus();
    void Enable(string reason);
    void Disable();
    void ScheduleEnable(DateTime scheduledAt, string reason);
    void CancelSchedule();
    MaintenanceScheduleDto GetSchedule();
}
