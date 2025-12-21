using CashFlow.Transactions.Domain.Entities;
using CashFlow.Transactions.Infrastructure.Outbox;
using CashFlow.Transactions.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Transactions.Infrastructure.Persistence;

public sealed class TransactionsDbContext : DbContext
{

    public TransactionsDbContext(
        DbContextOptions<TransactionsDbContext> options)
        : base(options)
    {
        
    }
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TransactionsDbContext).Assembly);

        modelBuilder.Entity<Transaction>()
            .Ignore(x => x.DomainEvents);

        base.OnModelCreating(modelBuilder);
    }

}
