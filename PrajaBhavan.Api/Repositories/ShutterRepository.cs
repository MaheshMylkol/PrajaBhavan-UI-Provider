using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.DTOs.Shutters;

namespace PrajaBhavan.Api.Repositories;

public sealed record ShutterUnitRecord(
    string ShutterNo,
    decimal RentPerMonth,
    decimal MaintenancePerMonth,
    int? ShutterFloorId);

public interface IShutterRepository
{
    Task<IReadOnlyList<ShutterDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<ShutterDto?> GetByIdAsync(int shutterId, CancellationToken cancellationToken);
    Task<int> CreateAsync(ShutterUnitRecord record, CancellationToken cancellationToken);
    Task UpdateAsync(int shutterId, ShutterUnitRecord record, CancellationToken cancellationToken);
    Task DeleteAsync(int shutterId, CancellationToken cancellationToken);
}

public sealed class ShutterRepository : IShutterRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ShutterRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<ShutterDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_Shutters_GetAll", connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var list = new List<ShutterDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(Map(reader));
        }

        return list;
    }

    public async Task<ShutterDto?> GetByIdAsync(int shutterId, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_Shutters_GetById", connection);
        command.Parameters.AddWithValue("@ShutterId", shutterId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return Map(reader);
    }

    public async Task<int> CreateAsync(ShutterUnitRecord record, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_Shutters_Create", connection);
        command.Parameters.AddWithValue("@ShutterNo", record.ShutterNo);
        command.Parameters.AddWithValue("@RentPerMonth", record.RentPerMonth);
        command.Parameters.AddWithValue("@MaintenancePerMonth", record.MaintenancePerMonth);
        command.Parameters.AddWithValue(
            "@ShutterFloorId",
            (object?)record.ShutterFloorId ?? DBNull.Value);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    public async Task UpdateAsync(int shutterId, ShutterUnitRecord record, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_Shutters_Update", connection);
        command.Parameters.AddWithValue("@ShutterId", shutterId);
        command.Parameters.AddWithValue("@ShutterNo", record.ShutterNo);
        command.Parameters.AddWithValue("@RentPerMonth", record.RentPerMonth);
        command.Parameters.AddWithValue("@MaintenancePerMonth", record.MaintenancePerMonth);
        command.Parameters.AddWithValue("@ShutterFloorId", record.ShutterFloorId ?? 0);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(int shutterId, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_Shutters_Delete", connection);
        command.Parameters.AddWithValue("@ShutterId", shutterId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static ShutterDto Map(SqlDataReader reader) =>
        new()
        {
            ShutterId = reader.GetInt32(0),
            ShutterNo = reader.GetString(1),
            RentPerMonth = reader.GetDecimal(2),
            MaintenancePerMonth = reader.GetDecimal(3),
            CreatedUtc = reader.GetDateTime(4),
            UpdatedUtc = reader.GetDateTime(5),
            ShutterTenancyId = reader.IsDBNull(6) ? null : reader.GetInt32(6),
            TenantName = reader.IsDBNull(7) ? null : reader.GetString(7),
            Mobile = reader.IsDBNull(8) ? null : reader.GetString(8),
            Village = reader.IsDBNull(9) ? null : reader.GetString(9),
            City = reader.IsDBNull(10) ? null : reader.GetString(10),
            Pincode = reader.IsDBNull(11) ? null : reader.GetString(11),
            State = reader.IsDBNull(12) ? null : reader.GetString(12),
            AdvanceAmount = reader.IsDBNull(13) ? null : reader.GetDecimal(13),
            AllocatedDate = reader.IsDBNull(14) ? null : DateOnly.FromDateTime(reader.GetDateTime(14)),
            IsOccupied = reader.GetBoolean(15),
            ShutterFloorId = reader.GetInt32(16),
            FloorName = reader.GetString(17),
        };
}