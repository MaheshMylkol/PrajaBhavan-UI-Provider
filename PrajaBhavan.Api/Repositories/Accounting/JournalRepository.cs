using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.Models;
using PrajaBhavan.Api.Repositories.Accounting;

namespace PrajaBhavan.Api.Repositories.Accounting;
public class JournalRepository : IJournalRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    public JournalRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<IReadOnlyList<JournalEntryRecord>> GetAllAsync()
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var items = new List<JournalEntryRecord>();

        await using (var command = SqlProcedure.Create("dbo.usp_Journal_GetList", connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                items.Add(MapHeader(reader));
            }
        }

        if (items.Count == 0)
        {
            return items;
        }

        var linesByEntry = await LoadAllLinesAsync(connection);
        foreach (var item in items)
        {
            item.Lines = linesByEntry.TryGetValue(item.JournalEntryId, out var lines)
                ? lines
                : Array.Empty<JournalEntryLineRecord>();
        }

        return items;
    }

    private static async Task<Dictionary<long, List<JournalEntryLineRecord>>> LoadAllLinesAsync(
        SqlConnection connection)
    {
        const string sql =
            """
            SELECT
                jl.JournalEntryLineId,
                jl.JournalEntryId,
                jl.LedgerAccountId,
                la.LedgerCode,
                la.LedgerName,
                jl.LineDescription,
                jl.DebitAmount,
                jl.CreditAmount,
                jl.ReferenceMemberId,
                jl.CreatedDate
            FROM dbo.JournalEntryLines jl
            INNER JOIN dbo.LedgerAccounts la
                ON la.LedgerAccountId = jl.LedgerAccountId
            ORDER BY jl.JournalEntryId, jl.JournalEntryLineId;
            """;

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        var linesByEntry = new Dictionary<long, List<JournalEntryLineRecord>>();

        while (await reader.ReadAsync())
        {
            var line = MapLine(reader);
            if (!linesByEntry.TryGetValue(line.JournalEntryId, out var lines))
            {
                lines = [];
                linesByEntry[line.JournalEntryId] = lines;
            }

            lines.Add(line);
        }

        return linesByEntry;
    }
    public async Task<JournalEntryRecord?> GetByIdAsync(long journalEntryId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_Journal_GetById", connection);
        command.Parameters.Add("@JournalEntryId", SqlDbType.BigInt).Value = journalEntryId;
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        var entry = MapHeader(reader);
        var lines = new List<JournalEntryLineRecord>();

        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                lines.Add(MapLine(reader));
            }
        }

        entry.Lines = lines;
        return entry;
    }
    public async Task<(long JournalEntryId, string JournalNumber)> CreateAsync(
        JournalEntryRecord entry,
        IReadOnlyList<JournalEntryLineRecord> lines,
        int? createdBy)
    {
        var payload = lines.Select(line => new
        {
            line.LedgerAccountId,
            line.LineDescription,
            line.DebitAmount,
            line.CreditAmount,
            line.ReferenceMemberId,
        });

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_Journal_Create", connection);
        command.Parameters.Add("@JournalDate", SqlDbType.Date).Value = entry.JournalDate.Date;
        command.Parameters.Add("@ReferenceNumber", SqlDbType.NVarChar, 50)
            .Value = (object?)entry.ReferenceNumber ?? DBNull.Value;
        command.Parameters.Add("@ReferenceType", SqlDbType.NVarChar, 50)
            .Value = (object?)entry.ReferenceType ?? DBNull.Value;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
            .Value = (object?)entry.Description ?? DBNull.Value;
        command.Parameters.Add("@LinesJson", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(payload);
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)createdBy ?? DBNull.Value;

        try
        {
            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                throw new InvalidOperationException("Journal entry was not created.");
            }

            return (
                reader.GetInt64(reader.GetOrdinal("JournalEntryId")),
                reader.GetString(reader.GetOrdinal("JournalNumber")));
        }
        catch (SqlException ex) when (ex.Number is >= 50120 and <= 50123)
        {
            throw new ArgumentException(ex.Message);
        }
    }
    public async Task PostAsync(long journalEntryId, int? modifiedBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_Journal_Post", connection);
        command.Parameters.Add("@JournalEntryId", SqlDbType.BigInt).Value = journalEntryId;
        command.Parameters.Add("@ModifiedBy", SqlDbType.Int).Value = (object?)modifiedBy ?? DBNull.Value;

        try
        {
            await command.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is >= 50130 and <= 50136)
        {
            throw new ArgumentException(ex.Message);
        }
    }
    private static JournalEntryRecord MapHeader(SqlDataReader reader)
    {
        return new JournalEntryRecord
        {
            JournalEntryId = reader.GetInt64(reader.GetOrdinal("JournalEntryId")),
            JournalNumber = reader.GetString(reader.GetOrdinal("JournalNumber")),
            JournalDate = reader.GetDateTime(reader.GetOrdinal("JournalDate")),
            ReferenceNumber = reader.IsDBNull(reader.GetOrdinal("ReferenceNumber"))
                ? null
                : reader.GetString(reader.GetOrdinal("ReferenceNumber")),
            ReferenceType = reader.IsDBNull(reader.GetOrdinal("ReferenceType"))
                ? null
                : reader.GetString(reader.GetOrdinal("ReferenceType")),
            Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                ? null
                : reader.GetString(reader.GetOrdinal("Description")),
            TotalDebit = reader.GetDecimal(reader.GetOrdinal("TotalDebit")),
            TotalCredit = reader.GetDecimal(reader.GetOrdinal("TotalCredit")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy"))
                ? null
                : reader.GetInt32(reader.GetOrdinal("CreatedBy")),
            CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
            ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy"))
                ? null
                : reader.GetInt32(reader.GetOrdinal("ModifiedBy")),
            ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
        };
    }
    private static JournalEntryLineRecord MapLine(SqlDataReader reader)
    {
        return new JournalEntryLineRecord
        {
            JournalEntryLineId = reader.GetInt64(reader.GetOrdinal("JournalEntryLineId")),
            JournalEntryId = reader.GetInt64(reader.GetOrdinal("JournalEntryId")),
            LedgerAccountId = reader.GetInt32(reader.GetOrdinal("LedgerAccountId")),
            LedgerCode = reader.IsDBNull(reader.GetOrdinal("LedgerCode"))
                ? null
                : reader.GetString(reader.GetOrdinal("LedgerCode")),
            LedgerName = reader.IsDBNull(reader.GetOrdinal("LedgerName"))
                ? null
                : reader.GetString(reader.GetOrdinal("LedgerName")),
            LineDescription = reader.IsDBNull(reader.GetOrdinal("LineDescription"))
                ? null
                : reader.GetString(reader.GetOrdinal("LineDescription")),
            DebitAmount = reader.GetDecimal(reader.GetOrdinal("DebitAmount")),
            CreditAmount = reader.GetDecimal(reader.GetOrdinal("CreditAmount")),
            ReferenceMemberId = reader.IsDBNull(reader.GetOrdinal("ReferenceMemberId"))
                ? null
                : reader.GetInt32(reader.GetOrdinal("ReferenceMemberId")),
            CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
        };
    }
}
