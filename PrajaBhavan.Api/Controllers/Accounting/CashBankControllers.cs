using Microsoft.AspNetCore.Mvc;
using PrajaBhavan.Api.DTOs.Accounting;
using PrajaBhavan.Api.Services.Accounting;

namespace PrajaBhavan.Api.Controllers.Accounting;

[ApiController]
[Route("api/[controller]")]
public class BankAccountsController : ControllerBase
{
    private readonly IBankAccountsService _service;

    public BankAccountsController(IBankAccountsService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null
            ? NotFound(new { message = "Bank account was not found." })
            : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBankAccountRequest request)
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
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBankAccountRequest request)
    {
        try
        {
            await _service.UpdateAsync(id, request, AccountingUser.CurrentUserId());
            return Ok(new { message = "Bank account updated successfully." });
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
    public async Task<IActionResult> SetOpeningBalance(int id, [FromBody] BankOpeningBalanceRequest request)
    {
        try
        {
            return Ok(await _service.SetOpeningBalanceAsync(id, request, AccountingUser.CurrentUserId()));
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
[Route("api/CashBank")]
public class CashBankTransactionsController : ControllerBase
{
    private readonly ICashBankService _service;

    public CashBankTransactionsController(ICashBankService service)
    {
        _service = service;
    }

    [HttpPost("receipt")]
    public async Task<IActionResult> Receipt([FromBody] CashBankReceiptPaymentRequest request)
    {
        try
        {
            return Ok(await _service.ReceiptAsync(request, AccountingUser.CurrentUserId()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("payment")]
    public async Task<IActionResult> Payment([FromBody] CashBankReceiptPaymentRequest request)
    {
        try
        {
            return Ok(await _service.PaymentAsync(request, AccountingUser.CurrentUserId()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("expenses")]
    public async Task<IActionResult> GetExpenses([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        try
        {
            return Ok(await _service.GetExpensesAsync(fromDate, toDate));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] CashBankTransferRequest request)
    {
        try
        {
            return Ok(await _service.TransferAsync(request, AccountingUser.CurrentUserId()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("cash-opening-balance")]
    public async Task<IActionResult> SetCashOpeningBalance([FromBody] CashOpeningBalanceRequest request)
    {
        try
        {
            return Ok(await _service.SetCashOpeningBalanceAsync(request, AccountingUser.CurrentUserId()));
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

    [HttpPost("cash-opening-balance/replace")]
    public async Task<IActionResult> ReplaceCashOpeningBalance([FromBody] CashOpeningBalanceRequest request)
    {
        try
        {
            return Ok(await _service.ReplaceCashOpeningBalanceAsync(request, AccountingUser.CurrentUserId()));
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

    [HttpPost("transactions/{id:long}/reverse")]
    public async Task<IActionResult> Reverse(long id, [FromBody] ReverseCashBankTransactionRequest? request)
    {
        try
        {
            return Ok(await _service.ReverseAsync(id, request?.Reason, AccountingUser.CurrentUserId()));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

[ApiController]
[Route("api/[controller]")]
public class CashBookController : ControllerBase
{
    private readonly ICashBankService _service;

    public CashBookController(ICashBankService service)
    {
        _service = service;
    }

    [HttpGet("range")]
    public async Task<IActionResult> GetRange([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
    {
        try
        {
            return Ok(await _service.GetCashBookAsync(fromDate, toDate));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetToday()
    {
        var today = DateTime.Today;
        return Ok(await _service.GetCashBookAsync(today, today));
    }

    [HttpGet("{date}")]
    public async Task<IActionResult> GetByDate(DateTime date)
    {
        try
        {
            return Ok(await _service.GetCashBookAsync(date.Date, date.Date));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

[ApiController]
[Route("api/[controller]")]
public class BankBookController : ControllerBase
{
    private readonly ICashBankService _service;

    public BankBookController(ICashBankService service)
    {
        _service = service;
    }

    [HttpGet("{bankAccountId:int}/range")]
    public async Task<IActionResult> GetRange(
        int bankAccountId,
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate)
    {
        try
        {
            return Ok(await _service.GetBankBookAsync(bankAccountId, fromDate, toDate));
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

    [HttpGet("{bankAccountId:int}")]
    public async Task<IActionResult> GetToday(int bankAccountId)
    {
        try
        {
            var today = DateTime.Today;
            return Ok(await _service.GetBankBookAsync(bankAccountId, today, today));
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
public class CashBankDailyClosingsController : ControllerBase
{
    private readonly ICashBankDailyClosingService _service;

    public CashBankDailyClosingsController(ICashBankDailyClosingService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] DateTime? date,
        [FromQuery] string? instrument,
        [FromQuery] int? bankAccountId) =>
        Ok(await _service.GetAsync(date, instrument, bankAccountId));

    [HttpPost("prepare")]
    public async Task<IActionResult> Prepare([FromBody] PrepareDailyClosingRequest request)
    {
        try
        {
            return Ok(await _service.PrepareAsync(request, AccountingUser.CurrentUserId()));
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

    [HttpPost("{id:int}/finalize")]
    public async Task<IActionResult> Finalize(int id)
    {
        try
        {
            await _service.FinalizeAsync(id, AccountingUser.CurrentUserId());
            return Ok(new { message = "Daily closing finalized." });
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