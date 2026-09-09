using SysCare.Application.Professional.DTOs;
using SysCare.Domain.Exceptions;

// Application/Professional/ProfessionalUseCase.cs
using SysCare.Application.Professional.DTOs;
using SysCare.Domain.Professional;
using ProfessionalEntity = SysCare.Domain.Professional.Professional;

namespace SysCare.Application.Professional;

public sealed class ProfessionalUseCase
{
    private readonly IProfessionalRepository _professionalRepository;

    public ProfessionalUseCase(IProfessionalRepository professionalRepository)
    {
        _professionalRepository = professionalRepository;
    }

    public async Task<ProfessionalDto> RegisterAsync(RegisterProfessionalRequest request)
    {
        var alreadyExists = await _professionalRepository.ExistsAsync();
        if (alreadyExists)
            throw new ConflictException("Já existe um profissional cadastrado no sistema.");

        var professional = ProfessionalEntity.Create(
            request.Name,
            request.LicenseNumber,
            request.Email,
            request.PhoneNumber);

        await _professionalRepository.AddAsync(professional);

        return ToDto(professional);
    }

    public async Task<ProfessionalDto> GetTheOnlyProfessionalAsync()
    {
        var professional = await _professionalRepository.GetTheOnlyProfessionalAsync()
            ?? throw new NotFoundException("Nenhum profissional cadastrado no sistema.");

        return ToDto(professional);
    }

    public async Task<ProfessionalDto> UpdateContactInfoAsync(
        Guid id, UpdateProfessionalContactRequest request)
    {
        var professional = await _professionalRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Profissional não encontrado.");

        professional.UpdateContactInfo(request.Email, request.PhoneNumber);
        await _professionalRepository.UpdateAsync(professional);

        return ToDto(professional);
    }

    public async Task DeactivateAsync(Guid id)
    {
        var professional = await _professionalRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Profissional não encontrado.");

        professional.Deactivate();
        await _professionalRepository.UpdateAsync(professional);
    }

    public async Task ActivateAsync(Guid id)
    {
        var professional = await _professionalRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Profissional não encontrado.");

        professional.Activate();
        await _professionalRepository.UpdateAsync(professional);
    }

    private static ProfessionalDto ToDto(ProfessionalEntity professional) => new(
        professional.Id,
        professional.Name,
        professional.ProfessionalLicenseNumber.Value,
        professional.Email.Value,
        professional.PhoneNumber.Value,
        professional.Category.ToString(),
        professional.IsActive);
}