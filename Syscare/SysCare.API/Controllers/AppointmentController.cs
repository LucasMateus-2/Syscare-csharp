// API/Controllers/AppointmentsController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SysCare.Application.Appointment;
using SysCare.Application.Appointment.DTOs;

namespace SysCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AppointmentsController : ControllerBase
{
    private readonly AppointmentUseCase _appointmentUseCase;

    public AppointmentsController(AppointmentUseCase appointmentUseCase)
    {
        _appointmentUseCase = appointmentUseCase;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Receptionist,Patient")]
    public async Task<ActionResult<AppointmentDto>> Schedule(ScheduleAppointmentRequest request)
    {
        var result = await _appointmentUseCase.ScheduleAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AppointmentDto>> GetById(Guid id)
    {
        var result = await _appointmentUseCase.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpGet("patient/{patientId:guid}")]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetByPatient(Guid patientId)
    {
        var result = await _appointmentUseCase.GetByPatientIdAsync(patientId);
        return Ok(result);
    }

    [HttpGet("availability")]
    public async Task<ActionResult<IReadOnlyList<DateTime>>> GetAvailableSlots([FromQuery] DateOnly date)
    {
        var result = await _appointmentUseCase.GetAvailableSlotsAsync(date);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/confirm")]
    [Authorize(Roles = "Admin,Receptionist,Professional")]
    public async Task<ActionResult<AppointmentDto>> Confirm(Guid id)
    {
        var result = await _appointmentUseCase.ConfirmAsync(id);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<ActionResult<AppointmentDto>> Cancel(Guid id, CancelAppointmentRequest request)
    {
        var result = await _appointmentUseCase.CancelAsync(id, request);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/complete")]
    [Authorize(Roles = "Professional")]
    public async Task<ActionResult<AppointmentDto>> Complete(Guid id)
    {
        var result = await _appointmentUseCase.CompleteAsync(id);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/no-show")]
    [Authorize(Roles = "Professional,Receptionist")]
    public async Task<ActionResult<AppointmentDto>> MarkAsNoShow(Guid id)
    {
        var result = await _appointmentUseCase.MarkAsNoShowAsync(id);
        return Ok(result);
    }
}