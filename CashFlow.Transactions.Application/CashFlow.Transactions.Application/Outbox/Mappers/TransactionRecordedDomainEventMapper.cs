using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Application.Interfaces;
using CashFlow.Transactions.Domain.Common;
using CashFlow.Transactions.Domain.Events;
using CashFlow.Transactions.Domain.Interfaces;

namespace CashFlow.Transactions.Application.Outbox.Mappers;

public sealed class TransactionRecordedDomainEventMapper : IOutboxEventMapper
{
    private readonly IDomainEventSerializer _serializer;

    public TransactionRecordedDomainEventMapper(IDomainEventSerializer serializer)
    {
        _serializer = serializer;
    }

    public bool CanMap(IDomainEvent domainEvent)
        => domainEvent is TransactionRecordedDomainEvent;

    public OutboxMessageDescriptor Map(IDomainEvent domainEvent)
    {
        var ev = domainEvent as TransactionRecordedDomainEvent
                 ?? throw new InvalidOperationException("Invalid domain event type.");

        var payload = _serializer.Serialize(ev);

        // EventType: use full name for uniqueness across bounded contexts
        var eventType = typeof(TransactionRecordedDomainEvent).FullName
                        ?? nameof(TransactionRecordedDomainEvent);

        return new OutboxMessageDescriptor(
            AggregateId: ev.TransactionId,
            EventType: eventType,
            Payload: payload,
            OccurredOnUtc: ev.OccurredOnUtc);
    }
}

