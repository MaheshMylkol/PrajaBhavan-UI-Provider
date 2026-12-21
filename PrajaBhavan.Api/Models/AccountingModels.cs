namespace PrajaBhavan.Api.Models;

public class ChartOfAccountRecord
{
    public int ChartOfAccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public int? ParentAccountId { get; set; }
    public string? ParentAccountCode { get; set; }
    public string? ParentAccountName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public int? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
}

public class LedgerAccountRecord
{
    public int LedgerAccountId { get; set; }
    public int ChartOfAccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string LedgerCode { get; set; } = string.Empty;
    public string LedgerName { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public string OpeningBalanceType { get; set; } = "Debit";
    public decimal CurrentBalance { get; set; }
    public bool IsControlAccount { get; set; }
    public bool IsCashAccount { get; set; }
    public bool IsBankAccount { get; set; }
    public bool IsMemberAccount { get; set; }
    public bool IsActive { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public int? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
}

public class JournalEntryRecord
{
    public long JournalEntryId { get; set; }
    public string JournalNumber { get; set; } = string.Empty;
    public DateTime JournalDate { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? ReferenceType { get; set; }
    public string? Description { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public string Status { get; set; } = "Draft";
    public int? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public int? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public IReadOnlyList<JournalEntryLineRecord> Lines { get; set; } =
        Array.Empty<JournalEntryLineRecord>();
}

public class JournalEntryLineRecord
{
    public long JournalEntryLineId { get; set; }
    public long JournalEntryId { get; set; }
    public int LedgerAccountId { get; set; }
    public string? LedgerCode { get; set; }
    public string? LedgerName { get; set; }
    public string? LineDescription { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public int? ReferenceMemberId { get; set; }
    public DateTime CreatedDate { get; set; }
}
