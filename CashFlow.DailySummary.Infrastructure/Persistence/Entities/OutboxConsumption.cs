namespace CashFlow.DailySummary.Infrastructure.Persistence.Entities;

public sealed class OutboxConsumption
{
    private OutboxConsumption() { }

    public OutboxConsumption(Guid outboxMessageId, string consumerName)
    {
        Id = Guid.NewGuid();
        OutboxMessageId = outboxMessageId;
        ConsumerName = consumerName;
        ConsumedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid OutboxMessageId { get; private set; }
    public string ConsumerName { get; private set; } = default!;
    public DateTime ConsumedAtUtc { get; private set; }
}
