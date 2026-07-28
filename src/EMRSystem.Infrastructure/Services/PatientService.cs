using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class PatientService : IPatientService
{
    private readonly ApplicationDbContext _context;
    private readonly IEncryptionService _encryptionService;
    private readonly ILogger<PatientService> _logger;

    public PatientService(ApplicationDbContext context, IEncryptionService encryptionService, ILogger<PatientService> logger)
    {
        _context = context;
        _encryptionService = encryptionService;
        _logger = logger;
    }

    public async Task<(IEnumerable<PatientListDto> Patients, int TotalCount)> GetPatientsAsync(int page, int pageSize, string? search = null, string? gender = null, bool? isActive = null, DateTime? dateFrom = null, DateTime? dateTo = null, int? requesterUserId = null, string? requesterRole = null)
    {
        var query = _context.Patients.AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }
        else
        {
            query = query.Where(p => p.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(gender))
        {
            query = query.Where(p => p.Gender == gender);
        }

        if (dateFrom.HasValue)
        {
            query = query.Where(p => p.CreatedAt >= dateFrom.Value);
        }

        if (dateTo.HasValue)
        {
            query = query.Where(p => p.CreatedAt <= dateTo.Value);
        }
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        _logger.LogInformation("GetPatientsAsync: role={Role}, requesterUserId={RequesterUserId}, scopedDoctorId={ScopedDoctorId}, search={Search}, page={Page}, pageSize={PageSize}",
            requesterRole, requesterUserId, scopedDoctorId, search, page, pageSize);

        if (IsDoctorRole(requesterRole))
        {
            if (!scopedDoctorId.HasValue)
            {
                return (Enumerable.Empty<PatientListDto>(), 0);
            }

            query = query.Where(p =>
                p.Appointments.Any(a => a.DoctorId == scopedDoctorId.Value) ||
                p.MedicalRecords.Any(r => r.DoctorId == scopedDoctorId.Value));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();
            var digitSearch = new string(normalizedSearch.Where(char.IsDigit).ToArray());
            var hydrated = await query
                .OrderByDescending(p => p.CreatedAt)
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

            foreach (var patient in hydrated)
            {
                patient.Phone = DecryptNullable(patient.Phone);
            }

            var filtered = hydrated
                .Where(p =>
                    p.PatientCode.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                    p.FullName.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrWhiteSpace(digitSearch) && (p.Phone?.Contains(digitSearch, StringComparison.OrdinalIgnoreCase) ?? false)))
                .ToList();

            var filteredCount = filtered.Count;
            var filteredPatients = filtered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            _logger.LogInformation("GetPatientsAsync search result: filteredCount={FilteredCount}, returnedCount={ReturnedCount}",
                filteredCount, filteredPatients.Count);

            return (filteredPatients, filteredCount);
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

        _logger.LogInformation("GetPatientsAsync result: totalCount={TotalCount}, returnedCount={ReturnedCount}",
            totalCount, patients.Count);

        return (patients, totalCount);
    }

    public async Task<PatientDto?> GetPatientByIdAsync(int patientId, int? requesterUserId = null, string? requesterRole = null)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        _logger.LogInformation("GetPatientByIdAsync: patientId={PatientId}, role={Role}, requesterUserId={RequesterUserId}, scopedDoctorId={ScopedDoctorId}",
            patientId, requesterRole, requesterUserId, scopedDoctorId);

        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == patientId
                && p.IsActive
                && (!IsDoctorRole(requesterRole)
                    || (scopedDoctorId.HasValue && (
                        p.Appointments.Any(a => a.DoctorId == scopedDoctorId.Value) ||
                        p.MedicalRecords.Any(r => r.DoctorId == scopedDoctorId.Value)))));

        _logger.LogInformation("GetPatientByIdAsync result: patientId={PatientId}, found={Found}",
            patientId, patient != null);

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

    public async Task<PatientDto?> UpdatePatientAsync(int patientId, UpdatePatientDto dto, int? requesterUserId = null, string? requesterRole = null)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);

        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == patientId
                && p.IsActive
                && (!IsDoctorRole(requesterRole)
                    || (scopedDoctorId.HasValue && (
                        p.Appointments.Any(a => a.DoctorId == scopedDoctorId.Value) ||
                        p.MedicalRecords.Any(r => r.DoctorId == scopedDoctorId.Value)))));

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

    private async Task<int?> ResolveScopedDoctorIdAsync(int? requesterUserId, string? requesterRole)
    {
        if (!IsDoctorRole(requesterRole) || !requesterUserId.HasValue)
        {
            return null;
        }

        return await _context.Doctors
            .Where(d => d.UserId == requesterUserId.Value && d.IsActive)
            .Select(d => (int?)d.DoctorId)
            .FirstOrDefaultAsync();
    }

    private static bool IsDoctorRole(string? requesterRole)
    {
        return string.Equals(requesterRole, "Doctor", StringComparison.OrdinalIgnoreCase);
    }
}
