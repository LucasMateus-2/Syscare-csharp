namespace SysCare.Application.Appointment.DTOs;

public sealed record AppointmentDto(
    Guid Id,
    Guid PatientId,
    Guid ProfessionalId,
    DateTime StartsAt,
    DateTime EndsAt,
    string Status,
    string? CancellationReason);