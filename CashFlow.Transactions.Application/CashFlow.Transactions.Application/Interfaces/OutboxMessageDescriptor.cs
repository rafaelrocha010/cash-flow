using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CashFlow.Transactions.Application.Interfaces;

public sealed record OutboxMessageDescriptor(
    Guid AggregateId,
    string EventType,
    string Payload,
    DateTime OccurredOnUtc);

