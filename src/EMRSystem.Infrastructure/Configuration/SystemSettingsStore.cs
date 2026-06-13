using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Hosting;
using EMRSystem.Core.DTOs;

namespace EMRSystem.Infrastructure.Configuration;

public sealed class SystemSettingsStore
{
    private const string SolutionFileName = "EMRSystem.sln";
    private readonly JsonSerializerOptions _serializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };

    public SystemSettingsStore(IHostEnvironment environment)
    {
        var repositoryRoot = ResolveRepositoryRoot(environment.ContentRootPath);
        SettingsFilePath = Path.Combine(repositoryRoot, "config", "system-settings.json");
    }

    public string SettingsFilePath { get; }

    public async Task<SystemSettingsDto> LoadAsync(CancellationToken cancellationToken = default)
    {
        var model = await LoadModelAsync(cancellationToken);
        return MapToDto(model);
    }

    public async Task<SystemSettingsDto> SaveAsync(UpdateSystemSettingsDto dto, CancellationToken cancellationToken = default)
    {
        var model = await LoadModelAsync(cancellationToken);

        model.Facility.Name = dto.FacilityName.Trim();
        model.Facility.Address = dto.FacilityAddress.Trim();
        model.Facility.Code = string.IsNullOrWhiteSpace(dto.FacilityCode) ? "PKEMR001" : dto.FacilityCode.Trim();
        model.Prescription.PrintFooter = NormalizeOptional(dto.PrescriptionPrintFooter);

        var directory = Path.GetDirectoryName(SettingsFilePath)
            ?? throw new InvalidOperationException("Unable to resolve config directory.");
        Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(model, _serializerOptions);
        await File.WriteAllTextAsync(SettingsFilePath, json, cancellationToken);

        return MapToDto(model);
    }

    private async Task<SystemSettingsFileModel> LoadModelAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(SettingsFilePath))
        {
            return CreateDefaultModel();
        }

        try
        {
            var json = await File.ReadAllTextAsync(SettingsFilePath, cancellationToken);
            return JsonSerializer.Deserialize<SystemSettingsFileModel>(json, _serializerOptions) ?? CreateDefaultModel();
        }
        catch (JsonException)
        {
            return CreateDefaultModel();
        }
    }

    private static SystemSettingsDto MapToDto(SystemSettingsFileModel model)
    {
        return new SystemSettingsDto
        {
            FacilityName = model.Facility.Name,
            FacilityAddress = model.Facility.Address,
            FacilityCode = model.Facility.Code,
            PrescriptionPrintFooter = model.Prescription.PrintFooter
        };
    }

    private static SystemSettingsFileModel CreateDefaultModel()
    {
        return new SystemSettingsFileModel
        {
            Facility = new FacilitySettingsSection
            {
                Name = "Phong kham Da khoa EMR System",
                Address = "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh",
                Code = "PKEMR001",
                Phone = "028-1234-5678",
                Email = "contact@emr.vn",
                Logo = "/images/hospital-logo.png"
            },
            Prescription = new PrescriptionSettingsSection
            {
                PrintFooter = "Tai kham theo lich hen hoac som hon neu trieu chung khong giam."
            },
            Encryption = new EncryptionSettingsSection
            {
                Algorithm = "AES-256-CBC"
            }
        };
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string ResolveRepositoryRoot(string contentRootPath)
    {
        var current = new DirectoryInfo(contentRootPath);

        while (current != null)
        {
            if (File.Exists(Path.Combine(current.FullName, SolutionFileName)))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        return Path.GetFullPath(Path.Combine(contentRootPath, "..", ".."));
    }
}

public sealed class SystemSettingsFileModel
{
    public FacilitySettingsSection Facility { get; set; } = new();
    public PrescriptionSettingsSection Prescription { get; set; } = new();
    public EncryptionSettingsSection Encryption { get; set; } = new();
}

public sealed class FacilitySettingsSection
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Logo { get; set; }
}

public sealed class PrescriptionSettingsSection
{
    public string? PrintFooter { get; set; }
}

public sealed class EncryptionSettingsSection
{
    public string Algorithm { get; set; } = string.Empty;
}
