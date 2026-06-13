using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Configuration;
using EMRSystem.Infrastructure.Data;

namespace EMRSystem.Infrastructure.Services;

public class SystemService : ISystemService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IServiceProvider _serviceProvider;
    private readonly BackupScheduleStore _backupScheduleStore;
    private readonly SystemSettingsStore _systemSettingsStore;
    private readonly string _backupDirectory;

    public SystemService(
        ApplicationDbContext context,
        IConfiguration configuration,
        IServiceProvider serviceProvider,
        BackupScheduleStore backupScheduleStore,
        SystemSettingsStore systemSettingsStore)
    {
        _context = context;
        _configuration = configuration;
        _serviceProvider = serviceProvider;
        _backupScheduleStore = backupScheduleStore;
        _systemSettingsStore = systemSettingsStore;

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
        var tempFileName = $"EMRSystem_Backup_{timestamp}.bak";
        var tempBackupPath = Path.Combine(_backupDirectory, tempFileName);
        var encryptedFileName = $"EMRSystem_Backup_{timestamp}.bak.enc";
        var encryptedPath = Path.Combine(_backupDirectory, encryptedFileName);

        // Get database name from connection string
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        var dbName = ExtractDatabaseName(connectionString);

        if (string.IsNullOrEmpty(dbName))
        {
            throw new InvalidOperationException("Could not extract database name from connection string");
        }

        var fileEncryption = GetFileEncryptionService();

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
            // Step 1: Create SQL backup
            await _context.Database.ExecuteSqlRawAsync(sql,
                new Microsoft.Data.SqlClient.SqlParameter("@backupPath", tempBackupPath));

            // Step 2: Encrypt backup file
            await fileEncryption.EncryptFileAsync(tempBackupPath, encryptedPath);

            // Step 3: Delete unencrypted temp file
            File.Delete(tempBackupPath);

            var fileInfo = new FileInfo(encryptedPath);

            return new BackupResponseDto
            {
                BackupFileName = encryptedFileName,
                BackupPath = encryptedPath,
                FileSizeBytes = fileInfo.Length,
                CreatedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            // Cleanup temp files on error
            if (File.Exists(tempBackupPath))
                File.Delete(tempBackupPath);
            if (File.Exists(encryptedPath))
                File.Delete(encryptedPath);

            throw new InvalidOperationException($"Backup failed: {ex.Message}", ex);
        }
    }

    public async Task<bool> RestoreDatabaseAsync(string backupFileName)
    {
        // Step 0: Create pre-restore safety backup
        await BackupDatabaseAsync("Pre-restore safety backup");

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

        var fileEncryption = GetFileEncryptionService();
        string? tempDecryptedPath = null;

        try
        {
            // Step 1: Decrypt if encrypted (.bak.enc)
            string restorePath;
            if (backupPath.EndsWith(".bak.enc", StringComparison.OrdinalIgnoreCase))
            {
                tempDecryptedPath = Path.Combine(_backupDirectory, $"temp_restore_{Guid.NewGuid()}.bak");
                await fileEncryption.DecryptFileAsync(backupPath, tempDecryptedPath);
                restorePath = tempDecryptedPath;
            }
            else
            {
                // Plain .bak file (legacy backups)
                restorePath = backupPath;
            }

            // Step 2: Restore database
            var sql = $@"
                USE master;
                ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                RESTORE DATABASE [{dbName}] FROM DISK = @backupPath WITH REPLACE;
                ALTER DATABASE [{dbName}] SET MULTI_USER;
            ";

            await _context.Database.ExecuteSqlRawAsync(sql,
                new Microsoft.Data.SqlClient.SqlParameter("@backupPath", restorePath));

            return true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Restore failed: {ex.Message}", ex);
        }
        finally
        {
            // Step 3: Cleanup temp decrypted file
            if (tempDecryptedPath != null && File.Exists(tempDecryptedPath))
            {
                File.Delete(tempDecryptedPath);
            }
        }
    }

    public Task<IEnumerable<BackupListDto>> GetBackupListAsync()
    {
        if (!Directory.Exists(_backupDirectory))
        {
            return Task.FromResult(Enumerable.Empty<BackupListDto>());
        }

        var backupFiles = Directory.GetFiles(_backupDirectory, "*.bak.enc")
            .Concat(Directory.GetFiles(_backupDirectory, "*.bak"))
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

    public Task<BackupScheduleConfigDto> GetBackupScheduleAsync()
    {
        return Task.FromResult(_backupScheduleStore.GetSnapshot());
    }

    public Task SetBackupScheduleAsync(bool enabled, int intervalHours)
    {
        _backupScheduleStore.Set(enabled, intervalHours);
        return Task.CompletedTask;
    }

    public async Task<SystemSettingsDto> GetSystemSettingsAsync()
    {
        return await _systemSettingsStore.LoadAsync();
    }

    public async Task<SystemSettingsDto> UpdateSystemSettingsAsync(UpdateSystemSettingsDto dto)
    {
        return await _systemSettingsStore.SaveAsync(dto);
    }

    private FileEncryptionService GetFileEncryptionService()
    {
        return _serviceProvider.GetRequiredService<FileEncryptionService>();
    }
}
