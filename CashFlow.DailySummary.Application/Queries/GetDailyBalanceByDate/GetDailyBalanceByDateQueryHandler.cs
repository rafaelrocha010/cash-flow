using CashFlow.DailySummary.Application.DTOs;
using CashFlow.DailySummary.Application.Interfaces;
using MediatR;

namespace CashFlow.DailySummary.Application.Queries.GetDailyBalanceByDate;

public sealed class GetDailyBalanceByDateQueryHandler
    : IRequestHandler<GetDailyBalanceByDateQuery, DailyBalanceResponseDto?>
{
    private readonly IDailyBalanceReadRepository _repo;

    public GetDailyBalanceByDateQueryHandler(IDailyBalanceReadRepository repo)
    {
        _repo = repo;
    }

    public Task<DailyBalanceResponseDto?> Handle(GetDailyBalanceByDateQuery request, CancellationToken ct)
        => _repo.GetByDateAsync(request.Date.Date, ct);
}
