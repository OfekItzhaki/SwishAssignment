using DogGroomingQueue.Application.DTOs.Requests;
using DogGroomingQueue.Application.DTOs.Responses;

namespace DogGroomingQueue.Application.Services;

public interface IAppointmentService
{
    Task<List<AppointmentDetailResponse>> GetAllAsync(string? customerName, DateTime? fromDate, DateTime? toDate);
    Task<AppointmentDetailResponse> GetByIdAsync(int appointmentId);
    Task<AppointmentResponse> CreateAsync(int customerId, CreateAppointmentRequest request);
    Task<AppointmentResponse> EditAsync(int customerId, int appointmentId, EditAppointmentRequest request);
    Task DeleteAsync(int customerId, int appointmentId);
}
