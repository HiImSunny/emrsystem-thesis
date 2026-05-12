using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly ApplicationDbContext _context;

    public PrescriptionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PrescriptionDto> CreatePrescriptionAsync(CreatePrescriptionDto dto)
    {
        var record = await _context.MedicalRecords
            .Include(r => r.Patient)
            .Include(r => r.Doctor)
            .Include(r => r.Prescription)
            .FirstOrDefaultAsync(r => r.RecordId == dto.RecordId);

        if (record == null)
        {
            throw new InvalidOperationException("Medical record not found");
        }

        if (record.Prescription != null)
        {
            throw new InvalidOperationException("Medical record already has a prescription");
        }

        var prescription = new Prescription
        {
            PrescriptionCode = await GeneratePrescriptionCodeAsync(),
            RecordId = dto.RecordId,
            DoctorId = dto.DoctorId,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.Prescriptions.Add(prescription);
        await _context.SaveChangesAsync();

        foreach (var detail in dto.Details)
        {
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

        return (await GetPrescriptionByIdAsync(prescription.PrescriptionId))!;
    }

    public async Task<(IEnumerable<PrescriptionListDto> Prescriptions, int TotalCount)> GetPrescriptionsAsync(int page, int pageSize, string? search = null)
    {
        var query = _context.Prescriptions
            .Include(p => p.Doctor)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Patient)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Disease)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.PrescriptionCode.Contains(search) ||
                p.MedicalRecord.Patient.FullName.Contains(search) ||
                p.Doctor.FullName.Contains(search));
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
                DoctorName = p.Doctor.FullName,
                PatientName = p.MedicalRecord.Patient.FullName,
                Diagnosis = p.MedicalRecord.Disease != null ? p.MedicalRecord.Disease.DiseaseName : p.MedicalRecord.DiagnosisText,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return (prescriptions, totalCount);
    }

    public async Task<PrescriptionDto?> GetPrescriptionByIdAsync(int prescriptionId)
    {
        var prescription = await LoadPrescriptionQuery()
            .FirstOrDefaultAsync(p => p.PrescriptionId == prescriptionId);

        return prescription == null ? null : MapToPrescriptionDto(prescription);
    }

    public async Task<PrescriptionDto?> GetPrescriptionByRecordIdAsync(int recordId)
    {
        var prescription = await LoadPrescriptionQuery()
            .FirstOrDefaultAsync(p => p.RecordId == recordId);

        return prescription == null ? null : MapToPrescriptionDto(prescription);
    }

    public async Task<PrescriptionPrintDto?> GetPrescriptionForPrintAsync(int prescriptionId)
    {
        var prescription = await LoadPrescriptionQuery()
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
            DoctorName = prescription.Doctor.FullName,
            PatientName = patient.FullName,
            PatientGender = patient.Gender,
            PatientAge = age,
            Diagnosis = prescription.MedicalRecord.Disease?.DiseaseName ?? prescription.MedicalRecord.DiagnosisText,
            Notes = prescription.Notes,
            Details = prescription.PrescriptionDetails.Select(MapToPrescriptionDetailDto).ToList()
        };
    }

    private IQueryable<Prescription> LoadPrescriptionQuery()
    {
        return _context.Prescriptions
            .Include(p => p.Doctor)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Patient)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Disease)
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
            DoctorName = prescription.Doctor.FullName,
            PatientName = prescription.MedicalRecord.Patient.FullName,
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
            Unit = detail.Medicine.Unit,
            Quantity = int.TryParse(detail.Duration, out var quantity) ? quantity : 0,
            Dosage = detail.Dosage,
            Frequency = detail.Frequency,
            Duration = int.TryParse(detail.Duration, out var duration) ? duration : 0,
            Instructions = detail.Note
        };
    }
}
