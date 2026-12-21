namespace PrajaBhavan.Api.Models;

public class BankAccountRecord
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
    public int? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public int? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
}

public class CashBankPostResult
{
    public long CashBankTransactionId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public long JournalEntryId { get; set; }
}

public class CashBankBookLineRecord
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

public class ExpenseTransactionRecord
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

public class CashBankReverseResult
{
    public long OriginalTransactionId { get; set; }
    public long ReversalTransactionId { get; set; }
    public string ReversalReferenceNumber { get; set; } = string.Empty;
    public long JournalEntryId { get; set; }
    public string JournalNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal? CashBalance { get; set; }
    public decimal? BankBalance { get; set; }
}

public class CashBankBookSummaryRecord
{
    public int? BankAccountId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public decimal OpeningBalance { get; set; }
    public decimal TotalReceipts { get; set; }
    public decimal TotalPayments { get; set; }
    public decimal ClosingBalance { get; set; }
}

public class CashBankBookRecord
{
    public CashBankBookSummaryRecord Summary { get; set; } = new();
    public IReadOnlyList<CashBankBookLineRecord> Lines { get; set; } =
        Array.Empty<CashBankBookLineRecord>();
}

public class CashBankDailyClosingRecord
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

public class BankReconciliationRecord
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
