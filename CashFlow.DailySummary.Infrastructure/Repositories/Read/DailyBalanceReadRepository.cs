using CashFlow.DailySummary.Application.DTOs;
using CashFlow.DailySummary.Application.Interfaces;
using CashFlow.DailySummary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.DailySummary.Infrastructure.Read;

public sealed class DailyBalanceReadRepository : IDailyBalanceReadRepository
{
    private readonly DailySummaryDbContext _db;

    public DailyBalanceReadRepository(DailySummaryDbContext db)
    {
        _db = db;
    }

    public async Task<DailyBalanceResponseDto?> GetByDateAsync(DateTime date, CancellationToken ct)
    {
        var d = date.Date;

        return await _db.DailyBalances
            .AsNoTracking()
            .Where(x => x.Date == d)
            .Select(x => new DailyBalanceResponseDto(
                x.Date,
                x.Balance,
                x.TotalCredits,
                x.TotalDebits,
                x.UpdatedAtUtc
            ))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyCollection<DailyBalanceResponseDto>> GetRangeAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        var start = from.Date;
        var end = to.Date;

        return await _db.DailyBalances
            .AsNoTracking()
            .Where(x => x.Date >= start && x.Date <= end)
            .OrderBy(x => x.Date)
            .Select(x => new DailyBalanceResponseDto(
                x.Date,
                x.Balance,
                x.TotalCredits,
                x.TotalDebits,
                x.UpdatedAtUtc
            ))
            .ToListAsync(ct);
    }
}
