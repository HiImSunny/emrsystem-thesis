using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IAppointmentService
{
    Task<(IEnumerable<AppointmentListDto> Appointments, int TotalCount)> GetAppointmentsAsync(
        int page,
        int pageSize,
        int? requesterUserId = null,
        string? requesterRole = null,
        string? search = null,
        int? patientId = null,
        int? doctorId = null,
        int? statusId = null,
        DateTime? startDate = null,
        DateTime? endDate = null);
    Task<AppointmentDto?> GetAppointmentByIdAsync(int appointmentId, int? requesterUserId = null, string? requesterRole = null);
    Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto);
    Task<AppointmentDto?> UpdateAppointmentAsync(int appointmentId, UpdateAppointmentDto dto);
    Task<bool> DeleteAppointmentAsync(int appointmentId);
}
