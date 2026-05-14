using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IPrescriptionService
{
    Task<PrescriptionDto> CreatePrescriptionAsync(CreatePrescriptionDto dto, int requesterUserId, string requesterRole);
    Task<(IEnumerable<PrescriptionListDto> Prescriptions, int TotalCount)> GetPrescriptionsAsync(int page, int pageSize, string? search = null, int? requesterUserId = null, string? requesterRole = null);
    Task<PrescriptionDto?> GetPrescriptionByIdAsync(int prescriptionId, int? requesterUserId = null, string? requesterRole = null);
    Task<PrescriptionDto?> GetPrescriptionByRecordIdAsync(int recordId, int? requesterUserId = null, string? requesterRole = null);
    Task<PrescriptionPrintDto?> GetPrescriptionForPrintAsync(int prescriptionId, int? requesterUserId = null, string? requesterRole = null);
    Task<SignPrescriptionResultDto?> SignPrescriptionAsync(int prescriptionId, int requesterUserId, string requesterRole);
}
