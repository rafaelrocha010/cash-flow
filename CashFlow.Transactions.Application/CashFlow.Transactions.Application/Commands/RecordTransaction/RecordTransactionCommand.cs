using CashFlow.Transactions.Application.DTOs;
using CashFlow.Transactions.Application.Interfaces;

namespace CashFlow.Transactions.Application.Commands.RecordTransaction;

public sealed record RecordTransactionCommand(
    DateTime Date,
    decimal Amount,
    string Currency,
    int Type,
    string Description,
    string CategoryCode,
    string CategoryName
) : ICommand<TransactionResponseDto>;
