namespace CashFlow.DailySummary.Application.Interfaces;

public interface IDailySummaryProcessor
{
    Task ProcessPendingAsync(CancellationToken cancellationToken);
}
