using PrajaBhavan.Api.DTOs.Accounting;

namespace PrajaBhavan.Api.Services.Accounting;
public interface IChartOfAccountsService
{
    Task<IReadOnlyList<ChartOfAccountResponse>> GetAllAsync();
    Task<ChartOfAccountResponse?> GetByIdAsync(int chartOfAccountId);
    Task<CreateEntityResponse> CreateAsync(CreateChartOfAccountRequest request, int? createdBy);
    Task UpdateAsync(int chartOfAccountId, UpdateChartOfAccountRequest request, int? modifiedBy);
}
public interface ILedgerAccountsService
{
    Task<IReadOnlyList<LedgerAccountResponse>> GetAllAsync();
    Task<LedgerAccountResponse?> GetByIdAsync(int ledgerAccountId);
    Task<CreateEntityResponse> CreateAsync(CreateLedgerAccountRequest request, int? createdBy);
    Task UpdateAsync(int ledgerAccountId, UpdateLedgerAccountRequest request, int? modifiedBy);
    Task<CreateJournalResponse> SetOpeningBalanceAsync(int ledgerAccountId, OpeningBalanceRequest request, int? createdBy);
}
public interface IJournalService
{
    Task<IReadOnlyList<JournalEntryResponse>> GetAllAsync();
    Task<JournalEntryResponse?> GetByIdAsync(long journalEntryId);
    Task<CreateJournalResponse> CreateAsync(CreateJournalEntryRequest request, int? createdBy);
    Task PostAsync(long journalEntryId, int? modifiedBy);
}
