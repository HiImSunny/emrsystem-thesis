using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class DoctorService : IDoctorService
{
    private readonly ApplicationDbContext _context;

    public DoctorService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<DoctorListDto> Doctors, int TotalCount)> GetDoctorsAsync(int page, int pageSize, int? departmentId = null)
    {
        var query = _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Department)
            .Where(d => d.IsActive);

        if (departmentId.HasValue)
        {
            query = query.Where(d => d.DepartmentId == departmentId.Value);
        }

        var totalCount = await query.CountAsync();

        var doctors = await query
            .OrderBy(d => d.User.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new DoctorListDto
            {
                DoctorId = d.DoctorId,
                FullName = d.User.FullName,
                DepartmentName = d.Department.DepartmentName,
                Specialization = d.Specialization,
                Phone = d.Phone,
                IsActive = d.IsActive
            })
            .ToListAsync();

        return (doctors, totalCount);
    }

    public async Task<DoctorDto?> GetDoctorByIdAsync(int doctorId)
    {
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Department)
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId && d.IsActive);

        if (doctor == null)
            return null;

        return new DoctorDto
        {
            DoctorId = doctor.DoctorId,
            UserId = doctor.UserId,
            Username = doctor.User.Username,
            FullName = doctor.User.FullName,
            DepartmentId = doctor.DepartmentId,
            DepartmentName = doctor.Department.DepartmentName,
            LicenseNumber = doctor.LicenseNumber,
            Specialization = doctor.Specialization,
            Qualifications = doctor.Qualifications,
            Phone = doctor.Phone,
            Email = doctor.Email,
            IsActive = doctor.IsActive,
            CreatedAt = doctor.CreatedAt,
            UpdatedAt = doctor.UpdatedAt
        };
    }

    public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto)
    {
        var doctor = new Doctor
        {
            UserId = dto.UserId,
            DepartmentId = dto.DepartmentId,
            LicenseNumber = dto.LicenseNumber,
            Specialization = dto.Specialization,
            Qualifications = dto.Qualifications,
            Phone = dto.Phone,
            Email = dto.Email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();

        var createdDoctor = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Department)
            .FirstAsync(d => d.DoctorId == doctor.DoctorId);

        return new DoctorDto
        {
            DoctorId = createdDoctor.DoctorId,
            UserId = createdDoctor.UserId,
            Username = createdDoctor.User.Username,
            FullName = createdDoctor.User.FullName,
            DepartmentId = createdDoctor.DepartmentId,
            DepartmentName = createdDoctor.Department.DepartmentName,
            LicenseNumber = createdDoctor.LicenseNumber,
            Specialization = createdDoctor.Specialization,
            Qualifications = createdDoctor.Qualifications,
            Phone = createdDoctor.Phone,
            Email = createdDoctor.Email,
            IsActive = createdDoctor.IsActive,
            CreatedAt = createdDoctor.CreatedAt,
            UpdatedAt = createdDoctor.UpdatedAt
        };
    }

    public async Task<DoctorDto?> UpdateDoctorAsync(int doctorId, UpdateDoctorDto dto)
    {
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Department)
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId && d.IsActive);

        if (doctor == null)
            return null;

        if (dto.DepartmentId.HasValue)
            doctor.DepartmentId = dto.DepartmentId.Value;

        if (!string.IsNullOrWhiteSpace(dto.Specialization))
            doctor.Specialization = dto.Specialization;

        if (dto.Qualifications != null)
            doctor.Qualifications = dto.Qualifications;

        if (dto.Phone != null)
            doctor.Phone = dto.Phone;

        if (dto.Email != null)
            doctor.Email = dto.Email;

        doctor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new DoctorDto
        {
            DoctorId = doctor.DoctorId,
            UserId = doctor.UserId,
            Username = doctor.User.Username,
            FullName = doctor.User.FullName,
            DepartmentId = doctor.DepartmentId,
            DepartmentName = doctor.Department.DepartmentName,
            LicenseNumber = doctor.LicenseNumber,
            Specialization = doctor.Specialization,
            Qualifications = doctor.Qualifications,
            Phone = doctor.Phone,
            Email = doctor.Email,
            IsActive = doctor.IsActive,
            CreatedAt = doctor.CreatedAt,
            UpdatedAt = doctor.UpdatedAt
        };
    }

    public async Task<bool> DeleteDoctorAsync(int doctorId)
    {
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId && d.IsActive);

        if (doctor == null)
            return false;

        doctor.IsActive = false;
        doctor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}
