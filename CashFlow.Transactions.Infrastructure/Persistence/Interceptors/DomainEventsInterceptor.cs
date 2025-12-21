using System.Text.Json;
using CashFlow.Transactions.Domain.Common;
using CashFlow.Transactions.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CashFlow.Transactions.Infrastructure.Persistence.Interceptors;

public sealed class DomainEventsInterceptor : SaveChangesInterceptor
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context is null)
            return ValueTask.FromResult(result);

        var entities = context.ChangeTracker
            .Entries<Entity>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToList();

        if (entities.Count == 0)
            return ValueTask.FromResult(result);

        var outboxMessages = new List<OutboxMessage>(capacity: 16);

        foreach (var entity in entities)
        {
            foreach (var domainEvent in entity.DomainEvents)
            {
                var eventType = domainEvent.GetType().FullName ?? domainEvent.GetType().Name;

                // ✅ SERIALIZAÇÃO CORRETA: usa o tipo concreto do evento
                var payload = JsonSerializer.Serialize(domainEvent, domainEvent.GetType(), JsonOptions);

                outboxMessages.Add(new OutboxMessage(
                    aggregateId: TryGetAggregateId(entity),
                    eventType: eventType,
                    payload: payload,
                    occurredOnUtc: domainEvent.OccurredOnUtc
                ));
            }

            entity.ClearDomainEvents();
        }

        // grava OUTBOX na mesma transação do SaveChanges
        context.Set<OutboxMessage>().AddRange(outboxMessages);

        return ValueTask.FromResult(result);
    }

    private static Guid TryGetAggregateId(Entity entity)
    {
        var prop = entity.GetType().GetProperty("Id");
        if (prop?.PropertyType == typeof(Guid))
        {
            var id = (Guid)prop.GetValue(entity)!;
            if (id != Guid.Empty) return id;
        }

        return Guid.NewGuid();
    }
}
