namespace PrajaBhavan.Api.Repositories;

using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.DTOs.Admin;

public interface IPackageTypePricingRepository
{
    Task<IReadOnlyList<PackageTypeDto>> GetPackageTypesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PackageTypePricingDto>> GetAllPricingAsync(CancellationToken cancellationToken);

    Task<PackageTypePricingDto?> ResolveAsync(
        bool isMemberBooking,
        string? eventTypeCode,
        CancellationToken cancellationToken);

    Task<PackageTypePricingDto> UpdatePricingAsync(
        int packageTypePricingId,
        UpdatePackageTypePricingRequest request,
        CancellationToken cancellationToken);

    Task<PackageTypePricingDto> CreatePricingAsync(
        CreatePackageTypePricingRequest request,
        CancellationToken cancellationToken);

    Task DeletePricingAsync(int packageTypePricingId, CancellationToken cancellationToken);
}

public sealed class PackageTypePricingRepository : IPackageTypePricingRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public PackageTypePricingRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<PackageTypeDto>> GetPackageTypesAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_PackageTypes_GetActive", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var list = new List<PackageTypeDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new PackageTypeDto
            {
                PackageTypeId = reader.GetInt32(0),
                PackageTypeCode = reader.GetString(1),
                DisplayName = reader.GetString(2),
                RequiresEventType = reader.GetBoolean(3),
                SortOrder = reader.GetInt32(4),
                IsActive = reader.GetBoolean(5),
                UpdatedUtc = reader.GetDateTime(6),
            });
        }

        return list;
    }

    public async Task<IReadOnlyList<PackageTypePricingDto>> GetAllPricingAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_PackageTypePricing_GetAll", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var list = new List<PackageTypePricingDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(MapPricing(reader));
        }

        return list;
    }

    public async Task<PackageTypePricingDto?> ResolveAsync(
        bool isMemberBooking,
        string? eventTypeCode,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_PackageTypePricing_Resolve", connection);
        command.Parameters.AddWithValue("@IsMemberBooking", isMemberBooking);
        command.Parameters.AddWithValue(
            "@EventTypeCode",
            string.IsNullOrWhiteSpace(eventTypeCode) ? DBNull.Value : eventTypeCode.Trim());

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return MapPricing(reader);
    }

    public async Task<PackageTypePricingDto> UpdatePricingAsync(
        int packageTypePricingId,
        UpdatePackageTypePricingRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_PackageTypePricing_Update", connection);
        command.Parameters.AddWithValue("@PackageTypePricingId", packageTypePricingId);
        command.Parameters.AddWithValue("@HallCharge", request.HallCharge);
        command.Parameters.AddWithValue("@LabourCharge", request.LabourCharge);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Package pricing was not found.");
        }

        return MapPricing(reader);
    }

    public async Task<PackageTypePricingDto> CreatePricingAsync(
        CreatePackageTypePricingRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_PackageTypePricing_Create", connection);
        command.Parameters.AddWithValue("@PackageTypeId", request.PackageTypeId);
        command.Parameters.AddWithValue(
            "@EventTypeCode",
            string.IsNullOrWhiteSpace(request.EventTypeCode) ? DBNull.Value : request.EventTypeCode.Trim());
        command.Parameters.AddWithValue("@HallCharge", request.HallCharge);
        command.Parameters.AddWithValue("@LabourCharge", request.LabourCharge);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Package pricing could not be created.");
        }

        return MapPricing(reader);
    }

    public async Task DeletePricingAsync(int packageTypePricingId, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_PackageTypePricing_Delete",
            connection);
        command.Parameters.AddWithValue("@PackageTypePricingId", packageTypePricingId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static PackageTypePricingDto MapPricing(SqlDataReader reader) =>
        new()
        {
            PackageTypePricingId = reader.GetInt32(0),
            PackageTypeId = reader.GetInt32(1),
            PackageTypeCode = reader.GetString(2),
            PackageTypeDisplayName = reader.GetString(3),
            RequiresEventType = reader.GetBoolean(4),
            EventTypeCode = reader.IsDBNull(5) ? null : reader.GetString(5),
            EventTypeDisplayName = reader.IsDBNull(6) ? null : reader.GetString(6),
            HallCharge = reader.GetDecimal(7),
            LabourCharge = reader.GetDecimal(8),
            LabourCount = reader.GetInt32(9),
            UpdatedUtc = reader.GetDateTime(10),
        };
}