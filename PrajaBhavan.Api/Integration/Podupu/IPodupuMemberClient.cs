namespace PrajaBhavan.Api.Integration.Podupu;

public interface IPodupuMemberClient
{
    Task<IReadOnlyList<PodupuMemberSearchItem>> SearchMembersAsync(
        string query,
        CancellationToken cancellationToken = default);

    Task<PodupuMemberSnapshot?> GetMemberAsync(
        int memberId,
        CancellationToken cancellationToken = default);
}