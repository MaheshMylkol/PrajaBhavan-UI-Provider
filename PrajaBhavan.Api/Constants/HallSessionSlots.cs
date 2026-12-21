namespace PrajaBhavan.Api.Constants;

public static class HallSessionSlots
{
    public const string Morning = "Morning";
    public const string Evening = "Evening";
    public const string FullDay = "FullDay";

    public static readonly HashSet<string> All = new(StringComparer.OrdinalIgnoreCase)
    {
        Morning,
        Evening,
        FullDay,
    };

    public static bool TryNormalize(string? value, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        foreach (var slot in All)
        {
            if (string.Equals(slot, value.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                normalized = slot;
                return true;
            }
        }

        return false;
    }
}