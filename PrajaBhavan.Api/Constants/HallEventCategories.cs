namespace PrajaBhavan.Api.Constants;

public static class HallEventCategories
{
    public const string Marriage = "Marriage";
    public const string Reception = "Reception";
    public const string HalfSareeFunction = "Half Saree Function";
    public const string DhotiFunction = "Dhoti Function";
    public const string CradleCeremony = "Cradle Ceremony";
    public const string DashaDinaKarma = "Dasha Dina Karma";
    public const string Others = "Others";

    public static readonly string[] All =
    [
        Marriage,
        Reception,
        HalfSareeFunction,
        DhotiFunction,
        CradleCeremony,
        DashaDinaKarma,
        Others,
    ];

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value)
        && All.Any(c => string.Equals(c, value.Trim(), StringComparison.Ordinal));
}