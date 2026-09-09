


using SysCare.Domain.Exceptions;
using SysCare.Domain.Shared;

namespace SysCare.Domain.Patient.VO;

public sealed class PhoneNumber : ValueObject
{
    public string Value { get; set; }

    private PhoneNumber(string value) => Value = value;

    public static PhoneNumber Create(string value)
    {
        var digitsOnly = new string(value.Where(char.IsDigit).ToArray());

        if (digitsOnly.Length < 10 || digitsOnly.Length > 11)
            throw new DomainException("Número de telefone inválido.");

        return new PhoneNumber(digitsOnly);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}