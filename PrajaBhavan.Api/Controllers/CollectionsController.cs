using Microsoft.AspNetCore.Mvc;
using PrajaBhavan.Api.DTOs.Collections;
using PrajaBhavan.Api.Services;

namespace PrajaBhavan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CollectionsController : ControllerBase
{
    private readonly ICollectionService _collectionService;

    public CollectionsController(ICollectionService collectionService)
    {
        _collectionService = collectionService;
    }

    [HttpGet("shutters/search")]
    public async Task<IActionResult> SearchShutters(
        [FromQuery] string? q,
        CancellationToken cancellationToken) =>
        Ok(await _collectionService.SearchShuttersAsync(q, cancellationToken));

    [HttpGet("shutters/{shutterId:int}/context")]
    public async Task<IActionResult> GetShutterContext(
        int shutterId,
        [FromQuery] DateOnly collectionDate,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _collectionService.GetShutterContextAsync(shutterId, collectionDate, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("shutters/rent")]
    public async Task<IActionResult> PostShutterRent(
        [FromBody] PostShutterRentCollectionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _collectionService.PostShutterRentAsync(request, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("prajabhavan/search")]
    public async Task<IActionResult> SearchHallBookings(
        [FromQuery] string? q,
        CancellationToken cancellationToken) =>
        Ok(await _collectionService.SearchHallBookingsAsync(q, cancellationToken));

    [HttpGet("prajabhavan/{hallBookingId:int}/context")]
    public async Task<IActionResult> GetHallBookingContext(
        int hallBookingId,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _collectionService.GetHallBookingContextAsync(hallBookingId, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("prajabhavan")]
    public async Task<IActionResult> PostPrajaBhavan(
        [FromBody] PostPrajaBhavanCollectionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _collectionService.PostPrajaBhavanAsync(request, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}