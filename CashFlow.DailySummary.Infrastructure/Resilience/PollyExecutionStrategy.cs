using CashFlow.DailySummary.Application.Interfaces;
using Polly;

namespace CashFlow.DailySummary.Infrastructure.Resilience;

public sealed class PollyExecutionStrategy : IExecutionStrategy
{
    private readonly int _retries;

    public PollyExecutionStrategy(int retries)
    {
        _retries = retries < 0 ? 0 : retries;
    }

    public Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken)
    {
        var policy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: _retries,
                sleepDurationProvider: attempt => TimeSpan.FromMilliseconds(200 * attempt));

        return policy.ExecuteAsync(ct => action(ct), cancellationToken);
    }
}
