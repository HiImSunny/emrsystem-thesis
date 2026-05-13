using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleDto>> GetAllRolesAsync();
    Task<RoleDto?> GetRoleByIdAsync(int roleId);
    Task<RoleDto> CreateRoleAsync(CreateRoleDto dto);
    Task<RoleDto?> UpdateRoleAsync(int roleId, UpdateRoleDto dto);
    Task<bool> DeleteRoleAsync(int roleId);
}
