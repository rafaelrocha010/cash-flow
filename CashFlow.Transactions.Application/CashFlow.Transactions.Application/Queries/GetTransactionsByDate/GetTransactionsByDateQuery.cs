using CashFlow.Transactions.Application.DTOs;
using MediatR;

namespace CashFlow.Transactions.Application.Queries.GetTransactionsByDate;

public sealed record GetTransactionsByDateQuery(DateTime Date)
    : IRequest<IReadOnlyCollection<TransactionResponseDto>>;
