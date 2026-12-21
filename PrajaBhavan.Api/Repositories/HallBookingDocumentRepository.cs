using System.Data;
using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;

namespace PrajaBhavan.Api.Repositories;

public sealed record HallBookingDocumentRecord(
    int HallBookingDocumentId,
    int HallBookingId,
    string DocumentType,
    string StoredRelativePath,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    DateTime UploadedUtc);

public interface IHallBookingDocumentRepository
{
    Task<IReadOnlyList<HallBookingDocumentRecord>> GetByBookingIdAsync(
        int hallBookingId,
        CancellationToken cancellationToken);

    Task<HallBookingDocumentRecord?> GetByIdAsync(
        int hallBookingDocumentId,
        int hallBookingId,
        CancellationToken cancellationToken);

    Task<HallBookingDocumentRecord> UpsertAsync(
        int hallBookingId,
        string documentType,
        string storedRelativePath,
        string originalFileName,
        string contentType,
        long fileSizeBytes,
        CancellationToken cancellationToken);
}

public sealed class HallBookingDocumentRepository : IHallBookingDocumentRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public HallBookingDocumentRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<HallBookingDocumentRecord>> GetByBookingIdAsync(
        int hallBookingId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_HallBookingDocuments_GetByBookingId",
            connection);
        command.Parameters.AddWithValue("@HallBookingId", hallBookingId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var list = new List<HallBookingDocumentRecord>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(Map(reader));
        }

        return list;
    }

    public async Task<HallBookingDocumentRecord?> GetByIdAsync(
        int hallBookingDocumentId,
        int hallBookingId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_HallBookingDocuments_GetById",
            connection);
        command.Parameters.AddWithValue("@HallBookingDocumentId", hallBookingDocumentId);
        command.Parameters.AddWithValue("@HallBookingId", hallBookingId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return Map(reader);
    }

    public async Task<HallBookingDocumentRecord> UpsertAsync(
        int hallBookingId,
        string documentType,
        string storedRelativePath,
        string originalFileName,
        string contentType,
        long fileSizeBytes,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_HallBookingDocuments_Upsert",
            connection);
        command.Parameters.AddWithValue("@HallBookingId", hallBookingId);
        command.Parameters.AddWithValue("@DocumentType", documentType);
        command.Parameters.AddWithValue("@StoredRelativePath", storedRelativePath);
        command.Parameters.AddWithValue("@OriginalFileName", originalFileName);
        command.Parameters.AddWithValue("@ContentType", contentType);
        command.Parameters.AddWithValue("@FileSizeBytes", fileSizeBytes);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Document save failed.");
        }

        return Map(reader);
    }

    private static HallBookingDocumentRecord Map(SqlDataReader reader) =>
        new(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetString(5),
            reader.GetInt64(6),
            reader.GetDateTime(7));
}