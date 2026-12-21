using System.Data;
using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.Models;
using PrajaBhavan.Api.Repositories.Accounting;

namespace PrajaBhavan.Api.Repositories.Accounting;
public class CashBankDailyClosingRepository : ICashBankDailyClosingRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    public CashBankDailyClosingRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<IReadOnlyList<CashBankDailyClosingRecord>> GetAsync(DateTime? closingDate, string? instrument, int? bankAccountId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_CashBankDailyClosing_Get", connection);
        command.Parameters.Add("@ClosingDate", SqlDbType.Date)
            .Value = closingDate.HasValue ? closingDate.Value.Date : DBNull.Value;
        command.Parameters.Add("@Instrument", SqlDbType.NVarChar, 10)
            .Value = (object?)instrument ?? DBNull.Value;
        command.Parameters.Add("@BankAccountId", SqlDbType.Int)
            .Value = (object?)bankAccountId ?? DBNull.Value;

        await using var reader = await command.ExecuteReaderAsync();
        var items = new List<CashBankDailyClosingRecord>();

        while (await reader.ReadAsync())
        {
            items.Add(new CashBankDailyClosingRecord
            {
                CashBankDailyClosingId = reader.GetInt32(reader.GetOrdinal("CashBankDailyClosingId")),
                ClosingDate = reader.GetDateTime(reader.GetOrdinal("ClosingDate")),
                Instrument = reader.GetString(reader.GetOrdinal("Instrument")),
                BankAccountId = reader.IsDBNull(reader.GetOrdinal("BankAccountId"))
                    ? null
                    : reader.GetInt32(reader.GetOrdinal("BankAccountId")),
                BankName = reader.IsDBNull(reader.GetOrdinal("BankName"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("BankName")),
                AccountNumber = reader.IsDBNull(reader.GetOrdinal("AccountNumber"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("AccountNumber")),
                OpeningBalance = reader.GetDecimal(reader.GetOrdinal("OpeningBalance")),
                TotalReceipts = reader.GetDecimal(reader.GetOrdinal("TotalReceipts")),
                TotalPayments = reader.GetDecimal(reader.GetOrdinal("TotalPayments")),
                SystemClosingBalance = reader.GetDecimal(reader.GetOrdinal("SystemClosingBalance")),
                DeclaredClosingBalance = reader.GetDecimal(reader.GetOrdinal("DeclaredClosingBalance")),
                Difference = reader.GetDecimal(reader.GetOrdinal("Difference")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                PreparedBy = reader.IsDBNull(reader.GetOrdinal("PreparedBy"))
                    ? null
                    : reader.GetInt32(reader.GetOrdinal("PreparedBy")),
                PreparedDate = reader.IsDBNull(reader.GetOrdinal("PreparedDate"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("PreparedDate")),
                FinalizedBy = reader.IsDBNull(reader.GetOrdinal("FinalizedBy"))
                    ? null
                    : reader.GetInt32(reader.GetOrdinal("FinalizedBy")),
                FinalizedDate = reader.IsDBNull(reader.GetOrdinal("FinalizedDate"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FinalizedDate")),
            });
        }

        return items;
    }
    public async Task<int> PrepareAsync(DateTime closingDate, string instrument, int? bankAccountId, decimal declaredClosingBalance,int? preparedBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_CashBankDailyClosing_Prepare", connection);
        command.Parameters.Add("@ClosingDate", SqlDbType.Date).Value = closingDate.Date;
        command.Parameters.Add("@Instrument", SqlDbType.NVarChar, 10).Value = instrument;
        command.Parameters.Add("@BankAccountId", SqlDbType.Int)
            .Value = (object?)bankAccountId ?? DBNull.Value;
        command.Parameters.Add("@DeclaredClosingBalance", SqlDbType.Decimal).Value = declaredClosingBalance;
        command.Parameters["@DeclaredClosingBalance"].Precision = 18;
        command.Parameters["@DeclaredClosingBalance"].Scale = 2;
        command.Parameters.Add("@PreparedBy", SqlDbType.Int).Value = (object?)preparedBy ?? DBNull.Value;

        try
        {
            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                throw new InvalidOperationException("Daily closing was not prepared.");
            }

            return Convert.ToInt32(reader["CashBankDailyClosingId"]);
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    public async Task FinalizeAsync(int cashBankDailyClosingId, int? finalizedBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_CashBankDailyClosing_Finalize", connection);
        command.Parameters.Add("@CashBankDailyClosingId", SqlDbType.Int).Value = cashBankDailyClosingId;
        command.Parameters.Add("@FinalizedBy", SqlDbType.Int).Value = (object?)finalizedBy ?? DBNull.Value;

        try
        {
            await command.ExecuteNonQueryAsync();
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    private static void ThrowMapped(SqlException ex)
    {
        if (ex.Number is 50207 or 50253 or 50261)
        {
            throw new KeyNotFoundException(ex.Message);
        }

        if (ex.Number is >= 50100 and <= 50299)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
