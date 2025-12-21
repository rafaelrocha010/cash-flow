using CashFlow.Transactions.Application.DTOs;
using CashFlow.Transactions.Application.Interfaces;
using MediatR;

namespace CashFlow.Transactions.Application.Queries.GetTransactionsByDate;

public sealed class GetTransactionsByDateQueryHandler
    : IRequestHandler<GetTransactionsByDateQuery, IReadOnlyCollection<TransactionResponseDto>>
{
    private readonly ITransactionReadRepository _readRepository;

    public GetTransactionsByDateQueryHandler(ITransactionReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public Task<IReadOnlyCollection<TransactionResponseDto>> Handle(
        GetTransactionsByDateQuery request,
        CancellationToken cancellationToken)
        => _readRepository.GetByDateAsync(request.Date, cancellationToken);
}
