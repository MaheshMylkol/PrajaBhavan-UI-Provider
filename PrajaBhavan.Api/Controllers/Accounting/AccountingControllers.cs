using Microsoft.AspNetCore.Mvc;
using PrajaBhavan.Api.DTOs.Accounting;
using PrajaBhavan.Api.Services.Accounting;

namespace PrajaBhavan.Api.Controllers.Accounting;

[ApiController]
[Route("api/[controller]")]
public class ChartOfAccountsController : ControllerBase
{
    private readonly IChartOfAccountsService _service;
    public ChartOfAccountsController(IChartOfAccountsService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);

        if (item is null)        
            return NotFound(new { message = "Chart of account was not found." });        

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateChartOfAccountRequest request)
    {
        try
        {
            return Ok(await _service.CreateAsync(request, AccountingUser.CurrentUserId()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateChartOfAccountRequest request)
    {
        try
        {
            await _service.UpdateAsync(id, request, AccountingUser.CurrentUserId());
            return Ok(new { message = "Chart of account updated successfully." });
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
}

[ApiController]
[Route("api/[controller]")]
public class LedgerAccountsController : ControllerBase
{
    private readonly ILedgerAccountsService _service;
    public LedgerAccountsController(ILedgerAccountsService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);

        if (item is null)
        {
            return NotFound(new { message = "Ledger account was not found." });
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLedgerAccountRequest request)
    {
        try
        {
            return Ok(await _service.CreateAsync(request, AccountingUser.CurrentUserId()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLedgerAccountRequest request)
    {
        try
        {
            await _service.UpdateAsync(id, request, AccountingUser.CurrentUserId());
            return Ok(new { message = "Ledger account updated successfully." });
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

    [HttpPost("{id:int}/opening-balance")]
    public async Task<IActionResult> SetOpeningBalance(int id, [FromBody] OpeningBalanceRequest request)
    {
        try
        {
            return Ok(await _service.SetOpeningBalanceAsync(id, request, AccountingUser.CurrentUserId()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

[ApiController]
[Route("api/[controller]")]
public class JournalController : ControllerBase
{
    private readonly IJournalService _service;
    public JournalController(IJournalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var item = await _service.GetByIdAsync(id);

        if (item is null)
        {
            return NotFound(new { message = "Journal entry was not found." });
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJournalEntryRequest request)
    {
        try
        {
            return Ok(await _service.CreateAsync(request, AccountingUser.CurrentUserId()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:long}/post")]
    public async Task<IActionResult> Post(long id)
    {
        try
        {
            await _service.PostAsync(id, AccountingUser.CurrentUserId());
            return Ok(new { message = "Journal entry posted successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}