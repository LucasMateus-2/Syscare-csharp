using Microsoft.EntityFrameworkCore;


using SysCare.Domain.VO;

namespace SysCare.Infrastructure.Persistence.Repositories;
using PatientEntity = SysCare.Domain.Patient.Patient;
public sealed class PatientRepository : IPatientRepository
{
    private readonly SysCareDbContext _context;

    public PatientRepository(SysCareDbContext context)
    {
        _context = context;
    }

    public async Task<PatientEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Patients
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PatientEntity?> GetByCpfAsync(string cpf)
    {
        var digitsOnly = new string(cpf.Where(char.IsDigit).ToArray());

        return await _context.Patients
            .FirstOrDefaultAsync(p => p.Cpf.Value == digitsOnly);
    }

    public async Task<IReadOnlyList<PatientEntity>> GetAllAsync()
    {
        return await _context.Patients
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task AddAsync(PatientEntity patient)
    {
        await _context.Patients.AddAsync(patient);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PatientEntity patient)
    {
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync();
    }
}