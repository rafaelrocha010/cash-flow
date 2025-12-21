using CashFlow.Transactions.Application.DTOs;
using MediatR;

namespace CashFlow.Transactions.Application.Queries.GetTransactionById;

public sealed record GetTransactionByIdQuery(Guid TransactionId)
    : IRequest<TransactionResponseDto?>;
