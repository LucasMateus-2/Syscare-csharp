using SysCare.Domain.Record;

using Microsoft.EntityFrameworkCore;


namespace SysCare.Infrastructure.Persistence.Repositories;

public sealed class MedicalRecordRepository : IMedicalRecordRepository
{
    private readonly SysCareDbContext _context;

    public MedicalRecordRepository(SysCareDbContext context)
    {
        _context = context;
    }

    public async Task<MedicalRecord?> GetByPatientIdAsync(Guid patientId)
    {
        return await _context.MedicalRecords
            .Include(m => m.Entries)
            .FirstOrDefaultAsync(m => m.PatientId == patientId);
    }

    public async Task AddAsync(MedicalRecord medicalRecord)
    {
        await _context.MedicalRecords.AddAsync(medicalRecord);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MedicalRecord medicalRecord)
    {
        _context.MedicalRecords.Update(medicalRecord);
        await _context.SaveChangesAsync();
    }
}