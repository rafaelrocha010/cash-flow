using CashFlow.Transactions.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.Transactions.Infrastructure.Persistence.Configurations;

public sealed class TransactionEntityConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Date)
            .HasColumnName("date")
            .IsRequired();

        builder.Property(x => x.Type)
            .HasColumnName("type")
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(400)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // -----------------------------
        // Money (Owned Type)
        // -----------------------------
        builder.OwnsOne(x => x.Amount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("amount")
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("currency")
                .HasMaxLength(10)
                .IsRequired();
        });

        // -----------------------------
        // Category (Owned Type) + INDEX ✅
        // -----------------------------
        builder.OwnsOne(x => x.Category, category =>
        {
            category.Property(c => c.Code)
                .HasColumnName("category_code")
                .HasMaxLength(50)
                .IsRequired();

            category.Property(c => c.Name)
                .HasColumnName("category_name")
                .HasMaxLength(100)
                .IsRequired();

            // ✅ índice correto (acesso simples no Owned Builder)
            category.HasIndex(c => c.Code)
                .HasDatabaseName("ix_transactions_category_code");
        });

        // -----------------------------
        // Indexes (root)
        // -----------------------------

        // consulta comum: listar transações por dia
        builder.HasIndex(x => x.Date)
            .HasDatabaseName("ix_transactions_date");

        // opcional (ótimo para /transactions?date=... ordenado por created_at)
        builder.HasIndex(x => new { x.Date, x.CreatedAt })
            .HasDatabaseName("ix_transactions_date_created_at");
    }
}
