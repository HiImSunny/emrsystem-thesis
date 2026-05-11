using Microsoft.EntityFrameworkCore;
using EMRSystem.Core.DTOs;
using EMRSystem.Core.Interfaces;
using EMRSystem.Infrastructure.Data;
using EMRSystem.Infrastructure.Entities;

namespace EMRSystem.Infrastructure.Services;

public class AppointmentService : IAppointmentService
{
    private readonly ApplicationDbContext _context;

    public AppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<AppointmentListDto> Appointments, int TotalCount)> GetAppointmentsAsync(
        int page, int pageSize, int? patientId = null, int? doctorId = null, int? statusId = null, DateTime? date = null)
    {
        var query = _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .AsQueryable();

        if (patientId.HasValue)
            query = query.Where(a => a.PatientId == patientId.Value);

        if (doctorId.HasValue)
            query = query.Where(a => a.DoctorId == doctorId.Value);

        if (statusId.HasValue)
            query = query.Where(a => a.StatusId == statusId.Value);

        if (date.HasValue)
            query = query.Where(a => a.AppointmentDate.Date == date.Value.Date);

        var totalCount = await query.CountAsync();

        var appointments = await query
            .OrderByDescending(a => a.AppointmentDate)
            .ThenBy(a => a.TimeSlot)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AppointmentListDto
            {
                AppointmentId = a.AppointmentId,
                PatientName = a.Patient.FullName,
                DoctorName = a.Doctor.User.FullName,
                DepartmentName = a.Doctor.Department.DepartmentName,
                AppointmentDate = a.AppointmentDate,
                TimeSlot = a.TimeSlot,
                StatusName = a.Status.StatusName,
                StatusCode = a.Status.StatusCode
            })
            .ToListAsync();

        return (appointments, totalCount);
    }

    public async Task<AppointmentDto?> GetAppointmentByIdAsync(int appointmentId)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .Include(a => a.CreatedByUser)
            .Include(a => a.UpdatedByUser)
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appointment == null)
            return null;

        return new AppointmentDto
        {
            AppointmentId = appointment.AppointmentId,
            PatientId = appointment.PatientId,
            PatientName = appointment.Patient.FullName,
            DoctorId = appointment.DoctorId,
            DoctorName = appointment.Doctor.User.FullName,
            DepartmentName = appointment.Doctor.Department.DepartmentName,
            AppointmentDate = appointment.AppointmentDate,
            TimeSlot = appointment.TimeSlot,
            StatusId = appointment.StatusId,
            StatusName = appointment.Status.StatusName,
            StatusCode = appointment.Status.StatusCode,
            Reason = appointment.Reason,
            Notes = appointment.Notes,
            CreatedBy = appointment.CreatedBy,
            CreatedByName = appointment.CreatedByUser?.FullName,
            CreatedAt = appointment.CreatedAt,
            UpdatedBy = appointment.UpdatedBy,
            UpdatedByName = appointment.UpdatedByUser?.FullName,
            UpdatedAt = appointment.UpdatedAt
        };
    }

    public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto, int createdBy)
    {
        var appointment = new Appointment
        {
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            AppointmentDate = dto.AppointmentDate,
            TimeSlot = dto.TimeSlot,
            StatusId = 1, // PENDING
            Reason = dto.Reason,
            Notes = dto.Notes,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        var createdAppointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .Include(a => a.CreatedByUser)
            .FirstAsync(a => a.AppointmentId == appointment.AppointmentId);

        return new AppointmentDto
        {
            AppointmentId = createdAppointment.AppointmentId,
            PatientId = createdAppointment.PatientId,
            PatientName = createdAppointment.Patient.FullName,
            DoctorId = createdAppointment.DoctorId,
            DoctorName = createdAppointment.Doctor.User.FullName,
            DepartmentName = createdAppointment.Doctor.Department.DepartmentName,
            AppointmentDate = createdAppointment.AppointmentDate,
            TimeSlot = createdAppointment.TimeSlot,
            StatusId = createdAppointment.StatusId,
            StatusName = createdAppointment.Status.StatusName,
            StatusCode = createdAppointment.Status.StatusCode,
            Reason = createdAppointment.Reason,
            Notes = createdAppointment.Notes,
            CreatedBy = createdAppointment.CreatedBy,
            CreatedByName = createdAppointment.CreatedByUser?.FullName,
            CreatedAt = createdAppointment.CreatedAt,
            UpdatedBy = createdAppointment.UpdatedBy,
            UpdatedByName = createdAppointment.UpdatedByUser?.FullName,
            UpdatedAt = createdAppointment.UpdatedAt
        };
    }

    public async Task<AppointmentDto?> UpdateAppointmentAsync(int appointmentId, UpdateAppointmentDto dto, int updatedBy)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
            .Include(a => a.Doctor)
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .Include(a => a.UpdatedByUser)
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appointment == null)
            return null;

        if (dto.DoctorId.HasValue)
            appointment.DoctorId = dto.DoctorId.Value;

        if (dto.AppointmentDate.HasValue)
            appointment.AppointmentDate = dto.AppointmentDate.Value;

        if (!string.IsNullOrWhiteSpace(dto.TimeSlot))
            appointment.TimeSlot = dto.TimeSlot;

        if (dto.StatusId.HasValue)
            appointment.StatusId = dto.StatusId.Value;

        if (dto.Reason != null)
            appointment.Reason = dto.Reason;

        if (dto.Notes != null)
            appointment.Notes = dto.Notes;

        appointment.UpdatedBy = updatedBy;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new AppointmentDto
        {
            AppointmentId = appointment.AppointmentId,
            PatientId = appointment.PatientId,
            PatientName = appointment.Patient.FullName,
            DoctorId = appointment.DoctorId,
            DoctorName = appointment.Doctor.User.FullName,
            DepartmentName = appointment.Doctor.Department.DepartmentName,
            AppointmentDate = appointment.AppointmentDate,
            TimeSlot = appointment.TimeSlot,
            StatusId = appointment.StatusId,
            StatusName = appointment.Status.StatusName,
            StatusCode = appointment.Status.StatusCode,
            Reason = appointment.Reason,
            Notes = appointment.Notes,
            CreatedBy = appointment.CreatedBy,
            CreatedByName = appointment.CreatedByUser?.FullName,
            CreatedAt = appointment.CreatedAt,
            UpdatedBy = appointment.UpdatedBy,
            UpdatedByName = appointment.UpdatedByUser?.FullName,
            UpdatedAt = appointment.UpdatedAt
        };
    }

    public async Task<bool> DeleteAppointmentAsync(int appointmentId)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appointment == null)
            return false;

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
        return true;
    }
}
