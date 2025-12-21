using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using CashFlow.Transactions.Application.Interfaces;
using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Domain.Common;

namespace CashFlow.Transactions.Application.Outbox;

public sealed class JsonDomainEventSerializer : IDomainEventSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public string Serialize(IDomainEvent domainEvent)
    {
        if (domainEvent is null) throw new ArgumentNullException(nameof(domainEvent));

        var type = domainEvent.GetType();
        return JsonSerializer.Serialize(domainEvent, type, Options);
    }
}

