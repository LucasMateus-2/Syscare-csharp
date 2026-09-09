// API/Controllers/RecordsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SysCare.Application.Record;
using SysCare.Application.Record.DTOs;

namespace SysCare.API.Controllers;

[ApiController]
[Route("api/patients/{patientId:guid}/record")]
[Authorize]
public sealed class RecordsController : ControllerBase
{
    private readonly RecordUseCase _recordUseCase;

    public RecordsController(RecordUseCase recordUseCase)
    {
        _recordUseCase = recordUseCase;
    }

    [HttpPost("entries")]
    [Authorize(Roles = "Professional")]
    public async Task<ActionResult<MedicalRecordDto>> AddEntry(
        Guid patientId, AddRecordEntryRequest request)
    {
        var result = await _recordUseCase.AddEntryAsync(patientId, request);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Professional")]
    public async Task<ActionResult<MedicalRecordDto>> GetByPatient(Guid patientId)
    {
        var result = await _recordUseCase.GetByPatientIdAsync(patientId);
        return Ok(result);
    }
}