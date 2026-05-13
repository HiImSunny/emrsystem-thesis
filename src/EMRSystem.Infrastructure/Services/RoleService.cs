using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class RoleService : IRoleService
{
    private readonly ApplicationDbContext _context;

    public RoleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
    {
        return await _context.Roles
            .Select(r => new RoleDto
            {
                RoleId = r.RoleId,
                RoleName = r.RoleName,
                Description = r.Description,
                UserCount = r.Users.Count,
                CreatedAt = r.CreatedAt
            })
            .OrderBy(r => r.RoleId)
            .ToListAsync();
    }

    public async Task<RoleDto?> GetRoleByIdAsync(int roleId)
    {
        var role = await _context.Roles
            .Where(r => r.RoleId == roleId)
            .Select(r => new RoleDto
            {
                RoleId = r.RoleId,
                RoleName = r.RoleName,
                Description = r.Description,
                UserCount = r.Users.Count,
                CreatedAt = r.CreatedAt
            })
            .FirstOrDefaultAsync();

        return role;
    }

    public async Task<RoleDto> CreateRoleAsync(CreateRoleDto dto)
    {
        var existingRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.RoleName == dto.RoleName);

        if (existingRole != null)
        {
            throw new InvalidOperationException($"Role '{dto.RoleName}' already exists");
        }

        var role = new Role
        {
            RoleName = dto.RoleName,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        _context.Roles.Add(role);
        await _context.SaveChangesAsync();

        return new RoleDto
        {
            RoleId = role.RoleId,
            RoleName = role.RoleName,
            Description = role.Description,
            UserCount = 0,
            CreatedAt = role.CreatedAt
        };
    }

    public async Task<RoleDto?> UpdateRoleAsync(int roleId, UpdateRoleDto dto)
    {
        var role = await _context.Roles.FindAsync(roleId);

        if (role == null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(dto.RoleName) && dto.RoleName != role.RoleName)
        {
            var existingRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == dto.RoleName && r.RoleId != roleId);

            if (existingRole != null)
            {
                throw new InvalidOperationException($"Role '{dto.RoleName}' already exists");
            }

            role.RoleName = dto.RoleName;
        }

        if (dto.Description != null)
        {
            role.Description = dto.Description;
        }

        await _context.SaveChangesAsync();

        var userCount = await _context.Users.CountAsync(u => u.RoleId == roleId);

        return new RoleDto
        {
            RoleId = role.RoleId,
            RoleName = role.RoleName,
            Description = role.Description,
            UserCount = userCount,
            CreatedAt = role.CreatedAt
        };
    }

    public async Task<bool> DeleteRoleAsync(int roleId)
    {
        var role = await _context.Roles.FindAsync(roleId);

        if (role == null)
        {
            return false;
        }

        var userCount = await _context.Users.CountAsync(u => u.RoleId == roleId);

        if (userCount > 0)
        {
            throw new InvalidOperationException($"Cannot delete role. {userCount} user(s) are assigned to this role");
        }

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync();

        return true;
    }
}
