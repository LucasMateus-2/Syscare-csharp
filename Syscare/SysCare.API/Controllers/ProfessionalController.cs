// API/Controllers/ProfessionalsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SysCare.Application.Professional;
using SysCare.Application.Professional.DTOs;

namespace SysCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProfessionalsController : ControllerBase
{
    private readonly ProfessionalUseCase _professionalUseCase;

    public ProfessionalsController(ProfessionalUseCase professionalUseCase)
    {
        _professionalUseCase = professionalUseCase;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProfessionalDto>> Register(RegisterProfessionalRequest request)
    {
        var result = await _professionalUseCase.RegisterAsync(request);
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<ProfessionalDto>> GetTheOnlyProfessional()
    {
        var result = await _professionalUseCase.GetTheOnlyProfessionalAsync();
        return Ok(result);
    }

    [HttpPut("{id:guid}/contact")]
    [Authorize(Roles = "Admin,Professional")]
    public async Task<ActionResult<ProfessionalDto>> UpdateContactInfo(
        Guid id, UpdateProfessionalContactRequest request)
    {
        var result = await _professionalUseCase.UpdateContactInfoAsync(id, request);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        await _professionalUseCase.DeactivateAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:guid}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Activate(Guid id)
    {
        await _professionalUseCase.ActivateAsync(id);
        return NoContent();
    }
}