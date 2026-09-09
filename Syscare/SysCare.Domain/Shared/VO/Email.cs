using SysCare.Domain.Exceptions;

namespace SysCare.Domain.Shared.VO;



public sealed class Email : ValueObject
{
    public string Value { get; set; }

    private Email(string value) => Value = value;

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            throw new DomainException("Email inválido.");

        return new Email(value.Trim().ToLowerInvariant());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}