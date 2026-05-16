using DogGroomingQueue.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DogGroomingQueue.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<HaircutType> HaircutTypes => Set<HaircutType>();
    public DbSet<AppointmentDetailView> AppointmentDetailViews => Set<AppointmentDetailView>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<AppointmentDetailView>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_AppointmentDetails");
        });
    }
}
