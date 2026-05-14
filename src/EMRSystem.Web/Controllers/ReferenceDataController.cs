using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Infrastructure.Data;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/reference")]
[Authorize(Roles = "Doctor,Receptionist")]
public class ReferenceDataController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ReferenceDataController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("symptoms")]
    public async Task<IActionResult> GetSymptoms([FromQuery] string? search = null, [FromQuery] int pageSize = 20)
    {
        var query = _context.Symptoms.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s =>
                s.SymptomName.Contains(search) ||
                (s.SymptomCode != null && s.SymptomCode.Contains(search)));
        }

        var symptoms = await query
            .OrderBy(s => s.SymptomName)
            .Take(pageSize)
            .Select(s => new SymptomLookupDto
            {
                SymptomId = s.SymptomId,
                SymptomName = s.SymptomName,
                SymptomCode = s.SymptomCode,
                Description = s.Description
            })
            .ToListAsync();

        return Ok(new ApiResponse<IEnumerable<SymptomLookupDto>>
        {
            Success = true,
            Data = symptoms
        });
    }

    [HttpGet("diseases")]
    public async Task<IActionResult> GetDiseases([FromQuery] string? search = null, [FromQuery] int pageSize = 20)
    {
        var query = _context.Diseases.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(d =>
                d.DiseaseName.Contains(search) ||
                d.Icd10Code.Contains(search));
        }

        var diseases = await query
            .OrderBy(d => d.DiseaseName)
            .Take(pageSize)
            .Select(d => new DiseaseLookupDto
            {
                DiseaseId = d.DiseaseId,
                DiseaseName = d.DiseaseName,
                Icd10Code = d.Icd10Code,
                Category = d.Category
            })
            .ToListAsync();

        return Ok(new ApiResponse<IEnumerable<DiseaseLookupDto>>
        {
            Success = true,
            Data = diseases
        });
    }

    [HttpGet("medicines")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> GetMedicines([FromQuery] string? search = null, [FromQuery] int pageSize = 20)
    {
        var query = _context.Medicines.Where(m => m.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(m =>
                m.MedicineName.Contains(search) ||
                m.MedicineCode.Contains(search) ||
                (m.ActiveIngredient != null && m.ActiveIngredient.Contains(search)));
        }

        var medicines = await query
            .OrderBy(m => m.MedicineName)
            .Take(pageSize)
            .Select(m => new MedicineLookupDto
            {
                MedicineId = m.MedicineId,
                MedicineCode = m.MedicineCode,
                MedicineName = m.MedicineName,
                Unit = m.Unit,
                ActiveIngredient = m.ActiveIngredient,
                Strength = m.Strength,
                DosageForm = m.DosageForm
            })
            .ToListAsync();

        return Ok(new ApiResponse<IEnumerable<MedicineLookupDto>>
        {
            Success = true,
            Data = medicines
        });
    }
}
