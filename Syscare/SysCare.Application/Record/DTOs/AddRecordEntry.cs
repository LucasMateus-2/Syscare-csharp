using System.ComponentModel.DataAnnotations;

namespace SysCare.Application.Record.DTOs;

public sealed record AddRecordEntryRequest(
    [Required(ErrorMessage = "O conteúdo da entrada é obrigatório.")]
    [MaxLength(4000)]
    string Notes,

    [Required(ErrorMessage = "Profissional responsável é obrigatório.")]
    Guid ProfessionalId);