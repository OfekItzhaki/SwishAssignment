using DogGroomingQueue.Domain.Entities;

namespace DogGroomingQueue.Domain.Interfaces;

public interface IAppointmentRepository
{
    Task<List<AppointmentDetailView>> GetAllFromViewAsync();
    Task<AppointmentDetailView?> GetDetailFromViewAsync(int appointmentId);
    Task<Appointment?> GetByIdAsync(int id);
    Task<Appointment> CreateAsync(Appointment appointment);
    Task UpdateAsync(Appointment appointment);
    Task DeleteViaStoredProcAsync(int appointmentId, int customerId);
    Task<int> GetPastAppointmentCountAsync(int customerId);
}
