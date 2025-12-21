using CashFlow.Transactions.Application.DTOs;
using CashFlow.Transactions.Application.Interfaces;
using MediatR;

namespace CashFlow.Transactions.Application.Queries.GetTransactionById;

public sealed class GetTransactionByIdQueryHandler
    : IRequestHandler<GetTransactionByIdQuery, TransactionResponseDto?>
{
    private readonly ITransactionReadRepository _readRepository;

    public GetTransactionByIdQueryHandler(ITransactionReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public Task<TransactionResponseDto?> Handle(
        GetTransactionByIdQuery request,
        CancellationToken cancellationToken)
        => _readRepository.GetByIdAsync(request.TransactionId, cancellationToken);
}
