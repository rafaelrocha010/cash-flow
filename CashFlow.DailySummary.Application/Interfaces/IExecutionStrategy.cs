namespace CashFlow.DailySummary.Application.Interfaces;

public interface IExecutionStrategy
{
    Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken);
}
