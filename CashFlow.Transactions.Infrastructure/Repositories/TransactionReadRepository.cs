using CashFlow.Transactions.Application.DTOs;
using CashFlow.Transactions.Application.Interfaces;
using CashFlow.Transactions.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Transactions.Infrastructure.Read;

public sealed class TransactionReadRepository : ITransactionReadRepository
{
    private readonly TransactionsDbContext _dbContext;

    public TransactionReadRepository(TransactionsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TransactionResponseDto?> GetByIdAsync(
        Guid transactionId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Transactions
            .AsNoTracking()
            .Where(t => t.Id == transactionId)
            .Select(t => new TransactionResponseDto
            {
                Id = t.Id,
                Date = t.Date,
                Type = (int)t.Type,
                Amount = t.Amount.Amount,
                Currency = t.Amount.Currency,
                Description = t.Description,
                CategoryCode = t.Category.Code,
                CategoryName = t.Category.Name
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TransactionResponseDto>> GetByDateAsync(
        DateTime date,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Transactions
            .AsNoTracking()
            .Where(t => t.Date == date.Date)
            .OrderBy(t => t.CreatedAt)
            .Select(t => new TransactionResponseDto
            {
                Id = t.Id,
                Date = t.Date,
                Type = (int)t.Type,
                Amount = t.Amount.Amount,
                Currency = t.Amount.Currency,
                Description = t.Description,
                CategoryCode = t.Category.Code,
                CategoryName = t.Category.Name
            })
            .ToListAsync(cancellationToken);
    }
}
