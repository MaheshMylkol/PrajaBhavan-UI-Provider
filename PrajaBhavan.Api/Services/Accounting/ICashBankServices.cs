using PrajaBhavan.Api.DTOs.Accounting;

namespace PrajaBhavan.Api.Services.Accounting;
public interface IBankAccountsService
{
    Task<IReadOnlyList<BankAccountResponse>> GetAllAsync();
    Task<BankAccountResponse?> GetByIdAsync(int bankAccountId);
    Task<CreateBankAccountResponse> CreateAsync(CreateBankAccountRequest request, int? createdBy);
    Task UpdateAsync(int bankAccountId, UpdateBankAccountRequest request, int? modifiedBy);
    Task<CreateJournalResponse> SetOpeningBalanceAsync(int bankAccountId, BankOpeningBalanceRequest request, int? createdBy);
}

public interface ICashBankService
{
    Task<CashBankPostResponse> ReceiptAsync(CashBankReceiptPaymentRequest request, int? createdBy);
    Task<CashBankPostResponse> PaymentAsync(CashBankReceiptPaymentRequest request, int? createdBy);
    Task<CashBankPostResponse> TransferAsync(CashBankTransferRequest request, int? createdBy);
    Task<CashBankBookResponse> GetCashBookAsync(DateTime fromDate, DateTime toDate);
    Task<CashBankBookResponse> GetBankBookAsync(int bankAccountId, DateTime fromDate, DateTime toDate);
    Task<CreateJournalResponse> SetCashOpeningBalanceAsync(CashOpeningBalanceRequest request, int? createdBy);
    Task<CreateJournalResponse> ReplaceCashOpeningBalanceAsync(CashOpeningBalanceRequest request, int? createdBy);
    Task<CashBankReverseResponse> ReverseAsync(long cashBankTransactionId, string? reason, int? userId);
    Task<IReadOnlyList<ExpenseTransactionResponse>> GetExpensesAsync(DateTime fromDate, DateTime toDate);
}
public interface ICashBankDailyClosingService
{
    Task<IReadOnlyList<CashBankDailyClosingResponse>> GetAsync(DateTime? closingDate, string? instrument, int? bankAccountId);
    Task<CreateEntityResponse> PrepareAsync(PrepareDailyClosingRequest request, int? preparedBy);
    Task FinalizeAsync(int cashBankDailyClosingId, int? finalizedBy);
}
