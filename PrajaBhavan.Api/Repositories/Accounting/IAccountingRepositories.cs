using PrajaBhavan.Api.Models;

namespace PrajaBhavan.Api.Repositories.Accounting;

public interface IChartOfAccountsRepository
{
    Task<IReadOnlyList<ChartOfAccountRecord>> GetAllAsync();
    Task<ChartOfAccountRecord?> GetByIdAsync(int chartOfAccountId);
    Task<int> CreateAsync(ChartOfAccountRecord account, int? createdBy);
    Task<bool> UpdateAsync(ChartOfAccountRecord account, int? modifiedBy);
}

public interface ILedgerAccountsRepository
{
    Task<IReadOnlyList<LedgerAccountRecord>> GetAllAsync();
    Task<LedgerAccountRecord?> GetByIdAsync(int ledgerAccountId);
    Task<int> CreateAsync(LedgerAccountRecord account, int? createdBy);
    Task<bool> UpdateAsync(LedgerAccountRecord account, int? modifiedBy);
    Task<(long JournalEntryId, string JournalNumber)> SetOpeningBalanceAsync(
        int ledgerAccountId,
        decimal openingBalance,
        string openingBalanceType,
        DateTime openingDate,
        string? description,
        int? createdBy);
}

public interface IJournalRepository
{
    Task<IReadOnlyList<JournalEntryRecord>> GetAllAsync();
    Task<JournalEntryRecord?> GetByIdAsync(long journalEntryId);
    Task<(long JournalEntryId, string JournalNumber)> CreateAsync(
        JournalEntryRecord entry,
        IReadOnlyList<JournalEntryLineRecord> lines,
        int? createdBy);
    Task PostAsync(long journalEntryId, int? modifiedBy);
}
