using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IPrescriptionService
{
    Task<PrescriptionDto> CreatePrescriptionAsync(CreatePrescriptionDto dto);
    Task<(IEnumerable<PrescriptionListDto> Prescriptions, int TotalCount)> GetPrescriptionsAsync(int page, int pageSize, string? search = null);
    Task<PrescriptionDto?> GetPrescriptionByIdAsync(int prescriptionId);
    Task<PrescriptionDto?> GetPrescriptionByRecordIdAsync(int recordId);
    Task<PrescriptionPrintDto?> GetPrescriptionForPrintAsync(int prescriptionId);
}
