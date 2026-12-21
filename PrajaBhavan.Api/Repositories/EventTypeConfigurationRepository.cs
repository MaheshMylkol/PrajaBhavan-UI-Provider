namespace PrajaBhavan.Api.Repositories;

using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.DTOs.Admin;

public interface IEventTypeConfigurationRepository
{
    Task<IReadOnlyList<EventTypeConfigurationDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<EventTypeConfigurationDto> UpdateAsync(
        string eventTypeCode,
        UpdateEventTypeConfigurationRequest request,
        CancellationToken cancellationToken);

    Task<EventTypeConfigurationDto> CreateAsync(
        CreateEventTypeConfigurationRequest request,
        CancellationToken cancellationToken);

    Task DeleteAsync(string eventTypeCode, CancellationToken cancellationToken);
}

public sealed class EventTypeConfigurationRepository : IEventTypeConfigurationRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public EventTypeConfigurationRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<EventTypeConfigurationDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_EventTypeConfigurations_GetAll",
            connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var list = new List<EventTypeConfigurationDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(Map(reader));
        }

        return list;
    }

    public async Task<EventTypeConfigurationDto> UpdateAsync(
        string eventTypeCode,
        UpdateEventTypeConfigurationRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_EventTypeConfigurations_Update",
            connection);
        command.Parameters.AddWithValue("@EventTypeCode", eventTypeCode);
        command.Parameters.AddWithValue("@DisplayName", request.DisplayName.Trim());
        command.Parameters.AddWithValue(
            "@MinMemberCount",
            (object?)request.MinMemberCount ?? DBNull.Value);
        command.Parameters.AddWithValue(
            "@MaxMemberCount",
            (object?)request.MaxMemberCount ?? DBNull.Value);
        command.Parameters.AddWithValue("@LabourCount", request.LabourCount);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Event type configuration was not found.");
        }

        return Map(reader);
    }

    public async Task<EventTypeConfigurationDto> CreateAsync(
        CreateEventTypeConfigurationRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_EventTypeConfigurations_Create",
            connection);
        command.Parameters.AddWithValue("@EventTypeCode", request.EventTypeCode.Trim());
        command.Parameters.AddWithValue("@DisplayName", request.DisplayName.Trim());
        command.Parameters.AddWithValue(
            "@MinMemberCount",
            (object?)request.MinMemberCount ?? DBNull.Value);
        command.Parameters.AddWithValue(
            "@MaxMemberCount",
            (object?)request.MaxMemberCount ?? DBNull.Value);
        command.Parameters.AddWithValue("@LabourCount", request.LabourCount);
        command.Parameters.AddWithValue("@SortOrder", DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Event type configuration could not be created.");
        }

        return Map(reader);
    }

    public async Task DeleteAsync(string eventTypeCode, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_EventTypeConfigurations_Delete",
            connection);
        command.Parameters.AddWithValue("@EventTypeCode", eventTypeCode);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static EventTypeConfigurationDto Map(SqlDataReader reader) =>
        new()
        {
            EventTypeConfigurationId = reader.GetInt32(0),
            EventTypeCode = reader.GetString(1),
            DisplayName = reader.GetString(2),
            MinMemberCount = reader.IsDBNull(3) ? null : reader.GetInt32(3),
            MaxMemberCount = reader.IsDBNull(4) ? null : reader.GetInt32(4),
            LabourCount = reader.GetInt32(5),
            SortOrder = reader.GetInt32(6),
            IsActive = reader.GetBoolean(7),
            UpdatedUtc = reader.GetDateTime(8),
        };
}