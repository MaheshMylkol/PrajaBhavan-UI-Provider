using PrajaBhavan.Api.Constants;
using PrajaBhavan.Api.DTOs.Shutters;

namespace PrajaBhavan.Api.Services;

internal static class ShutterRentLateFineCalculator
{
    public static int GetOverdueDays(DateOnly collectionDate, int dueDay)
    {
        var year = collectionDate.Year;
        var month = collectionDate.Month;
        var clampedDueDay = Math.Min(Math.Max(dueDay, 1), DateTime.DaysInMonth(year, month));
        var dueDate = new DateOnly(year, month, clampedDueDay);
        if (collectionDate <= dueDate)
        {
            return 0;
        }

        return collectionDate.DayNumber - dueDate.DayNumber;
    }

    public static decimal CalculateSuggestedLateFine(
        DateOnly collectionDate,
        decimal rentPerMonth,
        decimal maintenancePerMonth,
        ShutterBillingSettingsDto settings)
    {
        var overdueRentDays = GetOverdueDays(collectionDate, settings.RentDueDay);
        var overdueMaintDays = GetOverdueDays(collectionDate, settings.MaintenanceDueDay);
        var overdueDays = Math.Max(overdueRentDays, overdueMaintDays);
        if (overdueDays <= 0 || settings.LateFineValue <= 0)
        {
            return 0;
        }

        return CalculateFineAmount(
            overdueDays,
            rentPerMonth,
            maintenancePerMonth,
            settings.LateFineMode,
            settings.LateFineValue,
            settings.LateFineAppliesTo,
            overdueRentDays,
            overdueMaintDays);
    }

    private static decimal CalculateFineAmount(
        int maxOverdueDays,
        decimal rentPerMonth,
        decimal maintenancePerMonth,
        string lateFineMode,
        decimal lateFineValue,
        string appliesTo,
        int overdueRentDays,
        int overdueMaintDays)
    {
        if (maxOverdueDays <= 0)
        {
            return 0;
        }

        if (lateFineMode.Equals(ShutterLateFineModes.PerMonth, StringComparison.OrdinalIgnoreCase))
        {
            return FineOnBase(lateFineValue, rentPerMonth, maintenancePerMonth, appliesTo, useFullAmount: true);
        }

        if (lateFineMode.Equals(ShutterLateFineModes.PercentOfRentPerDay, StringComparison.OrdinalIgnoreCase))
        {
            var rentPart = overdueRentDays > 0
                ? rentPerMonth * (lateFineValue / 100m) * overdueRentDays
                : 0m;
            var maintPart = 0m;
            if (appliesTo.Equals(ShutterChargeAppliesTo.Maintenance, StringComparison.OrdinalIgnoreCase)
                || appliesTo.Equals(ShutterChargeAppliesTo.Both, StringComparison.OrdinalIgnoreCase))
            {
                maintPart = overdueMaintDays > 0
                    ? maintenancePerMonth * (lateFineValue / 100m) * overdueMaintDays
                    : 0m;
            }

            if (appliesTo.Equals(ShutterChargeAppliesTo.Rent, StringComparison.OrdinalIgnoreCase))
            {
                return Math.Round(rentPart, 0);
            }

            if (appliesTo.Equals(ShutterChargeAppliesTo.Maintenance, StringComparison.OrdinalIgnoreCase))
            {
                return Math.Round(maintPart, 0);
            }

            return Math.Round(rentPart + maintPart, 0);
        }

        // PerDay — fixed amount per overdue day
        var perDay = lateFineValue;
        var rentFine = overdueRentDays > 0 && AppliesToRent(appliesTo) ? perDay * overdueRentDays : 0m;
        var maintFine = overdueMaintDays > 0 && AppliesToMaintenance(appliesTo) ? perDay * overdueMaintDays : 0m;

        if (appliesTo.Equals(ShutterChargeAppliesTo.Both, StringComparison.OrdinalIgnoreCase))
        {
            return Math.Round(rentFine + maintFine, 0);
        }

        if (AppliesToRent(appliesTo))
        {
            return Math.Round(perDay * overdueRentDays, 0);
        }

        return Math.Round(perDay * overdueMaintDays, 0);
    }

    private static decimal FineOnBase(
        decimal fineValue,
        decimal rentPerMonth,
        decimal maintenancePerMonth,
        string appliesTo,
        bool useFullAmount)
    {
        if (appliesTo.Equals(ShutterChargeAppliesTo.Both, StringComparison.OrdinalIgnoreCase))
        {
            return fineValue;
        }

        if (AppliesToRent(appliesTo))
        {
            return fineValue;
        }

        return fineValue;
    }

    private static bool AppliesToRent(string appliesTo) =>
        appliesTo.Equals(ShutterChargeAppliesTo.Rent, StringComparison.OrdinalIgnoreCase)
        || appliesTo.Equals(ShutterChargeAppliesTo.Both, StringComparison.OrdinalIgnoreCase);

    private static bool AppliesToMaintenance(string appliesTo) =>
        appliesTo.Equals(ShutterChargeAppliesTo.Maintenance, StringComparison.OrdinalIgnoreCase)
        || appliesTo.Equals(ShutterChargeAppliesTo.Both, StringComparison.OrdinalIgnoreCase);
}