using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Infrastructure.Persistence;

namespace CashFlow.Transactions.Infrastructure.Persistence;

public sealed class EfUnitOfWork : IUnitOfWork
{
    private readonly TransactionsDbContext _dbContext;

    public EfUnitOfWork(TransactionsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task CommitAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}
