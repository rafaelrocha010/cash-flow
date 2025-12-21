using CashFlow.DailySummary.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.DailySummary.Infrastructure.Persistence.Configurations;

public sealed class DailyBalanceEntryConfiguration : IEntityTypeConfiguration<DailyBalanceEntry>
{
    public void Configure(EntityTypeBuilder<DailyBalanceEntry> builder)
    {
        builder.ToTable("daily_balance_entries");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.TransactionId).HasColumnName("transaction_id");
        builder.Property(x => x.Date).HasColumnName("date");
        builder.Property(x => x.Amount).HasColumnName("amount").IsRequired();
        builder.Property(x => x.SignedAmount).HasColumnName("signed_amount").IsRequired();
        builder.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");

        builder.HasIndex(x => x.TransactionId)
            .IsUnique()
            .HasDatabaseName("ux_daily_balance_entries_transaction_id");

        builder.HasIndex(x => x.Date)
            .HasDatabaseName("ix_daily_balance_entries_date");
    }
}
