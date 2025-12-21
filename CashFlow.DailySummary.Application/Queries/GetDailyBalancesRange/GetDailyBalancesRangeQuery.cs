using CashFlow.DailySummary.Application.DTOs;
using MediatR;

namespace CashFlow.DailySummary.Application.Queries.GetDailyBalancesRange;

public sealed record GetDailyBalancesRangeQuery(DateTime From, DateTime To)
    : IRequest<IReadOnlyCollection<DailyBalanceResponseDto>>;
