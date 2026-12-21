using Microsoft.AspNetCore.Mvc;
using PrajaBhavan.Api.DTOs.Shutters;
using PrajaBhavan.Api.Services;

namespace PrajaBhavan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ShutterBillingController : ControllerBase
{
    private readonly IShutterBillingService _billingService;

    public ShutterBillingController(IShutterBillingService billingService)
    {
        _billingService = billingService;
    }

    [HttpGet("floors")]
    public async Task<IActionResult> ListFloors(CancellationToken cancellationToken) =>
        Ok(await _billingService.ListFloorsAsync(cancellationToken));

    [HttpPost("floors")]
    public async Task<IActionResult> CreateFloor(
        [FromBody] CreateShutterFloorRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _billingService.CreateFloorAsync(request.Name, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("settings")]
    public async Task<IActionResult> GetSettings(
        [FromQuery] int? shutterFloorId,
        CancellationToken cancellationToken)
    {
        if (shutterFloorId is null or < 1)
        {
            return Ok(await _billingService.ListSettingsAsync(cancellationToken));
        }

        try
        {
            return Ok(await _billingService.GetSettingsAsync(shutterFloorId.Value, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("settings")]
    public async Task<IActionResult> UpdateSettings(
        [FromBody] UpdateShutterBillingSettingsRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _billingService.UpdateSettingsAsync(request, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("rent-hike/preview")]
    public async Task<IActionResult> PreviewRentHike(
        [FromBody] ApplyShutterRentHikeRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _billingService.PreviewRentHikeAsync(request, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("rent-hike/apply")]
    public async Task<IActionResult> ApplyRentHike(
        [FromBody] ApplyShutterRentHikeRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _billingService.ApplyRentHikeAsync(request, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}