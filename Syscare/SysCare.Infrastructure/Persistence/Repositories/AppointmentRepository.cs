// Infrastructure/Persistence/Repositories/AppointmentRepository.cs
using Microsoft.EntityFrameworkCore;
using SysCare.Domain.Appointment;
using AppointmentEntity = SysCare.Domain.Appointment.Appointment;

namespace SysCare.Infrastructure.Persistence.Repositories;

public sealed class AppointmentRepository : IAppointmentRepository
{
    private readonly SysCareDbContext _context;

    public AppointmentRepository(SysCareDbContext context)
    {
        _context = context;
    }

    public async Task<AppointmentEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IReadOnlyList<AppointmentEntity>> GetByPatientIdAsync(Guid patientId)
    {
        return await _context.Appointments
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.TimeSlot.StartsAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<AppointmentEntity>> GetByDateRangeAsync(DateTime start, DateTime end)
    {
        return await _context.Appointments
            .Where(a => a.TimeSlot.StartsAt >= start && a.TimeSlot.StartsAt < end)
            .OrderBy(a => a.TimeSlot.StartsAt)
            .ToListAsync();
    }

    public async Task AddAsync(AppointmentEntity appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(AppointmentEntity appointment)
    {
        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
    }
}