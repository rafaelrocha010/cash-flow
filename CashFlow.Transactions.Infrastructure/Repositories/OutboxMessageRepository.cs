using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CashFlow.Transactions.Infrastructure.Exceptions;
using CashFlow.Transactions.Infrastructure.Interfaces;
using CashFlow.Transactions.Infrastructure.Outbox;
using CashFlow.Transactions.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Transactions.Infrastructure.Repositories;

public sealed class OutboxMessageRepository : IOutboxMessageRepository
{
    private readonly TransactionsDbContext _dbContext;

    public OutboxMessageRepository(TransactionsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(OutboxMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            await _dbContext.OutboxMessages.AddAsync(message, cancellationToken);
        }
        catch (Exception ex)
        {
            throw new PersistenceException("Failed to add outbox message.", ex);
        }
    }

    public async Task<IReadOnlyCollection<OutboxMessage>> GetPendingBatchAsync(
        int batchSize,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _dbContext.OutboxMessages
                .Where(x => x.Status == OutboxStatus.Pending)
                .OrderBy(x => x.OccurredOnUtc)
                .Take(batchSize)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new PersistenceException("Failed to load pending outbox messages.", ex);
        }
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}

