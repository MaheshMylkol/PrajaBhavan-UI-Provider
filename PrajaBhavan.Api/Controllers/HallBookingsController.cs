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
    private readonly IHallBookingDocumentService _documentService;

    public HallBookingsController(
        IHallRepository hallRepository,
        IHallBookingService hallBookingService,
        IHallBookingDocumentService documentService)
    {
        _hallRepository = hallRepository;
        _hallBookingService = hallBookingService;
        _documentService = documentService;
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

    [HttpGet("{id:int}/documents")]
    public async Task<IActionResult> GetDocuments(int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _documentService.GetDocumentsAsync(id, cancellationToken));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/documents")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadDocument(
        int id,
        [FromForm] string documentType,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        try
        {
            var document = await _documentService.UploadAsync(id, documentType, file, cancellationToken);
            return Ok(document);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}/documents/{documentId:int}")]
    public async Task<IActionResult> DownloadDocument(
        int id,
        int documentId,
        CancellationToken cancellationToken)
    {
        try
        {
            var (physicalPath, contentType, _) =
                await _documentService.GetFileAsync(id, documentId, cancellationToken);

            return PhysicalFile(physicalPath, contentType);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}