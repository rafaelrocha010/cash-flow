using CashFlow.Transactions.Application.Commands.RecordTransaction;
using CashFlow.Transactions.Application.DTOs;
using CashFlow.Transactions.Application.Queries.GetTransactionById;
using CashFlow.Transactions.Application.Queries.GetTransactionsByDate;
using MediatR;

namespace CashFlow.Transactions.Application.Services;

public sealed class TransactionService : ITransactionService
{
    private readonly IMediator _mediator;

    public TransactionService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<TransactionResponseDto> RecordAsync(
        RecordTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RecordTransactionCommand(
            request.Date,
            request.Amount,
            request.Currency,
            request.Type,
            request.Description,
            request.CategoryCode,
            request.CategoryName);

        return await _mediator.Send(command, cancellationToken);
    }

    public Task<TransactionResponseDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
        => _mediator.Send(new GetTransactionByIdQuery(id), cancellationToken);

    public Task<IReadOnlyCollection<TransactionResponseDto>> GetByDateAsync(
        DateTime date,
        CancellationToken cancellationToken)
        => _mediator.Send(new GetTransactionsByDateQuery(date), cancellationToken);
}
