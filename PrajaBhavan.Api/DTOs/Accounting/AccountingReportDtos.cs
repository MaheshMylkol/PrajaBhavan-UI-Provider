namespace PrajaBhavan.Api.DTOs.Accounting;

public class TrialBalanceLineResponse
{
    public int LedgerAccountId { get; set; }
    public string LedgerCode { get; set; } = string.Empty;
    public string LedgerName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal PeriodDebit { get; set; }
    public decimal PeriodCredit { get; set; }
    public decimal ClosingDebit { get; set; }
    public decimal ClosingCredit { get; set; }
}

public class TrialBalanceResponse
{
    public DateTime AsOfDate { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public bool IsBalanced { get; set; }
    public IReadOnlyList<TrialBalanceLineResponse> Lines { get; set; } =
        Array.Empty<TrialBalanceLineResponse>();
}

public class IncomeExpenditureLineResponse
{
    public int LedgerAccountId { get; set; }
    public string LedgerCode { get; set; } = string.Empty;
    public string LedgerName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal PeriodDebit { get; set; }
    public decimal PeriodCredit { get; set; }
    public decimal Amount { get; set; }
}

public class IncomeExpenditureCashBankBalanceResponse
{
    public bool IsCash { get; set; }
    public int BankAccountId { get; set; }
    public string DisplayLabel { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public decimal ClosingBalance { get; set; }
    public int SortOrder { get; set; }
}

public class IncomeExpenditureResponse
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string? FinancialYear { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenditure { get; set; }
    public decimal NetSurplus { get; set; }
    public decimal TotalOpeningBalances { get; set; }
    public decimal TotalClosingBalances { get; set; }
    public decimal GrandTotalIncomeSide { get; set; }
    public decimal GrandTotalExpenditureSide { get; set; }
    public IReadOnlyList<IncomeExpenditureLineResponse> Lines { get; set; } =
        Array.Empty<IncomeExpenditureLineResponse>();
    public IReadOnlyList<IncomeExpenditureCashBankBalanceResponse> CashBankBalances { get; set; } =
        Array.Empty<IncomeExpenditureCashBankBalanceResponse>();
}

public class BalanceSheetLineResponse
{
    public int LedgerAccountId { get; set; }
    public string LedgerCode { get; set; } = string.Empty;
    public string LedgerName { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal PeriodDebit { get; set; }
    public decimal PeriodCredit { get; set; }
    public decimal Amount { get; set; }
    public bool IsComputedLine { get; set; }
}

public class BalanceSheetResponse
{
    public DateTime AsOfDate { get; set; }
    public decimal TotalAssets { get; set; }
    public decimal TotalLiabilities { get; set; }
    public decimal TotalEquity { get; set; }
    public decimal NetSurplus { get; set; }
    public decimal TotalLiabilitiesAndEquity { get; set; }
    public bool IsBalanced { get; set; }
    public IReadOnlyList<BalanceSheetLineResponse> Lines { get; set; } =
        Array.Empty<BalanceSheetLineResponse>();
}

public class ReceiptsAndPaymentsResponse
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string? FinancialYear { get; set; }
    public decimal TotalReceipts { get; set; }
    public decimal TotalPayments { get; set; }
    public decimal NetExcess { get; set; }
    public decimal TotalOpeningBalances { get; set; }
    public decimal TotalClosingBalances { get; set; }
    public decimal GrandTotalReceiptSide { get; set; }
    public decimal GrandTotalPaymentSide { get; set; }
    public bool IsBalanced { get; set; }
    public IReadOnlyList<string> Warnings { get; set; } = Array.Empty<string>();
    public IReadOnlyList<IncomeExpenditureLineResponse> ReceiptLines { get; set; } =
        Array.Empty<IncomeExpenditureLineResponse>();
    public IReadOnlyList<IncomeExpenditureLineResponse> PaymentLines { get; set; } =
        Array.Empty<IncomeExpenditureLineResponse>();
    public IReadOnlyList<IncomeExpenditureCashBankBalanceResponse> CashBankBalances { get; set; } =
        Array.Empty<IncomeExpenditureCashBankBalanceResponse>();
}
