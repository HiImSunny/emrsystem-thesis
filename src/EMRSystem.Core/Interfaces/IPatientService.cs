using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IPatientService
{
    Task<(IEnumerable<PatientListDto> Patients, int TotalCount)> GetPatientsAsync(int page, int pageSize, string? search);
    Task<PatientDto?> GetPatientByIdAsync(int patientId);
    Task<PatientDto> CreatePatientAsync(CreatePatientDto dto);
    Task<PatientDto?> UpdatePatientAsync(int patientId, UpdatePatientDto dto);
    Task<bool> DeletePatientAsync(int patientId);
}
