using SysCare.Domain.Appointment.VO;
using SysCare.Domain.Enums;
using SysCare.Domain.Exceptions;
using SysCare.Domain.Record;
using SysCare.Domain.Shared;

namespace SysCare.Domain.Appointment;


public sealed class Appointment : Entity, IAggregateRoot
{
    public Guid PatientId { get; private set; }
    public Guid ProfessionalId { get; private set; }
    public AppointmentTimeSlot TimeSlot { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    private Appointment() : base()
    {}
    private Appointment(
        Guid id,
        Guid patientId,
        Guid professionalId,
        AppointmentTimeSlot timeSlot) : base(id)
    {
        PatientId = patientId;
        ProfessionalId = professionalId;
        TimeSlot = timeSlot;
        Status = AppointmentStatus.Scheduled;
        CreatedAt = DateTime.UtcNow;
    }

    public static Appointment Schedule(
        Guid patientId,
        Guid professionalId,
        DateTime startsAt,
        TimeSpan duration)
    {
        var timeSlot = AppointmentTimeSlot.Create(startsAt, duration);
        return new Appointment(Guid.NewGuid(), patientId, professionalId, timeSlot);
    }

    public void Confirm()
    {
        if (Status != AppointmentStatus.Scheduled)
            throw new DomainException("Somente agendamentos com status 'Agendado' podem ser confirmados.");

        Status = AppointmentStatus.Confirmed;
    }

    public void Cancel(string reason)
    {
        if (Status is AppointmentStatus.Completed or AppointmentStatus.Cancelled)
            throw new DomainException("Não é possível cancelar um agendamento já concluído ou cancelado.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Motivo do cancelamento é obrigatório.");

        Status = AppointmentStatus.Cancelled;
        CancellationReason = reason.Trim();
    }

    public void Complete()
    {
        if (Status != AppointmentStatus.Confirmed)
            throw new DomainException("Somente agendamentos confirmados podem ser concluídos.");

        Status = AppointmentStatus.Completed;
    }

    public void MarkAsNoShow()
    {
        if (Status != AppointmentStatus.Confirmed)
            throw new DomainException("Somente agendamentos confirmados podem ser marcados como falta.");

        Status = AppointmentStatus.NoShow;
    }

    public bool ConflictsWith(Appointment other)
    {
        return TimeSlot.Overlaps(other.TimeSlot);
    }
}