using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Infrastructure.Interfaces;
using CashFlow.Transactions.Infrastructure.Outbox;
using Microsoft.Extensions.Logging;

namespace CashFlow.Transactions.Infrastructure.Messaging;

public sealed class OutboxDispatcher : IOutboxDispatcher
{
    private const int BatchSize = 50;
    private const int MaxRetries = 10;

    private readonly IOutboxMessageRepository _repository;
    private readonly IOutboxPublisher _publisher;
    private readonly IExecutionStrategy _executionStrategy;
    private readonly ILogger<OutboxDispatcher> _logger;

    public OutboxDispatcher(
        IOutboxMessageRepository repository,
        IOutboxPublisher publisher,
        IExecutionStrategy executionStrategy,
        ILogger<OutboxDispatcher> logger)
    {
        _repository = repository;
        _publisher = publisher;
        _executionStrategy = executionStrategy;
        _logger = logger;
    }

    public async Task DispatchPendingAsync(CancellationToken cancellationToken = default)
    {
        var messages = await _repository.GetPendingBatchAsync(BatchSize, cancellationToken);

        foreach (var message in messages)
        {
            if (cancellationToken.IsCancellationRequested) break;

            message.MarkProcessing();
            await _repository.SaveChangesAsync(cancellationToken);

            try
            {
                await _executionStrategy.ExecuteAsync(
                    ct => _publisher.PublishAsync(message, ct),
                    cancellationToken);

                message.MarkProcessed();
            }
            catch (Exception ex)
            {
                if (message.RetryCount >= MaxRetries)
                    message.MarkFailed(ex.Message);
                else
                    message.MarkPendingAgain(ex.Message);

                _logger.LogWarning(ex, "Outbox dispatch failed. MessageId={MessageId}", message.Id);
            }

            await _repository.SaveChangesAsync(cancellationToken);
        }
    }
}

