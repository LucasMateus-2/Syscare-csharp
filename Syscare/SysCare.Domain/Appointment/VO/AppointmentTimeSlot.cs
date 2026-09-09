using SysCare.Domain.Exceptions;

namespace SysCare.Domain.Appointment.VO;

// Domain/Appointment/ValueObjects/AppointmentTimeSlot.cs
using SysCare.Domain.Shared;



public sealed class AppointmentTimeSlot : ValueObject
{
    public DateTime StartsAt { get; }
    public DateTime EndsAt { get; }

    private AppointmentTimeSlot(DateTime startsAt, DateTime endsAt)
    {
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    public static AppointmentTimeSlot Create(DateTime startsAt, TimeSpan duration)
    {
        if (startsAt <= DateTime.UtcNow)
            throw new DomainException("Não é possível agendar em uma data/hora passada.");

        if (duration <= TimeSpan.Zero)
            throw new DomainException("Duração do agendamento inválida.");

        return new AppointmentTimeSlot(startsAt, startsAt.Add(duration));
    }

    public bool Overlaps(AppointmentTimeSlot other)
    {
        return StartsAt < other.EndsAt && other.StartsAt < EndsAt;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return StartsAt;
        yield return EndsAt;
    }
}