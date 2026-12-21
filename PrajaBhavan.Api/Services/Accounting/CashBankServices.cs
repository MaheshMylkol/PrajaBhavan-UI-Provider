using PrajaBhavan.Api.DTOs.Accounting;
using PrajaBhavan.Api.Models;
using PrajaBhavan.Api.Repositories.Accounting;
using PrajaBhavan.Api.Services.Accounting;

namespace PrajaBhavan.Api.Services.Accounting;
public class BankAccountsService : IBankAccountsService
{
    private static readonly HashSet<string> AccountTypes = ["Current", "Savings", "Other"];
    private static readonly HashSet<string> Statuses = ["Active", "Closed"];

    private readonly IBankAccountsRepository _repository;
    public BankAccountsService(IBankAccountsRepository repository)
    {
        _repository = repository;
    }
    public async Task<IReadOnlyList<BankAccountResponse>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(Map).ToList();
    }
    public async Task<BankAccountResponse?> GetByIdAsync(int bankAccountId)
    {
        if (bankAccountId <= 0)        
            throw new ArgumentException("Invalid bank account ID.");        

        var item = await _repository.GetByIdAsync(bankAccountId);
        return item is null ? null : Map(item);
    }
    public async Task<CreateBankAccountResponse> CreateAsync(CreateBankAccountRequest request, int? createdBy)
    {
        var bankName = request.BankName?.Trim() ?? string.Empty;
        var accountNumber = request.AccountNumber?.Trim() ?? string.Empty;
        var accountType = request.AccountType?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(bankName))        
            throw new ArgumentException("Bank name is required.");        

        if (string.IsNullOrWhiteSpace(accountNumber))        
            throw new ArgumentException("Account number is required.");        

        if (!AccountTypes.Contains(accountType))        
            throw new ArgumentException("Account type must be Current, Savings, or Other.");        

        if (request.OpeningDate == default)        
            throw new ArgumentException("Opening date is required.");        

        var (bankAccountId, ledgerAccountId, ledgerCode) = await _repository.CreateAsync(
            new BankAccountRecord
            {
                BankName = bankName,
                BranchName = string.IsNullOrWhiteSpace(request.BranchName) ? null : request.BranchName.Trim(),
                AccountNumber = accountNumber,
                IFSCCode = string.IsNullOrWhiteSpace(request.IFSCCode) ? null : request.IFSCCode.Trim(),
                AccountType = accountType,
                OpeningDate = request.OpeningDate.Date,
            },
            createdBy);

        return new CreateBankAccountResponse
        {
            BankAccountId = bankAccountId,
            LedgerAccountId = ledgerAccountId,
            LedgerCode = ledgerCode,
            Message = "Bank account created successfully.",
        };
    }
    public async Task UpdateAsync(int bankAccountId, UpdateBankAccountRequest request, int? modifiedBy)
    {
        if (bankAccountId <= 0)        
            throw new ArgumentException("Invalid bank account ID.");        

        var bankName = request.BankName?.Trim() ?? string.Empty;
        var accountNumber = request.AccountNumber?.Trim() ?? string.Empty;
        var accountType = request.AccountType?.Trim() ?? string.Empty;
        var status = request.Status?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(bankName))        
            throw new ArgumentException("Bank name is required.");        

        if (string.IsNullOrWhiteSpace(accountNumber))        
            throw new ArgumentException("Account number is required.");        

        if (!AccountTypes.Contains(accountType))        
            throw new ArgumentException("Account type must be Current, Savings, or Other.");        

        if (!Statuses.Contains(status))        
            throw new ArgumentException("Status must be Active or Closed.");
        
        var updated = await _repository.UpdateAsync(
            new BankAccountRecord
            {
                BankAccountId = bankAccountId,
                BankName = bankName,
                BranchName = string.IsNullOrWhiteSpace(request.BranchName) ? null : request.BranchName.Trim(),
                AccountNumber = accountNumber,
                IFSCCode = string.IsNullOrWhiteSpace(request.IFSCCode) ? null : request.IFSCCode.Trim(),
                AccountType = accountType,
                Status = status,
                ClosingDate = request.ClosingDate?.Date,
            },
            modifiedBy);

        if (!updated)        
            throw new KeyNotFoundException("Bank account was not found.");        
    }
    public async Task<CreateJournalResponse> SetOpeningBalanceAsync(int bankAccountId, BankOpeningBalanceRequest request, int? createdBy)
    {
        if (bankAccountId <= 0)        
            throw new ArgumentException("Invalid bank account ID.");        

        if (request.OpeningBalance < 0)        
            throw new ArgumentException("Opening balance cannot be negative.");        

        if (request.OpeningDate == default)        
            throw new ArgumentException("Opening date is required.");
        
        var (journalEntryId, journalNumber) = await _repository.SetOpeningBalanceAsync(
            bankAccountId,
            request.OpeningBalance,
            request.OpeningDate.Date,
            string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            createdBy);
        return new CreateJournalResponse
        {
            JournalEntryId = journalEntryId,
            JournalNumber = journalNumber,
            Message = journalEntryId == 0
                ? "Opening balance cleared."
                : "Opening balance posted.",
        };
    }
    private static BankAccountResponse Map(BankAccountRecord record)
    {
        return new BankAccountResponse
        {
            BankAccountId = record.BankAccountId,
            LedgerAccountId = record.LedgerAccountId,
            LedgerCode = record.LedgerCode,
            LedgerName = record.LedgerName,
            LedgerCurrentBalance = record.LedgerCurrentBalance,
            BankName = record.BankName,
            BranchName = record.BranchName,
            AccountNumber = record.AccountNumber,
            IFSCCode = record.IFSCCode,
            AccountType = record.AccountType,
            OpeningBalance = record.OpeningBalance,
            CurrentBalance = record.CurrentBalance,
            OpeningDate = record.OpeningDate,
            ClosingDate = record.ClosingDate,
            Status = record.Status,
            CreatedDate = record.CreatedDate,
            ModifiedDate = record.ModifiedDate,
        };
    }
}
public class CashBankService : ICashBankService
{
    private static readonly HashSet<string> Instruments = ["Cash", "Bank"];
    private static readonly HashSet<string> SourceTypes =
        ["Savings", "Loan", "Expense", "Income", "Manual", "Transfer", "Opening", "Other"];
    private static readonly HashSet<string> PaymentModes = ["Cash", "UPI", "Bank", "Cheque", "Other"];
    private static readonly HashSet<string> Directions = ["CashToBank", "BankToCash"];
    private readonly ICashBankRepository _repository;

    public CashBankService(ICashBankRepository repository)
    {
        _repository = repository;
    }
    public async Task<CashBankPostResponse> ReceiptAsync(CashBankReceiptPaymentRequest request, int? createdBy)
    {
        ValidateMovement(request);
        var result = await _repository.ReceiptAsync(
            request.TransactionDate.Date,
            request.Instrument.Trim(),
            request.Instrument.Trim() == "Bank" ? request.BankAccountId : null,
            request.ContraLedgerAccountId,
            request.Amount,
            string.IsNullOrWhiteSpace(request.SourceType) ? "Manual" : request.SourceType.Trim(),
            string.IsNullOrWhiteSpace(request.PaymentMode) ? null : request.PaymentMode.Trim(),
            string.IsNullOrWhiteSpace(request.ChequeOrInstrumentNo)
                ? null
                : request.ChequeOrInstrumentNo.Trim(),
            string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            createdBy);

        return MapPost(result, "Receipt posted.");
    }
    public async Task<CashBankPostResponse> PaymentAsync(CashBankReceiptPaymentRequest request, int? createdBy)
    {
        ValidateMovement(request);
        var result = await _repository.PaymentAsync(
            request.TransactionDate.Date,
            request.Instrument.Trim(),
            request.Instrument.Trim() == "Bank" ? request.BankAccountId : null,
            request.ContraLedgerAccountId,
            request.Amount,
            string.IsNullOrWhiteSpace(request.SourceType) ? "Manual" : request.SourceType.Trim(),
            string.IsNullOrWhiteSpace(request.PaymentMode) ? null : request.PaymentMode.Trim(),
            string.IsNullOrWhiteSpace(request.ChequeOrInstrumentNo)
                ? null
                : request.ChequeOrInstrumentNo.Trim(),
            string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            createdBy);

        return MapPost(result, "Payment posted.");
    }
    public async Task<CashBankPostResponse> TransferAsync(CashBankTransferRequest request, int? createdBy)
    {
        if (request.TransactionDate == default)        
            throw new ArgumentException("Transaction date is required.");        

        var direction = request.Direction?.Trim() ?? string.Empty;

        if (!Directions.Contains(direction))        
            throw new ArgumentException("Direction must be CashToBank or BankToCash.");        

        if (request.BankAccountId <= 0)        
            throw new ArgumentException("Bank account is required.");        

        if (request.Amount <= 0)        
            throw new ArgumentException("Amount must be greater than zero.");        

        var result = await _repository.TransferAsync(
            request.TransactionDate.Date,
            direction,
            request.BankAccountId,
            request.Amount,
            string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            createdBy);

        return MapPost(result, "Transfer posted.");
    }
    public async Task<CashBankReverseResponse> ReverseAsync(long cashBankTransactionId, string? reason, int? userId)
    {
        if (cashBankTransactionId <= 0)        
            throw new ArgumentException("Cash/bank transaction was not found.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("A reversal reason is required.");

        var trimmedReason = reason.Trim();
        var result = await _repository.ReverseAsync(cashBankTransactionId, trimmedReason, userId);

        return new CashBankReverseResponse
        {
            OriginalTransactionId = result.OriginalTransactionId,
            ReversalTransactionId = result.ReversalTransactionId,
            ReversalReferenceNumber = result.ReversalReferenceNumber,
            JournalEntryId = result.JournalEntryId,
            JournalNumber = result.JournalNumber,
            Amount = result.Amount,
            CashBalance = result.CashBalance,
            BankBalance = result.BankBalance,
            Message = $"Reversal {result.ReversalReferenceNumber} posted.",
        };
    }
    public async Task<CashBankBookResponse> GetCashBookAsync(DateTime fromDate, DateTime toDate)
    {
        ValidateRange(fromDate, toDate);
        var book = await _repository.GetCashBookAsync(fromDate.Date, toDate.Date);
        var response = MapBook(book);
        response.Lines = response.Lines
            .OrderByDescending(line => line.TransactionDate)
            .ThenByDescending(line => line.CashBankTransactionId)
            .ToList();
        return response;
    }
    public async Task<CashBankBookResponse> GetBankBookAsync(int bankAccountId, DateTime fromDate, DateTime toDate)
    {
        if (bankAccountId <= 0)        
            throw new ArgumentException("Invalid bank account ID.");        

        ValidateRange(fromDate, toDate);
        var book = await _repository.GetBankBookAsync(bankAccountId, fromDate.Date, toDate.Date);
        return MapBook(book);
    }
    public async Task<IReadOnlyList<ExpenseTransactionResponse>> GetExpensesAsync(DateTime fromDate, DateTime toDate)
    {
        ValidateRange(fromDate, toDate);
        var items = await _repository.GetExpensesAsync(fromDate.Date, toDate.Date);

        return items.Select(item => new ExpenseTransactionResponse
        {
            CashBankTransactionId = item.CashBankTransactionId,
            TransactionDate = item.TransactionDate,
            ReferenceNumber = item.ReferenceNumber,
            Instrument = item.Instrument,
            PaymentMode = item.PaymentMode,
            Amount = item.Amount,
            Description = item.Description,
            JournalEntryId = item.JournalEntryId,
            Status = item.Status,
            ExpenseLedgerCode = item.ExpenseLedgerCode,
            ExpenseLedgerName = item.ExpenseLedgerName,
            PaidFrom = item.PaidFrom,
        }).ToList();
    }
    public async Task<CreateJournalResponse> SetCashOpeningBalanceAsync(CashOpeningBalanceRequest request, int? createdBy)
    {
        if (request.OpeningBalance < 0)        
            throw new ArgumentException("Opening balance cannot be negative.");        

        if (request.OpeningDate == default)        
            throw new ArgumentException("Opening date is required.");        

        var (journalEntryId, journalNumber) = await _repository.SetCashOpeningBalanceAsync(
            request.OpeningBalance,
            request.OpeningDate.Date,
            string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            createdBy);

        return new CreateJournalResponse
        {
            JournalEntryId = journalEntryId,
            JournalNumber = journalNumber,
            Message = journalEntryId == 0
                ? "Opening balance cleared."
                : "Opening balance posted.",
        };
    }

    public async Task<CreateJournalResponse> ReplaceCashOpeningBalanceAsync(CashOpeningBalanceRequest request, int? createdBy)
    {
        if (request.OpeningBalance < 0)
            throw new ArgumentException("Opening balance cannot be negative.");

        if (request.OpeningDate == default)
            throw new ArgumentException("Opening date is required.");

        var (journalEntryId, journalNumber) = await _repository.ReplaceCashOpeningBalanceAsync(
            request.OpeningBalance,
            request.OpeningDate.Date,
            string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            createdBy);

        return new CreateJournalResponse
        {
            JournalEntryId = journalEntryId,
            JournalNumber = journalNumber,
            Message = request.OpeningBalance == 0
                ? "Cash opening balance cleared."
                : "Cash opening balance replaced.",
        };
    }

    private static void ValidateMovement(CashBankReceiptPaymentRequest request)
    {
        if (request.TransactionDate == default)        
            throw new ArgumentException("Transaction date is required.");        

        var instrument = request.Instrument?.Trim() ?? string.Empty;

        if (!Instruments.Contains(instrument))        
            throw new ArgumentException("Instrument must be Cash or Bank.");        

        if (instrument == "Bank" && request.BankAccountId is not > 0)        
            throw new ArgumentException("Bank account is required for a bank transaction.");        

        if (request.ContraLedgerAccountId <= 0)        
            throw new ArgumentException("Contra ledger is required.");        

        if (request.Amount <= 0)        
            throw new ArgumentException("Amount must be greater than zero.");        

        var sourceType = string.IsNullOrWhiteSpace(request.SourceType) ? "Manual" : request.SourceType.Trim();

        if (!SourceTypes.Contains(sourceType))        
            throw new ArgumentException("Invalid source type.");        

        if (!string.IsNullOrWhiteSpace(request.PaymentMode) && !PaymentModes.Contains(request.PaymentMode.Trim()))        
            throw new ArgumentException("Invalid payment mode.");        
    }
    private static void ValidateRange(DateTime fromDate, DateTime toDate)
    {
        if (fromDate == default || toDate == default)        
            throw new ArgumentException("From date and to date are required.");        

        if (toDate.Date < fromDate.Date)        
            throw new ArgumentException("To date cannot be before from date.");        
    }
    private static CashBankPostResponse MapPost(CashBankPostResult result, string message)
    {
        return new CashBankPostResponse
        {
            CashBankTransactionId = result.CashBankTransactionId,
            ReferenceNumber = result.ReferenceNumber,
            JournalEntryId = result.JournalEntryId,
            Message = message,
        };
    }
    private static CashBankBookResponse MapBook(CashBankBookRecord book)
    {
        return new CashBankBookResponse
        {
            BankAccountId = book.Summary.BankAccountId,
            FromDate = book.Summary.FromDate,
            ToDate = book.Summary.ToDate,
            OpeningBalance = book.Summary.OpeningBalance,
            TotalReceipts = book.Summary.TotalReceipts,
            TotalPayments = book.Summary.TotalPayments,
            ClosingBalance = book.Summary.ClosingBalance,
            Lines = book.Lines.Select(line => new CashBookEntryResponse
            {
                CashBankTransactionId = line.CashBankTransactionId,
                TransactionDate = line.TransactionDate,
                ReferenceNumber = line.ReferenceNumber,
                TransactionType = line.TransactionType,
                SourceType = line.SourceType,
                ContraLedgerCode = line.ContraLedgerCode,
                ContraLedgerName = line.ContraLedgerName,
                Receipt = line.Receipt,
                Payment = line.Payment,
                Amount = line.Amount,
                Instrument = line.Instrument,
                PaymentMode = line.PaymentMode,
                ChequeOrInstrumentNo = line.ChequeOrInstrumentNo,
                Direction = line.Direction,
                Balance = line.Balance,
                Description = line.Description,
                JournalEntryId = line.JournalEntryId,
                Status = line.Status,
                ReversedByTransactionId = line.ReversedByTransactionId,
            }).ToList(),
        };
    }
}
public class CashBankDailyClosingService : ICashBankDailyClosingService
{
    private readonly ICashBankDailyClosingRepository _repository;
    public CashBankDailyClosingService(ICashBankDailyClosingRepository repository)
    {
        _repository = repository;
    }
    public async Task<IReadOnlyList<CashBankDailyClosingResponse>> GetAsync(DateTime? closingDate, string? instrument, int? bankAccountId)
    {
        var items = await _repository.GetAsync(
            closingDate?.Date,
            string.IsNullOrWhiteSpace(instrument) ? null : instrument.Trim(),
            bankAccountId is > 0 ? bankAccountId : null);

        return items.Select(Map).ToList();
    }
    public async Task<CreateEntityResponse> PrepareAsync(PrepareDailyClosingRequest request, int? preparedBy)
    {
        if (request.ClosingDate == default)        
            throw new ArgumentException("Closing date is required.");        

        var instrument = request.Instrument?.Trim() ?? string.Empty;

        if (instrument is not ("Cash" or "Bank"))        
            throw new ArgumentException("Instrument must be Cash or Bank.");        

        if (instrument == "Bank" && request.BankAccountId is not > 0)        
            throw new ArgumentException("Bank account is required for a bank closing.");        

        if (request.DeclaredClosingBalance < 0)        
            throw new ArgumentException("Declared closing balance cannot be negative.");        

        var id = await _repository.PrepareAsync(
            request.ClosingDate.Date,
            instrument,
            instrument == "Bank" ? request.BankAccountId : null,
            request.DeclaredClosingBalance,
            preparedBy);

        return new CreateEntityResponse
        {
            Id = id,
            Message = "Daily closing prepared.",
        };
    }
    public async Task FinalizeAsync(int cashBankDailyClosingId, int? finalizedBy)
    {
        if (cashBankDailyClosingId <= 0)        
            throw new ArgumentException("Invalid daily closing ID.");        

        await _repository.FinalizeAsync(cashBankDailyClosingId, finalizedBy);
    }
    private static CashBankDailyClosingResponse Map(CashBankDailyClosingRecord record)
    {
        return new CashBankDailyClosingResponse
        {
            CashBankDailyClosingId = record.CashBankDailyClosingId,
            ClosingDate = record.ClosingDate,
            Instrument = record.Instrument,
            BankAccountId = record.BankAccountId,
            BankName = record.BankName,
            AccountNumber = record.AccountNumber,
            OpeningBalance = record.OpeningBalance,
            TotalReceipts = record.TotalReceipts,
            TotalPayments = record.TotalPayments,
            SystemClosingBalance = record.SystemClosingBalance,
            DeclaredClosingBalance = record.DeclaredClosingBalance,
            Difference = record.Difference,
            Status = record.Status,
            PreparedBy = record.PreparedBy,
            PreparedDate = record.PreparedDate,
            FinalizedBy = record.FinalizedBy,
            FinalizedDate = record.FinalizedDate,
        };
    }
}
