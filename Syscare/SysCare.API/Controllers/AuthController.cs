
// API/Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using SysCare.Application.Auth;
using SysCare.Application.Auth.DTOs;

namespace SysCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly AuthUseCase _authUseCase;

    public AuthController(AuthUseCase authUseCase)
    {
        _authUseCase = authUseCase;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResultDto>> Register(RegisterUserRequest request)
    {
        var result = await _authUseCase.RegisterAsync(request);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResultDto>> Login(LoginRequest request)
    {
        var result = await _authUseCase.LoginAsync(request);
        return Ok(result);
    }
}