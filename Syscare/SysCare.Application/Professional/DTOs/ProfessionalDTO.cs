namespace SysCare.Application.Professional.DTOs;



public sealed record ProfessionalDto(
    Guid Id,
    string Name,
    string LicenseNumber,
    string Email,
    string PhoneNumber,
    string Category,
    bool IsActive);