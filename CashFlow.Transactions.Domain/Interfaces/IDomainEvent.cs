namespace CashFlow.Transactions.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
