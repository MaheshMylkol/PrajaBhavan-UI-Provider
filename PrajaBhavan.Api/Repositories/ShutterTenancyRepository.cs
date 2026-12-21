using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.DTOs.Shutters;

namespace PrajaBhavan.Api.Repositories;

public sealed record AllocateTenancyRecord(
    int ShutterId,
    string TenantName,
    string Mobile,
    string Village,
    string City,
    string Pincode,
    string State,
    decimal RentPerMonth,
    decimal MaintenancePerMonth,
    decimal AdvanceAmount,
    DateOnly AllocatedDate);

public interface IShutterTenancyRepository
{
    Task<ShutterTenancyDto?> GetByIdAsync(int shutterTenancyId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShutterTenancyDto>> GetByShutterIdAsync(
        int shutterId,
        CancellationToken cancellationToken);

    Task<int> AllocateAsync(AllocateTenancyRecord record, CancellationToken cancellationToken);

    Task VacateAsync(int shutterId, DateOnly vacatedDate, CancellationToken cancellationToken);
}

public sealed class ShutterTenancyRepository : IShutterTenancyRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ShutterTenancyRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<ShutterTenancyDto?> GetByIdAsync(
        int shutterTenancyId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterTenancies_GetById", connection);
        command.Parameters.AddWithValue("@ShutterTenancyId", shutterTenancyId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return Map(reader);
    }

    public async Task<IReadOnlyList<ShutterTenancyDto>> GetByShutterIdAsync(
        int shutterId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_ShutterTenancies_GetByShutterId",
            connection);
        command.Parameters.AddWithValue("@ShutterId", shutterId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var list = new List<ShutterTenancyDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(Map(reader));
        }

        return list;
    }

    public async Task<int> AllocateAsync(AllocateTenancyRecord record, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterTenancies_Allocate", connection);
        command.Parameters.AddWithValue("@ShutterId", record.ShutterId);
        command.Parameters.AddWithValue("@TenantName", record.TenantName);
        command.Parameters.AddWithValue("@Mobile", record.Mobile);
        command.Parameters.AddWithValue("@Village", record.Village);
        command.Parameters.AddWithValue("@City", record.City);
        command.Parameters.AddWithValue("@Pincode", record.Pincode);
        command.Parameters.AddWithValue("@State", record.State);
        command.Parameters.AddWithValue("@RentPerMonth", record.RentPerMonth);
        command.Parameters.AddWithValue("@MaintenancePerMonth", record.MaintenancePerMonth);
        command.Parameters.AddWithValue("@AdvanceAmount", record.AdvanceAmount);
        command.Parameters.AddWithValue("@AllocatedDate", record.AllocatedDate.ToDateTime(TimeOnly.MinValue));

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    public async Task VacateAsync(int shutterId, DateOnly vacatedDate, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterTenancies_Vacate", connection);
        command.Parameters.AddWithValue("@ShutterId", shutterId);
        command.Parameters.AddWithValue("@VacatedDate", vacatedDate.ToDateTime(TimeOnly.MinValue));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static ShutterTenancyDto Map(SqlDataReader reader) =>
        new()
        {
            ShutterTenancyId = reader.GetInt32(0),
            ShutterId = reader.GetInt32(1),
            TenantName = reader.GetString(2),
            Mobile = reader.GetString(3),
            Village = reader.GetString(4),
            City = reader.GetString(5),
            Pincode = reader.GetString(6),
            State = reader.GetString(7),
            RentPerMonth = reader.GetDecimal(8),
            MaintenancePerMonth = reader.GetDecimal(9),
            AdvanceAmount = reader.GetDecimal(10),
            AllocatedDate = DateOnly.FromDateTime(reader.GetDateTime(11)),
            VacatedDate = reader.IsDBNull(12) ? null : DateOnly.FromDateTime(reader.GetDateTime(12)),
            CreatedUtc = reader.GetDateTime(13),
        };
}