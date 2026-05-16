using DogGroomingQueue.Application.DTOs.Requests;
using DogGroomingQueue.Application.DTOs.Responses;
using DogGroomingQueue.Application.Exceptions;
using DogGroomingQueue.Domain.Entities;
using DogGroomingQueue.Domain.Interfaces;

namespace DogGroomingQueue.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IHaircutTypeRepository _haircutTypeRepository;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IHaircutTypeRepository haircutTypeRepository)
    {
        _appointmentRepository = appointmentRepository;
        _haircutTypeRepository = haircutTypeRepository;
    }

    public async Task<List<AppointmentDetailResponse>> GetAllAsync(
        string? customerName, DateTime? fromDate, DateTime? toDate)
    {
        var appointments = await _appointmentRepository.GetAllFromViewAsync();

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            appointments = appointments
                .Where(a => a.CustomerName.Contains(customerName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (fromDate.HasValue)
        {
            appointments = appointments
                .Where(a => a.ScheduledAt >= fromDate.Value)
                .ToList();
        }

        if (toDate.HasValue)
        {
            appointments = appointments
                .Where(a => a.ScheduledAt <= toDate.Value)
                .ToList();
        }

        return appointments
            .OrderBy(a => a.ScheduledAt)
            .Select(MapToDetailResponse)
            .ToList();
    }

    public async Task<AppointmentDetailResponse> GetByIdAsync(int appointmentId)
    {
        var detail = await _appointmentRepository.GetDetailFromViewAsync(appointmentId);
        if (detail is null)
        {
            throw new NotFoundException("Appointment not found");
        }

        return MapToDetailResponse(detail);
    }

    public async Task<AppointmentResponse> CreateAsync(int customerId, CreateAppointmentRequest request)
    {
        if (request.ScheduledAt <= DateTime.UtcNow)
        {
            throw new Exceptions.ValidationException("The scheduled date must be in the future");
        }

        if (!await _haircutTypeRepository.ExistsAsync(request.HaircutTypeId))
        {
            throw new Exceptions.ValidationException("The selected haircut type is invalid");
        }

        var appointment = new Appointment
        {
            CustomerId = customerId,
            HaircutTypeId = request.HaircutTypeId,
            ScheduledAt = request.ScheduledAt,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _appointmentRepository.CreateAsync(appointment);

        return new AppointmentResponse
        {
            Id = created.Id,
            CustomerId = created.CustomerId,
            HaircutTypeId = created.HaircutTypeId,
            ScheduledAt = created.ScheduledAt,
            CreatedAt = created.CreatedAt
        };
    }

    public async Task<AppointmentResponse> EditAsync(
        int customerId, int appointmentId, EditAppointmentRequest request)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment is null)
        {
            throw new NotFoundException("Appointment not found");
        }

        if (appointment.CustomerId != customerId)
        {
            throw new ForbiddenException();
        }

        if (request.ScheduledAt.HasValue && request.ScheduledAt.Value <= DateTime.UtcNow)
        {
            throw new Exceptions.ValidationException("The scheduled date must be in the future");
        }

        if (request.HaircutTypeId.HasValue && !await _haircutTypeRepository.ExistsAsync(request.HaircutTypeId.Value))
        {
            throw new Exceptions.ValidationException("The selected haircut type is invalid");
        }

        if (request.ScheduledAt.HasValue)
            appointment.ScheduledAt = request.ScheduledAt.Value;

        if (request.HaircutTypeId.HasValue)
            appointment.HaircutTypeId = request.HaircutTypeId.Value;

        await _appointmentRepository.UpdateAsync(appointment);

        return new AppointmentResponse
        {
            Id = appointment.Id,
            CustomerId = appointment.CustomerId,
            HaircutTypeId = appointment.HaircutTypeId,
            ScheduledAt = appointment.ScheduledAt,
            CreatedAt = appointment.CreatedAt
        };
    }

    public async Task DeleteAsync(int customerId, int appointmentId)
    {
        await _appointmentRepository.DeleteViaStoredProcAsync(appointmentId, customerId);
    }

    private static AppointmentDetailResponse MapToDetailResponse(AppointmentDetailView view)
    {
        return new AppointmentDetailResponse
        {
            AppointmentId = view.AppointmentId,
            CustomerId = view.CustomerId,
            CustomerName = view.CustomerName,
            HaircutTypeName = view.HaircutTypeName,
            DurationMinutes = view.DurationMinutes,
            ScheduledAt = view.ScheduledAt,
            CreatedAt = view.CreatedAt,
            BasePriceILS = view.BasePriceILS,
            DiscountPercentage = view.DiscountPercentage,
            DiscountAmount = view.DiscountAmount,
            FinalPriceILS = view.FinalPriceILS
        };
    }
}
