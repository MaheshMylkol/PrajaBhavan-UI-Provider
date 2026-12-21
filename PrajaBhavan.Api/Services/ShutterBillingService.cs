using PrajaBhavan.Api.Constants;
using PrajaBhavan.Api.DTOs.Shutters;
using PrajaBhavan.Api.Repositories;

namespace PrajaBhavan.Api.Services;

public interface IShutterBillingService
{
    Task<IReadOnlyList<ShutterBillingSettingsDto>> ListSettingsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ShutterFloorDto>> ListFloorsAsync(CancellationToken cancellationToken);

    Task<ShutterFloorDto> CreateFloorAsync(string name, CancellationToken cancellationToken);

    Task<ShutterBillingSettingsDto> GetSettingsAsync(int shutterFloorId, CancellationToken cancellationToken);

    Task<ShutterBillingSettingsDto> UpdateSettingsAsync(
        UpdateShutterBillingSettingsRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ShutterRentHikePreviewRow>> PreviewRentHikeAsync(
        ApplyShutterRentHikeRequest request,
        CancellationToken cancellationToken);

    Task<ApplyShutterRentHikeResponse> ApplyRentHikeAsync(
        ApplyShutterRentHikeRequest request,
        CancellationToken cancellationToken);
}

public sealed class ShutterBillingService : IShutterBillingService
{
    private readonly IShutterBillingRepository _billing;
    private readonly IShutterRepository _shutters;

    public ShutterBillingService(
        IShutterBillingRepository billing,
        IShutterRepository shutters)
    {
        _billing = billing;
        _shutters = shutters;
    }

    public Task<IReadOnlyList<ShutterFloorDto>> ListFloorsAsync(CancellationToken cancellationToken) =>
        _billing.ListFloorsAsync(cancellationToken);

    public async Task<ShutterFloorDto> CreateFloorAsync(string name, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("Floor name is required.");
        }

        return await _billing.CreateFloorAsync(name.Trim(), cancellationToken);
    }

    public Task<IReadOnlyList<ShutterBillingSettingsDto>> ListSettingsAsync(CancellationToken cancellationToken) =>
        _billing.ListSettingsAsync(cancellationToken);

    public Task<ShutterBillingSettingsDto> GetSettingsAsync(
        int shutterFloorId,
        CancellationToken cancellationToken) =>
        _billing.GetSettingsAsync(shutterFloorId, cancellationToken);

    public async Task<ShutterBillingSettingsDto> UpdateSettingsAsync(
        UpdateShutterBillingSettingsRequest request,
        CancellationToken cancellationToken)
    {
        ValidateSettings(request);
        await _billing.UpdateSettingsAsync(request, cancellationToken);
        return await _billing.GetSettingsAsync(request.ShutterFloorId, cancellationToken);
    }

    public async Task<IReadOnlyList<ShutterRentHikePreviewRow>> PreviewRentHikeAsync(
        ApplyShutterRentHikeRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHike(request);
        var floorIds = NormalizeFloorIds(request.ShutterFloorIds);
        var shutters = await _shutters.GetAllAsync(cancellationToken);
        return shutters
            .Where(shutter => floorIds.Contains(shutter.ShutterFloorId))
            .Select(shutter => BuildPreviewRow(shutter, request))
            .ToList();
    }

    public async Task<ApplyShutterRentHikeResponse> ApplyRentHikeAsync(
        ApplyShutterRentHikeRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHike(request);
        var floorIds = NormalizeFloorIds(request.ShutterFloorIds);
        var eventIds = new List<int>();
        foreach (var floorId in floorIds)
        {
            var single = new ApplyShutterRentHikeRequest
            {
                ShutterFloorIds = [floorId],
                HikeType = request.HikeType,
                HikeValue = request.HikeValue,
                AppliesTo = request.AppliesTo,
                EffectiveFrom = request.EffectiveFrom,
                UpdateActiveTenancies = request.UpdateActiveTenancies,
            };
            eventIds.Add(await _billing.ApplyRentHikeAsync(single, cancellationToken));
        }

        return new ApplyShutterRentHikeResponse
        {
            ShutterRentHikeEventId = eventIds.Count > 0 ? eventIds[0] : 0,
            ShutterRentHikeEventIds = eventIds,
        };
    }

    internal static ShutterRentHikePreviewRow BuildPreviewRow(
        ShutterDto shutter,
        ApplyShutterRentHikeRequest request)
    {
        var (newRent, newMaint) = ComputeHike(
            shutter.RentPerMonth,
            shutter.MaintenancePerMonth,
            request.HikeType,
            request.HikeValue,
            request.AppliesTo);

        return new ShutterRentHikePreviewRow
        {
            ShutterId = shutter.ShutterId,
            ShutterNo = shutter.ShutterNo,
            OldRentPerMonth = shutter.RentPerMonth,
            NewRentPerMonth = newRent,
            OldMaintenancePerMonth = shutter.MaintenancePerMonth,
            NewMaintenancePerMonth = newMaint,
        };
    }

    internal static (decimal Rent, decimal Maintenance) ComputeHike(
        decimal oldRent,
        decimal oldMaint,
        string hikeType,
        decimal hikeValue,
        string appliesTo)
    {
        var newRent = oldRent;
        var newMaint = oldMaint;

        if (appliesTo.Equals(ShutterChargeAppliesTo.Rent, StringComparison.OrdinalIgnoreCase)
            || appliesTo.Equals(ShutterChargeAppliesTo.Both, StringComparison.OrdinalIgnoreCase))
        {
            newRent = ApplyHikeToAmount(oldRent, hikeType, hikeValue);
        }

        if (appliesTo.Equals(ShutterChargeAppliesTo.Maintenance, StringComparison.OrdinalIgnoreCase)
            || appliesTo.Equals(ShutterChargeAppliesTo.Both, StringComparison.OrdinalIgnoreCase))
        {
            newMaint = ApplyHikeToAmount(oldMaint, hikeType, hikeValue);
        }

        return (newRent, newMaint);
    }

    private static decimal ApplyHikeToAmount(decimal amount, string hikeType, decimal hikeValue) =>
        hikeType.Equals(ShutterHikeTypes.Percent, StringComparison.OrdinalIgnoreCase)
            ? Math.Round(amount * (1 + hikeValue / 100m), 0)
            : amount + hikeValue;

    private static void ValidateSettings(UpdateShutterBillingSettingsRequest request)
    {
        if (request.ShutterFloorId < 1)
        {
            throw new InvalidOperationException("Floor is required.");
        }

        if (request.RentDueDay is < 1 or > 31 || request.MaintenanceDueDay is < 1 or > 31)
        {
            throw new InvalidOperationException("Due day must be between 1 and 31.");
        }

        if (!ShutterLateFineModes.IsValid(request.LateFineMode))
        {
            throw new InvalidOperationException("Invalid late fine mode.");
        }

        if (!ShutterChargeAppliesTo.IsValid(request.LateFineAppliesTo))
        {
            throw new InvalidOperationException("Invalid late fine applies-to value.");
        }

        if (request.LateFineValue < 0)
        {
            throw new InvalidOperationException("Late fine value cannot be negative.");
        }

        if (request.DefaultRentPerMonth < 0 || request.DefaultMaintenancePerMonth < 0)
        {
            throw new InvalidOperationException("Default rent and maintenance cannot be negative.");
        }
    }

    private static IReadOnlyList<int> NormalizeFloorIds(IReadOnlyList<int> floorIds) =>
        floorIds.Where(id => id > 0).Distinct().ToList();

    private static void ValidateHike(ApplyShutterRentHikeRequest request)
    {
        if (NormalizeFloorIds(request.ShutterFloorIds).Count == 0)
        {
            throw new InvalidOperationException("Select at least one floor.");
        }

        if (!ShutterHikeTypes.IsValid(request.HikeType))
        {
            throw new InvalidOperationException("Hike type must be Percent or Fixed.");
        }

        if (!ShutterChargeAppliesTo.IsValid(request.AppliesTo))
        {
            throw new InvalidOperationException("Applies-to must be Rent, Maintenance, or Both.");
        }

        if (request.HikeValue < 0)
        {
            throw new InvalidOperationException("Hike value cannot be negative.");
        }
    }
}