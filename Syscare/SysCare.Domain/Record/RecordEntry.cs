
using SysCare.Domain.Enums;
using SysCare.Domain.Exceptions;
using SysCare.Domain.Shared;

namespace SysCare.Domain.Record;

public sealed class RecordEntry : Entity
{
    public string Notes { get; private set; }
    public Guid AuthoredByProfessionalId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    private RecordEntry ()
    {}
    private RecordEntry(
        Guid id,
        string notes,
        Guid authoredByProfessionalId) : base(id)
    {
        Notes = notes;
        AuthoredByProfessionalId = authoredByProfessionalId;
        CreatedAt = DateTime.UtcNow;
    }

    internal static RecordEntry Create(string notes, Guid authoredByProfessionalId)
    {
        if (string.IsNullOrWhiteSpace(notes))
            throw new DomainException("O conteúdo da entrada do prontuário é obrigatório.");

        return new RecordEntry(Guid.NewGuid(), notes.Trim(), authoredByProfessionalId);
    }
}