using Microsoft.AspNetCore.Mvc;
using PrajaBhavan.Api.DTOs.Bookings;
using PrajaBhavan.Api.Repositories;
using PrajaBhavan.Api.Services;

namespace PrajaBhavan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HallBookingsController : ControllerBase
{
    private readonly IHallRepository _hallRepository;
    private readonly IHallBookingService _hallBookingService;
    public HallBookingsController(IHallRepository hallRepository, IHallBookingService hallBookingService)
    {
        _hallRepository = hallRepository;
        _hallBookingService = hallBookingService;
    }

    [HttpGet]
    public async Task<IActionResult> GetBookings(CancellationToken cancellationToken)
    {
        var bookings = await _hallRepository.GetBookingsAsync(cancellationToken);
        return Ok(bookings);
    }

    [HttpGet("availability")]
    public async Task<IActionResult> GetDayAvailability(
        [FromQuery] int functionHallId,
        [FromQuery] DateOnly eventDate,
        [FromQuery] int? excludeHallBookingId,
        CancellationToken cancellationToken)
    {
        if (functionHallId <= 0)
        {
            return BadRequest(new { message = "functionHallId is required." });
        }

        var availability = await _hallBookingService.GetDayAvailabilityAsync(
            functionHallId,
            eventDate,
            excludeHallBookingId,
            cancellationToken);
        return Ok(availability);
    }

    [HttpPost("pricing-preview")]
    public async Task<IActionResult> PreviewPricing([FromBody] BookingPricingPreviewRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var preview = await _hallBookingService.PreviewPricingAsync(request, cancellationToken);
            return Ok(preview);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateHallBookingRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var booking = await _hallBookingService.CreateBookingAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetBookings), new { id = booking.HallBookingId }, booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBooking(
        int id,
        [FromBody] UpdateHallBookingRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var booking = await _hallBookingService.UpdateBookingAsync(id, request, cancellationToken);
            return Ok(booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBooking(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _hallBookingService.DeleteBookingAsync(id, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}