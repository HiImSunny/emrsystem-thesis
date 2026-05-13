using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class PatientService : IPatientService
{
    private readonly ApplicationDbContext _context;
    private readonly IEncryptionService _encryptionService;

    public PatientService(ApplicationDbContext context, IEncryptionService encryptionService)
    {
        _context = context;
        _encryptionService = encryptionService;
    }

    public async Task<(IEnumerable<PatientListDto> Patients, int TotalCount)> GetPatientsAsync(int page, int pageSize, string? search)
    {
        var query = _context.Patients.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.PatientCode.Contains(search) ||
                p.FullName.Contains(search));
        }

        var totalCount = await query.CountAsync();

        var patients = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PatientListDto
            {
                PatientId = p.PatientId,
                PatientCode = p.PatientCode,
                FullName = p.FullName,
                DateOfBirth = p.DateOfBirth,
                Gender = p.Gender,
                Phone = p.Phone,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        foreach (var patient in patients)
        {
            patient.Phone = DecryptNullable(patient.Phone);
        }

        return (patients, totalCount);
    }

    public async Task<PatientDto?> GetPatientByIdAsync(int patientId)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == patientId && p.IsActive);

        return patient == null ? null : MapPatient(patient);
    }

    public async Task<PatientDto> CreatePatientAsync(CreatePatientDto dto)
    {
        var patient = new Patient
        {
            PatientCode = await GeneratePatientCodeAsync(),
            FullName = dto.FullName,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            IdCard = EncryptNullable(dto.IdCard),
            Phone = EncryptNullable(dto.Phone),
            Address = dto.Address,
            MedicalHistory = dto.MedicalHistory,
            Allergies = dto.Allergies,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        return MapPatient(patient);
    }

    public async Task<PatientDto?> UpdatePatientAsync(int patientId, UpdatePatientDto dto)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == patientId && p.IsActive);

        if (patient == null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(dto.FullName))
            patient.FullName = dto.FullName;

        if (dto.DateOfBirth.HasValue)
            patient.DateOfBirth = dto.DateOfBirth.Value;

        if (!string.IsNullOrWhiteSpace(dto.Gender))
            patient.Gender = dto.Gender;

        if (dto.IdCard != null)
            patient.IdCard = EncryptNullable(dto.IdCard);

        if (dto.Phone != null)
            patient.Phone = EncryptNullable(dto.Phone);

        if (dto.Address != null)
            patient.Address = dto.Address;

        if (dto.MedicalHistory != null)
            patient.MedicalHistory = dto.MedicalHistory;

        if (dto.Allergies != null)
            patient.Allergies = dto.Allergies;

        await _context.SaveChangesAsync();
        return MapPatient(patient);
    }

    public async Task<bool> DeletePatientAsync(int patientId)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == patientId && p.IsActive);

        if (patient == null)
        {
            return false;
        }

        patient.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    private PatientDto MapPatient(Patient patient)
    {
        return new PatientDto
        {
            PatientId = patient.PatientId,
            PatientCode = patient.PatientCode,
            FullName = patient.FullName,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender,
            IdCard = DecryptNullable(patient.IdCard),
            Phone = DecryptNullable(patient.Phone),
            Address = patient.Address,
            MedicalHistory = patient.MedicalHistory,
            Allergies = patient.Allergies,
            IsActive = patient.IsActive,
            CreatedAt = patient.CreatedAt
        };
    }

    private async Task<string> GeneratePatientCodeAsync()
    {
        var prefix = $"BN{DateTime.UtcNow.Year}";
        var lastPatient = await _context.Patients
            .Where(p => p.PatientCode.StartsWith(prefix))
            .OrderByDescending(p => p.PatientCode)
            .FirstOrDefaultAsync();

        if (lastPatient == null)
        {
            return $"{prefix}0001";
        }

        var lastNumber = int.Parse(lastPatient.PatientCode[prefix.Length..]);
        return $"{prefix}{(lastNumber + 1):D4}";
    }

    private string? EncryptNullable(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : _encryptionService.Encrypt(value);
    }

    private string? DecryptNullable(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : _encryptionService.Decrypt(value);
    }
}
