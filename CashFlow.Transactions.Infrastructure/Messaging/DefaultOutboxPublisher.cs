using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Infrastructure.Interfaces;
using CashFlow.Transactions.Infrastructure.Outbox;
using Microsoft.Extensions.Logging;

namespace CashFlow.Transactions.Infrastructure.Messaging;

public sealed class DefaultOutboxPublisher : IOutboxPublisher
{
    private readonly ILogger<DefaultOutboxPublisher> _logger;

    public DefaultOutboxPublisher(ILogger<DefaultOutboxPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Outbox event published. EventType={EventType}, AggregateId={AggregateId}",
            message.EventType,
            message.AggregateId);

        return Task.CompletedTask;
    }
}

