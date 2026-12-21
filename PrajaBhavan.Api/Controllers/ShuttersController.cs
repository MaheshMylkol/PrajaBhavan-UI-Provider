using Microsoft.AspNetCore.Mvc;
using PrajaBhavan.Api.DTOs.Shutters;
using PrajaBhavan.Api.Services;

namespace PrajaBhavan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ShuttersController : ControllerBase
{
    private readonly IShutterService _shutterService;
    private readonly IShutterDocumentService _documentService;

    public ShuttersController(
        IShutterService shutterService,
        IShutterDocumentService documentService)
    {
        _shutterService = shutterService;
        _documentService = documentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await _shutterService.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _shutterService.GetByIdAsync(id, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateShutterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var shutter = await _shutterService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = shutter.ShutterId }, shutter);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateShutterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _shutterService.UpdateAsync(id, request, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _shutterService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}/tenancies")]
    public async Task<IActionResult> GetTenancies(int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _shutterService.GetTenancyHistoryAsync(id, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/allocate")]
    public async Task<IActionResult> Allocate(
        int id,
        [FromBody] AllocateShutterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var tenancy = await _shutterService.AllocateAsync(id, request, cancellationToken);
            return Ok(tenancy);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/vacate")]
    public async Task<IActionResult> Vacate(
        int id,
        [FromBody] VacateShutterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _shutterService.VacateAsync(id, request, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("tenancies/{tenancyId:int}/documents")]
    public async Task<IActionResult> GetDocuments(int tenancyId, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _documentService.GetDocumentsAsync(tenancyId, cancellationToken));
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

    [HttpPost("tenancies/{tenancyId:int}/documents")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadDocument(
        int tenancyId,
        [FromForm] string documentType,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        try
        {
            var document = await _documentService.UploadAsync(
                tenancyId,
                documentType,
                file,
                cancellationToken);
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

    [HttpGet("tenancies/{tenancyId:int}/documents/{documentId:int}")]
    public async Task<IActionResult> DownloadDocument(
        int tenancyId,
        int documentId,
        CancellationToken cancellationToken)
    {
        try
        {
            var (physicalPath, contentType, _) =
                await _documentService.GetFileAsync(tenancyId, documentId, cancellationToken);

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