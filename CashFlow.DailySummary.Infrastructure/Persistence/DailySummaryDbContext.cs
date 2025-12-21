using CashFlow.DailySummary.Domain.Entities;
using CashFlow.DailySummary.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CashFlow.DailySummary.Infrastructure.Persistence;

public sealed class DailySummaryDbContext : DbContext
{
    public DailySummaryDbContext(DbContextOptions<DailySummaryDbContext> options) : base(options) { }

    public DbSet<DailyBalance> DailyBalances => Set<DailyBalance>();
    public DbSet<DailyBalanceEntry> DailyBalanceEntries => Set<DailyBalanceEntry>();
    public DbSet<OutboxConsumption> OutboxConsumptions => Set<OutboxConsumption>();

    // Read models mapped to existing tables (Transactions)
    public DbSet<OutboxMessageRow> OutboxMessages => Set<OutboxMessageRow>();
    public DbSet<TransactionRow> Transactions => Set<TransactionRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DailySummaryDbContext).Assembly);
    }
}
