using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Application.Interfaces;
using CashFlow.Transactions.Infrastructure.Interfaces;
using CashFlow.Transactions.Infrastructure.Outbox;

namespace CashFlow.Transactions.Infrastructure.Outbox;

public sealed class OutboxWriter : IOutboxWriter
{
    private readonly IOutboxMessageRepository _repository;

    public OutboxWriter(IOutboxMessageRepository repository)
    {
        _repository = repository;
    }

    public async Task AddAsync(OutboxMessageDescriptor message, CancellationToken cancellationToken = default)
    {
        var entity = new OutboxMessage(
            aggregateId: message.AggregateId,
            eventType: message.EventType,
            payload: message.Payload,
            occurredOnUtc: message.OccurredOnUtc);

        await _repository.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<OutboxMessageDescriptor> messages, CancellationToken cancellationToken = default)
    {
        foreach (var msg in messages)
            await AddAsync(msg, cancellationToken);
    }


}

