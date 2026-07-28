using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IDoctorService
{
    Task<(IEnumerable<DoctorListDto> Doctors, int TotalCount)> GetDoctorsAsync(int page, int pageSize, int? departmentId = null, string? search = null, bool? isActive = null);
    Task<DoctorDto?> GetDoctorByIdAsync(int doctorId);
    Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto);
    Task<DoctorDto?> UpdateDoctorAsync(int doctorId, UpdateDoctorDto dto);
    Task<bool> DeleteDoctorAsync(int doctorId);
}
