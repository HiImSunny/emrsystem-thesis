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

        // Filter by user
        if (query.UserId.HasValue)
        {
            logsQuery = logsQuery.Where(l => l.UserId == query.UserId.Value);
        }

        // Filter by action
        if (query.ActionId.HasValue)
        {
            logsQuery = logsQuery.Where(l => l.ActionId == query.ActionId.Value);
        }

        // Filter by date range
        if (query.StartDate.HasValue)
        {
            logsQuery = logsQuery.Where(l => l.CreatedAt >= query.StartDate.Value);
        }

        if (query.EndDate.HasValue)
        {
            logsQuery = logsQuery.Where(l => l.CreatedAt <= query.EndDate.Value);
        }

        // Get total count
        var totalCount = await logsQuery.CountAsync();

        // Apply pagination
        var logs = await logsQuery
            .OrderByDescending(l => l.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(l => new SystemLogDto
            {
                LogId = l.LogId,
                UserId = l.UserId,
                Username = l.User.Username,
                FullName = l.User.FullName,
                ActionId = l.ActionId,
                ActionName = l.LogAction.ActionName,
                Details = BuildDetails(l),
                IpAddress = l.IpAddress ?? "Unknown",
                Timestamp = l.CreatedAt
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

    private static string BuildDetails(SystemLog log)
    {
        var parts = new List<string>();

        if (!string.IsNullOrEmpty(log.TableName))
        {
            parts.Add($"Table: {log.TableName}");
        }

        if (log.RecordId.HasValue)
        {
            parts.Add($"RecordId: {log.RecordId}");
        }

        if (!string.IsNullOrEmpty(log.OldValue))
        {
            parts.Add($"Old: {log.OldValue}");
        }

        if (!string.IsNullOrEmpty(log.NewValue))
        {
            parts.Add($"New: {log.NewValue}");
        }

        return parts.Count > 0 ? string.Join(" | ", parts) : string.Empty;
    }
}
