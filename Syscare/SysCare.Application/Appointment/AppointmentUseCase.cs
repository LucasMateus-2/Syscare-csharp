// Application/Appointment/AppointmentUseCase.cs
using SysCare.Application.Appointment.DTOs;
using SysCare.Domain.Appointment;
using SysCare.Domain.Appointment.Services;
using SysCare.Domain.Exceptions;
using SysCare.Domain.Patient;
using SysCare.Domain.Professional;
using AppointmentEntity = SysCare.Domain.Appointment.Appointment;

namespace SysCare.Application.Appointment;

public sealed class AppointmentUseCase
{
    private static readonly TimeSpan DefaultDuration = TimeSpan.FromMinutes(30);

    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IProfessionalRepository _professionalRepository;

    public AppointmentUseCase(
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IProfessionalRepository professionalRepository)
    {
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _professionalRepository = professionalRepository;
    }

    public async Task<AppointmentDto> ScheduleAsync(ScheduleAppointmentRequest request)
    {
        var patient = await _patientRepository.GetByIdAsync(request.PatientId)
            ?? throw new NotFoundException("Paciente não encontrado.");

        var professional = await _professionalRepository.GetTheOnlyProfessionalAsync()
            ?? throw new NotFoundException("Nenhum profissional cadastrado no sistema.");

        var newAppointment = AppointmentEntity.Schedule(
            patient.Id, professional.Id, request.StartsAt, DefaultDuration);

        var dayStart = request.StartsAt.Date;
        var dayEnd = dayStart.AddDays(1);
        var appointmentsOnDay = await _appointmentRepository.GetByDateRangeAsync(dayStart, dayEnd);

        var hasConflict = appointmentsOnDay
            .Where(a => a.Status is not (AppointmentStatus.Cancelled or AppointmentStatus.NoShow))
            .Any(a => a.ConflictsWith(newAppointment));

        if (hasConflict)
            throw new ConflictException("Já existe um agendamento nesse horário.");

        await _appointmentRepository.AddAsync(newAppointment);

        return ToDto(newAppointment);
    }

    public async Task<AppointmentDto> ConfirmAsync(Guid id)
    {
        var appointment = await GetOrThrowAsync(id);
        appointment.Confirm();
        await _appointmentRepository.UpdateAsync(appointment);
        return ToDto(appointment);
    }

    public async Task<AppointmentDto> CancelAsync(Guid id, CancelAppointmentRequest request)
    {
        var appointment = await GetOrThrowAsync(id);
        appointment.Cancel(request.Reason);
        await _appointmentRepository.UpdateAsync(appointment);
        return ToDto(appointment);
    }

    public async Task<AppointmentDto> CompleteAsync(Guid id)
    {
        var appointment = await GetOrThrowAsync(id);
        appointment.Complete();
        await _appointmentRepository.UpdateAsync(appointment);
        return ToDto(appointment);
    }

    public async Task<AppointmentDto> MarkAsNoShowAsync(Guid id)
    {
        var appointment = await GetOrThrowAsync(id);
        appointment.MarkAsNoShow();
        await _appointmentRepository.UpdateAsync(appointment);
        return ToDto(appointment);
    }

    public async Task<AppointmentDto> GetByIdAsync(Guid id)
    {
        var appointment = await GetOrThrowAsync(id);
        return ToDto(appointment);
    }

    public async Task<IReadOnlyList<AppointmentDto>> GetByPatientIdAsync(Guid patientId)
    {
        var appointments = await _appointmentRepository.GetByPatientIdAsync(patientId);
        return appointments.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<DateTime>> GetAvailableSlotsAsync(DateOnly date)
    {
        var professional = await _professionalRepository.GetTheOnlyProfessionalAsync()
            ?? throw new NotFoundException("Nenhum profissional cadastrado no sistema.");

        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);
        var appointmentsOnDay = await _appointmentRepository.GetByDateRangeAsync(dayStart, dayEnd);

        var occupiedSlots = appointmentsOnDay
            .Where(a => a.Status is not (AppointmentStatus.Cancelled or AppointmentStatus.NoShow))
            .Select(a => a.TimeSlot)
            .ToList();

        return AvailabilityCalculator.CalculateFreeSlots(date, DefaultDuration, occupiedSlots);
    }

    private async Task<AppointmentEntity> GetOrThrowAsync(Guid id)
    {
        return await _appointmentRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Agendamento não encontrado.");
    }

    private static AppointmentDto ToDto(AppointmentEntity appointment) => new(
        appointment.Id, appointment.PatientId, appointment.ProfessionalId,
        appointment.TimeSlot.StartsAt, appointment.TimeSlot.EndsAt,
        appointment.Status.ToString(), appointment.CancellationReason);
}