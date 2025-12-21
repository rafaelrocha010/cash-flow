using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CashFlow.Transactions.Application.Interfaces;

public interface IOutboxWriter
{
    Task AddAsync(OutboxMessageDescriptor message, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<OutboxMessageDescriptor> messages, CancellationToken cancellationToken = default);

}

