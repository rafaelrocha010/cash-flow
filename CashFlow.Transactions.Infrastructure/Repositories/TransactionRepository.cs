using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Domain.Entities;
using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Infrastructure.Exceptions;
using CashFlow.Transactions.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Transactions.Infrastructure.Repositories;

public sealed class TransactionRepository : ITransactionRepository
{
    private readonly TransactionsDbContext _dbContext;

    public TransactionRepository(TransactionsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbContext.Transactions.AddAsync(transaction, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new PersistenceException("Failed to add transaction.", ex);
        }
    }

    public async Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            // Note: DomainEvents is ignored via EF config, safe to load entity.
            return await _dbContext.Transactions
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new PersistenceException("Failed to load transaction by id.", ex);
        }
    }

    public async Task<IReadOnlyCollection<Transaction>> GetByDateAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        try
        {
            var target = date.Date;

            return await _dbContext.Transactions
                .AsNoTracking()
                .Where(x => x.Date.Date == target)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new PersistenceException("Failed to load transactions by date.", ex);
        }
    }
}

