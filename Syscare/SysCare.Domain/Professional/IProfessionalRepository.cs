using SysCare.Domain.Enums;
using DayOfWeek = System.DayOfWeek;

namespace SysCare.Domain.Professional;
public interface IProfessionalRepository
{
    Task<Professional?> GetByIdAsync(Guid id);
    Task<Professional?> GetTheOnlyProfessionalAsync();
    Task<bool> ExistsAsync();
    Task AddAsync(Professional professional);
    Task UpdateAsync(Professional professional);
}
