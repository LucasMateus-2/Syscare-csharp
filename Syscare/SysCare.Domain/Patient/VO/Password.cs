


namespace SysCare.Domain.VO;
public class Password : IEquatable<Password>
{
    public string Hash { get; }
    public string PlainText { get; } // apenas para uso temporário

    private Password(string plainText, string hash)
    {
        PlainText = plainText;
        Hash = hash;
    }
    

    public static Password CreateFromHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("Hash não pode ser vazio.", nameof(hash));

        return new Password(string.Empty, hash);
    }

    private static bool IsStrong(string password)
    {
        // Mínimo 8 caracteres, com letras, números e caracteres especiais
        if (password.Length < 8) return false;

        var hasUpper = password.Any(char.IsUpper);
        var hasLower = password.Any(char.IsLower);
        var hasDigit = password.Any(char.IsDigit);
        var hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

        return hasUpper && hasLower && hasDigit && hasSpecial;
    }

    

    public override string ToString() => Hash;

    public bool Equals(Password? other) =>
        other is not null && Hash == other.Hash;

    public override bool Equals(object? obj) =>
        Equals(obj as Password);

    public override int GetHashCode() =>
        Hash.GetHashCode();

    public static implicit operator string(Password password) => password.Hash;

    public static bool operator ==(Password left, Password right) =>
        Equals(left, right);

    public static bool operator !=(Password left, Password right) =>
        !Equals(left, right);
}
