using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IPrescriptionService
{
    Task<PrescriptionDto> CreatePrescriptionAsync(CreatePrescriptionDto dto);
    Task<PrescriptionDto?> GetPrescriptionByIdAsync(int prescriptionId);
    Task<PrescriptionPrintDto?> GetPrescriptionForPrintAsync(int prescriptionId);
}
