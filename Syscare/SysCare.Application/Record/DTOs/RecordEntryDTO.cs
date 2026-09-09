namespace SysCare.Application.Record.DTOs;

public sealed record RecordEntryDto(
    Guid Id,
    string Notes,
    Guid AuthoredByProfessionalId,
    DateTime CreatedAt);