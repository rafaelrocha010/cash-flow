using CashFlow.Transactions.Domain.Entities;

namespace CashFlow.Transactions.Domain.Interfaces;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken);
    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Transaction>> GetByDateAsync(DateTime date, CancellationToken cancellationToken);
}
