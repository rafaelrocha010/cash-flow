using CashFlow.DailySummary.Domain;
using CashFlow.DailySummary.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.DailySummary.Infrastructure.Persistence.Configurations;

public sealed class DailyBalanceConfiguration : IEntityTypeConfiguration<DailyBalance>
{
    public void Configure(EntityTypeBuilder<DailyBalance> builder)
    {
        builder.ToTable("daily_balances");

        builder.HasKey(x => x.Date);

        builder.Property(x => x.Date).HasColumnName("date");
        builder.Property(x => x.TotalCredits).HasColumnName("total_credits").HasPrecision(18, 2);
        builder.Property(x => x.TotalDebits).HasColumnName("total_debits").HasPrecision(18, 2);
        builder.Property(x => x.Balance).HasColumnName("balance").HasPrecision(18, 2);
        builder.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
    }
}
