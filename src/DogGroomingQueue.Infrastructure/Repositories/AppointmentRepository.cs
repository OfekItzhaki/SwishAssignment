using DogGroomingQueue.Application.Exceptions;
using DogGroomingQueue.Domain.Entities;
using DogGroomingQueue.Domain.Interfaces;
using DogGroomingQueue.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DogGroomingQueue.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppDbContext _context;

    public AppointmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AppointmentDetailView>> GetAllFromViewAsync()
    {
        return await _context.AppointmentDetailViews
            .OrderBy(a => a.ScheduledAt)
            .ToListAsync();
    }

    public async Task<AppointmentDetailView?> GetDetailFromViewAsync(int appointmentId)
    {
        return await _context.AppointmentDetailViews
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments.FindAsync(id);
    }

    public async Task<Appointment> CreateAsync(Appointment appointment)
    {
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    public async Task UpdateAsync(Appointment appointment)
    {
        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteViaStoredProcAsync(int appointmentId, int customerId)
    {
        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteAppointment @AppointmentId = {0}, @CustomerId = {1}",
                appointmentId, customerId);
        }
        catch (SqlException ex)
        {
            throw ex.State switch
            {
                1 => new NotFoundException("Appointment not found"),
                2 => new ForbiddenException("You do not own this appointment"),
                3 => new BusinessRuleException("Past appointments cannot be deleted"),
                4 => new BusinessRuleException("Same-day appointments cannot be deleted"),
                _ => new BusinessRuleException(ex.Message)
            };
        }
    }

    public async Task<int> GetPastAppointmentCountAsync(int customerId)
    {
        return await _context.Appointments
            .CountAsync(a => a.CustomerId == customerId && a.ScheduledAt < DateTime.UtcNow);
    }
}
