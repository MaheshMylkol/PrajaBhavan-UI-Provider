using Microsoft.AspNetCore.Mvc;
using PrajaBhavan.Api.Repositories;

namespace PrajaBhavan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FunctionHallsController : ControllerBase
{
    private readonly IHallRepository _hallRepository;

    public FunctionHallsController(IHallRepository hallRepository)
    {
        _hallRepository = hallRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetActiveHalls(CancellationToken cancellationToken)
    {
        var halls = await _hallRepository.GetActiveHallsAsync(cancellationToken);
        return Ok(halls);
    }
}