using CashFlow.DailySummary.Application.DTOs;
using CashFlow.DailySummary.Application.Interfaces;
using MediatR;

namespace CashFlow.DailySummary.Application.Queries.GetDailyBalancesRange;

public sealed class GetDailyBalancesRangeQueryHandler
    : IRequestHandler<GetDailyBalancesRangeQuery, IReadOnlyCollection<DailyBalanceResponseDto>>
{
    private readonly IDailyBalanceReadRepository _repo;

    public GetDailyBalancesRangeQueryHandler(IDailyBalanceReadRepository repo)
    {
        _repo = repo;
    }

    public Task<IReadOnlyCollection<DailyBalanceResponseDto>> Handle(GetDailyBalancesRangeQuery request, CancellationToken ct)
        => _repo.GetRangeAsync(request.From.Date, request.To.Date, ct);
}
