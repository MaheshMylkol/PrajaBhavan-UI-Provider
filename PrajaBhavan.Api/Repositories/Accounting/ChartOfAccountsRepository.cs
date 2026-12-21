using System.Data;
using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.Models;
using PrajaBhavan.Api.Repositories.Accounting;

namespace PrajaBhavan.Api.Repositories.Accounting;
public class ChartOfAccountsRepository : IChartOfAccountsRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    public ChartOfAccountsRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<ChartOfAccountRecord>> GetAllAsync()
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_ChartOfAccounts_GetAll", connection);
        await using var reader = await command.ExecuteReaderAsync();
        var items = new List<ChartOfAccountRecord>();

        while (await reader.ReadAsync())
        {
            items.Add(Map(reader));
        }

        return items;
    }
    public async Task<ChartOfAccountRecord?> GetByIdAsync(int chartOfAccountId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_ChartOfAccounts_GetById", connection);
        command.Parameters.Add("@ChartOfAccountId", SqlDbType.Int).Value = chartOfAccountId;
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }
    public async Task<int> CreateAsync(ChartOfAccountRecord account, int? createdBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_ChartOfAccounts_Create", connection);
        AddWriteParameters(command, account);
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)createdBy ?? DBNull.Value;

        try
        {
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
        catch (SqlException ex) when (ex.Number is >= 50101 and <= 50108)
        {
            throw new ArgumentException(ex.Message);
        }
    }
    public async Task<bool> UpdateAsync(ChartOfAccountRecord account, int? modifiedBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_ChartOfAccounts_Update", connection);
        command.Parameters.Add("@ChartOfAccountId", SqlDbType.Int).Value = account.ChartOfAccountId;
        AddWriteParameters(command, account);
        command.Parameters.Add("@ModifiedBy", SqlDbType.Int).Value = (object?)modifiedBy ?? DBNull.Value;

        try
        {
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }
        catch (SqlException ex) when (ex.Number is >= 50101 and <= 50108)
        {
            throw new ArgumentException(ex.Message);
        }
    }
    private static void AddWriteParameters(SqlCommand command, ChartOfAccountRecord account)
    {
        command.Parameters.Add("@AccountCode", SqlDbType.NVarChar, 20).Value = account.AccountCode;
        command.Parameters.Add("@AccountName", SqlDbType.NVarChar, 150).Value = account.AccountName;
        command.Parameters.Add("@AccountType", SqlDbType.NVarChar, 30).Value = account.AccountType;
        command.Parameters.Add("@ParentAccountId", SqlDbType.Int)
            .Value = (object?)account.ParentAccountId ?? DBNull.Value;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
            .Value = (object?)account.Description ?? DBNull.Value;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = account.IsActive;
        command.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = account.DisplayOrder;
    }
    private static ChartOfAccountRecord Map(SqlDataReader reader)
    {
        return new ChartOfAccountRecord
        {
            ChartOfAccountId = reader.GetInt32(reader.GetOrdinal("ChartOfAccountId")),
            AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
            AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
            AccountType = reader.GetString(reader.GetOrdinal("AccountType")),
            ParentAccountId = reader.IsDBNull(reader.GetOrdinal("ParentAccountId"))
                ? null
                : reader.GetInt32(reader.GetOrdinal("ParentAccountId")),
            ParentAccountCode = reader.IsDBNull(reader.GetOrdinal("ParentAccountCode"))
                ? null
                : reader.GetString(reader.GetOrdinal("ParentAccountCode")),
            ParentAccountName = reader.IsDBNull(reader.GetOrdinal("ParentAccountName"))
                ? null
                : reader.GetString(reader.GetOrdinal("ParentAccountName")),
            Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                ? null
                : reader.GetString(reader.GetOrdinal("Description")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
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
