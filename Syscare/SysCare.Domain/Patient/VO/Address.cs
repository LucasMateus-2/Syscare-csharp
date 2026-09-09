namespace SysCare.Domain.VO;

public class Address : IEquatable<Address>
{
    public string Street { get; }
    public string Number { get; }
    public string? Complement { get; }
    public string Neighborhood { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }
    public string Country { get; }

    public Address(
        string street,
        string number,
        string neighborhood,
        string city,
        string state,
        string zipCode,
        string? complement = null,
        string country = "Brasil")
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Rua não pode ser vazia.", nameof(street));
        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Número não pode ser vazio.", nameof(number));
        if (string.IsNullOrWhiteSpace(neighborhood))
            throw new ArgumentException("Bairro não pode ser vazio.", nameof(neighborhood));
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("Cidade não pode ser vazia.", nameof(city));
        if (string.IsNullOrWhiteSpace(state))
            throw new ArgumentException("Estado não pode ser vazio.", nameof(state));
        if (string.IsNullOrWhiteSpace(zipCode))
            throw new ArgumentException("CEP não pode ser vazio.", nameof(zipCode));

        Street = street.Trim();
        Number = number.Trim();
        Complement = complement?.Trim();
        Neighborhood = neighborhood.Trim();
        City = city.Trim();
        State = state.Trim().ToUpper();
        ZipCode = zipCode.Trim().Replace("-", "");
        Country = country.Trim();
    }

    public override string ToString() =>
        $"{Street}, {Number}{(string.IsNullOrEmpty(Complement) ? "" : $" - {Complement}")}, {Neighborhood} - {City}/{State}, {ZipCode}";

    public bool Equals(Address? other) =>
        other is not null &&
        Street == other.Street &&
        Number == other.Number &&
        Complement == other.Complement &&
        Neighborhood == other.Neighborhood &&
        City == other.City &&
        State == other.State &&
        ZipCode == other.ZipCode &&
        Country == other.Country;

    public override bool Equals(object? obj) =>
        Equals(obj as Address);

    public override int GetHashCode() =>
        HashCode.Combine(Street, Number, Complement, Neighborhood, City, State, ZipCode, Country);

    public static bool operator ==(Address left, Address right) =>
        Equals(left, right);

    public static bool operator !=(Address left, Address right) =>
        !Equals(left, right);
}
