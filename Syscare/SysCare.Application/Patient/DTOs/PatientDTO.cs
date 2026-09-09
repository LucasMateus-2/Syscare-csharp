namespace SysCare.Application.Patient.DTOs;

public sealed record PatientDto(
    Guid Id,
    string Name,
    string Cpf,
    DateOnly DateOfBirth,
    string Email,
    string PhoneNumber,
    bool IsActive);