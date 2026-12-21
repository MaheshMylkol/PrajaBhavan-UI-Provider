using System.Data;
using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.Models;
using PrajaBhavan.Api.Repositories.Accounting;

namespace PrajaBhavan.Api.Repositories.Accounting;
public class CashBankRepository : ICashBankRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    public CashBankRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public Task<CashBankPostResult> ReceiptAsync(DateTime transactionDate, string instrument, int? bankAccountId, int contraLedgerAccountId, decimal amount,
        string sourceType, string? paymentMode, string? chequeOrInstrumentNo, string? description, int? createdBy)
    {
        return ExecutePostAsync(
            "dbo.usp_CashBank_Receipt",
            transactionDate,
            instrument,
            bankAccountId,
            contraLedgerAccountId,
            amount,
            sourceType,
            paymentMode,
            chequeOrInstrumentNo,
            description,
            createdBy);
    }
    public Task<CashBankPostResult> PaymentAsync(DateTime transactionDate, string instrument, int? bankAccountId, int contraLedgerAccountId,decimal amount,
        string sourceType, string? paymentMode, string? chequeOrInstrumentNo, string? description, int? createdBy)
    {
        return ExecutePostAsync(
            "dbo.usp_CashBank_Payment",
            transactionDate,
            instrument,
            bankAccountId,
            contraLedgerAccountId,
            amount,
            sourceType,
            paymentMode,
            chequeOrInstrumentNo,
            description,
            createdBy);
    }
    public async Task<CashBankPostResult> TransferAsync(DateTime transactionDate, string direction, int bankAccountId, decimal amount, string? description,
        int? createdBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_CashBank_Transfer", connection);
        command.Parameters.Add("@TransactionDate", SqlDbType.Date).Value = transactionDate.Date;
        command.Parameters.Add("@Direction", SqlDbType.NVarChar, 20).Value = direction;
        command.Parameters.Add("@BankAccountId", SqlDbType.Int).Value = bankAccountId;
        AddMoney(command, "@Amount", amount);
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
            .Value = (object?)description ?? DBNull.Value;
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)createdBy ?? DBNull.Value;

        try
        {
            return await ReadPostResultAsync(command);
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    public async Task<CashBankBookRecord> GetCashBookAsync(DateTime fromDate, DateTime toDate)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_CashBook_Get", connection);
        command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;

        try
        {
            await using var reader = await command.ExecuteReaderAsync();
            return await ReadBookAsync(reader, includeBankAccountId: false);
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    public async Task<CashBankBookRecord> GetBankBookAsync(int bankAccountId,DateTime fromDate,DateTime toDate)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_BankBook_Get", connection);
        command.Parameters.Add("@BankAccountId", SqlDbType.Int).Value = bankAccountId;
        command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;

        try
        {
            await using var reader = await command.ExecuteReaderAsync();
            return await ReadBookAsync(reader, includeBankAccountId: true);
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    public async Task<IReadOnlyList<ExpenseTransactionRecord>> GetExpensesAsync(DateTime fromDate, DateTime toDate)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_CashBank_GetExpenses", connection);
        command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate.Date;

        var items = new List<ExpenseTransactionRecord>();

        try
        {
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                items.Add(new ExpenseTransactionRecord
                {
                    CashBankTransactionId = reader.GetInt64(reader.GetOrdinal("CashBankTransactionId")),
                    TransactionDate = reader.GetDateTime(reader.GetOrdinal("TransactionDate")),
                    ReferenceNumber = reader.GetString(reader.GetOrdinal("ReferenceNumber")),
                    Instrument = reader.GetString(reader.GetOrdinal("Instrument")),
                    PaymentMode = reader.IsDBNull(reader.GetOrdinal("PaymentMode"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("PaymentMode")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Description")),
                    JournalEntryId = reader.GetInt64(reader.GetOrdinal("JournalEntryId")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    ExpenseLedgerCode = reader.GetString(reader.GetOrdinal("ExpenseLedgerCode")),
                    ExpenseLedgerName = reader.GetString(reader.GetOrdinal("ExpenseLedgerName")),
                    PaidFrom = reader.IsDBNull(reader.GetOrdinal("PaidFrom"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("PaidFrom")),
                });
            }

            return items;
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    public async Task<(long JournalEntryId, string JournalNumber)> SetCashOpeningBalanceAsync(decimal openingBalance,DateTime openingDate,
        string? description, int? createdBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_CashBank_SetCashOpeningBalance", connection);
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

    public async Task<(long JournalEntryId, string JournalNumber)> ReplaceCashOpeningBalanceAsync(
        decimal openingBalance,
        DateTime openingDate,
        string? description,
        int? createdBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_CashBank_ReplaceCashOpeningBalance", connection);
        AddMoney(command, "@OpeningBalance", openingBalance);
        command.Parameters.Add("@OpeningDate", SqlDbType.Date).Value = openingDate.Date;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
            .Value = (object?)description ?? DBNull.Value;
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)createdBy ?? DBNull.Value;

        try
        {
            await using var reader = await command.ExecuteReaderAsync();
            try
            {
                return ReadJournalResult(reader);
            }
            catch (InvalidOperationException)
            {
                return (0, string.Empty);
            }
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }

    private async Task<CashBankPostResult> ExecutePostAsync(string procedureName, DateTime transactionDate, string instrument, int? bankAccountId,
        int contraLedgerAccountId, decimal amount, string sourceType, string? paymentMode, string? chequeOrInstrumentNo, string? description, 
        int? createdBy)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create(procedureName, connection);
        command.Parameters.Add("@TransactionDate", SqlDbType.Date).Value = transactionDate.Date;
        command.Parameters.Add("@Instrument", SqlDbType.NVarChar, 10).Value = instrument;
        command.Parameters.Add("@BankAccountId", SqlDbType.Int)
            .Value = (object?)bankAccountId ?? DBNull.Value;
        command.Parameters.Add("@ContraLedgerAccountId", SqlDbType.Int).Value = contraLedgerAccountId;
        AddMoney(command, "@Amount", amount);
        command.Parameters.Add("@SourceType", SqlDbType.NVarChar, 30).Value = sourceType;
        command.Parameters.Add("@PaymentMode", SqlDbType.NVarChar, 30)
            .Value = (object?)paymentMode ?? DBNull.Value;
        command.Parameters.Add("@ChequeOrInstrumentNo", SqlDbType.NVarChar, 50)
            .Value = (object?)chequeOrInstrumentNo ?? DBNull.Value;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
            .Value = (object?)description ?? DBNull.Value;
        command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = (object?)createdBy ?? DBNull.Value;

        try
        {
            return await ReadPostResultAsync(command);
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
    }
    private static async Task<CashBankPostResult> ReadPostResultAsync(SqlCommand command)
    {
        await using var reader = await command.ExecuteReaderAsync();
        do
        {
            if (!HasColumn(reader, "CashBankTransactionId") || !HasColumn(reader, "ReferenceNumber"))
            {
                continue;
            }

            if (!await reader.ReadAsync())
            {
                continue;
            }

            return new CashBankPostResult
            {
                CashBankTransactionId = Convert.ToInt64(reader["CashBankTransactionId"]),
                ReferenceNumber = reader.GetString(reader.GetOrdinal("ReferenceNumber")),
                JournalEntryId = Convert.ToInt64(reader["JournalEntryId"]),
            };
        }
        while (await reader.NextResultAsync());
        throw new InvalidOperationException("Cash/bank transaction was not posted.");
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
    public async Task<CashBankReverseResult> ReverseAsync(long cashBankTransactionId, string reason, int? userId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = SqlProcedure.Create("dbo.usp_CashBank_Reverse", connection);
        command.CommandTimeout = 180;
        command.Parameters.Add("@CashBankTransactionId", SqlDbType.BigInt).Value = cashBankTransactionId;
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = (object?)userId ?? DBNull.Value;
        command.Parameters.Add("@Reason", SqlDbType.NVarChar, 500).Value = reason;

        try
        {
            await using var reader = await command.ExecuteReaderAsync();

            do
            {
                if (!HasColumn(reader, "ReversalTransactionId"))
                {
                    continue;
                }

                if (!await reader.ReadAsync())
                {
                    continue;
                }

                return new CashBankReverseResult
                {
                    OriginalTransactionId = Convert.ToInt64(reader["OriginalTransactionId"]),
                    ReversalTransactionId = Convert.ToInt64(reader["ReversalTransactionId"]),
                    ReversalReferenceNumber = reader.GetString(reader.GetOrdinal("ReversalReferenceNumber")),
                    JournalEntryId = Convert.ToInt64(reader["JournalEntryId"]),
                    JournalNumber = reader.IsDBNull(reader.GetOrdinal("JournalNumber"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("JournalNumber")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    CashBalance = reader.IsDBNull(reader.GetOrdinal("CashBalance"))
                        ? null
                        : reader.GetDecimal(reader.GetOrdinal("CashBalance")),
                    BankBalance = reader.IsDBNull(reader.GetOrdinal("BankBalance"))
                        ? null
                        : reader.GetDecimal(reader.GetOrdinal("BankBalance")),
                };
            }
            while (await reader.NextResultAsync());

            throw new InvalidOperationException("Cash/bank transaction was not reversed.");
        }
        catch (SqlException ex)
        {
            ThrowMapped(ex);
            throw;
        }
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
    private static async Task<CashBankBookRecord> ReadBookAsync(SqlDataReader reader, bool includeBankAccountId)
    {
        var lines = new List<CashBankBookLineRecord>();

        while (await reader.ReadAsync())
        {
            lines.Add(new CashBankBookLineRecord
            {
                CashBankTransactionId = reader.GetInt64(reader.GetOrdinal("CashBankTransactionId")),
                TransactionDate = reader.GetDateTime(reader.GetOrdinal("TransactionDate")),
                ReferenceNumber = reader.GetString(reader.GetOrdinal("ReferenceNumber")),
                TransactionType = reader.GetString(reader.GetOrdinal("TransactionType")),
                SourceType = reader.GetString(reader.GetOrdinal("SourceType")),
                ContraLedgerCode = reader.GetString(reader.GetOrdinal("ContraLedgerCode")),
                ContraLedgerName = reader.GetString(reader.GetOrdinal("ContraLedgerName")),
                Receipt = reader.GetDecimal(reader.GetOrdinal("Receipt")),
                Payment = reader.GetDecimal(reader.GetOrdinal("Payment")),
                Amount = HasColumn(reader, "Amount")
                    ? reader.GetDecimal(reader.GetOrdinal("Amount"))
                    : reader.GetDecimal(reader.GetOrdinal("Receipt"))
                        + reader.GetDecimal(reader.GetOrdinal("Payment")),
                Instrument = HasColumn(reader, "Instrument") && !reader.IsDBNull(reader.GetOrdinal("Instrument"))
                    ? reader.GetString(reader.GetOrdinal("Instrument"))
                    : null,
                PaymentMode = HasColumn(reader, "PaymentMode") && !reader.IsDBNull(reader.GetOrdinal("PaymentMode"))
                    ? reader.GetString(reader.GetOrdinal("PaymentMode"))
                    : null,
                ChequeOrInstrumentNo = HasColumn(reader, "ChequeOrInstrumentNo")
                    && !reader.IsDBNull(reader.GetOrdinal("ChequeOrInstrumentNo"))
                    ? reader.GetString(reader.GetOrdinal("ChequeOrInstrumentNo"))
                    : null,
                Direction = HasColumn(reader, "Direction") && !reader.IsDBNull(reader.GetOrdinal("Direction"))
                    ? reader.GetString(reader.GetOrdinal("Direction"))
                    : null,
                Balance = reader.GetDecimal(reader.GetOrdinal("Balance")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Description")),
                JournalEntryId = reader.GetInt64(reader.GetOrdinal("JournalEntryId")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                ReversedByTransactionId = HasColumn(reader, "ReversedByTransactionId")
                    && !reader.IsDBNull(reader.GetOrdinal("ReversedByTransactionId"))
                    ? reader.GetInt64(reader.GetOrdinal("ReversedByTransactionId"))
                    : null,
            });
        }

        var summary = new CashBankBookSummaryRecord();

        if (await reader.NextResultAsync() && await reader.ReadAsync())
        {
            summary.FromDate = reader.GetDateTime(reader.GetOrdinal("FromDate"));
            summary.ToDate = reader.GetDateTime(reader.GetOrdinal("ToDate"));
            summary.OpeningBalance = reader.GetDecimal(reader.GetOrdinal("OpeningBalance"));
            summary.TotalReceipts = reader.GetDecimal(reader.GetOrdinal("TotalReceipts"));
            summary.TotalPayments = reader.GetDecimal(reader.GetOrdinal("TotalPayments"));
            summary.ClosingBalance = reader.GetDecimal(reader.GetOrdinal("ClosingBalance"));

            if (includeBankAccountId)
            {
                summary.BankAccountId = reader.GetInt32(reader.GetOrdinal("BankAccountId"));
            }
        }

        return new CashBankBookRecord
        {
            Summary = summary,
            Lines = lines,
        };
    }
    private static void AddMoney(SqlCommand command, string name, decimal value)
    {
        command.Parameters.Add(name, SqlDbType.Decimal).Value = value;
        command.Parameters[name].Precision = 18;
        command.Parameters[name].Scale = 2;
    }
    private static void ThrowMapped(SqlException ex)
    {
        if (ex.Number is 50207 or 50253 or 50261 or 50270)
        {
            throw new KeyNotFoundException(ex.Message);
        }

        if (ex.Number is >= 50100 and <= 50399)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
