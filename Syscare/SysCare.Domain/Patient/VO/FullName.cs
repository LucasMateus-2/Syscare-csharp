namespace SysCare.Domain.VO;


public class FullName : IEquatable<FullName>
{
    public string Value { get; }

    public FullName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Nome completo não pode ser vazio.", nameof(value));

        var trimmed = value.Trim();
        if (trimmed.Length < 3)
            throw new ArgumentException("Nome completo deve ter pelo menos 3 caracteres.");

        if (trimmed.Split(' ').Length < 2)
            throw new ArgumentException("Nome completo deve conter pelo menos nome e sobrenome.");

        Value = trimmed;
    }

    public string FirstName => Value.Split(' ')[0];
    public string LastName => string.Join(" ", Value.Split(' ').Skip(1));

    public override string ToString() => Value;

    public bool Equals(FullName? other) =>
        other is not null && Value == other.Value;

    public override bool Equals(object? obj) =>
        Equals(obj as FullName);

    public override int GetHashCode() =>
        Value.GetHashCode();

    public static implicit operator string(FullName name) => name.Value;
    public static explicit operator FullName(string value) => new(value);

    public static bool operator ==(FullName left, FullName right) =>
        Equals(left, right);

    public static bool operator !=(FullName left, FullName right) =>
        !Equals(left, right);
}
