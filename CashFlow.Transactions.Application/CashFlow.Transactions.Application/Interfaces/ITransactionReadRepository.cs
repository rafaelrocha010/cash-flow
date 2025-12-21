using CashFlow.Transactions.Application.DTOs;

namespace CashFlow.Transactions.Application.Interfaces;

public interface ITransactionReadRepository
{
    Task<TransactionResponseDto?> GetByIdAsync(
        Guid transactionId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<TransactionResponseDto>> GetByDateAsync(
        DateTime date,
        CancellationToken cancellationToken);
}
