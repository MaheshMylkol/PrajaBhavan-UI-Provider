using System.Data;
using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.Models;
using PrajaBhavan.Api.Repositories.Accounting;

namespace PrajaBhavan.Api.Repositories.Accounting;
public class LedgerAccountsRepository : ILedgerAccountsRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    public LedgerAccountsRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<IReadOnlyList<LedgerAccountRecord>> GetAllAsync()
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_LedgerAccounts_GetAll", connection);
        await using var reader = await command.ExecuteReaderAsync();
        var items = new List<LedgerAccountRecord>();

        while (await reader.ReadAsync())
        {
            items.Add(Map(reader));
        }

        return items;
    }
    public async Task<LedgerAccountRecord?> GetByIdAsync(int ledgerAccountId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_LedgerAccounts_GetById", connection);
        command.Parameters.Add("@LedgerAccountId", SqlDbType.Int).Value = ledgerAccountId;
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }
    public async Task<int> CreateAsync(LedgerAccountRecord account, int? createdBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_LedgerAccounts_Create", connection);
        AddWriteParameters(command, account);
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)createdBy ?? DBNull.Value;

        try
        {
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
        catch (SqlException ex) when (ex.Number is >= 50110 and <= 50114)
        {
            throw new ArgumentException(ex.Message);
        }
    }
    public async Task<bool> UpdateAsync(LedgerAccountRecord account, int? modifiedBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_LedgerAccounts_Update", connection);
        command.Parameters.Add("@LedgerAccountId", SqlDbType.Int).Value = account.LedgerAccountId;
        AddWriteParameters(command, account);
        command.Parameters.Add("@ModifiedBy", SqlDbType.Int).Value = (object?)modifiedBy ?? DBNull.Value;

        try
        {
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }
        catch (SqlException ex) when (ex.Number is >= 50110 and <= 50114)
        {
            throw new ArgumentException(ex.Message);
        }
    }
    public async Task<(long JournalEntryId, string JournalNumber)> SetOpeningBalanceAsync(int ledgerAccountId, decimal openingBalance,
        string openingBalanceType, DateTime openingDate, string? description, int? createdBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_LedgerAccounts_SetOpeningBalance", connection);
        command.Parameters.Add("@LedgerAccountId", SqlDbType.Int).Value = ledgerAccountId;
        command.Parameters.Add("@OpeningBalance", SqlDbType.Decimal).Value = openingBalance;
        command.Parameters["@OpeningBalance"].Precision = 18;
        command.Parameters["@OpeningBalance"].Scale = 2;
        command.Parameters.Add("@OpeningBalanceType", SqlDbType.NVarChar, 10).Value = openingBalanceType;
        command.Parameters.Add("@OpeningDate", SqlDbType.Date).Value = openingDate.Date;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
            .Value = (object?)description ?? DBNull.Value;
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)createdBy ?? DBNull.Value;

        try
        {
            await using var reader = await command.ExecuteReaderAsync();
            return await ReadJournalResultAsync(reader);
        }
        catch (SqlException ex) when (ex.Number is >= 50114 and <= 50145 or >= 50300 and <= 50499)
        {
            throw new ArgumentException(ex.Message);
        }
        catch (SqlException ex) when (ex.Number is >= 50000 and <= 59999)
        {
            throw new ArgumentException(ex.Message);
        }
    }
    private static async Task<(long JournalEntryId, string JournalNumber)> ReadJournalResultAsync(SqlDataReader reader)
    {
        do
        {
            if (!HasColumn(reader, "JournalNumber"))
            {
                continue;
            }

            if (!await reader.ReadAsync())
            {
                continue;
            }

            return (
                Convert.ToInt64(reader["JournalEntryId"]),
                reader.IsDBNull(reader.GetOrdinal("JournalNumber"))
                    ? string.Empty
                    : reader.GetString(reader.GetOrdinal("JournalNumber")));
        }
        while (await reader.NextResultAsync());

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

    private static void AddWriteParameters(SqlCommand command, LedgerAccountRecord account)
    {
        command.Parameters.Add("@ChartOfAccountId", SqlDbType.Int).Value = account.ChartOfAccountId;
        command.Parameters.Add("@LedgerCode", SqlDbType.NVarChar, 30).Value = account.LedgerCode;
        command.Parameters.Add("@LedgerName", SqlDbType.NVarChar, 150).Value = account.LedgerName;
        command.Parameters.Add("@IsControlAccount", SqlDbType.Bit).Value = account.IsControlAccount;
        command.Parameters.Add("@IsCashAccount", SqlDbType.Bit).Value = account.IsCashAccount;
        command.Parameters.Add("@IsBankAccount", SqlDbType.Bit).Value = account.IsBankAccount;
        command.Parameters.Add("@IsMemberAccount", SqlDbType.Bit).Value = account.IsMemberAccount;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = account.IsActive;
    }
    private static LedgerAccountRecord Map(SqlDataReader reader)
    {
        return new LedgerAccountRecord
        {
            LedgerAccountId = reader.GetInt32(reader.GetOrdinal("LedgerAccountId")),
            ChartOfAccountId = reader.GetInt32(reader.GetOrdinal("ChartOfAccountId")),
            AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
            AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
            AccountType = reader.GetString(reader.GetOrdinal("AccountType")),
            LedgerCode = reader.GetString(reader.GetOrdinal("LedgerCode")),
            LedgerName = reader.GetString(reader.GetOrdinal("LedgerName")),
            OpeningBalance = reader.GetDecimal(reader.GetOrdinal("OpeningBalance")),
            OpeningBalanceType = reader.GetString(reader.GetOrdinal("OpeningBalanceType")),
            CurrentBalance = reader.GetDecimal(reader.GetOrdinal("CurrentBalance")),
            IsControlAccount = reader.GetBoolean(reader.GetOrdinal("IsControlAccount")),
            IsCashAccount = reader.GetBoolean(reader.GetOrdinal("IsCashAccount")),
            IsBankAccount = reader.GetBoolean(reader.GetOrdinal("IsBankAccount")),
            IsMemberAccount = reader.GetBoolean(reader.GetOrdinal("IsMemberAccount")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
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
