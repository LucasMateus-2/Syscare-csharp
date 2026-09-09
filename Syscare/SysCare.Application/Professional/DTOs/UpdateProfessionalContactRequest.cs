// Application/Professional/DTOs/UpdateProfessionalContactRequest.cs
using System.ComponentModel.DataAnnotations;

namespace SysCare.Application.Professional.DTOs;

public sealed record UpdateProfessionalContactRequest(
    [Required(ErrorMessage = "Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de email inválido.")]
    string Email,

    [Required(ErrorMessage = "Telefone é obrigatório.")]
    string PhoneNumber);