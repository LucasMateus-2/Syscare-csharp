// Infrastructure/Persistence/Configurations/ProfessionalConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProfessionalEntity = SysCare.Domain.Professional.Professional;

namespace SysCare.Infrastructure.Persistence.Configurations;

public sealed class ProfessionalConfiguration : IEntityTypeConfiguration<ProfessionalEntity>
{
    public void Configure(EntityTypeBuilder<ProfessionalEntity> builder)
    {
        builder.ToTable("Professionals");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(p => p.Category)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(p => p.IsActive)
            .IsRequired();

        builder.OwnsOne(p => p.ProfessionalLicenseNumber, license =>
        {
            license.Property(l => l.Value)
                .HasColumnName("LicenseNumber")
                .HasMaxLength(50)
                .IsRequired();

            license.HasIndex(l => l.Value).IsUnique();
        });

        builder.OwnsOne(p => p.Email, email =>
        {
            email.Property(e => e.Value)
                .HasColumnName("Email")
                .HasMaxLength(320)
                .IsRequired();
        });

        builder.OwnsOne(p => p.PhoneNumber, phone =>
        {
            phone.Property(ph => ph.Value)
                .HasColumnName("PhoneNumber")
                .HasMaxLength(11)
                .IsRequired();
        });
    }
}