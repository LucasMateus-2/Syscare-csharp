using Microsoft.EntityFrameworkCore;
using SysCare.Domain.Auth;
using SysCare.Domain.Record;

using PatientEntity = SysCare.Domain.Patient.Patient;
using ProfessionalEntity = SysCare.Domain.Professional.Professional;
using AppointmentEntity = SysCare.Domain.Appointment.Appointment;

namespace SysCare.Infrastructure.Persistence;

public sealed class SysCareDbContext : DbContext
{
    public SysCareDbContext(DbContextOptions<SysCareDbContext> options) : base(options)
    {
    }

    public DbSet<PatientEntity> Patients => Set<PatientEntity>();
    public DbSet<ProfessionalEntity> Professionals => Set<ProfessionalEntity>();
    public DbSet<AppointmentEntity> Appointments => Set<AppointmentEntity>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SysCareDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}