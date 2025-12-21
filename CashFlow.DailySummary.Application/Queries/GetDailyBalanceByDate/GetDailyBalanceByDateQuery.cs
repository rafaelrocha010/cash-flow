using CashFlow.DailySummary.Application.DTOs;
using MediatR;

namespace CashFlow.DailySummary.Application.Queries.GetDailyBalanceByDate;

public sealed record GetDailyBalanceByDateQuery(DateTime Date)
    : IRequest<DailyBalanceResponseDto?>;
