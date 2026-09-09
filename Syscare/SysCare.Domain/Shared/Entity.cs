namespace SysCare.Domain.Shared;

public abstract class Entity
{
    public Guid Id { get; protected set; }

    protected Entity(Guid id)
    {
        Id = id;
    }

    // Construtor exclusivo para o EF Core materializar entidades a partir do banco.
    // O EF preenche Id e as demais propriedades via reflexão logo em seguida.
    protected Entity() { }

    public override bool Equals(object? obj)
    {
        if (obj is not Entity other) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;
        return Id == other.Id;
    }

    public override int GetHashCode() => Id.GetHashCode();
}