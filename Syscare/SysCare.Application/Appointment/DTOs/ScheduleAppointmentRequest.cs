using System.ComponentModel.DataAnnotations;

namespace SysCare.Application.Appointment.DTOs;

public sealed record ScheduleAppointmentRequest(
    [Required(ErrorMessage = "Paciente é obrigatório.")]
    Guid PatientId,

    [Required(ErrorMessage = "Data e hora do agendamento são obrigatórias.")]
    DateTime StartsAt);