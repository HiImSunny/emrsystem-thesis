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
        // Verify medical record exists
        var record = await _context.MedicalRecords
            .Include(r => r.Doctor)
            .FirstOrDefaultAsync(r => r.RecordId == dto.RecordId);

        if (record == null)
        {
            throw new InvalidOperationException("Medical record not found");
        }

        // Generate prescription code
        var prescriptionCode = await GeneratePrescriptionCodeAsync();

        var prescription = new Prescription
        {
            PrescriptionCode = prescriptionCode,
            RecordId = dto.RecordId,
            DoctorId = dto.DoctorId,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.Prescriptions.Add(prescription);
        await _context.SaveChangesAsync();

        // Add prescription details
        foreach (var detail in dto.Details)
        {
            var prescriptionDetail = new PrescriptionDetail
            {
                PrescriptionId = prescription.PrescriptionId,
                MedicineId = detail.MedicineId,
                Dosage = detail.Dosage,
                Frequency = detail.Frequency,
                Duration = detail.Duration.ToString(),
                Note = detail.Instructions
            };

            _context.PrescriptionDetails.Add(prescriptionDetail);
        }

        await _context.SaveChangesAsync();

        // Load relationships
        await _context.Entry(prescription)
            .Reference(p => p.Doctor)
            .LoadAsync();

        await _context.Entry(prescription)
            .Collection(p => p.PrescriptionDetails)
            .Query()
            .Include(pd => pd.Medicine)
            .LoadAsync();

        return MapToPrescriptionDto(prescription);
    }

    public async Task<PrescriptionDto?> GetPrescriptionByIdAsync(int prescriptionId)
    {
        var prescription = await _context.Prescriptions
            .Include(p => p.Doctor)
            .Include(p => p.PrescriptionDetails)
                .ThenInclude(pd => pd.Medicine)
            .FirstOrDefaultAsync(p => p.PrescriptionId == prescriptionId);

        if (prescription == null) return null;

        return MapToPrescriptionDto(prescription);
    }

    public async Task<PrescriptionPrintDto?> GetPrescriptionForPrintAsync(int prescriptionId)
    {
        var prescription = await _context.Prescriptions
            .Include(p => p.Doctor)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Patient)
            .Include(p => p.MedicalRecord)
                .ThenInclude(r => r.Disease)
            .Include(p => p.PrescriptionDetails)
                .ThenInclude(pd => pd.Medicine)
            .FirstOrDefaultAsync(p => p.PrescriptionId == prescriptionId);

        if (prescription == null) return null;

        var patient = prescription.MedicalRecord.Patient;
        var age = DateTime.UtcNow.Year - patient.DateOfBirth.Year;

        return new PrescriptionPrintDto
        {
            PrescriptionCode = prescription.PrescriptionCode,
            CreatedAt = prescription.CreatedAt,
            DoctorName = prescription.Doctor.FullName,
            PatientName = patient.FullName,
            PatientGender = patient.Gender,
            PatientAge = age,
            Diagnosis = prescription.MedicalRecord.Disease?.DiseaseName,
            Notes = prescription.Notes,
            Details = prescription.PrescriptionDetails.Select(pd => new PrescriptionDetailDto
            {
                DetailId = pd.DetailId,
                MedicineId = pd.MedicineId,
                MedicineName = pd.Medicine.MedicineName,
                Unit = pd.Medicine.Unit,
                Quantity = int.TryParse(pd.Duration, out var qty) ? qty : 0,
                Dosage = pd.Dosage,
                Frequency = pd.Frequency,
                Duration = int.TryParse(pd.Duration, out var dur) ? dur : 0,
                Instructions = pd.Note
            }).ToList()
        };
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

        var lastNumber = int.Parse(lastPrescription.PrescriptionCode.Substring(prefix.Length));
        var newNumber = lastNumber + 1;

        return $"{prefix}{newNumber:D3}";
    }

    private static PrescriptionDto MapToPrescriptionDto(Prescription prescription)
    {
        return new PrescriptionDto
        {
            PrescriptionId = prescription.PrescriptionId,
            PrescriptionCode = prescription.PrescriptionCode,
            RecordId = prescription.RecordId,
            DoctorId = prescription.DoctorId,
            DoctorName = prescription.Doctor.FullName,
            Notes = prescription.Notes,
            CreatedAt = prescription.CreatedAt,
            Details = prescription.PrescriptionDetails.Select(pd => new PrescriptionDetailDto
            {
                DetailId = pd.DetailId,
                MedicineId = pd.MedicineId,
                MedicineName = pd.Medicine.MedicineName,
                Unit = pd.Medicine.Unit,
                Quantity = int.TryParse(pd.Duration, out var qty) ? qty : 0,
                Dosage = pd.Dosage,
                Frequency = pd.Frequency,
                Duration = int.TryParse(pd.Duration, out var dur) ? dur : 0,
                Instructions = pd.Note
            }).ToList()
        };
    }
}
