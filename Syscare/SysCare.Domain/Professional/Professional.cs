// Domain/Professional/Professional.cs

using SysCare.Domain.Exceptions;
using SysCare.Domain.Patient.VO;
using SysCare.Domain.Professional.ValueObjects;
using SysCare.Domain.Shared;
using SysCare.Domain.Shared.VO;

namespace SysCare.Domain.Professional;

public sealed class Professional : Entity, IAggregateRoot
{
    public string Name { get; private set; }
    public ProfessionalLicenseNumber ProfessionalLicenseNumber { get; private set; } // COREN
    public Email Email { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }
    public ProfessionalCategory Category { get; private set; }
    public bool IsActive { get; private set; }
    
    private Professional(){}
    private Professional(
        Guid id,
        string name,
        string professionalLicenseNumber,
        string email,
        string phoneNumber,
        ProfessionalCategory category) : base(id)
    {
        Name = name;
        ProfessionalLicenseNumber.Value = professionalLicenseNumber;
        Email.Value = email;
        PhoneNumber.Value = phoneNumber;
        Category = category;
        IsActive = true;
    }

    public static Professional Create(
        string name,
        string professionalLicenseNumber,
        string email,
        string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Nome do profissional é obrigatório.");

        if (string.IsNullOrWhiteSpace(professionalLicenseNumber))
            throw new DomainException("Número de registro profissional (COREN) é obrigatório.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("Email do profissional é inválido.");

        return new Professional(
            Guid.NewGuid(),
            name.Trim(),
            professionalLicenseNumber.Trim(),
            email.Trim().ToLowerInvariant(),
            phoneNumber.Trim(),
            ProfessionalCategory.Nurse);
    }

    public void UpdateContactInfo(string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("Email do profissional é inválido.");

        Email.Value = email.Trim().ToLowerInvariant();
        PhoneNumber.Value = phoneNumber.Trim();
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}