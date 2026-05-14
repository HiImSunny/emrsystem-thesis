using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class SymptomCatalogSyncService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SymptomCatalogSyncService> _logger;

    public SymptomCatalogSyncService(
        ApplicationDbContext context,
        ILogger<SymptomCatalogSyncService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SyncAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var dataRoot = Path.Combine(AppContext.BaseDirectory, "AIData");
            var catalogPath = Path.Combine(dataRoot, "symptom_vocabulary.json");

            if (!File.Exists(catalogPath))
            {
                _logger.LogWarning("Symptom vocabulary file not found in {DataRoot}. Skip symptom sync.", dataRoot);
                return;
            }

            var payload = JsonSerializer.Deserialize<SymptomVocabularyFile>(
                await File.ReadAllTextAsync(catalogPath, cancellationToken));

            if (payload?.Symptoms == null || payload.Symptoms.Count == 0)
            {
                _logger.LogWarning("Unable to parse symptom vocabulary payload. Skip symptom sync.");
                return;
            }

            var existingSymptoms = await _context.Symptoms
                .ToDictionaryAsync(s => s.SymptomCode ?? string.Empty, StringComparer.OrdinalIgnoreCase, cancellationToken);

            var hasChanges = false;

            foreach (var item in payload.Symptoms)
            {
                if (string.IsNullOrWhiteSpace(item.SymptomCode))
                {
                    continue;
                }

                if (!existingSymptoms.TryGetValue(item.SymptomCode, out var symptom))
                {
                    symptom = new Symptom
                    {
                        SymptomCode = item.SymptomCode.Trim().ToUpperInvariant(),
                        SymptomName = item.SymptomName.Trim(),
                        Description = item.Description?.Trim()
                    };
                    _context.Symptoms.Add(symptom);
                    existingSymptoms[item.SymptomCode] = symptom;
                    hasChanges = true;
                    continue;
                }

                if (!string.Equals(symptom.SymptomName, item.SymptomName, StringComparison.Ordinal))
                {
                    symptom.SymptomName = item.SymptomName.Trim();
                    hasChanges = true;
                }

                var normalizedDescription = item.Description?.Trim();
                if (!string.Equals(symptom.Description, normalizedDescription, StringComparison.Ordinal))
                {
                    symptom.Description = normalizedDescription;
                    hasChanges = true;
                }
            }

            if (!hasChanges)
            {
                _logger.LogInformation("Symptom vocabulary already synchronized. Entries: {Count}", payload.Symptoms.Count);
                return;
            }

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Synchronized symptom vocabulary. Entries: {Count}", payload.Symptoms.Count);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Symptom vocabulary sync failed. Application will continue with existing symptom data.");
        }
    }
}

internal sealed class SymptomVocabularyFile
{
    [JsonPropertyName("catalog_version")]
    public string CatalogVersion { get; set; } = string.Empty;

    [JsonPropertyName("symptoms")]
    public List<SymptomVocabularyEntry> Symptoms { get; set; } = new();
}

internal sealed class SymptomVocabularyEntry
{
    [JsonPropertyName("symptom_code")]
    public string SymptomCode { get; set; } = string.Empty;

    [JsonPropertyName("symptom_name")]
    public string SymptomName { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
