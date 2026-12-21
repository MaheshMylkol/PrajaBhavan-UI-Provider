namespace PodupuSangam.Api.DTOs.Accounting;

public class ChartOfAccountResponse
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
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
}

public class CreateChartOfAccountRequest
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public int? ParentAccountId { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}

public class UpdateChartOfAccountRequest : CreateChartOfAccountRequest
{
}

public class LedgerAccountResponse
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
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
}

public class CreateLedgerAccountRequest
{
    public int ChartOfAccountId { get; set; }
    public string LedgerCode { get; set; } = string.Empty;
    public string LedgerName { get; set; } = string.Empty;
    public bool IsControlAccount { get; set; }
    public bool IsCashAccount { get; set; }
    public bool IsBankAccount { get; set; }
    public bool IsMemberAccount { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateLedgerAccountRequest : CreateLedgerAccountRequest
{
}

public class OpeningBalanceRequest
{
    public decimal OpeningBalance { get; set; }
    public string OpeningBalanceType { get; set; } = "Debit";
    public DateTime OpeningDate { get; set; }
    public string? Description { get; set; }
}

public class JournalEntryLineRequest
{
    public int LedgerAccountId { get; set; }
    public string? LineDescription { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public int? ReferenceMemberId { get; set; }
}

public class CreateJournalEntryRequest
{
    public DateTime JournalDate { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? ReferenceType { get; set; }
    public string? Description { get; set; }
    public IReadOnlyList<JournalEntryLineRequest> Lines { get; set; } =
        Array.Empty<JournalEntryLineRequest>();
}

public class JournalEntryLineResponse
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

public class JournalEntryResponse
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
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public IReadOnlyList<JournalEntryLineResponse> Lines { get; set; } =
        Array.Empty<JournalEntryLineResponse>();
}

public class CreateEntityResponse
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class CreateJournalResponse
{
    public long JournalEntryId { get; set; }
    public string JournalNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
