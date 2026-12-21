namespace PrajaBhavan.Api.DTOs.Members;

public sealed class MemberSearchResultDto
{
    public int MemberId { get; init; }
    public int? AccountNumber { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? MobileNumber { get; init; }
    public string MembershipType { get; init; } = string.Empty;
    public string MemberStatus { get; init; } = string.Empty;
}