using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Configuration;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly ApplicationDbContext _context;
    private readonly SystemSettingsStore _systemSettingsStore;

    public PrescriptionService(
        ApplicationDbContext context,
        SystemSettingsStore systemSettingsStore)
    {
        _context = context;
        _systemSettingsStore = systemSettingsStore;
    }

    public async Task<PrescriptionDto> CreatePrescriptionAsync(CreatePrescriptionDto dto, int requesterUserId, string requesterRole)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var record = await _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.Disease)
            .Include(r => r.AISuggestion)
            .Include(r => r.Prescription)
            .FirstOrDefaultAsync(r => r.RecordId == dto.RecordId);

        if (record == null)
        {
            throw new InvalidOperationException("Medical record not found");
        }

        if (IsDoctorRole(requesterRole) && scopedDoctorId != record.DoctorId)
        {
            throw new UnauthorizedAccessException("Doctors can only create prescriptions for their own medical records");
        }

        if (record.Prescription != null)
        {
            throw new InvalidOperationException("Medical record already has a prescription");
        }

        if (dto.DoctorId != record.DoctorId)
        {
            throw new InvalidOperationException("Prescription doctor must match the medical record doctor");
        }

        if (dto.Details.Count == 0)
        {
            throw new InvalidOperationException("Prescription must contain at least one medicine");
        }

        var medicines = await _context.Medicines
            .Where(m => dto.Details.Select(d => d.MedicineId).Contains(m.MedicineId))
            .ToDictionaryAsync(m => m.MedicineId);

        if (medicines.Count != dto.Details.Select(d => d.MedicineId).Distinct().Count())
        {
            throw new InvalidOperationException("One or more medicines were not found");
        }

        var createdAt = DateTime.UtcNow;
        var prescription = new Prescription
        {
            PrescriptionCode = await GeneratePrescriptionCodeAsync(),
            RecordId = dto.RecordId,
            DoctorId = record.DoctorId,
            Notes = dto.Notes,
            CreatedAt = createdAt
        };

        _context.Prescriptions.Add(prescription);
        await _context.SaveChangesAsync();

        foreach (var detail in dto.Details)
        {
            var medicine = medicines[detail.MedicineId];
            _context.PrescriptionDetails.Add(new PrescriptionDetail
            {
                PrescriptionId = prescription.PrescriptionId,
                MedicineId = detail.MedicineId,
                Dosage = detail.Dosage,
                Frequency = detail.Frequency,
                Duration = detail.Duration.ToString(),
                Note = detail.Instructions
            });
        }

        await _context.SaveChangesAsync();

        return (await GetPrescriptionByIdAsync(prescription.PrescriptionId, requesterUserId, requesterRole))!;
    }

    public async Task<(IEnumerable<PrescriptionListDto> Prescriptions, int TotalCount)> GetPrescriptionsAsync(int page, int pageSize, string? search = null, DateTime? dateFrom = null, DateTime? dateTo = null, int? requesterUserId = null, string? requesterRole = null)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var query = _context.Prescriptions
            .Include(p => p.Doctor)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Patient)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Disease)
            .AsQueryable();

        if (IsDoctorRole(requesterRole))
        {
            if (!scopedDoctorId.HasValue)
            {
                return (Enumerable.Empty<PrescriptionListDto>(), 0);
            }

            query = query.Where(p => p.DoctorId == scopedDoctorId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.PrescriptionCode.Contains(search) ||
                p.MedicalRecord.Patient.FullName.Contains(search) ||
                p.Doctor.User != null && p.Doctor.User.FullName.Contains(search));
        }

        if (dateFrom.HasValue)
        {
            query = query.Where(p => p.CreatedAt >= dateFrom.Value);
        }

        if (dateTo.HasValue)
        {
            query = query.Where(p => p.CreatedAt <= dateTo.Value);
        }

        var totalCount = await query.CountAsync();
        var prescriptions = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PrescriptionListDto
            {
                PrescriptionId = p.PrescriptionId,
                PrescriptionCode = p.PrescriptionCode,
                DoctorName = p.Doctor.User != null ? p.Doctor.User.FullName : string.Empty,
                PatientName = p.MedicalRecord.Patient.FullName,
                Diagnosis = p.MedicalRecord.Disease != null ? p.MedicalRecord.Disease.DiseaseName : p.MedicalRecord.DiagnosisText,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return (prescriptions, totalCount);
    }

    public async Task<PrescriptionDto?> GetPrescriptionByIdAsync(int prescriptionId, int? requesterUserId = null, string? requesterRole = null)
    {
        var scopedQuery = await ApplyPrescriptionAccessScope(LoadPrescriptionQuery(), requesterUserId, requesterRole);
        var prescription = await scopedQuery
            .FirstOrDefaultAsync(p => p.PrescriptionId == prescriptionId);

        return prescription == null ? null : MapToPrescriptionDto(prescription);
    }

    public async Task<PrescriptionDto?> GetPrescriptionByRecordIdAsync(int recordId, int? requesterUserId = null, string? requesterRole = null)
    {
        var scopedQuery = await ApplyPrescriptionAccessScope(LoadPrescriptionQuery(), requesterUserId, requesterRole);
        var prescription = await scopedQuery
            .FirstOrDefaultAsync(p => p.RecordId == recordId);

        return prescription == null ? null : MapToPrescriptionDto(prescription);
    }

    public async Task<PrescriptionPrintDto?> GetPrescriptionForPrintAsync(int prescriptionId, int? requesterUserId = null, string? requesterRole = null)
    {
        var scopedQuery = await ApplyPrescriptionAccessScope(LoadPrescriptionQuery(), requesterUserId, requesterRole);
        var prescription = await scopedQuery
            .FirstOrDefaultAsync(p => p.PrescriptionId == prescriptionId);

        if (prescription == null)
        {
            return null;
        }

        var patient = prescription.MedicalRecord.Patient;
        var age = DateTime.Today.Year - patient.DateOfBirth.Year;
        if (patient.DateOfBirth.Date > DateTime.Today.AddYears(-age))
        {
            age--;
        }

        return new PrescriptionPrintDto
        {
            PrescriptionCode = prescription.PrescriptionCode,
            CreatedAt = prescription.CreatedAt,
            DoctorName = prescription.Doctor.User != null ? prescription.Doctor.User.FullName : string.Empty,
            DoctorLicenseNumber = prescription.Doctor.LicenseNumber,
            PatientName = patient.FullName,
            PatientGender = patient.Gender,
            PatientAge = age,
            Diagnosis = prescription.MedicalRecord.Disease?.DiseaseName ?? prescription.MedicalRecord.DiagnosisText,
            AiSuggestedDiagnosis = prescription.MedicalRecord.AISuggestion?.SuggestedDiagnosis,
            Notes = prescription.Notes,
            Details = prescription.PrescriptionDetails.Select(MapToPrescriptionDetailDto).ToList()
        };
    }

    private IQueryable<Prescription> LoadPrescriptionQuery()
    {
        return _context.Prescriptions
            .Include(p => p.Doctor)
                .ThenInclude(d => d.User)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Patient)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Disease)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.AISuggestion)
            .Include(p => p.PrescriptionDetails)
                .ThenInclude(pd => pd.Medicine);
    }

    private async Task<string> GeneratePrescriptionCodeAsync()
    {
        var today = DateTime.UtcNow;
        var prefix = $"RX{today:yyyyMMdd}";

        var lastPrescription = await _context.Prescriptions
            .Where(p => p.PrescriptionCode.StartsWith(prefix))
            .OrderByDescending(p => p.PrescriptionCode)
            .FirstOrDefaultAsync();

        if (lastPrescription == null)
        {
            return $"{prefix}001";
        }

        var lastNumber = int.Parse(lastPrescription.PrescriptionCode[prefix.Length..]);
        return $"{prefix}{lastNumber + 1:D3}";
    }

    private static PrescriptionDto MapToPrescriptionDto(Prescription prescription)
    {
        return new PrescriptionDto
        {
            PrescriptionId = prescription.PrescriptionId,
            PrescriptionCode = prescription.PrescriptionCode,
            RecordId = prescription.RecordId,
            RecordCode = prescription.MedicalRecord.RecordCode,
            DoctorId = prescription.DoctorId,
            DoctorName = prescription.Doctor.User != null ? prescription.Doctor.User.FullName : string.Empty,
            PatientName = prescription.MedicalRecord.Patient.FullName,
            Diagnosis = prescription.MedicalRecord.Disease?.DiseaseName ?? prescription.MedicalRecord.DiagnosisText,
            AiSuggestedDiagnosis = prescription.MedicalRecord.AISuggestion?.SuggestedDiagnosis,
            Notes = prescription.Notes,
            CreatedAt = prescription.CreatedAt,
            Details = prescription.PrescriptionDetails
                .Select(MapToPrescriptionDetailDto)
                .ToList()
        };
    }

    private static PrescriptionDetailDto MapToPrescriptionDetailDto(PrescriptionDetail detail)
    {
        return new PrescriptionDetailDto
        {
            DetailId = detail.DetailId,
            MedicineId = detail.MedicineId,
            MedicineName = detail.Medicine.MedicineName,
            ActiveIngredient = detail.Medicine.ActiveIngredient,
            Unit = detail.Medicine.Unit,
            Dosage = detail.Dosage,
            Frequency = detail.Frequency,
            Duration = int.TryParse(detail.Duration, out var duration) ? duration : 0,
            Instructions = detail.Note
        };
    }

    private async Task<IQueryable<Prescription>> ApplyPrescriptionAccessScope(IQueryable<Prescription> query, int? requesterUserId, string? requesterRole)
    {
        if (!IsDoctorRole(requesterRole))
        {
            return query;
        }

        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        if (!scopedDoctorId.HasValue)
        {
            return query.Where(_ => false);
        }

        return query.Where(p => p.DoctorId == scopedDoctorId.Value);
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
