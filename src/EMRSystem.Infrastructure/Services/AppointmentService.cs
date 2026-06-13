using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class AppointmentService : IAppointmentService
{
    private readonly ApplicationDbContext _context;
    private readonly IEncryptionService _encryptionService;

    public AppointmentService(ApplicationDbContext context, IEncryptionService encryptionService)
    {
        _context = context;
        _encryptionService = encryptionService;
    }

    public async Task<(IEnumerable<AppointmentListDto> Appointments, int TotalCount)> GetAppointmentsAsync(
        int page,
        int pageSize,
        int? requesterUserId = null,
        string? requesterRole = null,
        string? search = null,
        int? patientId = null,
        int? doctorId = null,
        int? statusId = null,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var query = _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .AsQueryable();

        if (IsDoctorRole(requesterRole))
        {
            if (!scopedDoctorId.HasValue)
            {
                return (Enumerable.Empty<AppointmentListDto>(), 0);
            }

            query = query.Where(a => a.DoctorId == scopedDoctorId.Value);
        }

        if (patientId.HasValue)
            query = query.Where(a => a.PatientId == patientId.Value);

        if (doctorId.HasValue)
            query = query.Where(a => a.DoctorId == doctorId.Value);

        if (statusId.HasValue)
            query = query.Where(a => a.StatusId == statusId.Value);

        if (startDate.HasValue && endDate.HasValue)
            query = query.Where(a => a.AppointmentDate.Date >= startDate.Value.Date && a.AppointmentDate.Date <= endDate.Value.Date);
        else if (startDate.HasValue)
            query = query.Where(a => a.AppointmentDate.Date >= startDate.Value.Date);
        else if (endDate.HasValue)
            query = query.Where(a => a.AppointmentDate.Date <= endDate.Value.Date);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();
            var searchDigits = new string(normalizedSearch.Where(char.IsDigit).ToArray());
            var hydrated = await query
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            var filtered = hydrated
                .Where(a =>
                {
                    var patientPhone = DecryptNullable(a.Patient.Phone) ?? string.Empty;
                    var appointmentCode = $"LH{a.AppointmentId:D6}";
                    return appointmentCode.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)
                        || a.AppointmentId.ToString().Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)
                        || a.Patient.PatientCode.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)
                        || a.Patient.FullName.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)
                        || (a.Doctor.User != null && a.Doctor.User.FullName.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase))
                        || (!string.IsNullOrWhiteSpace(searchDigits) && patientPhone.Contains(searchDigits, StringComparison.OrdinalIgnoreCase));
                })
                .ToList();

            var filteredCount = filtered.Count;
            var filteredAppointments = filtered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(MapAppointmentList)
                .ToList();

            return (filteredAppointments, filteredCount);
        }

        var totalCount = await query.CountAsync();

        var appointments = await query
            .OrderByDescending(a => a.AppointmentDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AppointmentListDto
            {
                AppointmentId = a.AppointmentId,
                PatientId = a.PatientId,
                PatientCode = a.Patient.PatientCode,
                PatientName = a.Patient.FullName,
                DoctorCode = a.Doctor.DoctorCode,
                DoctorName = a.Doctor.User != null ? a.Doctor.User.FullName : string.Empty,
                DepartmentName = a.Doctor.Department.DepartmentName,
                AppointmentDate = a.AppointmentDate,
                StatusName = a.Status.StatusName,
                StatusCode = a.Status.StatusCode,
                Note = a.Note,
                Reason = a.Reason
            })
            .ToListAsync();

        return (appointments, totalCount);
    }

    public async Task<AppointmentDto?> GetAppointmentByIdAsync(int appointmentId, int? requesterUserId = null, string? requesterRole = null)
    {
        var scopedDoctorId = await ResolveScopedDoctorIdAsync(requesterUserId, requesterRole);
        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId
                && (!IsDoctorRole(requesterRole) || (scopedDoctorId.HasValue && a.DoctorId == scopedDoctorId.Value)));

        return appointment == null ? null : MapAppointment(appointment);
    }

    public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto)
    {
        var appointment = new Appointment
        {
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            AppointmentDate = dto.AppointmentDate,
            StatusId = 1,
            Reason = dto.Reason,
            Note = dto.Note,
            CreatedAt = DateTime.UtcNow
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        var createdAppointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .FirstAsync(a => a.AppointmentId == appointment.AppointmentId);

        return MapAppointment(createdAppointment);
    }

    public async Task<AppointmentDto?> UpdateAppointmentAsync(int appointmentId, UpdateAppointmentDto dto)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appointment == null)
        {
            return null;
        }

        if (dto.DoctorId.HasValue)
            appointment.DoctorId = dto.DoctorId.Value;

        if (dto.AppointmentDate.HasValue)
            appointment.AppointmentDate = dto.AppointmentDate.Value;

        if (dto.StatusId.HasValue)
        {
            var allowedStatusIds = new[] { 1, 2, 4, 5 };
            if (dto.StatusId.Value == 3)
            {
                throw new InvalidOperationException("Appointment status 'COMPLETED' is managed automatically by the system.");
            }

            if (!allowedStatusIds.Contains(dto.StatusId.Value))
            {
                throw new InvalidOperationException("Invalid appointment status.");
            }

            appointment.StatusId = dto.StatusId.Value;
        }

        if (dto.Reason != null)
            appointment.Reason = dto.Reason;

        if (dto.Note != null)
            appointment.Note = dto.Note;

        await _context.SaveChangesAsync();

        var updatedAppointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .FirstAsync(a => a.AppointmentId == appointmentId);

        return MapAppointment(updatedAppointment);
    }

    public async Task<bool> DeleteAppointmentAsync(int appointmentId)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appointment == null)
        {
            return false;
        }

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
        return true;
    }

    private static AppointmentDto MapAppointment(Appointment appointment)
    {
        return new AppointmentDto
        {
            AppointmentId = appointment.AppointmentId,
            PatientId = appointment.PatientId,
            PatientCode = appointment.Patient.PatientCode,
            PatientName = appointment.Patient.FullName,
            DoctorId = appointment.DoctorId,
            DoctorCode = appointment.Doctor.DoctorCode,
            DoctorName = appointment.Doctor.User != null ? appointment.Doctor.User.FullName : string.Empty,
            DepartmentName = appointment.Doctor.Department.DepartmentName,
            AppointmentDate = appointment.AppointmentDate,
            StatusId = appointment.StatusId,
            StatusName = appointment.Status.StatusName,
            StatusCode = appointment.Status.StatusCode,
            Reason = appointment.Reason,
            Note = appointment.Note,
            CreatedAt = appointment.CreatedAt
        };
    }

    private AppointmentListDto MapAppointmentList(Appointment appointment)
    {
        return new AppointmentListDto
        {
            AppointmentId = appointment.AppointmentId,
            PatientCode = appointment.Patient.PatientCode,
            PatientName = appointment.Patient.FullName,
            PatientPhone = DecryptNullable(appointment.Patient.Phone),
            DoctorCode = appointment.Doctor.DoctorCode,
            DoctorName = appointment.Doctor.User != null ? appointment.Doctor.User.FullName : string.Empty,
            DepartmentName = appointment.Doctor.Department.DepartmentName,
            AppointmentDate = appointment.AppointmentDate,
            StatusName = appointment.Status.StatusName,
            StatusCode = appointment.Status.StatusCode,
            Note = appointment.Note,
            Reason = appointment.Reason
        };
    }

    private async Task<int?> ResolveScopedDoctorIdAsync(int? requesterUserId, string? requesterRole)
    {
        if (!IsDoctorRole(requesterRole) || !requesterUserId.HasValue)
        {
            return null;
        }

        return await _context.Doctors
            .Where(d => d.UserId == requesterUserId.Value && d.IsActive)
            .Select(d => (int?)d.DoctorId)
            .FirstOrDefaultAsync();
    }

    private string? DecryptNullable(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : _encryptionService.Decrypt(value);
    }

    private static bool IsDoctorRole(string? requesterRole)
    {
        return string.Equals(requesterRole, "Doctor", StringComparison.OrdinalIgnoreCase);
    }
}
