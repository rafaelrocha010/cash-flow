using CashFlow.Transactions.Domain.Common;
using CashFlow.Transactions.Domain.Events;
using CashFlow.Transactions.Domain.ValueObjects;

namespace CashFlow.Transactions.Domain.Entities;

public sealed class Transaction : Entity
{
    private Transaction() { }

    private Transaction(
        Guid id,
        DateTime date,
        Money amount,
        TransactionType type,
        string description,
        TransactionCategory category)
    {
        Id = id;
        Date = date;
        Amount = amount;
        Type = type;
        Description = description;
        Category = category;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new TransactionRecordedDomainEvent(id));
    }

    public Guid Id { get; private set; }
    public DateTime Date { get; private set; }
    public Money Amount { get; private set; } = default!;
    public TransactionType Type { get; private set; }
    public string Description { get; private set; } = default!;
    public TransactionCategory Category { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static Transaction Create(
        DateTime date,
        Money amount,
        TransactionType type,
        string description,
        TransactionCategory category)
    {
        return new Transaction(
            Guid.NewGuid(),
            date.Date,
            amount,
            type,
            description.Trim(),
            category);
    }
}
