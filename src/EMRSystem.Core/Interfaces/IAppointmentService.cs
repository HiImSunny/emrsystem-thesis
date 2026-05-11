using EMRSystem.Core.DTOs;

namespace EMRSystem.Core.Interfaces;

public interface IAppointmentService
{
    Task<(IEnumerable<AppointmentListDto> Appointments, int TotalCount)> GetAppointmentsAsync(
        int page, int pageSize, int? patientId = null, int? doctorId = null, int? statusId = null, DateTime? date = null);
    Task<AppointmentDto?> GetAppointmentByIdAsync(int appointmentId);
    Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto, int createdBy);
    Task<AppointmentDto?> UpdateAppointmentAsync(int appointmentId, UpdateAppointmentDto dto, int updatedBy);
    Task<bool> DeleteAppointmentAsync(int appointmentId);
}
