
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SysCare.Application.Patient;
using SysCare.Application.Patient.DTOs;

namespace SysCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class PatientsController : ControllerBase
{
    private readonly PatientUseCase _patientUseCase;

    public PatientsController(PatientUseCase patientUseCase)
    {
        _patientUseCase = patientUseCase;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<ActionResult<PatientDto>> Register(RegisterPatientRequest request)
    {
        var result = await _patientUseCase.RegisterAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PatientDto>> GetById(Guid id)
    {
        var result = await _patientUseCase.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Receptionist,Professional")]
    public async Task<ActionResult<IReadOnlyList<PatientDto>>> GetAll()
    {
        var result = await _patientUseCase.GetAllAsync();
        return Ok(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        await _patientUseCase.DeactivateAsync(id);
        return NoContent();
    }
}