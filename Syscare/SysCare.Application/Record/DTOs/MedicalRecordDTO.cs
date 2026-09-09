namespace SysCare.Application.Record.DTOs;

public sealed record MedicalRecordDto(
    Guid Id,
    Guid PatientId,
    IReadOnlyList<RecordEntryDto> Entries);