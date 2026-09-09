using SysCare.Domain.Appointment.VO;

namespace SysCare.Domain.Appointment.Services;

public static class AvailabilityCalculator
{
    private static readonly TimeOnly WorkDayStart = new(8, 0);
    private static readonly TimeOnly WorkDayEnd = new(18, 0);

    public static IReadOnlyList<DateTime> CalculateFreeSlots(
        DateOnly date,
        TimeSpan slotDuration,
        IReadOnlyList<AppointmentTimeSlot> occupiedSlots)
    {
        var freeSlots = new List<DateTime>();
        var cursor = date.ToDateTime(WorkDayStart);
        var dayEnd = date.ToDateTime(WorkDayEnd);

        while (cursor.Add(slotDuration) <= dayEnd)
        {
            var candidate = AppointmentTimeSlot.Create(cursor, slotDuration);
            var isFree = !occupiedSlots.Any(occupied => occupied.Overlaps(candidate));

            if (isFree)
                freeSlots.Add(cursor);

            cursor = cursor.Add(slotDuration);
        }

        return freeSlots;
    }
}