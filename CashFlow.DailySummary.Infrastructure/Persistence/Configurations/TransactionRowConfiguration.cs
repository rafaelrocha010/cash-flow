using CashFlow.DailySummary.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.DailySummary.Infrastructure.Persistence.Configurations;

public sealed class TransactionRowConfiguration : IEntityTypeConfiguration<TransactionRow>
{
    public void Configure(EntityTypeBuilder<TransactionRow> builder)
    {
        builder.ToTable("transactions");

        builder.HasNoKey();

        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Date).HasColumnName("date");
        builder.Property(x => x.Type).HasColumnName("type");
        builder.Property(x => x.Amount).HasColumnName("amount");
        builder.Property(x => x.Currency).HasColumnName("currency");
    }
}
