namespace PrajaBhavan.Api.Constants;

public static class ShutterLateFineModes
{
    public const string PerDay = "PerDay";
    public const string PerMonth = "PerMonth";
    public const string PercentOfRentPerDay = "PercentOfRentPerDay";

    public static readonly HashSet<string> All =
        new(StringComparer.OrdinalIgnoreCase) { PerDay, PerMonth, PercentOfRentPerDay };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim());
}

public static class ShutterHikeTypes
{
    public const string Percent = "Percent";
    public const string Fixed = "Fixed";

    public static readonly HashSet<string> All =
        new(StringComparer.OrdinalIgnoreCase) { Percent, Fixed };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim());
}

public static class ShutterChargeAppliesTo
{
    public const string Rent = "Rent";
    public const string Maintenance = "Maintenance";
    public const string Both = "Both";

    public static readonly HashSet<string> All =
        new(StringComparer.OrdinalIgnoreCase) { Rent, Maintenance, Both };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim());
}