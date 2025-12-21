namespace CashFlow.Transactions.Infrastructure.Outbox;

public sealed class OutboxMessage
{
    private OutboxMessage() { } // EF Core

    public OutboxMessage(Guid aggregateId, string eventType, string payload, DateTime occurredOnUtc)
    {
        if (aggregateId == Guid.Empty) throw new ArgumentException("AggregateId is required.", nameof(aggregateId));
        if (string.IsNullOrWhiteSpace(eventType)) throw new ArgumentException("EventType is required.", nameof(eventType));
        if (string.IsNullOrWhiteSpace(payload)) throw new ArgumentException("Payload is required.", nameof(payload));

        Id = Guid.NewGuid();
        AggregateId = aggregateId;
        EventType = eventType;
        Payload = payload;
        OccurredOnUtc = occurredOnUtc;

        Status = OutboxStatus.Pending;
        RetryCount = 0;
    }

    public Guid Id { get; private set; }
    public Guid AggregateId { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTime OccurredOnUtc { get; private set; }

    public OutboxStatus Status { get; private set; }
    public DateTime? ProcessedOnUtc { get; private set; }
    public int RetryCount { get; private set; }
    public string? LastError { get; private set; }

    public void MarkProcessing()
    {
        Status = OutboxStatus.Processing;
    }

    public void MarkProcessed()
    {
        Status = OutboxStatus.Processed;
        ProcessedOnUtc = DateTime.UtcNow;
        LastError = null;
    }

    public void MarkFailed(string error)
    {
        Status = OutboxStatus.Failed;
        RetryCount++;
        LastError = Trim(error, 2000);
    }

    public void MarkPendingAgain(string error)
    {
        Status = OutboxStatus.Pending;
        RetryCount++;
        LastError = Trim(error, 2000);
    }

    private static string Trim(string value, int max)
        => string.IsNullOrWhiteSpace(value) ? value : (value.Length <= max ? value : value[..max]);
}
