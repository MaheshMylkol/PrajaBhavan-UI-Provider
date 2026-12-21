namespace PrajaBhavan.Api.Integration.Podupu;

using PrajaBhavan.Api.Constants;

/// <summary>Phase 1 stub until Podupu Sangam integration endpoints are available.</summary>
public sealed class StubPodupuMemberClient : IPodupuMemberClient
{
    private static readonly IReadOnlyList<PodupuMemberSnapshot> SampleMembers =
    [
        new()
        {
            MemberId = 1001,
            AccountNumber = 12045,
            FullName = "Rama Krishna Regular",
            MobileNumber = "9876543210",
            MemberStatus = MemberStatuses.Active,
            MembershipType = MembershipTypes.Regular,
            MembershipStatus = MembershipStatuses.Active,
            MembershipStartDate = new DateOnly(2018, 4, 1),
        },
        new()
        {
            MemberId = 1002,
            AccountNumber = 33012,
            FullName = "Lakshmi Nominal",
            MobileNumber = "9876501234",
            MemberStatus = MemberStatuses.Active,
            MembershipType = MembershipTypes.Nominal,
            MembershipStatus = MembershipStatuses.Active,
            MembershipStartDate = new DateOnly(2022, 1, 15),
        },
        new()
        {
            MemberId = 1003,
            AccountNumber = 5001,
            FullName = "Young Balanidi Member",
            MobileNumber = "9000011111",
            MemberStatus = MemberStatuses.Active,
            MembershipType = MembershipTypes.Balanidi,
            MembershipStatus = MembershipStatuses.Active,
            MembershipStartDate = new DateOnly(2024, 6, 1),
        },
        new()
        {
            MemberId = 1004,
            AccountNumber = 88021,
            FullName = "Market Stall Holder",
            MobileNumber = "9123456789",
            MemberStatus = MemberStatuses.Active,
            MembershipType = MembershipTypes.MarketMembers,
            MembershipStatus = MembershipStatuses.Active,
            MembershipStartDate = new DateOnly(2019, 3, 10),
        },
        new()
        {
            MemberId = 1005,
            AccountNumber = 12099,
            FullName = "Suspended Regular",
            MobileNumber = "9988776655",
            MemberStatus = "Suspended",
            MembershipType = MembershipTypes.Regular,
            MembershipStatus = MembershipStatuses.Active,
            MembershipStartDate = new DateOnly(2015, 8, 20),
        },
    ];

    public Task<IReadOnlyList<PodupuMemberSearchItem>> SearchMembersAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        var q = query.Trim();
        if (q.Length < 2)
        {
            return Task.FromResult<IReadOnlyList<PodupuMemberSearchItem>>([]);
        }

        var comparison = StringComparison.OrdinalIgnoreCase;
        var matches = SampleMembers
            .Where(m =>
                m.FullName.Contains(q, comparison)
                || (m.AccountNumber?.ToString().Contains(q, comparison) ?? false)
                || (m.MobileNumber?.Contains(q, comparison) ?? false))
            .Select(m => new PodupuMemberSearchItem
            {
                MemberId = m.MemberId,
                AccountNumber = m.AccountNumber,
                FullName = m.FullName,
                MobileNumber = m.MobileNumber,
                MembershipType = m.MembershipType,
                MemberStatus = m.MemberStatus,
            })
            .ToList();

        return Task.FromResult<IReadOnlyList<PodupuMemberSearchItem>>(matches);
    }

    public Task<PodupuMemberSnapshot?> GetMemberAsync(
        int memberId,
        CancellationToken cancellationToken = default)
    {
        var member = SampleMembers.FirstOrDefault(m => m.MemberId == memberId);
        return Task.FromResult(member);
    }
}