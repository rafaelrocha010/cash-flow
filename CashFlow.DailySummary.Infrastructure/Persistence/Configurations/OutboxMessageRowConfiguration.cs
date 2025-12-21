using CashFlow.DailySummary.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.DailySummary.Infrastructure.Persistence.Configurations;

public sealed class OutboxMessageRowConfiguration : IEntityTypeConfiguration<OutboxMessageRow>
{
    public void Configure(EntityTypeBuilder<OutboxMessageRow> builder)
    {
        builder.ToTable("outbox_messages");

        builder.HasNoKey();

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.AggregateId).HasColumnName("aggregate_id");
        builder.Property(x => x.EventType).HasColumnName("event_type");
        builder.Property(x => x.Payload).HasColumnName("payload");
        builder.Property(x => x.OccurredOnUtc).HasColumnName("occurred_on_utc");
    }
}
