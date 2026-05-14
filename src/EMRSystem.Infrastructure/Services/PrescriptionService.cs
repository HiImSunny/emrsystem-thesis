using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Configuration;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IEnumerable<IPrescriptionSigningProvider> _signingProviders;

    public PrescriptionService(
        ApplicationDbContext context,
        IConfiguration configuration,
        IEnumerable<IPrescriptionSigningProvider> signingProviders)
    {
        _context = context;
        _configuration = configuration;
        _signingProviders = signingProviders;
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

        var settings = await GetSystemSettingsSnapshotAsync();
        var createdAt = DateTime.UtcNow;
        var prescription = new Prescription
        {
            PrescriptionCode = await GeneratePrescriptionCodeAsync(),
            RecordId = dto.RecordId,
            DoctorId = record.DoctorId,
            FacilityName = settings.FacilityName,
            FacilityAddress = settings.FacilityAddress,
            PrescriberName = record.Doctor.FullName,
            PrescriberLicenseNumber = record.Doctor.LicenseNumber,
            PatientName = record.Patient.FullName,
            PatientDateOfBirth = record.Patient.DateOfBirth,
            PatientGender = record.Patient.Gender,
            PatientAddress = record.Patient.Address,
            Notes = dto.Notes,
            SignatureStatus = "UNSIGNED",
            PrescriptionStatus = "READY_FOR_SIGN",
            NationalSyncStatus = string.IsNullOrWhiteSpace(settings.NationalPrescriptionApiBaseUrl) ? "NOT_CONFIGURED" : "PENDING",
            CreatedAt = createdAt,
            SignedAt = null,
            IssuedAt = null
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
                Quantity = Math.Max(detail.Quantity, 1),
                MedicineNameSnapshot = medicine.MedicineName,
                ActiveIngredientSnapshot = medicine.ActiveIngredient,
                StrengthSnapshot = medicine.Strength,
                DosageFormSnapshot = medicine.DosageForm,
                UnitSnapshot = medicine.Unit,
                Dosage = detail.Dosage,
                Frequency = detail.Frequency,
                Duration = detail.Duration.ToString(),
                Note = detail.Instructions
            });
        }

        await _context.SaveChangesAsync();

        return (await GetPrescriptionByIdAsync(prescription.PrescriptionId, requesterUserId, requesterRole))!;
    }

    public async Task<(IEnumerable<PrescriptionListDto> Prescriptions, int TotalCount)> GetPrescriptionsAsync(int page, int pageSize, string? search = null, int? requesterUserId = null, string? requesterRole = null)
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
                SignatureStatus = p.SignatureStatus,
                PrescriptionStatus = p.PrescriptionStatus,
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
            FacilityName = prescription.FacilityName,
            FacilityAddress = prescription.FacilityAddress,
            DoctorName = prescription.PrescriberName,
            DoctorLicenseNumber = prescription.PrescriberLicenseNumber,
            PatientName = prescription.PatientName,
            PatientGender = prescription.PatientGender,
            PatientAge = age,
            PatientDateOfBirth = prescription.PatientDateOfBirth,
            PatientAddress = prescription.PatientAddress,
            Diagnosis = prescription.MedicalRecord.Disease?.DiseaseName ?? prescription.MedicalRecord.DiagnosisText,
            AiSuggestedDiagnosis = prescription.MedicalRecord.AISuggestion?.SuggestedDiagnosis,
            Notes = prescription.Notes,
            SignatureStatus = prescription.SignatureStatus,
            PrescriptionStatus = prescription.PrescriptionStatus,
            SignatureAlgorithm = prescription.SignatureAlgorithm,
            DigitalSignature = prescription.DigitalSignature,
            SignedAt = prescription.SignedAt,
            IssuedAt = prescription.IssuedAt,
            NationalPrescriptionCode = prescription.NationalPrescriptionCode,
            NationalSyncStatus = prescription.NationalSyncStatus,
            Details = prescription.PrescriptionDetails.Select(MapToPrescriptionDetailDto).ToList()
        };
    }

    public async Task<SignPrescriptionResultDto?> SignPrescriptionAsync(int prescriptionId, int requesterUserId, string requesterRole)
    {
        var scopedQuery = await ApplyPrescriptionAccessScope(LoadPrescriptionQuery(), requesterUserId, requesterRole);
        var prescription = await scopedQuery
            .FirstOrDefaultAsync(p => p.PrescriptionId == prescriptionId);

        if (prescription == null)
        {
            return null;
        }

        if (!IsDoctorRole(requesterRole))
        {
            throw new UnauthorizedAccessException("Only doctors can sign prescriptions");
        }

        if (string.Equals(prescription.SignatureStatus, "SIGNED_DIGITAL", StringComparison.OrdinalIgnoreCase)
            || string.Equals(prescription.SignatureStatus, "SIGNED_INTERNAL", StringComparison.OrdinalIgnoreCase))
        {
            return new SignPrescriptionResultDto
            {
                Success = true,
                SignatureStatus = prescription.SignatureStatus,
                PrescriptionStatus = prescription.PrescriptionStatus,
                SignatureAlgorithm = prescription.SignatureAlgorithm,
                SignedAt = prescription.SignedAt,
                IssuedAt = prescription.IssuedAt,
                Message = "Prescription already signed"
            };
        }

        var settings = await GetSystemSettingsSnapshotAsync();
        var providerMode = string.IsNullOrWhiteSpace(settings.SigningProviderMode)
            ? "INTERNAL"
            : settings.SigningProviderMode.Trim().ToUpperInvariant();

        var provider = _signingProviders.FirstOrDefault(item =>
            string.Equals(item.ProviderMode, providerMode, StringComparison.OrdinalIgnoreCase));

        if (provider == null)
        {
            return new SignPrescriptionResultDto
            {
                Success = false,
                SignatureStatus = prescription.SignatureStatus,
                PrescriptionStatus = prescription.PrescriptionStatus,
                Message = providerMode == "INTERNAL"
                    ? "Internal signing provider is not available"
                    : "Digital signing provider is not configured yet"
            };
        }

        var artifact = provider.Sign(prescription, prescription.PrescriptionDetails.ToList(), prescription.MedicalRecord);
        prescription.SignatureStatus = artifact.SignatureStatus;
        prescription.PrescriptionStatus = artifact.PrescriptionStatus;
        prescription.SignatureAlgorithm = artifact.SignatureAlgorithm;
        prescription.DigitalSignature = artifact.DigitalSignature;
        prescription.SignedAt = artifact.SignedAt;
        prescription.IssuedAt = artifact.IssuedAt;
        if (!string.IsNullOrWhiteSpace(settings.NationalPrescriptionApiBaseUrl))
        {
            prescription.NationalSyncStatus = "PENDING";
        }

        await _context.SaveChangesAsync();

        return new SignPrescriptionResultDto
        {
            Success = true,
            SignatureStatus = prescription.SignatureStatus,
            PrescriptionStatus = prescription.PrescriptionStatus,
            SignatureAlgorithm = prescription.SignatureAlgorithm,
            SignedAt = prescription.SignedAt,
            IssuedAt = prescription.IssuedAt,
            Message = artifact.Message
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
            DoctorName = prescription.Doctor.FullName,
            PatientName = prescription.MedicalRecord.Patient.FullName,
            FacilityName = prescription.FacilityName,
            FacilityAddress = prescription.FacilityAddress,
            PrescriberName = prescription.PrescriberName,
            PrescriberLicenseNumber = prescription.PrescriberLicenseNumber,
            PatientGender = prescription.PatientGender,
            PatientDateOfBirth = prescription.PatientDateOfBirth,
            PatientAddress = prescription.PatientAddress,
            SignatureStatus = prescription.SignatureStatus,
            PrescriptionStatus = prescription.PrescriptionStatus,
            SignatureAlgorithm = prescription.SignatureAlgorithm,
            DigitalSignature = prescription.DigitalSignature,
            SignedAt = prescription.SignedAt,
            IssuedAt = prescription.IssuedAt,
            NationalPrescriptionCode = prescription.NationalPrescriptionCode,
            NationalSyncStatus = prescription.NationalSyncStatus,
            NationalSyncedAt = prescription.NationalSyncedAt,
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
            MedicineName = string.IsNullOrWhiteSpace(detail.MedicineNameSnapshot) ? detail.Medicine.MedicineName : detail.MedicineNameSnapshot,
            ActiveIngredient = string.IsNullOrWhiteSpace(detail.ActiveIngredientSnapshot) ? detail.Medicine.ActiveIngredient : detail.ActiveIngredientSnapshot,
            Strength = string.IsNullOrWhiteSpace(detail.StrengthSnapshot) ? detail.Medicine.Strength : detail.StrengthSnapshot,
            DosageForm = string.IsNullOrWhiteSpace(detail.DosageFormSnapshot) ? detail.Medicine.DosageForm : detail.DosageFormSnapshot,
            Unit = string.IsNullOrWhiteSpace(detail.UnitSnapshot) ? detail.Medicine.Unit : detail.UnitSnapshot,
            Quantity = detail.Quantity > 0 ? detail.Quantity : 1,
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

    private async Task<SystemSettingsDto> GetSystemSettingsSnapshotAsync()
    {
        var settings = await _context.SystemSettings
            .AsNoTracking()
            .ToDictionaryAsync(item => item.SettingKey, item => item.SettingValue);

        return new SystemSettingsDto
        {
            FacilityName = ResolveSetting(settings, SystemSettingKeys.FacilityName, _configuration["Facility:Name"], "Phong kham Da khoa EMR System"),
            FacilityAddress = ResolveSetting(settings, SystemSettingKeys.FacilityAddress, _configuration["Facility:Address"], "12 Nguyen Huu Canh, Phuong 22, Binh Thanh, TP. Ho Chi Minh"),
            FacilityCode = ResolveSetting(settings, SystemSettingKeys.FacilityCode, null, "PKEMR001"),
            SigningProviderMode = ResolveSetting(settings, SystemSettingKeys.SigningProviderMode, null, "INTERNAL"),
            SigningCertificateName = ResolveOptionalSetting(settings, SystemSettingKeys.SigningCertificateName),
            NationalPrescriptionApiBaseUrl = ResolveOptionalSetting(settings, SystemSettingKeys.NationalPrescriptionApiBaseUrl),
            PrescriptionPrintFooter = ResolveOptionalSetting(settings, SystemSettingKeys.PrescriptionPrintFooter)
        };
    }

    private static string ResolveSetting(IReadOnlyDictionary<string, string?> settings, string key, string? fallback, string defaultValue)
    {
        if (settings.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        return string.IsNullOrWhiteSpace(fallback) ? defaultValue : fallback;
    }

    private static string? ResolveOptionalSetting(IReadOnlyDictionary<string, string?> settings, string key)
    {
        if (settings.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        return null;
    }

    private static bool IsDoctorRole(string? requesterRole)
    {
        return string.Equals(requesterRole, "Doctor", StringComparison.OrdinalIgnoreCase);
    }
}
