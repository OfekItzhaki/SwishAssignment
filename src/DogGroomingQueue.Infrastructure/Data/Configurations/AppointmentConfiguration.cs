using DogGroomingQueue.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DogGroomingQueue.Infrastructure.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.ScheduledAt).IsRequired();
        builder.Property(a => a.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(a => a.CustomerId).HasDatabaseName("IX_Appointments_CustomerId");
        builder.HasIndex(a => a.ScheduledAt).HasDatabaseName("IX_Appointments_ScheduledAt");

        builder.HasOne(a => a.HaircutType)
            .WithMany(h => h.Appointments)
            .HasForeignKey(a => a.HaircutTypeId);
    }
}
