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
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AppointmentListDto
            {
                AppointmentId = a.AppointmentId,
                PatientCode = a.Patient.PatientCode,
                PatientName = a.Patient.FullName,
                DoctorCode = a.Doctor.DoctorCode,
                DoctorName = a.Doctor.FullName,
                DepartmentName = a.Doctor.Department.DepartmentName,
                AppointmentDate = a.AppointmentDate,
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
                .ThenInclude(d => d.Department)
            .Include(a => a.Status)
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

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
            appointment.StatusId = dto.StatusId.Value;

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
            DoctorName = appointment.Doctor.FullName,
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
}
