using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class DepartmentService : IDepartmentService
{
    private readonly ApplicationDbContext _context;

    public DepartmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DepartmentDto>> GetDepartmentsAsync()
    {
        return await _context.Departments
            .Where(d => d.IsActive)
            .OrderBy(d => d.DepartmentName)
            .Select(d => new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName,
                Description = d.Description,
                Phone = d.Phone,
                Location = d.Location,
                IsActive = d.IsActive,
                CreatedAt = d.CreatedAt,
                UpdatedAt = d.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<DepartmentDto?> GetDepartmentByIdAsync(int departmentId)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.DepartmentId == departmentId && d.IsActive);

        if (department == null)
            return null;

        return new DepartmentDto
        {
            DepartmentId = department.DepartmentId,
            DepartmentName = department.DepartmentName,
            Description = department.Description,
            Phone = department.Phone,
            Location = department.Location,
            IsActive = department.IsActive,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt
        };
    }

    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto)
    {
        var department = new Department
        {
            DepartmentName = dto.DepartmentName,
            Description = dto.Description,
            Phone = dto.Phone,
            Location = dto.Location,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        return new DepartmentDto
        {
            DepartmentId = department.DepartmentId,
            DepartmentName = department.DepartmentName,
            Description = department.Description,
            Phone = department.Phone,
            Location = department.Location,
            IsActive = department.IsActive,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt
        };
    }

    public async Task<DepartmentDto?> UpdateDepartmentAsync(int departmentId, UpdateDepartmentDto dto)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.DepartmentId == departmentId && d.IsActive);

        if (department == null)
            return null;

        if (!string.IsNullOrWhiteSpace(dto.DepartmentName))
            department.DepartmentName = dto.DepartmentName;

        if (dto.Description != null)
            department.Description = dto.Description;

        if (dto.Phone != null)
            department.Phone = dto.Phone;

        if (dto.Location != null)
            department.Location = dto.Location;

        department.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new DepartmentDto
        {
            DepartmentId = department.DepartmentId,
            DepartmentName = department.DepartmentName,
            Description = department.Description,
            Phone = department.Phone,
            Location = department.Location,
            IsActive = department.IsActive,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt
        };
    }

    public async Task<bool> DeleteDepartmentAsync(int departmentId)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.DepartmentId == departmentId && d.IsActive);

        if (department == null)
            return false;

        department.IsActive = false;
        department.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}
