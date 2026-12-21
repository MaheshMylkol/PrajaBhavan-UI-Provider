namespace PodupuSangam.Api.DTOs.Accounting;

public class BankAccountResponse
{
    public int BankAccountId { get; set; }
    public int LedgerAccountId { get; set; }
    public string LedgerCode { get; set; } = string.Empty;
    public string LedgerName { get; set; } = string.Empty;
    public decimal LedgerCurrentBalance { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string? IFSCCode { get; set; }
    public string AccountType { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public decimal CurrentBalance { get; set; }
    public DateTime OpeningDate { get; set; }
    public DateTime? ClosingDate { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
}

public class CreateBankAccountRequest
{
    public string BankName { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string? IFSCCode { get; set; }
    public string AccountType { get; set; } = string.Empty;
    public DateTime OpeningDate { get; set; }
}

public class UpdateBankAccountRequest
{
    public string BankName { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string? IFSCCode { get; set; }
    public string AccountType { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTime? ClosingDate { get; set; }
}

public class CreateBankAccountResponse
{
    public int BankAccountId { get; set; }
    public int LedgerAccountId { get; set; }
    public string LedgerCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class BankOpeningBalanceRequest
{
    public decimal OpeningBalance { get; set; }
    public DateTime OpeningDate { get; set; }
    public string? Description { get; set; }
}

public class CashOpeningBalanceRequest
{
    public decimal OpeningBalance { get; set; }
    public DateTime OpeningDate { get; set; }
    public string? Description { get; set; }
}

public class CashBankReceiptPaymentRequest
{
    public DateTime TransactionDate { get; set; }
    public string Instrument { get; set; } = string.Empty;
    public int? BankAccountId { get; set; }
    public int ContraLedgerAccountId { get; set; }
    public decimal Amount { get; set; }
    public string SourceType { get; set; } = "Manual";
    public string? PaymentMode { get; set; }
    public string? ChequeOrInstrumentNo { get; set; }
    public string? Description { get; set; }
}

public class CashBankTransferRequest
{
    public DateTime TransactionDate { get; set; }
    public string Direction { get; set; } = string.Empty;
    public int BankAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}

public class CashBankPostResponse
{
    public long CashBankTransactionId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public long JournalEntryId { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class ReverseCashBankTransactionRequest
{
    public string? Reason { get; set; }
}

public class CashBankReverseResponse
{
    public long OriginalTransactionId { get; set; }
    public long ReversalTransactionId { get; set; }
    public string ReversalReferenceNumber { get; set; } = string.Empty;
    public long JournalEntryId { get; set; }
    public string JournalNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal? CashBalance { get; set; }
    public decimal? BankBalance { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class CashBookEntryResponse
{
    public long CashBankTransactionId { get; set; }
    public DateTime TransactionDate { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public string TransactionType { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public string ContraLedgerCode { get; set; } = string.Empty;
    public string ContraLedgerName { get; set; } = string.Empty;
    public decimal Receipt { get; set; }
    public decimal Payment { get; set; }
    public decimal Amount { get; set; }
    public string? Instrument { get; set; }
    public string? PaymentMode { get; set; }
    public string? ChequeOrInstrumentNo { get; set; }
    public string? Direction { get; set; }
    public decimal Balance { get; set; }
    public string? Description { get; set; }
    public long JournalEntryId { get; set; }
    public string Status { get; set; } = "Posted";
    public long? ReversedByTransactionId { get; set; }
}

public class BankBookEntryResponse : CashBookEntryResponse
{
}

public class ExpenseTransactionResponse
{
    public long CashBankTransactionId { get; set; }
    public DateTime TransactionDate { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public string Instrument { get; set; } = string.Empty;
    public string? PaymentMode { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public long JournalEntryId { get; set; }
    public string Status { get; set; } = "Posted";
    public string ExpenseLedgerCode { get; set; } = string.Empty;
    public string ExpenseLedgerName { get; set; } = string.Empty;
    public string? PaidFrom { get; set; }
}

public class CashBankBookResponse
{
    public int? BankAccountId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal TotalReceipts { get; set; }
    public decimal TotalPayments { get; set; }
    public decimal ClosingBalance { get; set; }
    public IReadOnlyList<CashBookEntryResponse> Lines { get; set; } =
        Array.Empty<CashBookEntryResponse>();
}

public class CashBankDailyClosingResponse
{
    public int CashBankDailyClosingId { get; set; }
    public DateTime ClosingDate { get; set; }
    public string Instrument { get; set; } = string.Empty;
    public int? BankAccountId { get; set; }
    public string? BankName { get; set; }
    public string? AccountNumber { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal TotalReceipts { get; set; }
    public decimal TotalPayments { get; set; }
    public decimal SystemClosingBalance { get; set; }
    public decimal DeclaredClosingBalance { get; set; }
    public decimal Difference { get; set; }
    public string Status { get; set; } = "Prepared";
    public int? PreparedBy { get; set; }
    public DateTime? PreparedDate { get; set; }
    public int? FinalizedBy { get; set; }
    public DateTime? FinalizedDate { get; set; }
}

public class PrepareDailyClosingRequest
{
    public DateTime ClosingDate { get; set; }
    public string Instrument { get; set; } = string.Empty;
    public int? BankAccountId { get; set; }
    public decimal DeclaredClosingBalance { get; set; }
}

public class BankReconciliationResponse
{
    public int BankReconciliationId { get; set; }
    public int BankAccountId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public DateTime StatementDate { get; set; }
    public string? StatementReference { get; set; }
    public decimal StatementAmount { get; set; }
    public decimal BookAmount { get; set; }
    public decimal Difference { get; set; }
    public bool IsReconciled { get; set; }
    public DateTime? ReconciledDate { get; set; }
    public int? ReconciledBy { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class CreateBankReconciliationRequest
{
    public int BankAccountId { get; set; }
    public DateTime StatementDate { get; set; }
    public string? StatementReference { get; set; }
    public decimal StatementAmount { get; set; }
    public string? Notes { get; set; }
    public bool IsReconciled { get; set; }
}

public class UpdateBankReconciliationRequest
{
    public string? StatementReference { get; set; }
    public decimal StatementAmount { get; set; }
    public string? Notes { get; set; }
    public bool IsReconciled { get; set; }
}
