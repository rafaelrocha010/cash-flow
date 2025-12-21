using CashFlow.DailySummary.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.DailySummary.Infrastructure.Persistence.Configurations;

public sealed class OutboxConsumptionConfiguration : IEntityTypeConfiguration<OutboxConsumption>
{
    public void Configure(EntityTypeBuilder<OutboxConsumption> builder)
    {
        builder.ToTable("outbox_consumption");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.OutboxMessageId).HasColumnName("outbox_message_id").IsRequired();
        builder.Property(x => x.ConsumerName).HasColumnName("consumer_name").HasMaxLength(80).IsRequired();
        builder.Property(x => x.ConsumedAtUtc).HasColumnName("consumed_at_utc").IsRequired();

        builder.HasIndex(x => new { x.OutboxMessageId, x.ConsumerName })
            .IsUnique()
            .HasDatabaseName("ux_outbox_consumption_message_consumer");
    }
}
