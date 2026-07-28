using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EMRSystem.Core.DTOs;
using EMRSystem.Infrastructure.Services;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/icd10-catalog")]
[Authorize(Roles = "Admin")]
public class Icd10CatalogController : ControllerBase
{
    private readonly DiseaseCatalogSyncService _diseaseCatalogSyncService;

    public Icd10CatalogController(DiseaseCatalogSyncService diseaseCatalogSyncService)
    {
        _diseaseCatalogSyncService = diseaseCatalogSyncService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCatalog([FromQuery] string? search = null, [FromQuery] bool? primaryOnly = null, [FromQuery] string? chapter = null)
    {
        var catalogPath = Path.Combine(AppContext.BaseDirectory, "AIData", "icd10_catalog.json");
        if (!System.IO.File.Exists(catalogPath))
        {
            return NotFound(new ApiErrorResponse
            {
                Error = new ErrorDetail
                {
                    Code = "ICD10_CATALOG_NOT_FOUND",
                    Details = "ICD-10 catalog file not found."
                }
            });
        }

        await using var stream = System.IO.File.OpenRead(catalogPath);
        using var document = await JsonDocument.ParseAsync(stream);
        var entries = document.RootElement.GetProperty("entries")
            .EnumerateArray()
            .Select(entry => new Icd10CatalogEntryDto
            {
                Icd10Code = entry.GetProperty("icd10_code").GetString() ?? string.Empty,
                DiseaseNameVi = entry.TryGetProperty("disease_name_vi", out var diseaseNameVi) ? diseaseNameVi.GetString() : null,
                DiseaseNameEn = entry.TryGetProperty("disease_name_en", out var diseaseNameEn) ? diseaseNameEn.GetString() : null,
                ChapterNameVi = entry.TryGetProperty("chapter_name_vi", out var chapterNameVi) ? chapterNameVi.GetString() : null,
                MainGroupNameVi = entry.TryGetProperty("main_group_name_vi", out var mainGroupNameVi) ? mainGroupNameVi.GetString() : null,
                TypeNameVi = entry.TryGetProperty("type_name_vi", out var typeNameVi) ? typeNameVi.GetString() : null,
                Note = entry.TryGetProperty("note", out var note) ? note.GetString() : null,
                IsPrimaryDiagnosisAllowed = entry.TryGetProperty("is_primary_diagnosis_allowed", out var primary) && primary.GetBoolean(),
                Mdc = entry.TryGetProperty("mdc", out var mdc) ? mdc.GetString() : null
            });

        if (!string.IsNullOrWhiteSpace(search))
        {
            entries = entries.Where(entry =>
                entry.Icd10Code.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(entry.DiseaseNameVi) && entry.DiseaseNameVi.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(entry.DiseaseNameEn) && entry.DiseaseNameEn.Contains(search, StringComparison.OrdinalIgnoreCase)));
        }

        if (primaryOnly == true)
        {
            entries = entries.Where(entry => entry.IsPrimaryDiagnosisAllowed);
        }

        if (!string.IsNullOrWhiteSpace(chapter))
        {
            entries = entries.Where(entry =>
                !string.IsNullOrWhiteSpace(entry.ChapterNameVi) &&
                entry.ChapterNameVi.Contains(chapter, StringComparison.OrdinalIgnoreCase));
        }

        var results = entries
            .OrderBy(entry => entry.Icd10Code)
            .Take(300)
            .ToList();

        return Ok(new ApiResponse<IEnumerable<Icd10CatalogEntryDto>>
        {
            Success = true,
            Data = results,
            Message = "ICD-10 catalog retrieved successfully"
        });
    }

    [HttpPost("sync-diseases")]
    public async Task<IActionResult> SyncDiseases()
    {
        await _diseaseCatalogSyncService.SyncAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = "Disease catalog synchronized successfully"
        });
    }
}
