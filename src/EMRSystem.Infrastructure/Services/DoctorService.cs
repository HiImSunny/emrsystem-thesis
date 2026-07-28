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

    public async Task<(IEnumerable<DoctorListDto> Doctors, int TotalCount)> GetDoctorsAsync(int page, int pageSize, int? departmentId = null, string? search = null, bool? isActive = null)
    {
        IQueryable<Doctor> query = _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Department);

        if (isActive.HasValue)
        {
            query = query.Where(d => d.IsActive == isActive.Value);
        }
        else
        {
            query = query.Where(d => d.IsActive);
        }

        if (departmentId.HasValue)
        {
            query = query.Where(d => d.DepartmentId == departmentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(d =>
                d.DoctorCode.Contains(search) ||
                (d.User != null && d.User.FullName.Contains(search)));
        }

        var totalCount = await query.CountAsync();

        var doctors = await query
            .OrderBy(d => d.User != null ? d.User.FullName : d.DoctorCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new DoctorListDto
            {
                DoctorId = d.DoctorId,
                DoctorCode = d.DoctorCode,
                FullName = d.User != null ? d.User.FullName : string.Empty,
                DepartmentName = d.Department.DepartmentName,
                Specialty = d.Specialty,
                LicenseNumber = d.LicenseNumber,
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

        return doctor == null ? null : MapDoctor(doctor);
    }

    public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto dto)
    {
        var doctor = new Doctor
        {
            DoctorCode = await GenerateDoctorCodeAsync(),
            UserId = dto.UserId,
            DepartmentId = dto.DepartmentId,
            Specialty = dto.Specialty,
            LicenseNumber = dto.LicenseNumber,
            IsActive = true
        };

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();

        var createdDoctor = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Department)
            .FirstAsync(d => d.DoctorId == doctor.DoctorId);

        return MapDoctor(createdDoctor);
    }

    public async Task<DoctorDto?> UpdateDoctorAsync(int doctorId, UpdateDoctorDto dto)
    {
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Department)
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId && d.IsActive);

        if (doctor == null)
        {
            return null;
        }

        if (dto.DepartmentId.HasValue)
            doctor.DepartmentId = dto.DepartmentId.Value;

        if (!string.IsNullOrWhiteSpace(dto.Specialty))
            doctor.Specialty = dto.Specialty;

        if (dto.LicenseNumber != null)
            doctor.LicenseNumber = dto.LicenseNumber;

        await _context.SaveChangesAsync();
        return MapDoctor(doctor);
    }

    public async Task<bool> DeleteDoctorAsync(int doctorId)
    {
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.DoctorId == doctorId && d.IsActive);

        if (doctor == null)
        {
            return false;
        }

        doctor.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    private DoctorDto MapDoctor(Doctor doctor)
    {
        return new DoctorDto
        {
            DoctorId = doctor.DoctorId,
            DoctorCode = doctor.DoctorCode,
            UserId = doctor.UserId,
            Username = doctor.User?.Username ?? string.Empty,
            FullName = doctor.User?.FullName ?? string.Empty,
            DepartmentId = doctor.DepartmentId,
            DepartmentName = doctor.Department.DepartmentName,
            Specialty = doctor.Specialty,
            LicenseNumber = doctor.LicenseNumber,
            IsActive = doctor.IsActive
        };
    }

    private async Task<string> GenerateDoctorCodeAsync()
    {
        const string prefix = "BS";
        var lastDoctor = await _context.Doctors
            .Where(d => d.DoctorCode.StartsWith(prefix))
            .OrderByDescending(d => d.DoctorCode)
            .FirstOrDefaultAsync();

        if (lastDoctor == null)
        {
            return $"{prefix}000001";
        }

        var lastNumber = int.Parse(lastDoctor.DoctorCode[prefix.Length..]);
        return $"{prefix}{(lastNumber + 1):D6}";
    }
}
