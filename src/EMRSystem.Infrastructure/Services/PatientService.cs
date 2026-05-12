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
                p.FullName.Contains(search) ||
                p.Email!.Contains(search));
        }

        var totalCount = await query.CountAsync();

        var patients = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PatientListDto
            {
                PatientId = p.PatientId,
                FullName = p.FullName,
                DateOfBirth = p.DateOfBirth,
                Gender = p.Gender,
                Phone = p.Phone, // Encrypted, will decrypt below
                Email = p.Email,
                BloodType = p.BloodType,
                LastVisit = p.Appointments
                    .OrderByDescending(a => a.AppointmentDate)
                    .Select(a => (DateTime?)a.AppointmentDate)
                    .FirstOrDefault(),
                IsActive = p.IsActive
            })
            .ToListAsync();

        // Decrypt phone numbers
        foreach (var patient in patients)
        {
            patient.Phone = _encryptionService.Decrypt(patient.Phone);
        }

        return (patients, totalCount);
    }

    public async Task<PatientDto?> GetPatientByIdAsync(int patientId)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == patientId && p.IsActive);

        if (patient == null)
            return null;

        return new PatientDto
        {
            PatientId = patient.PatientId,
            FullName = patient.FullName,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender,
            IdCard = _encryptionService.Decrypt(patient.IdCard),
            Phone = _encryptionService.Decrypt(patient.Phone),
            Email = patient.Email,
            Address = patient.Address,
            EmergencyContact = patient.EmergencyContact,
            EmergencyPhone = patient.EmergencyPhone,
            BloodType = patient.BloodType,
            Allergies = patient.Allergies,
            MedicalHistory = patient.MedicalHistory,
            IsActive = patient.IsActive,
            CreatedAt = patient.CreatedAt,
            UpdatedAt = patient.UpdatedAt
        };
    }

    public async Task<PatientDto> CreatePatientAsync(CreatePatientDto dto)
    {
        var patient = new Patient
        {
            FullName = dto.FullName,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            IdCard = _encryptionService.Encrypt(dto.IdCard),
            Phone = _encryptionService.Encrypt(dto.Phone),
            Email = dto.Email,
            Address = dto.Address,
            EmergencyContact = dto.EmergencyContact,
            EmergencyPhone = dto.EmergencyPhone,
            BloodType = dto.BloodType,
            Allergies = dto.Allergies,
            MedicalHistory = dto.MedicalHistory,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        return new PatientDto
        {
            PatientId = patient.PatientId,
            FullName = patient.FullName,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender,
            IdCard = dto.IdCard, // Return plain text
            Phone = dto.Phone, // Return plain text
            Email = patient.Email,
            Address = patient.Address,
            EmergencyContact = patient.EmergencyContact,
            EmergencyPhone = patient.EmergencyPhone,
            BloodType = patient.BloodType,
            Allergies = patient.Allergies,
            MedicalHistory = patient.MedicalHistory,
            IsActive = patient.IsActive,
            CreatedAt = patient.CreatedAt,
            UpdatedAt = patient.UpdatedAt
        };
    }

    public async Task<PatientDto?> UpdatePatientAsync(int patientId, UpdatePatientDto dto)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == patientId && p.IsActive);

        if (patient == null)
            return null;

        if (!string.IsNullOrWhiteSpace(dto.FullName))
            patient.FullName = dto.FullName;

        if (dto.DateOfBirth.HasValue)
            patient.DateOfBirth = dto.DateOfBirth.Value;

        if (!string.IsNullOrWhiteSpace(dto.Gender))
            patient.Gender = dto.Gender;

        if (!string.IsNullOrWhiteSpace(dto.Phone))
            patient.Phone = _encryptionService.Encrypt(dto.Phone);

        if (dto.Email != null)
            patient.Email = dto.Email;

        if (dto.Address != null)
            patient.Address = dto.Address;

        if (dto.EmergencyContact != null)
            patient.EmergencyContact = dto.EmergencyContact;

        if (dto.EmergencyPhone != null)
            patient.EmergencyPhone = dto.EmergencyPhone;

        if (dto.BloodType != null)
            patient.BloodType = dto.BloodType;

        if (dto.Allergies != null)
            patient.Allergies = dto.Allergies;

        if (dto.MedicalHistory != null)
            patient.MedicalHistory = dto.MedicalHistory;

        patient.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new PatientDto
        {
            PatientId = patient.PatientId,
            FullName = patient.FullName,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender,
            IdCard = _encryptionService.Decrypt(patient.IdCard),
            Phone = _encryptionService.Decrypt(patient.Phone),
            Email = patient.Email,
            Address = patient.Address,
            EmergencyContact = patient.EmergencyContact,
            EmergencyPhone = patient.EmergencyPhone,
            BloodType = patient.BloodType,
            Allergies = patient.Allergies,
            MedicalHistory = patient.MedicalHistory,
            IsActive = patient.IsActive,
            CreatedAt = patient.CreatedAt,
            UpdatedAt = patient.UpdatedAt
        };
    }

    public async Task<bool> DeletePatientAsync(int patientId)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientId == patientId && p.IsActive);

        if (patient == null)
            return false;

        patient.IsActive = false;
        patient.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}
