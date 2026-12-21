namespace PrajaBhavan.Api.Services;

using PrajaBhavan.Api.Constants;

public static class HallSessionScheduling
{
    private static readonly TimeSpan IstOffset = TimeSpan.FromHours(5) + TimeSpan.FromMinutes(30);

    public static decimal BillableFraction(string sessionSlot) =>
        string.Equals(sessionSlot, HallSessionSlots.FullDay, StringComparison.OrdinalIgnoreCase)
            ? 1m
            : 0.5m;

    public static (DateTime StartUtc, DateTime EndUtc) ToEventRangeUtc(DateOnly eventDate, string sessionSlot)
    {
        var (startLocal, endLocal) = sessionSlot switch
        {
            _ when string.Equals(sessionSlot, HallSessionSlots.Morning, StringComparison.OrdinalIgnoreCase)
                => (new TimeOnly(9, 0), new TimeOnly(14, 0)),
            _ when string.Equals(sessionSlot, HallSessionSlots.Evening, StringComparison.OrdinalIgnoreCase)
                => (new TimeOnly(15, 0), new TimeOnly(22, 0)),
            _ when string.Equals(sessionSlot, HallSessionSlots.FullDay, StringComparison.OrdinalIgnoreCase)
                => (new TimeOnly(9, 0), new TimeOnly(22, 0)),
            _ => throw new InvalidOperationException($"Unknown session slot: {sessionSlot}"),
        };

        var startUtc = IstToUtc(eventDate.ToDateTime(startLocal));
        var endUtc = IstToUtc(eventDate.ToDateTime(endLocal));
        return (startUtc, endUtc);
    }

    public static bool CanBook(string sessionSlot, IReadOnlyCollection<string> existingSlots)
    {
        var occupied = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var slot in existingSlots)
        {
            if (string.Equals(slot, HallSessionSlots.FullDay, StringComparison.OrdinalIgnoreCase))
            {
                occupied.Add(HallSessionSlots.Morning);
                occupied.Add(HallSessionSlots.Evening);
                occupied.Add(HallSessionSlots.FullDay);
            }
            else
            {
                occupied.Add(slot);
            }
        }

        if (string.Equals(sessionSlot, HallSessionSlots.FullDay, StringComparison.OrdinalIgnoreCase))
        {
            return occupied.Count == 0;
        }

        if (occupied.Contains(HallSessionSlots.FullDay))
        {
            return false;
        }

        return !occupied.Contains(sessionSlot);
    }

    public static string DescribeConflict(string sessionSlot)
    {
        return sessionSlot switch
        {
            _ when string.Equals(sessionSlot, HallSessionSlots.Morning, StringComparison.OrdinalIgnoreCase)
                => "Morning session is not available (already booked or full-day event).",
            _ when string.Equals(sessionSlot, HallSessionSlots.Evening, StringComparison.OrdinalIgnoreCase)
                => "Evening session is not available (already booked or full-day event).",
            _ when string.Equals(sessionSlot, HallSessionSlots.FullDay, StringComparison.OrdinalIgnoreCase)
                => "Full day is not available (one or both sessions are already booked).",
            _ => "Selected session is not available.",
        };
    }

    /// <summary>Day is fully booked when both sessions are taken.</summary>
    public static bool IsDayFullyBooked(IReadOnlyCollection<string> existingSlots)
    {
        var morningTaken = existingSlots.Any(s =>
            string.Equals(s, HallSessionSlots.Morning, StringComparison.OrdinalIgnoreCase)
            || string.Equals(s, HallSessionSlots.FullDay, StringComparison.OrdinalIgnoreCase));
        var eveningTaken = existingSlots.Any(s =>
            string.Equals(s, HallSessionSlots.Evening, StringComparison.OrdinalIgnoreCase)
            || string.Equals(s, HallSessionSlots.FullDay, StringComparison.OrdinalIgnoreCase));
        return morningTaken && eveningTaken;
    }

    public static bool HasAnyBooking(IReadOnlyCollection<string> existingSlots) => existingSlots.Count > 0;

    private static DateTime IstToUtc(DateTime istUnspecified)
    {
        var utc = istUnspecified - IstOffset;
        return DateTime.SpecifyKind(utc, DateTimeKind.Utc);
    }
}