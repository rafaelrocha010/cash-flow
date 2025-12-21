using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Infrastructure.Interfaces;
using Polly;

namespace CashFlow.Transactions.Infrastructure.Resilience;

public sealed class PollyExecutionStrategy : IExecutionStrategy
{
    private readonly AsyncPolicy _policy;

    public PollyExecutionStrategy(int retries = 3)
    {
        _policy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(retries, attempt =>
                TimeSpan.FromMilliseconds(200 * Math.Pow(2, attempt)));
    }

    public Task ExecuteAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
        => _policy.ExecuteAsync(ct => action(ct), cancellationToken);
}

