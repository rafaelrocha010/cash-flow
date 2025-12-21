using CashFlow.DailySummary.Application.Queries.GetDailyBalanceByDate;
using CashFlow.DailySummary.Application.Queries.GetDailyBalancesRange;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.DailySummary.Api.Controllers;

[ApiController]
[Route("api/daily-balances")]
public sealed class DailyBalancesController : ControllerBase
{
    private readonly IMediator _mediator;

    public DailyBalancesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{date}")]
    public async Task<IActionResult> GetByDate(DateTime date, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetDailyBalanceByDateQuery(date), ct);

        if (result is null)
            return NotFound(new { message = $"No daily balance found for {date:yyyy-MM-dd}" });

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetRange([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
    {
        if (to.Date < from.Date)
            return BadRequest(new { message = "'to' must be >= 'from'." });

        var result = await _mediator.Send(new GetDailyBalancesRangeQuery(from, to), ct);
        return Ok(result);
    }
}
