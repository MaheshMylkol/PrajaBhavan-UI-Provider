using Microsoft.AspNetCore.Mvc;
using PrajaBhavan.Api.DTOs.Members;
using PrajaBhavan.Api.Integration.Podupu;

namespace PrajaBhavan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MembersController : ControllerBase
{
    private readonly IPodupuMemberClient _podupuMemberClient;

    public MembersController(IPodupuMemberClient podupuMemberClient)
    {
        _podupuMemberClient = podupuMemberClient;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken cancellationToken)
    {
        var results = await _podupuMemberClient.SearchMembersAsync(q ?? string.Empty, cancellationToken);
        var mapped = results.Select(m => new MemberSearchResultDto
        {
            MemberId = m.MemberId,
            AccountNumber = m.AccountNumber,
            FullName = m.FullName,
            MobileNumber = m.MobileNumber,
            MembershipType = m.MembershipType,
            MemberStatus = m.MemberStatus,
        });

        return Ok(mapped);
    }
}