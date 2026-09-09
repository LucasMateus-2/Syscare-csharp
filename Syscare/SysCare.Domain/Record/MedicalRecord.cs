
using SysCare.Domain.Shared;

namespace SysCare.Domain.Record;


public sealed class MedicalRecord : Entity, IAggregateRoot
{
    private readonly List<RecordEntry> _entries = new();

    public Guid PatientId { get; private set; }
    public IReadOnlyCollection<RecordEntry> Entries => _entries.AsReadOnly();
    
    private MedicalRecord()
    {}
    private MedicalRecord(Guid id, Guid patientId) : base(id)
    {
        PatientId = patientId;
    }

    public static MedicalRecord CreateFor(Guid patientId)
    {
        return new MedicalRecord(Guid.NewGuid(), patientId);
    }

    public void AddEntry(string notes, Guid authoredByProfessionalId)
    {
        var entry = RecordEntry.Create(notes, authoredByProfessionalId);
        _entries.Add(entry);
    }
}