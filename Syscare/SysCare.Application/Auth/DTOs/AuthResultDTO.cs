namespace SysCare.Application.Auth.DTOs;


public sealed record AuthResultDto(
    Guid UserId,
    string Email,
    string Role,
    string Token);