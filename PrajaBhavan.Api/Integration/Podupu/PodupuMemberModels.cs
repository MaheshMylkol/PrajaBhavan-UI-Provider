namespace PrajaBhavan.Api.Integration.Podupu;

public sealed class PodupuMemberSnapshot
{
    public int MemberId { get; init; }
    public int? AccountNumber { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? MobileNumber { get; init; }
    public string MemberStatus { get; init; } = string.Empty;
    public string MembershipType { get; init; } = string.Empty;
    public string MembershipStatus { get; init; } = string.Empty;
    public DateOnly? MembershipStartDate { get; init; }
    public DateOnly? MembershipEndDate { get; init; }
}

public sealed class PodupuMemberSearchItem
{
    public int MemberId { get; init; }
    public int? AccountNumber { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? MobileNumber { get; init; }
    public string MembershipType { get; init; } = string.Empty;
    public string MemberStatus { get; init; } = string.Empty;
}