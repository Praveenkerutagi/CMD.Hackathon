using CMD.Hackathon.Application.DTO;

namespace CMD.Hackathon.Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentResponseDTO> ScheduleAsync(AppointmentRequestDTO dto);
        Task<List<AppointmentResponseDTO>> GetAppointmentsAsync();
        Task<AppointmentResponseDTO?> GetByIdAsync(Guid id); // optional for GET /{id}

    }
}
