using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;

namespace PrajaBhavan.Api.Repositories;

public sealed record ShutterDocumentRecord(
    int ShutterDocumentId,
    int ShutterTenancyId,
    string DocumentType,
    string StoredRelativePath,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    DateTime UploadedUtc);

public interface IShutterDocumentRepository
{
    Task<IReadOnlyList<ShutterDocumentRecord>> GetByTenancyIdAsync(
        int shutterTenancyId,
        CancellationToken cancellationToken);

    Task<ShutterDocumentRecord?> GetByIdAsync(
        int shutterDocumentId,
        int shutterTenancyId,
        CancellationToken cancellationToken);

    Task<ShutterDocumentRecord> UpsertAsync(
        int shutterTenancyId,
        string documentType,
        string storedRelativePath,
        string originalFileName,
        string contentType,
        long fileSizeBytes,
        CancellationToken cancellationToken);
}

public sealed class ShutterDocumentRepository : IShutterDocumentRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ShutterDocumentRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<ShutterDocumentRecord>> GetByTenancyIdAsync(
        int shutterTenancyId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_ShutterDocuments_GetByTenancyId",
            connection);
        command.Parameters.AddWithValue("@ShutterTenancyId", shutterTenancyId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var list = new List<ShutterDocumentRecord>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(Map(reader));
        }

        return list;
    }

    public async Task<ShutterDocumentRecord?> GetByIdAsync(
        int shutterDocumentId,
        int shutterTenancyId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_ShutterDocuments_GetById",
            connection);
        command.Parameters.AddWithValue("@ShutterDocumentId", shutterDocumentId);
        command.Parameters.AddWithValue("@ShutterTenancyId", shutterTenancyId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return Map(reader);
    }

    public async Task<ShutterDocumentRecord> UpsertAsync(
        int shutterTenancyId,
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
            "dbo.usp_ShutterDocuments_Upsert",
            connection);
        command.Parameters.AddWithValue("@ShutterTenancyId", shutterTenancyId);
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

    private static ShutterDocumentRecord Map(SqlDataReader reader) =>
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