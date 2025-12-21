using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CashFlow.Transactions.Infrastructure.Exceptions;

public sealed class OutboxPublishException : Exception
{
    public OutboxPublishException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

