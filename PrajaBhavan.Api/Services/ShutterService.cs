using PrajaBhavan.Api.DTOs.Shutters;
using PrajaBhavan.Api.Repositories;

namespace PrajaBhavan.Api.Services;

public interface IShutterService
{
    Task<IReadOnlyList<ShutterDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<ShutterDto> GetByIdAsync(int shutterId, CancellationToken cancellationToken);
    Task<ShutterDto> CreateAsync(CreateShutterRequest request, CancellationToken cancellationToken);
    Task<ShutterDto> UpdateAsync(int shutterId, UpdateShutterRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int shutterId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ShutterTenancyDto>> GetTenancyHistoryAsync(
        int shutterId,
        CancellationToken cancellationToken);
    Task<ShutterTenancyDto> AllocateAsync(
        int shutterId,
        AllocateShutterRequest request,
        CancellationToken cancellationToken);
    Task VacateAsync(int shutterId, VacateShutterRequest request, CancellationToken cancellationToken);
}

public sealed class ShutterService : IShutterService
{
    private readonly IShutterRepository _shutters;
    private readonly IShutterTenancyRepository _tenancies;

    public ShutterService(IShutterRepository shutters, IShutterTenancyRepository tenancies)
    {
        _shutters = shutters;
        _tenancies = tenancies;
    }

    public Task<IReadOnlyList<ShutterDto>> GetAllAsync(CancellationToken cancellationToken) =>
        _shutters.GetAllAsync(cancellationToken);

    public async Task<ShutterDto> GetByIdAsync(int shutterId, CancellationToken cancellationToken)
    {
        var shutter = await _shutters.GetByIdAsync(shutterId, cancellationToken)
            ?? throw new InvalidOperationException("Shutter was not found.");
        return shutter;
    }

    public async Task<ShutterDto> CreateAsync(CreateShutterRequest request, CancellationToken cancellationToken)
    {
        var record = ValidateUnit(
            request.ShutterNo,
            request.RentPerMonth,
            request.MaintenancePerMonth,
            request.ShutterFloorId);
        var id = await _shutters.CreateAsync(record, cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<ShutterDto> UpdateAsync(
        int shutterId,
        UpdateShutterRequest request,
        CancellationToken cancellationToken)
    {
        var record = ValidateUnit(
            request.ShutterNo,
            request.RentPerMonth,
            request.MaintenancePerMonth,
            request.ShutterFloorId);
        await _shutters.UpdateAsync(shutterId, record, cancellationToken);
        return await GetByIdAsync(shutterId, cancellationToken);
    }

    public async Task DeleteAsync(int shutterId, CancellationToken cancellationToken)
    {
        await GetByIdAsync(shutterId, cancellationToken);
        await _shutters.DeleteAsync(shutterId, cancellationToken);
    }

    public async Task<IReadOnlyList<ShutterTenancyDto>> GetTenancyHistoryAsync(
        int shutterId,
        CancellationToken cancellationToken)
    {
        await GetByIdAsync(shutterId, cancellationToken);
        return await _tenancies.GetByShutterIdAsync(shutterId, cancellationToken);
    }

    public async Task<ShutterTenancyDto> AllocateAsync(
        int shutterId,
        AllocateShutterRequest request,
        CancellationToken cancellationToken)
    {
        var shutter = await GetByIdAsync(shutterId, cancellationToken);
        if (shutter.IsOccupied)
        {
            throw new InvalidOperationException("Shutter is already occupied.");
        }

        ValidateTenant(
            request.TenantName,
            request.Mobile,
            request.Village,
            request.City,
            request.Pincode,
            request.State,
            request.AdvanceAmount);

        var rent = request.RentPerMonth ?? shutter.RentPerMonth;
        var maintenance = request.MaintenancePerMonth ?? shutter.MaintenancePerMonth;
        if (rent < 0 || maintenance < 0)
        {
            throw new InvalidOperationException("Rent and maintenance cannot be negative.");
        }

        var tenancyId = await _tenancies.AllocateAsync(
            new AllocateTenancyRecord(
                shutterId,
                request.TenantName.Trim(),
                request.Mobile.Trim(),
                request.Village.Trim(),
                request.City.Trim(),
                request.Pincode.Trim(),
                request.State.Trim(),
                rent,
                maintenance,
                request.AdvanceAmount,
                request.AllocatedDate),
            cancellationToken);

        var history = await _tenancies.GetByShutterIdAsync(shutterId, cancellationToken);
        return history.First(t => t.ShutterTenancyId == tenancyId);
    }

    public async Task VacateAsync(
        int shutterId,
        VacateShutterRequest request,
        CancellationToken cancellationToken)
    {
        await GetByIdAsync(shutterId, cancellationToken);
        await _tenancies.VacateAsync(shutterId, request.VacatedDate, cancellationToken);
    }

    private static ShutterUnitRecord ValidateUnit(
        string shutterNo,
        decimal rentPerMonth,
        decimal maintenancePerMonth,
        int? shutterFloorId)
    {
        if (string.IsNullOrWhiteSpace(shutterNo))
        {
            throw new InvalidOperationException("Shutter number is required.");
        }

        if (rentPerMonth < 0 || maintenancePerMonth < 0)
        {
            throw new InvalidOperationException("Amounts cannot be negative.");
        }

        if (shutterFloorId is < 1)
        {
            throw new InvalidOperationException("Floor is required.");
        }

        return new ShutterUnitRecord(shutterNo.Trim(), rentPerMonth, maintenancePerMonth, shutterFloorId);
    }

    private static void ValidateTenant(
        string tenantName,
        string mobile,
        string village,
        string city,
        string pincode,
        string state,
        decimal advanceAmount)
    {
        if (string.IsNullOrWhiteSpace(tenantName)
            || string.IsNullOrWhiteSpace(mobile)
            || string.IsNullOrWhiteSpace(village)
            || string.IsNullOrWhiteSpace(city)
            || string.IsNullOrWhiteSpace(pincode)
            || string.IsNullOrWhiteSpace(state))
        {
            throw new InvalidOperationException("Tenant name, mobile, and full address are required.");
        }

        if (advanceAmount < 0)
        {
            throw new InvalidOperationException("Advance amount cannot be negative.");
        }
    }
}