using DogGroomingQueue.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DogGroomingQueue.Infrastructure.Data.Configurations;

public class HaircutTypeConfiguration : IEntityTypeConfiguration<HaircutType>
{
    public void Configure(EntityTypeBuilder<HaircutType> builder)
    {
        builder.ToTable("HaircutTypes");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Name).HasMaxLength(50).IsRequired();
        builder.Property(h => h.DurationMinutes).IsRequired();
        builder.Property(h => h.BasePriceILS).HasColumnType("decimal(10,2)").IsRequired();
    }
}
