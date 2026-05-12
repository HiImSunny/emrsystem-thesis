using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;

namespace EMRSystem.Infrastructure.Services;

public class SystemService : ISystemService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly string _backupDirectory;

    public SystemService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;

        // Default backup directory
        _backupDirectory = configuration["Backup:Directory"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "Backups");

        // Ensure backup directory exists
        if (!Directory.Exists(_backupDirectory))
        {
            Directory.CreateDirectory(_backupDirectory);
        }
    }

    public async Task<BackupResponseDto> BackupDatabaseAsync(string? description)
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        var fileName = $"EMRSystem_Backup_{timestamp}.bak";
        var backupPath = Path.Combine(_backupDirectory, fileName);

        // Get database name from connection string
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        var dbName = ExtractDatabaseName(connectionString);

        if (string.IsNullOrEmpty(dbName))
        {
            throw new InvalidOperationException("Could not extract database name from connection string");
        }

        // Execute SQL Server backup command
        var sql = $@"
            BACKUP DATABASE [{dbName}]
            TO DISK = @backupPath
            WITH FORMAT,
                 MEDIANAME = 'EMRSystemBackup',
                 NAME = 'Full Backup of EMRSystem';
        ";

        try
        {
            await _context.Database.ExecuteSqlRawAsync(sql,
                new Microsoft.Data.SqlClient.SqlParameter("@backupPath", backupPath));

            var fileInfo = new FileInfo(backupPath);

            return new BackupResponseDto
            {
                BackupFileName = fileName,
                BackupPath = backupPath,
                FileSizeBytes = fileInfo.Length,
                CreatedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Backup failed: {ex.Message}", ex);
        }
    }

    public async Task<bool> RestoreDatabaseAsync(string backupFileName)
    {
        var backupPath = Path.Combine(_backupDirectory, backupFileName);

        if (!File.Exists(backupPath))
        {
            throw new FileNotFoundException("Backup file not found", backupPath);
        }

        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        var dbName = ExtractDatabaseName(connectionString);

        if (string.IsNullOrEmpty(dbName))
        {
            throw new InvalidOperationException("Could not extract database name from connection string");
        }

        // Set database to single user mode, restore, then back to multi-user
        var sql = $@"
            USE master;
            ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
            RESTORE DATABASE [{dbName}] FROM DISK = @backupPath WITH REPLACE;
            ALTER DATABASE [{dbName}] SET MULTI_USER;
        ";

        try
        {
            await _context.Database.ExecuteSqlRawAsync(sql,
                new Microsoft.Data.SqlClient.SqlParameter("@backupPath", backupPath));

            return true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Restore failed: {ex.Message}", ex);
        }
    }

    public Task<IEnumerable<BackupListDto>> GetBackupListAsync()
    {
        if (!Directory.Exists(_backupDirectory))
        {
            return Task.FromResult(Enumerable.Empty<BackupListDto>());
        }

        var backupFiles = Directory.GetFiles(_backupDirectory, "*.bak")
            .Select(filePath =>
            {
                var fileInfo = new FileInfo(filePath);
                return new BackupListDto
                {
                    FileName = fileInfo.Name,
                    FileSizeBytes = fileInfo.Length,
                    CreatedAt = fileInfo.CreationTimeUtc,
                    Description = $"Backup created on {fileInfo.CreationTimeUtc:yyyy-MM-dd HH:mm:ss} UTC"
                };
            })
            .OrderByDescending(b => b.CreatedAt);

        return Task.FromResult(backupFiles.AsEnumerable());
    }

    private static string? ExtractDatabaseName(string? connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            return null;
        }

        var parts = connectionString.Split(';');
        foreach (var part in parts)
        {
            var keyValue = part.Split('=');
            if (keyValue.Length == 2)
            {
                var key = keyValue[0].Trim().ToLower();
                if (key == "database" || key == "initial catalog")
                {
                    return keyValue[1].Trim();
                }
            }
        }

        return null;
    }
}
