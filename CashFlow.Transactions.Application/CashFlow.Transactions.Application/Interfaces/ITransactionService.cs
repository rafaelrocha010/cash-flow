using CashFlow.Transactions.Application.DTOs;

namespace CashFlow.Transactions.Application.Services;

public interface ITransactionService
{
    Task<TransactionResponseDto> RecordAsync(
        RecordTransactionRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResponseDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<TransactionResponseDto>> GetByDateAsync(
        DateTime date,
        CancellationToken cancellationToken);
}
