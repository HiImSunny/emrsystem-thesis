using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDto>> GetDepartmentsAsync(string? search = null, bool? isActive = null);
    Task<DepartmentDto?> GetDepartmentByIdAsync(int departmentId);
    Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto);
    Task<DepartmentDto?> UpdateDepartmentAsync(int departmentId, UpdateDepartmentDto dto);
    Task<bool> DeleteDepartmentAsync(int departmentId);
}
