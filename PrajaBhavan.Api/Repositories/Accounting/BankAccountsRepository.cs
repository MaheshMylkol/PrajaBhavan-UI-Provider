using System.Data;
using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.Models;
using PrajaBhavan.Api.Repositories.Accounting;

namespace PrajaBhavan.Api.Repositories.Accounting;

public class BankAccountsRepository : IBankAccountsRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public BankAccountsRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<IReadOnlyList<BankAccountRecord>> GetAllAsync()
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_BankAccounts_GetAll", connection);
        await using var reader = await command.ExecuteReaderAsync();
        var items = new List<BankAccountRecord>();

        while (await reader.ReadAsync())
        {
            items.Add(Map(reader));
        }

        return items;
    }
    public async Task<BankAccountRecord?> GetByIdAsync(int bankAccountId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_BankAccounts_GetById", connection);
        command.Parameters.Add("@BankAccountId", SqlDbType.Int).Value = bankAccountId;
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }
    public async Task<(int BankAccountId, int LedgerAccountId, string LedgerCode)> CreateAsync(BankAccountRecord account, int? createdBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_BankAccounts_Create", connection);
        command.Parameters.Add("@BankName", SqlDbType.NVarChar, 150).Value = account.BankName;
        command.Parameters.Add("@BranchName", SqlDbType.NVarChar, 150)
            .Value = (object?)account.BranchName ?? DBNull.Value;
        command.Parameters.Add("@AccountNumber", SqlDbType.NVarChar, 50).Value = account.AccountNumber;
        command.Parameters.Add("@IFSCCode", SqlDbType.NVarChar, 20)
            .Value = (object?)account.IFSCCode ?? DBNull.Value;
        command.Parameters.Add("@AccountType", SqlDbType.NVarChar, 20).Value = account.AccountType;
        command.Parameters.Add("@OpeningDate", SqlDbType.Date).Value = account.OpeningDate.Date;
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)createdBy ?? DBNull.Value;

        try
        {
            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                throw new InvalidOperationException("Bank account was not created.");
            }

            return (
                reader.GetInt32(reader.GetOrdinal("BankAccountId")),
                reader.GetInt32(reader.GetOrdinal("LedgerAccountId")),
                reader.GetString(reader.GetOrdinal("LedgerCode")));
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    public async Task<bool> UpdateAsync(BankAccountRecord account, int? modifiedBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_BankAccounts_Update", connection);
        command.Parameters.Add("@BankAccountId", SqlDbType.Int).Value = account.BankAccountId;
        command.Parameters.Add("@BankName", SqlDbType.NVarChar, 150).Value = account.BankName;
        command.Parameters.Add("@BranchName", SqlDbType.NVarChar, 150)
            .Value = (object?)account.BranchName ?? DBNull.Value;
        command.Parameters.Add("@AccountNumber", SqlDbType.NVarChar, 50).Value = account.AccountNumber;
        command.Parameters.Add("@IFSCCode", SqlDbType.NVarChar, 20)
            .Value = (object?)account.IFSCCode ?? DBNull.Value;
        command.Parameters.Add("@AccountType", SqlDbType.NVarChar, 20).Value = account.AccountType;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = account.Status;
        command.Parameters.Add("@ClosingDate", SqlDbType.Date)
            .Value = account.ClosingDate.HasValue ? account.ClosingDate.Value.Date : DBNull.Value;
        command.Parameters.Add("@ModifiedBy", SqlDbType.Int).Value = (object?)modifiedBy ?? DBNull.Value;

        try
        {
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    public async Task<(long JournalEntryId, string JournalNumber)> SetOpeningBalanceAsync(int bankAccountId, decimal openingBalance, DateTime openingDate,
        string? description, int? createdBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_BankAccounts_SetOpeningBalance", connection);
        command.Parameters.Add("@BankAccountId", SqlDbType.Int).Value = bankAccountId;
        AddMoney(command, "@OpeningBalance", openingBalance);
        command.Parameters.Add("@OpeningDate", SqlDbType.Date).Value = openingDate.Date;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
            .Value = (object?)description ?? DBNull.Value;
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)createdBy ?? DBNull.Value;

        try
        {
            await using var reader = await command.ExecuteReaderAsync();
            return ReadJournalResult(reader);
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    private static (long JournalEntryId, string JournalNumber) ReadJournalResult(SqlDataReader reader)
    {
        do
        {
            if (!HasColumn(reader, "JournalNumber"))
            {
                continue;
            }

            if (!reader.Read())
            {
                continue;
            }

            return (
                Convert.ToInt64(reader["JournalEntryId"]),
                reader.IsDBNull(reader.GetOrdinal("JournalNumber"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("JournalNumber")));
        }
        while (reader.NextResult());

        throw new InvalidOperationException("Opening balance was not applied.");
    }
    private static bool HasColumn(SqlDataReader reader, string name)
    {
        for (var i = 0; i < reader.FieldCount; i++)
        {
            if (string.Equals(reader.GetName(i), name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
    private static void AddMoney(SqlCommand command, string name, decimal value)
    {
        command.Parameters.Add(name, SqlDbType.Decimal).Value = value;
        command.Parameters[name].Precision = 18;
        command.Parameters[name].Scale = 2;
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
    private static BankAccountRecord Map(SqlDataReader reader)
    {
        return new BankAccountRecord
        {
            BankAccountId = reader.GetInt32(reader.GetOrdinal("BankAccountId")),
            LedgerAccountId = reader.GetInt32(reader.GetOrdinal("LedgerAccountId")),
            LedgerCode = reader.GetString(reader.GetOrdinal("LedgerCode")),
            LedgerName = reader.GetString(reader.GetOrdinal("LedgerName")),
            LedgerCurrentBalance = reader.GetDecimal(reader.GetOrdinal("LedgerCurrentBalance")),
            BankName = reader.GetString(reader.GetOrdinal("BankName")),
            BranchName = reader.IsDBNull(reader.GetOrdinal("BranchName"))
                ? null
                : reader.GetString(reader.GetOrdinal("BranchName")),
            AccountNumber = reader.GetString(reader.GetOrdinal("AccountNumber")),
            IFSCCode = reader.IsDBNull(reader.GetOrdinal("IFSCCode"))
                ? null
                : reader.GetString(reader.GetOrdinal("IFSCCode")),
            AccountType = reader.GetString(reader.GetOrdinal("AccountType")),
            OpeningBalance = reader.GetDecimal(reader.GetOrdinal("OpeningBalance")),
            CurrentBalance = reader.GetDecimal(reader.GetOrdinal("CurrentBalance")),
            OpeningDate = reader.GetDateTime(reader.GetOrdinal("OpeningDate")),
            ClosingDate = reader.IsDBNull(reader.GetOrdinal("ClosingDate"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("ClosingDate")),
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
}
