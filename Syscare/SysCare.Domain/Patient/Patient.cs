using SysCare.Domain.Enums;
using SysCare.Domain.Exceptions;
using SysCare.Domain.Record;

// Domain/Patient/Patient.cs
using SysCare.Domain.Shared;
using SysCare.Domain.Patient.VO;
using SysCare.Domain.Shared.VO;
using SysCare.Domain.VO;

namespace SysCare.Domain.Patient;

public sealed class Patient : Entity, IAggregateRoot
{
    public string Name { get; private set; }
    public Cpf Cpf { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    public Email Email { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }
    public bool IsActive { get; private set; }
    private Patient()
    {}
    private Patient(
        Guid id,
        string name,
        Cpf cpf,
        DateOnly dateOfBirth,
        Email email,
        PhoneNumber phoneNumber) : base(id)
    {
        Name = name;
        Cpf = cpf;
        DateOfBirth = dateOfBirth;
        Email = email;
        PhoneNumber = phoneNumber;
        IsActive = true;
    }

    public static Patient Create(
        string name,
        string cpf,
        DateOnly dateOfBirth,
        string email,
        string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Nome do paciente é obrigatório.");

        if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new DomainException("Data de nascimento inválida.");

        return new Patient(
            Guid.NewGuid(),
            name.Trim(),
            Cpf.Create(cpf),
            dateOfBirth,
            Email.Create(email),
            PhoneNumber.Create(phoneNumber));
    }

    public void UpdateContactInfo(string email, string phoneNumber)
    {
        Email = Email.Create(email);
        PhoneNumber = PhoneNumber.Create(phoneNumber);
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