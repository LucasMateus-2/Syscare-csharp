using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AppointmentEntity = SysCare.Domain.Appointment.Appointment;

namespace SysCare.Infrastructure.Persistence.Configurations;

public sealed class AppointmentConfiguration : IEntityTypeConfiguration<AppointmentEntity>
{
    public void Configure(EntityTypeBuilder<AppointmentEntity> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.PatientId).IsRequired();
        builder.Property(a => a.ProfessionalId).IsRequired();

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(a => a.CancellationReason)
            .HasMaxLength(500);

        builder.Property(a => a.CreatedAt).IsRequired();

        builder.OwnsOne(a => a.TimeSlot, slot =>
        {
            slot.Property(s => s.StartsAt)
                .HasColumnName("StartsAt")
                .IsRequired();

            slot.Property(s => s.EndsAt)
                .HasColumnName("EndsAt")
                .IsRequired();
        });

        builder.HasIndex(a => a.ProfessionalId);
    }
}