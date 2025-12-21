using CashFlow.Transactions.Application.DTOs;
using CashFlow.Transactions.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.Transactions.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public sealed class TransactionsController : ControllerBase
{
    private readonly ITransactionService _service;

    public TransactionsController(ITransactionService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] RecordTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.RecordAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetByDate([FromQuery] DateTime date, CancellationToken cancellationToken)
    {
        var result = await _service.GetByDateAsync(date, cancellationToken);
        return Ok(result);
    }
}
