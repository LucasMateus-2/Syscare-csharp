using System.ComponentModel.DataAnnotations;

namespace SysCare.Application.Appointment.DTOs;

public sealed record CancelAppointmentRequest(
    [Required(ErrorMessage = "Motivo do cancelamento é obrigatório.")]
    [MaxLength(500)]
    string Reason);