// Domain/Professional/ValueObjects/ProfessionalLicenseNumber.cs

using SysCare.Domain.Exceptions;
using SysCare.Domain.Shared;

namespace SysCare.Domain.Professional.ValueObjects;

public sealed class ProfessionalLicenseNumber : ValueObject
{
    public string Value { get; set; }

    private ProfessionalLicenseNumber(string value) => Value = value;

    public static ProfessionalLicenseNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Número de registro profissional (COREN) é obrigatório.");

        return new ProfessionalLicenseNumber(value.Trim());
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}