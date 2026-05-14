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
public class MedicinesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MedicinesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetMedicines([FromQuery] string? search = null)
    {
        var query = _context.Medicines.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(m =>
                m.MedicineName.Contains(search) ||
                m.MedicineCode.Contains(search) ||
                (m.ActiveIngredient != null && m.ActiveIngredient.Contains(search)));
        }

        var medicines = await query
            .OrderBy(m => m.MedicineName)
            .Select(m => new MedicineAdminDto
            {
                MedicineId = m.MedicineId,
                MedicineCode = m.MedicineCode,
                MedicineName = m.MedicineName,
                ActiveIngredient = m.ActiveIngredient,
                Strength = m.Strength,
                DosageForm = m.DosageForm,
                Unit = m.Unit,
                Manufacturer = m.Manufacturer,
                IsActive = m.IsActive
            })
            .ToListAsync();

        return Ok(new ApiResponse<IEnumerable<MedicineAdminDto>>
        {
            Success = true,
            Data = medicines,
            Message = "Medicines retrieved successfully"
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMedicine(int id)
    {
        var medicine = await _context.Medicines
            .Where(m => m.MedicineId == id)
            .Select(m => new MedicineAdminDto
            {
                MedicineId = m.MedicineId,
                MedicineCode = m.MedicineCode,
                MedicineName = m.MedicineName,
                ActiveIngredient = m.ActiveIngredient,
                Strength = m.Strength,
                DosageForm = m.DosageForm,
                Unit = m.Unit,
                Manufacturer = m.Manufacturer,
                IsActive = m.IsActive
            })
            .FirstOrDefaultAsync();

        if (medicine == null)
        {
            return NotFound(BuildError("MEDICINE_NOT_FOUND", "Medicine not found"));
        }

        return Ok(new ApiResponse<MedicineAdminDto>
        {
            Success = true,
            Data = medicine,
            Message = "Medicine retrieved successfully"
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateMedicine([FromBody] CreateMedicineAdminDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.MedicineCode) ||
            string.IsNullOrWhiteSpace(dto.MedicineName) ||
            string.IsNullOrWhiteSpace(dto.Unit))
        {
            return BadRequest(BuildError("INVALID_REQUEST", "Medicine code, name and unit are required."));
        }

        var code = dto.MedicineCode.Trim().ToUpperInvariant();
        var name = dto.MedicineName.Trim();

        if (await _context.Medicines.AnyAsync(m => m.MedicineCode == code))
        {
            return BadRequest(BuildError("DUPLICATE_MEDICINE_CODE", "Medicine code already exists."));
        }

        if (await _context.Medicines.AnyAsync(m => m.MedicineName == name))
        {
            return BadRequest(BuildError("DUPLICATE_MEDICINE", "Medicine name already exists."));
        }

        var medicine = new Medicine
        {
            MedicineCode = code,
            MedicineName = name,
            ActiveIngredient = string.IsNullOrWhiteSpace(dto.ActiveIngredient) ? null : dto.ActiveIngredient.Trim(),
            Strength = string.IsNullOrWhiteSpace(dto.Strength) ? null : dto.Strength.Trim(),
            DosageForm = string.IsNullOrWhiteSpace(dto.DosageForm) ? null : dto.DosageForm.Trim(),
            Unit = dto.Unit.Trim(),
            Manufacturer = string.IsNullOrWhiteSpace(dto.Manufacturer) ? null : dto.Manufacturer.Trim(),
            IsActive = dto.IsActive
        };

        _context.Medicines.Add(medicine);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMedicine), new { id = medicine.MedicineId }, new ApiResponse<MedicineAdminDto>
        {
            Success = true,
            Data = MapMedicine(medicine),
            Message = "Medicine created successfully"
        });
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateMedicine(int id, [FromBody] UpdateMedicineAdminDto dto)
    {
        var medicine = await _context.Medicines.FirstOrDefaultAsync(m => m.MedicineId == id);
        if (medicine == null)
        {
            return NotFound(BuildError("MEDICINE_NOT_FOUND", "Medicine not found"));
        }

        if (string.IsNullOrWhiteSpace(dto.MedicineCode) ||
            string.IsNullOrWhiteSpace(dto.MedicineName) ||
            string.IsNullOrWhiteSpace(dto.Unit))
        {
            return BadRequest(BuildError("INVALID_REQUEST", "Medicine code, name and unit are required."));
        }

        var code = dto.MedicineCode.Trim().ToUpperInvariant();
        var name = dto.MedicineName.Trim();

        if (await _context.Medicines.AnyAsync(m => m.MedicineId != id && m.MedicineCode == code))
        {
            return BadRequest(BuildError("DUPLICATE_MEDICINE_CODE", "Medicine code already exists."));
        }

        if (await _context.Medicines.AnyAsync(m => m.MedicineId != id && m.MedicineName == name))
        {
            return BadRequest(BuildError("DUPLICATE_MEDICINE", "Medicine name already exists."));
        }

        medicine.MedicineCode = code;
        medicine.MedicineName = name;
        medicine.ActiveIngredient = string.IsNullOrWhiteSpace(dto.ActiveIngredient) ? null : dto.ActiveIngredient.Trim();
        medicine.Strength = string.IsNullOrWhiteSpace(dto.Strength) ? null : dto.Strength.Trim();
        medicine.DosageForm = string.IsNullOrWhiteSpace(dto.DosageForm) ? null : dto.DosageForm.Trim();
        medicine.Unit = dto.Unit.Trim();
        medicine.Manufacturer = string.IsNullOrWhiteSpace(dto.Manufacturer) ? null : dto.Manufacturer.Trim();
        medicine.IsActive = dto.IsActive;
        await _context.SaveChangesAsync();

        return Ok(new ApiResponse<MedicineAdminDto>
        {
            Success = true,
            Data = MapMedicine(medicine),
            Message = "Medicine updated successfully"
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMedicine(int id)
    {
        var medicine = await _context.Medicines.FirstOrDefaultAsync(m => m.MedicineId == id);
        if (medicine == null)
        {
            return NotFound(BuildError("MEDICINE_NOT_FOUND", "Medicine not found"));
        }

        var isInUse = await _context.PrescriptionDetails.AnyAsync(pd => pd.MedicineId == id);
        if (isInUse)
        {
            return BadRequest(BuildError("MEDICINE_IN_USE", "Medicine is already used in prescriptions and cannot be deleted."));
        }

        _context.Medicines.Remove(medicine);
        await _context.SaveChangesAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Data = null,
            Message = "Medicine deleted successfully"
        });
    }

    private static MedicineAdminDto MapMedicine(Medicine medicine)
    {
        return new MedicineAdminDto
        {
            MedicineId = medicine.MedicineId,
            MedicineCode = medicine.MedicineCode,
            MedicineName = medicine.MedicineName,
            ActiveIngredient = medicine.ActiveIngredient,
            Strength = medicine.Strength,
            DosageForm = medicine.DosageForm,
            Unit = medicine.Unit,
            Manufacturer = medicine.Manufacturer,
            IsActive = medicine.IsActive
        };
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
