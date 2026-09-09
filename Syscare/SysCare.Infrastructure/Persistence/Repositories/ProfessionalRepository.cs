// Infrastructure/Persistence/Repositories/ProfessionalRepository.cs
using Microsoft.EntityFrameworkCore;
using SysCare.Domain.Professional;
using ProfessionalEntity = SysCare.Domain.Professional.Professional;

namespace SysCare.Infrastructure.Persistence.Repositories;

public sealed class ProfessionalRepository : IProfessionalRepository
{
    private readonly SysCareDbContext _context;

    public ProfessionalRepository(SysCareDbContext context)
    {
        _context = context;
    }

    public async Task<ProfessionalEntity?> GetByIdAsync(Guid id)
    {
        return await _context.Professionals
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<ProfessionalEntity?> GetTheOnlyProfessionalAsync()
    {
        return await _context.Professionals
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsAsync()
    {
        return await _context.Professionals.AnyAsync();
    }

    public async Task AddAsync(ProfessionalEntity professional)
    {
        await _context.Professionals.AddAsync(professional);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ProfessionalEntity professional)
    {
        _context.Professionals.Update(professional);
        await _context.SaveChangesAsync();
    }
}