using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IPatientService
{
    Task<(IEnumerable<PatientListDto> Patients, int TotalCount)> GetPatientsAsync(int page, int pageSize, string? search, int? requesterUserId = null, string? requesterRole = null);
    Task<PatientDto?> GetPatientByIdAsync(int patientId, int? requesterUserId = null, string? requesterRole = null);
    Task<PatientDto> CreatePatientAsync(CreatePatientDto dto);
    Task<PatientDto?> UpdatePatientAsync(int patientId, UpdatePatientDto dto, int? requesterUserId = null, string? requesterRole = null);
    Task<bool> DeletePatientAsync(int patientId);
}
