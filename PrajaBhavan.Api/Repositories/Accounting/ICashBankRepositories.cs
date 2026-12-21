using PrajaBhavan.Api.Models;

namespace PrajaBhavan.Api.Repositories.Accounting;

public interface IBankAccountsRepository
{
    Task<IReadOnlyList<BankAccountRecord>> GetAllAsync();
    Task<BankAccountRecord?> GetByIdAsync(int bankAccountId);
    Task<(int BankAccountId, int LedgerAccountId, string LedgerCode)> CreateAsync(
        BankAccountRecord account,
        int? createdBy);
    Task<bool> UpdateAsync(BankAccountRecord account, int? modifiedBy);
    Task<(long JournalEntryId, string JournalNumber)> SetOpeningBalanceAsync(
        int bankAccountId,
        decimal openingBalance,
        DateTime openingDate,
        string? description,
        int? createdBy);
}

public interface ICashBankRepository
{
    Task<CashBankPostResult> ReceiptAsync(
        DateTime transactionDate,
        string instrument,
        int? bankAccountId,
        int contraLedgerAccountId,
        decimal amount,
        string sourceType,
        string? paymentMode,
        string? chequeOrInstrumentNo,
        string? description,
        int? createdBy);

    Task<CashBankPostResult> PaymentAsync(
        DateTime transactionDate,
        string instrument,
        int? bankAccountId,
        int contraLedgerAccountId,
        decimal amount,
        string sourceType,
        string? paymentMode,
        string? chequeOrInstrumentNo,
        string? description,
        int? createdBy);

    Task<CashBankPostResult> TransferAsync(
        DateTime transactionDate,
        string direction,
        int bankAccountId,
        decimal amount,
        string? description,
        int? createdBy);

    Task<CashBankBookRecord> GetCashBookAsync(DateTime fromDate, DateTime toDate);
    Task<CashBankBookRecord> GetBankBookAsync(int bankAccountId, DateTime fromDate, DateTime toDate);

    Task<(long JournalEntryId, string JournalNumber)> SetCashOpeningBalanceAsync(
        decimal openingBalance,
        DateTime openingDate,
        string? description,
        int? createdBy);

    Task<(long JournalEntryId, string JournalNumber)> ReplaceCashOpeningBalanceAsync(
        decimal openingBalance,
        DateTime openingDate,
        string? description,
        int? createdBy);

    Task<CashBankReverseResult> ReverseAsync(long cashBankTransactionId, string reason, int? userId);

    Task<IReadOnlyList<ExpenseTransactionRecord>> GetExpensesAsync(
        DateTime fromDate,
        DateTime toDate);
}

public interface ICashBankDailyClosingRepository
{
    Task<IReadOnlyList<CashBankDailyClosingRecord>> GetAsync(
        DateTime? closingDate,
        string? instrument,
        int? bankAccountId);

    Task<int> PrepareAsync(
        DateTime closingDate,
        string instrument,
        int? bankAccountId,
        decimal declaredClosingBalance,
        int? preparedBy);

    Task FinalizeAsync(int cashBankDailyClosingId, int? finalizedBy);
}

public interface IBankReconciliationRepository
{
    Task<IReadOnlyList<BankReconciliationRecord>> GetAsync(int? bankAccountId);
    Task<int> CreateAsync(
        int bankAccountId,
        DateTime statementDate,
        string? statementReference,
        decimal statementAmount,
        string? notes,
        bool isReconciled,
        int? reconciledBy);
    Task UpdateAsync(
        int bankReconciliationId,
        string? statementReference,
        decimal statementAmount,
        string? notes,
        bool isReconciled,
        int? reconciledBy);
}
