using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.DTOs.Shutters;

namespace PrajaBhavan.Api.Repositories;

public interface IShutterBillingRepository
{
    Task<IReadOnlyList<ShutterFloorDto>> ListFloorsAsync(CancellationToken cancellationToken);

    Task<ShutterFloorDto> CreateFloorAsync(string name, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShutterBillingSettingsDto>> ListSettingsAsync(CancellationToken cancellationToken);

    Task<ShutterBillingSettingsDto> GetSettingsAsync(int shutterFloorId, CancellationToken cancellationToken);

    Task UpdateSettingsAsync(
        UpdateShutterBillingSettingsRequest request,
        CancellationToken cancellationToken);

    Task<int> ApplyRentHikeAsync(
        ApplyShutterRentHikeRequest request,
        CancellationToken cancellationToken);
}

public sealed class ShutterBillingRepository : IShutterBillingRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ShutterBillingRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<ShutterFloorDto>> ListFloorsAsync(CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterFloors_List", connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var list = new List<ShutterFloorDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new ShutterFloorDto
            {
                ShutterFloorId = reader.GetInt32(0),
                Name = reader.GetString(1),
                DisplayOrder = reader.GetInt32(2),
            });
        }

        return list;
    }

    public async Task<ShutterFloorDto> CreateFloorAsync(string name, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterFloors_Create", connection);
        command.Parameters.AddWithValue("@Name", name);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Could not create floor.");
        }

        return new ShutterFloorDto
        {
            ShutterFloorId = reader.GetInt32(0),
            Name = reader.GetString(1),
            DisplayOrder = reader.GetInt32(2),
        };
    }

    public async Task<IReadOnlyList<ShutterBillingSettingsDto>> ListSettingsAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterBillingSettings_List", connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var list = new List<ShutterBillingSettingsDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(MapSettings(reader));
        }

        return list;
    }

    public async Task<ShutterBillingSettingsDto> GetSettingsAsync(
        int shutterFloorId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterBillingSettings_Get", connection);
        command.Parameters.AddWithValue("@ShutterFloorId", shutterFloorId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Billing settings were not found.");
        }

        return MapSettings(reader);
    }

    public async Task UpdateSettingsAsync(
        UpdateShutterBillingSettingsRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterBillingSettings_Update", connection);
        command.Parameters.AddWithValue("@ShutterFloorId", request.ShutterFloorId);
        command.Parameters.AddWithValue("@RentDueDay", request.RentDueDay);
        command.Parameters.AddWithValue("@MaintenanceDueDay", request.MaintenanceDueDay);
        command.Parameters.AddWithValue("@DefaultRentPerMonth", request.DefaultRentPerMonth);
        command.Parameters.AddWithValue("@DefaultMaintenancePerMonth", request.DefaultMaintenancePerMonth);
        command.Parameters.AddWithValue("@LateFineMode", request.LateFineMode);
        command.Parameters.AddWithValue("@LateFineValue", request.LateFineValue);
        command.Parameters.AddWithValue("@LateFineAppliesTo", request.LateFineAppliesTo);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<int> ApplyRentHikeAsync(
        ApplyShutterRentHikeRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterRentHike_Apply", connection);
        command.Parameters.AddWithValue("@HikeType", request.HikeType);
        command.Parameters.AddWithValue("@HikeValue", request.HikeValue);
        command.Parameters.AddWithValue("@AppliesTo", request.AppliesTo);
        command.Parameters.AddWithValue("@EffectiveFrom", request.EffectiveFrom.ToDateTime(TimeOnly.MinValue));
        command.Parameters.AddWithValue("@UpdateActiveTenancies", request.UpdateActiveTenancies);
        var floorId = request.ShutterFloorIds.Count > 0 ? request.ShutterFloorIds[0] : 0;
        command.Parameters.AddWithValue("@ShutterFloorId", floorId);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    private static ShutterBillingSettingsDto MapSettings(SqlDataReader reader) =>
        new()
        {
            ShutterFloorId = reader.GetInt32(0),
            FloorName = reader.GetString(1),
            RentDueDay = reader.GetInt32(2),
            MaintenanceDueDay = reader.GetInt32(3),
            DefaultRentPerMonth = reader.GetDecimal(4),
            DefaultMaintenancePerMonth = reader.GetDecimal(5),
            LateFineMode = reader.GetString(6),
            LateFineValue = reader.GetDecimal(7),
            LateFineAppliesTo = reader.GetString(8),
            UpdatedUtc = reader.GetDateTime(9),
        };
}