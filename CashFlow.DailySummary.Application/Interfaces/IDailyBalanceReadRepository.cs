using CashFlow.DailySummary.Application.DTOs;

namespace CashFlow.DailySummary.Application.Interfaces;

public interface IDailyBalanceReadRepository
{
    Task<DailyBalanceResponseDto?> GetByDateAsync(DateTime date, CancellationToken ct);
    Task<IReadOnlyCollection<DailyBalanceResponseDto>> GetRangeAsync(DateTime from, DateTime to, CancellationToken ct);
}
