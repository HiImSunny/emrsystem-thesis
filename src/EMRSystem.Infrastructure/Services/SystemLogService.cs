using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class SystemLogService : ISystemLogService
{
    private readonly ApplicationDbContext _context;

    public SystemLogService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<SystemLogDto>> GetLogsAsync(SystemLogQueryDto query)
    {
        var logsQuery = _context.SystemLogs
            .Include(l => l.User)
            .Include(l => l.LogAction)
            .AsQueryable();

        if (query.UserId.HasValue)
            logsQuery = logsQuery.Where(l => l.UserId == query.UserId.Value);

        if (query.ActionId.HasValue)
            logsQuery = logsQuery.Where(l => l.ActionId == query.ActionId.Value);

        if (query.StartDate.HasValue)
            logsQuery = logsQuery.Where(l => l.CreatedAt >= query.StartDate.Value);

        if (query.EndDate.HasValue)
            logsQuery = logsQuery.Where(l => l.CreatedAt <= query.EndDate.Value);

        var totalCount = await logsQuery.CountAsync();

        var logs = await logsQuery
            .OrderByDescending(l => l.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(l => new SystemLogDto
            {
                LogId = l.LogId,
                UserId = l.UserId,
                Username = l.User != null ? l.User.Username : string.Empty,
                FullName = l.User != null ? l.User.FullName : "System",
                ActionId = l.ActionId,
                ActionName = l.LogAction.ActionName,
                TableName = l.TableName,
                RecordId = l.RecordId,
                OldValue = l.OldValue,
                NewValue = l.NewValue,
                IpAddress = l.IpAddress,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<SystemLogDto>
        {
            Items = logs,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task LogActionAsync(int userId, int actionId, string? tableName, int? recordId, string? oldValue, string? newValue, string ipAddress)
    {
        var log = new SystemLog
        {
            UserId = userId,
            ActionId = actionId,
            TableName = tableName,
            RecordId = recordId,
            OldValue = oldValue,
            NewValue = newValue,
            IpAddress = ipAddress,
            CreatedAt = DateTime.UtcNow
        };

        _context.SystemLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}
