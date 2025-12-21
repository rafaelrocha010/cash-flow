using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Domain.Common;
using CashFlow.Transactions.Domain.Interfaces;

namespace CashFlow.Transactions.Application.Interfaces;

public interface IOutboxMessageFactory
{
    IReadOnlyCollection<OutboxMessageDescriptor> CreateFrom(IEnumerable<IDomainEvent> domainEvents);
}

