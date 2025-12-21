namespace CashFlow.Transactions.Application.Services;

public sealed record RecordTransactionRequest(
    DateTime Date,
    decimal Amount,
    string Currency,
    int Type,
    string Description,
    string CategoryCode,
    string CategoryName
);
