using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.DTOs.Admin;
using PrajaBhavan.Api.Repositories;

namespace PrajaBhavan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PackageTypePricingController : ControllerBase
{
    private readonly IPackageTypePricingRepository _repository;

    public PackageTypePricingController(IPackageTypePricingRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllPricingAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("package-types")]
    public async Task<IActionResult> GetPackageTypes(CancellationToken cancellationToken)
    {
        var items = await _repository.GetPackageTypesAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("resolve")]
    public async Task<IActionResult> Resolve(
        [FromQuery] bool isMemberBooking,
        [FromQuery] string eventTypeCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(eventTypeCode))
        {
            return BadRequest("Event type is required.");
        }

        var item = await _repository.ResolveAsync(isMemberBooking, eventTypeCode, cancellationToken);
        return item == null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePackageTypePricingRequest request,
        CancellationToken cancellationToken)
    {
        if (request.HallCharge < 0 || request.LabourCharge < 0)
        {
            return BadRequest("Charges cannot be negative.");
        }

        try
        {
            var created = await _repository.CreatePricingAsync(request, cancellationToken);
            return Ok(created);
        }
        catch (SqlException ex) when (ex.Number is 50000 or 2627 or 2601)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("{packageTypePricingId:int}")]
    public async Task<IActionResult> Update(
        int packageTypePricingId,
        [FromBody] UpdatePackageTypePricingRequest request,
        CancellationToken cancellationToken)
    {
        if (request.HallCharge < 0 || request.LabourCharge < 0)
        {
            return BadRequest("Charges cannot be negative.");
        }

        try
        {
            var updated = await _repository.UpdatePricingAsync(
                packageTypePricingId,
                request,
                cancellationToken);
            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{packageTypePricingId:int}")]
    public async Task<IActionResult> Delete(
        int packageTypePricingId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _repository.DeletePricingAsync(packageTypePricingId, cancellationToken);
            return NoContent();
        }
        catch (SqlException ex) when (ex.Number == 50000)
        {
            return NotFound(ex.Message);
        }
    }
}