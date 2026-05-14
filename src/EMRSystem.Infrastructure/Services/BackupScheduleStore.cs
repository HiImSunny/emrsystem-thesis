using EMRSystem.Core.DTOs;

namespace EMRSystem.Infrastructure.Services;

public class BackupScheduleStore
{
    private readonly object _lock = new();
    private BackupScheduleConfigDto _schedule = new();

    public BackupScheduleConfigDto GetSnapshot()
    {
        lock (_lock)
        {
            return new BackupScheduleConfigDto
            {
                Enabled = _schedule.Enabled,
                IntervalHours = _schedule.IntervalHours,
                NextBackupAt = _schedule.NextBackupAt
            };
        }
    }

    public void Set(bool enabled, int intervalHours)
    {
        lock (_lock)
        {
            _schedule = new BackupScheduleConfigDto
            {
                Enabled = enabled,
                IntervalHours = intervalHours,
                NextBackupAt = enabled ? DateTime.UtcNow.AddHours(intervalHours) : null
            };
        }
    }
}
