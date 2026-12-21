using PrajaBhavan.Api.DTOs.Accounting;
using PrajaBhavan.Api.Models;
using PrajaBhavan.Api.Repositories.Accounting;
using PrajaBhavan.Api.Services.Accounting;

namespace PrajaBhavan.Api.Services.Accounting;

public class ChartOfAccountsService : IChartOfAccountsService
{
    private static readonly HashSet<string> AccountTypes =["Asset", "Liability", "Income", "Expense", "Equity"];
    private readonly IChartOfAccountsRepository _repository;
    public ChartOfAccountsService(IChartOfAccountsRepository repository)
    {
        _repository = repository;
    }
    public async Task<IReadOnlyList<ChartOfAccountResponse>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(Map).ToList();
    }
    public async Task<ChartOfAccountResponse?> GetByIdAsync(int chartOfAccountId)
    {
        var item = await _repository.GetByIdAsync(chartOfAccountId);
        return item is null ? null : Map(item);
    }
    public async Task<CreateEntityResponse> CreateAsync(CreateChartOfAccountRequest request, int? createdBy)
    {
        var record = Validate(request);
        var id = await _repository.CreateAsync(record, createdBy);

        return new CreateEntityResponse
        {
            Id = id,
            Message = "Chart of account created successfully.",
        };
    }
    public async Task UpdateAsync(int chartOfAccountId, UpdateChartOfAccountRequest request, int? modifiedBy)
    {
        if (chartOfAccountId <= 0)        
            throw new ArgumentException("Invalid chart of account ID.");        

        var record = Validate(request);
        record.ChartOfAccountId = chartOfAccountId;
        var updated = await _repository.UpdateAsync(record, modifiedBy);

        if (!updated)        
            throw new KeyNotFoundException("Chart of account was not found.");        
    }
    private static ChartOfAccountRecord Validate(CreateChartOfAccountRequest request)
    {
        var code = request.AccountCode?.Trim() ?? string.Empty;
        var name = request.AccountName?.Trim() ?? string.Empty;
        var type = request.AccountType?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(code))        
            throw new ArgumentException("Account code is required.");        

        if (string.IsNullOrWhiteSpace(name))        
            throw new ArgumentException("Account name is required.");        

        if (!AccountTypes.Contains(type))        
            throw new ArgumentException("Account type must be Asset, Liability, Income, Expense, or Equity.");        

        return new ChartOfAccountRecord
        {
            AccountCode = code,
            AccountName = name,
            AccountType = type,
            ParentAccountId = request.ParentAccountId is > 0 ? request.ParentAccountId : null,
            Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim(),
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder,
        };
    }
    private static ChartOfAccountResponse Map(ChartOfAccountRecord record)
    {
        return new ChartOfAccountResponse
        {
            ChartOfAccountId = record.ChartOfAccountId,
            AccountCode = record.AccountCode,
            AccountName = record.AccountName,
            AccountType = record.AccountType,
            ParentAccountId = record.ParentAccountId,
            ParentAccountCode = record.ParentAccountCode,
            ParentAccountName = record.ParentAccountName,
            Description = record.Description,
            IsActive = record.IsActive,
            DisplayOrder = record.DisplayOrder,
            CreatedDate = record.CreatedDate,
            ModifiedDate = record.ModifiedDate,
        };
    }
}
public class LedgerAccountsService : ILedgerAccountsService
{
    private readonly ILedgerAccountsRepository _repository;
    public LedgerAccountsService(ILedgerAccountsRepository repository)
    {
        _repository = repository;
    }
    public async Task<IReadOnlyList<LedgerAccountResponse>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(Map).ToList();
    }
    public async Task<LedgerAccountResponse?> GetByIdAsync(int ledgerAccountId)
    {
        var item = await _repository.GetByIdAsync(ledgerAccountId);
        return item is null ? null : Map(item);
    }
    public async Task<CreateEntityResponse> CreateAsync(CreateLedgerAccountRequest request, int? createdBy)
    {
        var record = Validate(request);
        var id = await _repository.CreateAsync(record, createdBy);

        return new CreateEntityResponse
        {
            Id = id,
            Message = "Ledger account created successfully.",
        };
    }
    public async Task UpdateAsync(int ledgerAccountId, UpdateLedgerAccountRequest request, int? modifiedBy)
    {
        if (ledgerAccountId <= 0)        
            throw new ArgumentException("Invalid ledger account ID.");        

        var record = Validate(request);
        record.LedgerAccountId = ledgerAccountId;
        var updated = await _repository.UpdateAsync(record, modifiedBy);

        if (!updated)
        {
            throw new KeyNotFoundException("Ledger account was not found.");
        }
    }
    public async Task<CreateJournalResponse> SetOpeningBalanceAsync(int ledgerAccountId, OpeningBalanceRequest request, int? createdBy)
    {
        if (ledgerAccountId <= 0)        
            throw new ArgumentException("Invalid ledger account ID.");        

        if (request.OpeningBalance < 0)        
            throw new ArgumentException("Opening balance cannot be negative.");        

        var type = request.OpeningBalanceType?.Trim() ?? string.Empty;

        if (type is not ("Debit" or "Credit"))        
            throw new ArgumentException("Opening balance type must be Debit or Credit.");        

        if (request.OpeningDate == default)        
            throw new ArgumentException("Opening date is required.");        

        var (journalEntryId, journalNumber) = await _repository.SetOpeningBalanceAsync(
            ledgerAccountId,
            request.OpeningBalance,
            type,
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
    private static LedgerAccountRecord Validate(CreateLedgerAccountRequest request)
    {
        if (request.ChartOfAccountId <= 0)        
            throw new ArgumentException("Chart of account is required.");        

        var code = request.LedgerCode?.Trim() ?? string.Empty;
        var name = request.LedgerName?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(code))        
            throw new ArgumentException("Ledger code is required.");        

        if (string.IsNullOrWhiteSpace(name))        
            throw new ArgumentException("Ledger name is required.");        

        return new LedgerAccountRecord
        {
            ChartOfAccountId = request.ChartOfAccountId,
            LedgerCode = code,
            LedgerName = name,
            IsControlAccount = request.IsControlAccount,
            IsCashAccount = request.IsCashAccount,
            IsBankAccount = request.IsBankAccount,
            IsMemberAccount = request.IsMemberAccount,
            IsActive = request.IsActive,
        };
    }
    private static LedgerAccountResponse Map(LedgerAccountRecord record)
    {
        return new LedgerAccountResponse
        {
            LedgerAccountId = record.LedgerAccountId,
            ChartOfAccountId = record.ChartOfAccountId,
            AccountCode = record.AccountCode,
            AccountName = record.AccountName,
            AccountType = record.AccountType,
            LedgerCode = record.LedgerCode,
            LedgerName = record.LedgerName,
            OpeningBalance = record.OpeningBalance,
            OpeningBalanceType = record.OpeningBalanceType,
            CurrentBalance = record.CurrentBalance,
            IsControlAccount = record.IsControlAccount,
            IsCashAccount = record.IsCashAccount,
            IsBankAccount = record.IsBankAccount,
            IsMemberAccount = record.IsMemberAccount,
            IsActive = record.IsActive,
            CreatedDate = record.CreatedDate,
            ModifiedDate = record.ModifiedDate,
        };
    }
}
public class JournalService : IJournalService
{
    private readonly IJournalRepository _repository;
    public JournalService(IJournalRepository repository)
    {
        _repository = repository;
    }
    public async Task<IReadOnlyList<JournalEntryResponse>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(Map).ToList();
    }
    public async Task<JournalEntryResponse?> GetByIdAsync(long journalEntryId)
    {
        var item = await _repository.GetByIdAsync(journalEntryId);
        return item is null ? null : Map(item);
    }
    public async Task<CreateJournalResponse> CreateAsync(CreateJournalEntryRequest request, int? createdBy)
    {
        if (request.JournalDate == default)        
            throw new ArgumentException("Journal date is required.");        

        var lines = (request.Lines ?? []).ToList();

        if (lines.Count < 2)        
            throw new ArgumentException("At least two journal lines are required.");        

        foreach (var line in lines)
        {
            if (line.LedgerAccountId <= 0)            
                throw new ArgumentException("Each line must have a ledger account.");            

            if (line.DebitAmount < 0 || line.CreditAmount < 0)            
                throw new ArgumentException("Debit and credit amounts cannot be negative.");            

            if (line.DebitAmount > 0 && line.CreditAmount > 0)            
                throw new ArgumentException("A line cannot have both debit and credit amounts.");            

            if (line.DebitAmount == 0 && line.CreditAmount == 0)            
                throw new ArgumentException("Each line must have either a debit or a credit.");            
        }

        var totalDebit = lines.Sum(line => line.DebitAmount);
        var totalCredit = lines.Sum(line => line.CreditAmount);

        if (totalDebit != totalCredit)        
            throw new ArgumentException("Journal entry is not balanced. Total debit must equal total credit.");        

        var (journalEntryId, journalNumber) = await _repository.CreateAsync(
            new JournalEntryRecord
            {
                JournalDate = request.JournalDate.Date,
                ReferenceNumber = string.IsNullOrWhiteSpace(request.ReferenceNumber)
                    ? null
                    : request.ReferenceNumber.Trim(),
                ReferenceType = string.IsNullOrWhiteSpace(request.ReferenceType)
                    ? null
                    : request.ReferenceType.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
            },
            lines.Select(line => new JournalEntryLineRecord
            {
                LedgerAccountId = line.LedgerAccountId,
                LineDescription = string.IsNullOrWhiteSpace(line.LineDescription)
                    ? null
                    : line.LineDescription.Trim(),
                DebitAmount = line.DebitAmount,
                CreditAmount = line.CreditAmount,
                ReferenceMemberId = line.ReferenceMemberId is > 0 ? line.ReferenceMemberId : null,
            }).ToList(),
            createdBy);

        return new CreateJournalResponse
        {
            JournalEntryId = journalEntryId,
            JournalNumber = journalNumber,
            Message = "Journal entry created as draft.",
        };
    }
    public async Task PostAsync(long journalEntryId, int? modifiedBy)
    {
        if (journalEntryId <= 0)        
            throw new ArgumentException("Invalid journal entry ID.");        

        await _repository.PostAsync(journalEntryId, modifiedBy);
    }
    private static JournalEntryResponse Map(JournalEntryRecord record)
    {
        return new JournalEntryResponse
        {
            JournalEntryId = record.JournalEntryId,
            JournalNumber = record.JournalNumber,
            JournalDate = record.JournalDate,
            ReferenceNumber = record.ReferenceNumber,
            ReferenceType = record.ReferenceType,
            Description = record.Description,
            TotalDebit = record.TotalDebit,
            TotalCredit = record.TotalCredit,
            Status = record.Status,
            CreatedDate = record.CreatedDate,
            ModifiedDate = record.ModifiedDate,
            Lines = record.Lines.Select(line => new JournalEntryLineResponse
            {
                JournalEntryLineId = line.JournalEntryLineId,
                JournalEntryId = line.JournalEntryId,
                LedgerAccountId = line.LedgerAccountId,
                LedgerCode = line.LedgerCode,
                LedgerName = line.LedgerName,
                LineDescription = line.LineDescription,
                DebitAmount = line.DebitAmount,
                CreditAmount = line.CreditAmount,
                ReferenceMemberId = line.ReferenceMemberId,
                CreatedDate = line.CreatedDate,
            }).ToList(),
        };
    }
}
