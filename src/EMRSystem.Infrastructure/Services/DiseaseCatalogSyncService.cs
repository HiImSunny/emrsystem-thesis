using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class DiseaseCatalogSyncService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DiseaseCatalogSyncService> _logger;

    public DiseaseCatalogSyncService(
        ApplicationDbContext context,
        ILogger<DiseaseCatalogSyncService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SyncAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var dataRoot = Path.Combine(AppContext.BaseDirectory, "AIData");
            var catalogPath = Path.Combine(dataRoot, "icd10_catalog.json");
            var supportedPath = Path.Combine(dataRoot, "ai_supported_diseases.json");

            if (!File.Exists(catalogPath) || !File.Exists(supportedPath))
            {
                _logger.LogWarning("ICD-10 catalog files not found in {DataRoot}. Skip disease sync.", dataRoot);
                return;
            }

            var catalog = JsonSerializer.Deserialize<Icd10CatalogFile>(
                await File.ReadAllTextAsync(catalogPath, cancellationToken));
            var supported = JsonSerializer.Deserialize<AiSupportedDiseasesFile>(
                await File.ReadAllTextAsync(supportedPath, cancellationToken));

            if (catalog?.Entries == null || supported?.Diseases == null)
            {
                _logger.LogWarning("Unable to parse ICD-10 catalog payloads. Skip disease sync.");
                return;
            }

            var supportedByCode = supported.Diseases.ToDictionary(
                disease => disease.Icd10Code,
                StringComparer.OrdinalIgnoreCase);

            var existingDiseases = await _context.Diseases
                .ToDictionaryAsync(d => d.Icd10Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

            var hasChanges = false;

            foreach (var entry in catalog.Entries)
            {
                if (!existingDiseases.TryGetValue(entry.Icd10Code, out var disease))
                {
                    disease = new Disease
                    {
                        Icd10Code = entry.Icd10Code
                    };
                    _context.Diseases.Add(disease);
                    existingDiseases[entry.Icd10Code] = disease;
                    hasChanges = true;
                }

                var desiredValues = BuildDesiredValues(entry, supportedByCode);
                hasChanges |= ApplyDesiredValues(disease, desiredValues);
            }

            if (!hasChanges)
            {
                _logger.LogInformation("Disease catalog already synchronized. Entries: {Count}", catalog.EntryCount);
                return;
            }

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Synchronized ICD-10 disease catalog. Entries: {Count}", catalog.EntryCount);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Disease catalog sync failed. Application will continue with existing disease data.");
        }
    }

    private static DiseaseDesiredValues BuildDesiredValues(
        Icd10CatalogEntry entry,
        IReadOnlyDictionary<string, AiSupportedDiseaseEntry> supportedByCode)
    {
        if (supportedByCode.TryGetValue(entry.Icd10Code, out var supported))
        {
            return new DiseaseDesiredValues(
                supported.DiseaseName,
                supported.DiseaseNameEn,
                supported.Category,
                supported.Description);
        }

        return new DiseaseDesiredValues(
            entry.DiseaseNameVi,
            entry.DiseaseNameEn,
            entry.MainGroupNameVi ?? entry.ChapterNameVi ?? entry.TypeNameVi,
            entry.Note ?? entry.DiseaseNameVi);
    }

    private static bool ApplyDesiredValues(Disease disease, DiseaseDesiredValues desiredValues)
    {
        var changed = false;

        if (!string.Equals(disease.DiseaseName, desiredValues.DiseaseName, StringComparison.Ordinal))
        {
            disease.DiseaseName = desiredValues.DiseaseName;
            changed = true;
        }

        if (!string.Equals(disease.DiseaseNameEn, desiredValues.DiseaseNameEn, StringComparison.Ordinal))
        {
            disease.DiseaseNameEn = desiredValues.DiseaseNameEn;
            changed = true;
        }

        if (!string.Equals(disease.Category, desiredValues.Category, StringComparison.Ordinal))
        {
            disease.Category = desiredValues.Category;
            changed = true;
        }

        if (!string.Equals(disease.Description, desiredValues.Description, StringComparison.Ordinal))
        {
            disease.Description = desiredValues.Description;
            changed = true;
        }

        return changed;
    }
}

internal sealed record DiseaseDesiredValues(
    string DiseaseName,
    string? DiseaseNameEn,
    string? Category,
    string? Description);

internal sealed class Icd10CatalogFile
{
    [JsonPropertyName("catalog_version")]
    public string CatalogVersion { get; set; } = string.Empty;

    [JsonPropertyName("entry_count")]
    public int EntryCount { get; set; }

    [JsonPropertyName("entries")]
    public List<Icd10CatalogEntry> Entries { get; set; } = new();
}

internal sealed class Icd10CatalogEntry
{
    [JsonPropertyName("icd10_code")]
    public string Icd10Code { get; set; } = string.Empty;

    [JsonPropertyName("disease_name_vi")]
    public string DiseaseNameVi { get; set; } = string.Empty;

    [JsonPropertyName("disease_name_en")]
    public string DiseaseNameEn { get; set; } = string.Empty;

    [JsonPropertyName("chapter_name_vi")]
    public string? ChapterNameVi { get; set; }

    [JsonPropertyName("main_group_name_vi")]
    public string? MainGroupNameVi { get; set; }

    [JsonPropertyName("type_name_vi")]
    public string? TypeNameVi { get; set; }

    [JsonPropertyName("note")]
    public string? Note { get; set; }
}

internal sealed class AiSupportedDiseasesFile
{
    [JsonPropertyName("catalog_version")]
    public string CatalogVersion { get; set; } = string.Empty;

    [JsonPropertyName("diseases")]
    public List<AiSupportedDiseaseEntry> Diseases { get; set; } = new();
}

internal sealed class AiSupportedDiseaseEntry
{
    [JsonPropertyName("icd10_code")]
    public string Icd10Code { get; set; } = string.Empty;

    [JsonPropertyName("disease_name")]
    public string DiseaseName { get; set; } = string.Empty;

    [JsonPropertyName("disease_name_en")]
    public string DiseaseNameEn { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}
