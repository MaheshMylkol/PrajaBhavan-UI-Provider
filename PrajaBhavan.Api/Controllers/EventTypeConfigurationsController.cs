using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.DTOs.Admin;
using PrajaBhavan.Api.Repositories;

namespace PrajaBhavan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EventTypeConfigurationsController : ControllerBase
{
    private readonly IEventTypeConfigurationRepository _repository;

    public EventTypeConfigurationsController(IEventTypeConfigurationRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateEventTypeConfigurationRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.EventTypeCode))
        {
            return BadRequest("Event type code is required.");
        }

        if (string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return BadRequest("Display name is required.");
        }

        if (request.LabourCount < 0)
        {
            return BadRequest("Labour count cannot be negative.");
        }

        try
        {
            var created = await _repository.CreateAsync(request, cancellationToken);
            return Ok(created);
        }
        catch (SqlException ex) when (ex.Number is 50000 or 2627 or 2601)
        {
            return Conflict("Event type code already exists.");
        }
    }

    [HttpPut("{eventTypeCode}")]
    public async Task<IActionResult> Update(
        string eventTypeCode,
        [FromBody] UpdateEventTypeConfigurationRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return BadRequest("Display name is required.");
        }

        if (request.LabourCount < 0)
        {
            return BadRequest("Labour count cannot be negative.");
        }

        try
        {
            var updated = await _repository.UpdateAsync(
                eventTypeCode,
                request,
                cancellationToken);
            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{eventTypeCode}")]
    public async Task<IActionResult> Delete(string eventTypeCode, CancellationToken cancellationToken)
    {
        try
        {
            await _repository.DeleteAsync(eventTypeCode, cancellationToken);
            return NoContent();
        }
        catch (SqlException ex) when (ex.Number == 50000)
        {
            return NotFound(ex.Message);
        }
    }
}