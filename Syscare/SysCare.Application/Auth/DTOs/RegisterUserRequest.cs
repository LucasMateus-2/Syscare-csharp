using System.ComponentModel.DataAnnotations;
using SysCare.Domain.Enums;

namespace SysCare.Application.Auth.DTOs;

public sealed record RegisterUserRequest(
    [Required(ErrorMessage = "Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de email inválido.")]
    string Email,

    [Required(ErrorMessage = "Senha é obrigatória.")]
    [MinLength(8, ErrorMessage = "Senha deve ter no mínimo 8 caracteres.")]
    string Password,

    [Required(ErrorMessage = "Papel (role) é obrigatório.")]
    string Role,

    Guid? RelatedPatientId,
    Guid? RelatedProfessionalId);