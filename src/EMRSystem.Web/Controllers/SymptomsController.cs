using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class SymptomsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SymptomsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetSymptoms([FromQuery] string? search = null)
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
            .Select(s => new SymptomAdminDto
            {
                SymptomId = s.SymptomId,
                SymptomName = s.SymptomName,
                SymptomCode = s.SymptomCode,
                Description = s.Description,
                IsSystemSeed = s.SymptomCode != null && s.SymptomCode.StartsWith("SYM")
            })
            .ToListAsync();

        return Ok(new ApiResponse<IEnumerable<SymptomAdminDto>>
        {
            Success = true,
            Data = symptoms,
            Message = "Symptoms retrieved successfully"
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSymptom(int id)
    {
        var symptom = await _context.Symptoms
            .Where(s => s.SymptomId == id)
            .Select(s => new SymptomAdminDto
            {
                SymptomId = s.SymptomId,
                SymptomName = s.SymptomName,
                SymptomCode = s.SymptomCode,
                Description = s.Description,
                IsSystemSeed = s.SymptomCode != null && s.SymptomCode.StartsWith("SYM")
            })
            .FirstOrDefaultAsync();

        if (symptom == null)
        {
            return NotFound(BuildError("SYMPTOM_NOT_FOUND", "Symptom not found"));
        }

        return Ok(new ApiResponse<SymptomAdminDto>
        {
            Success = true,
            Data = symptom,
            Message = "Symptom retrieved successfully"
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateSymptom([FromBody] CreateSymptomAdminDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.SymptomName))
        {
            return BadRequest(BuildError("INVALID_REQUEST", "Symptom name is required."));
        }

        var normalizedName = dto.SymptomName.Trim();
        var normalizedCode = string.IsNullOrWhiteSpace(dto.SymptomCode) ? null : dto.SymptomCode.Trim().ToUpperInvariant();

        if (await _context.Symptoms.AnyAsync(s => s.SymptomName == normalizedName))
        {
            return BadRequest(BuildError("DUPLICATE_SYMPTOM", "Symptom name already exists."));
        }

        if (normalizedCode != null && await _context.Symptoms.AnyAsync(s => s.SymptomCode == normalizedCode))
        {
            return BadRequest(BuildError("DUPLICATE_SYMPTOM_CODE", "Symptom code already exists."));
        }

        var symptom = new Symptom
        {
            SymptomName = normalizedName,
            SymptomCode = normalizedCode,
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
        };

        _context.Symptoms.Add(symptom);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSymptom), new { id = symptom.SymptomId }, new ApiResponse<SymptomAdminDto>
        {
            Success = true,
            Data = new SymptomAdminDto
            {
                SymptomId = symptom.SymptomId,
                SymptomName = symptom.SymptomName,
                SymptomCode = symptom.SymptomCode,
                Description = symptom.Description,
                IsSystemSeed = false
            },
            Message = "Symptom created successfully"
        });
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateSymptom(int id, [FromBody] UpdateSymptomAdminDto dto)
    {
        var symptom = await _context.Symptoms.FirstOrDefaultAsync(s => s.SymptomId == id);
        if (symptom == null)
        {
            return NotFound(BuildError("SYMPTOM_NOT_FOUND", "Symptom not found"));
        }

        if (string.IsNullOrWhiteSpace(dto.SymptomName))
        {
            return BadRequest(BuildError("INVALID_REQUEST", "Symptom name is required."));
        }

        var normalizedName = dto.SymptomName.Trim();
        var normalizedCode = string.IsNullOrWhiteSpace(dto.SymptomCode) ? null : dto.SymptomCode.Trim().ToUpperInvariant();

        if (await _context.Symptoms.AnyAsync(s => s.SymptomId != id && s.SymptomName == normalizedName))
        {
            return BadRequest(BuildError("DUPLICATE_SYMPTOM", "Symptom name already exists."));
        }

        if (normalizedCode != null && await _context.Symptoms.AnyAsync(s => s.SymptomId != id && s.SymptomCode == normalizedCode))
        {
            return BadRequest(BuildError("DUPLICATE_SYMPTOM_CODE", "Symptom code already exists."));
        }

        symptom.SymptomName = normalizedName;
        symptom.SymptomCode = normalizedCode;
        symptom.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        await _context.SaveChangesAsync();

        return Ok(new ApiResponse<SymptomAdminDto>
        {
            Success = true,
            Data = new SymptomAdminDto
            {
                SymptomId = symptom.SymptomId,
                SymptomName = symptom.SymptomName,
                SymptomCode = symptom.SymptomCode,
                Description = symptom.Description,
                IsSystemSeed = symptom.SymptomCode != null && symptom.SymptomCode.StartsWith("SYM")
            },
            Message = "Symptom updated successfully"
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSymptom(int id)
    {
        var symptom = await _context.Symptoms.FirstOrDefaultAsync(s => s.SymptomId == id);
        if (symptom == null)
        {
            return NotFound(BuildError("SYMPTOM_NOT_FOUND", "Symptom not found"));
        }

        var isInUse = await _context.RecordSymptoms.AnyAsync(rs => rs.SymptomId == id);
        if (isInUse)
        {
            return BadRequest(BuildError("SYMPTOM_IN_USE", "Symptom is already used in medical records and cannot be deleted."));
        }

        _context.Symptoms.Remove(symptom);
        await _context.SaveChangesAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = "Symptom deleted successfully"
        });
    }

    private static ApiErrorResponse BuildError(string code, string details)
    {
        return new ApiErrorResponse
        {
            Error = new ErrorDetail
            {
                Code = code,
                Details = details
            }
        };
    }
}
