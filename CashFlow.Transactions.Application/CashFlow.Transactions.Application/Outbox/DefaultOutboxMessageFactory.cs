using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Application.Interfaces;
using CashFlow.Transactions.Domain.Common;
using CashFlow.Transactions.Domain.Interfaces;

namespace CashFlow.Transactions.Application.Outbox;

public sealed class DefaultOutboxMessageFactory : IOutboxMessageFactory
{
    private readonly IReadOnlyCollection<IOutboxEventMapper> _mappers;

    public DefaultOutboxMessageFactory(IEnumerable<IOutboxEventMapper> mappers)
    {
        _mappers = mappers?.ToArray() ?? Array.Empty<IOutboxEventMapper>();
    }

    public IReadOnlyCollection<OutboxMessageDescriptor> CreateFrom(IEnumerable<IDomainEvent> domainEvents)
    {
        if (domainEvents is null) return Array.Empty<OutboxMessageDescriptor>();

        var list = new List<OutboxMessageDescriptor>();

        foreach (var ev in domainEvents)
        {
            var mapper = _mappers.FirstOrDefault(m => m.CanMap(ev));
            if (mapper is null)
            {
                // Você pode decidir “falhar rápido” aqui para garantir consistência:
                throw new InvalidOperationException($"No outbox mapper registered for event '{ev.GetType().FullName}'.");
            }

            list.Add(mapper.Map(ev));
        }

        return list;
    }
}

