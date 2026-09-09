using System.ComponentModel.DataAnnotations;


namespace SysCare.Application.Patient.DTOs;

public sealed record RegisterPatientRequest(
    [Required(ErrorMessage = "Nome é obrigatório.")]
    [MaxLength(200)]
    string Name,

    [Required(ErrorMessage = "CPF é obrigatório.")]
    string Cpf,

    [Required(ErrorMessage = "Data de nascimento é obrigatória.")]
    DateOnly DateOfBirth,

    [Required(ErrorMessage = "Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de email inválido.")]
    string Email,

    [Required(ErrorMessage = "Telefone é obrigatório.")]
    string PhoneNumber);