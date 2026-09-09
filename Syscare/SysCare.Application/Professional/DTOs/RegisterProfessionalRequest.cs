namespace SysCare.Application.Professional.DTOs;

// Application/Professional/DTOs/RegisterProfessionalRequest.cs
using System.ComponentModel.DataAnnotations;



public sealed record RegisterProfessionalRequest(
    [Required(ErrorMessage = "Nome é obrigatório.")]
    [MaxLength(200)]
    string Name,

    [Required(ErrorMessage = "Número de registro (COREN) é obrigatório.")]
    string LicenseNumber,

    [Required(ErrorMessage = "Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de email inválido.")]
    string Email,

    [Required(ErrorMessage = "Telefone é obrigatório.")]
    string PhoneNumber);