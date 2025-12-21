using CashFlow.Transactions.Domain.Common;

namespace CashFlow.Transactions.Domain.Events;

public sealed class TransactionRecordedDomainEvent : IDomainEvent
{
    public TransactionRecordedDomainEvent(Guid transactionId)
    {
        TransactionId = transactionId;
        OccurredOnUtc = DateTime.UtcNow;
    }

    public Guid TransactionId { get; }
    public DateTime OccurredOnUtc { get; }
}
