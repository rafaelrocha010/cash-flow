using Microsoft.EntityFrameworkCore;

namespace CashFlow.DailySummary.Infrastructure.Persistence.Entities;

[Keyless]
public sealed class OutboxMessageRow
{
    public Guid Id { get; set; }
    public Guid AggregateId { get; set; }
    public string EventType { get; set; } = default!;
    public string Payload { get; set; } = default!;
    public DateTime OccurredOnUtc { get; set; }
}
