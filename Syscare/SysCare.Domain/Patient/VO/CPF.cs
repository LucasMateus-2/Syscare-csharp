// Domain/Patient/ValueObjects/Cpf.cs

using SysCare.Domain.Exceptions;
using SysCare.Domain.Shared;

namespace SysCare.Domain.Patient.VO;

public sealed class Cpf : ValueObject
{
    public string Value { get; }

    private Cpf(string value) => Value = value;

    public static Cpf Create(string value)
    {
        var digitsOnly = new string(value.Where(char.IsDigit).ToArray());

        if (digitsOnly.Length != 11)
            throw new DomainException("CPF inválido.");

        return new Cpf(digitsOnly);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}