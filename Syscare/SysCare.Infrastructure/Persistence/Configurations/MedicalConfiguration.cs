using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SysCare.Domain.Record;

namespace SysCare.Infrastructure.Persistence.Configurations;

public sealed class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        builder.ToTable("MedicalRecords");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.PatientId).IsRequired();
        builder.HasIndex(m => m.PatientId).IsUnique();

        builder.Metadata
            .FindNavigation(nameof(MedicalRecord.Entries))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(m => m.Entries, entry =>
        {
            entry.ToTable("RecordEntries");

            entry.WithOwner().HasForeignKey("MedicalRecordId");

            entry.HasKey(e => e.Id);

            entry.Property(e => e.Notes)
                .HasMaxLength(4000)
                .IsRequired();

            entry.Property(e => e.AuthoredByProfessionalId).IsRequired();

            entry.Property(e => e.CreatedAt).IsRequired();
        });
    }
}