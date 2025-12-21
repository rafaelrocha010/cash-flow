using CashFlow.Transactions.Domain.Entities;
using CashFlow.Transactions.Domain.ValueObjects;

namespace CashFlow.Transactions.Tests.Shared;

internal static class TransactionTestBuilder
{
    public static Transaction CreateDefault(
        DateTime? date = null,
        decimal amountValue = 12.3m,
        string currency = "BRL",
        TransactionType type = TransactionType.Credit,
        string description = "Teste App",
        string categoryCode = "TEST",
        string categoryName = "Test")
    {
        var money = new Money(amountValue, currency);
        var category = new TransactionCategory(categoryCode, categoryName);

        return Transaction.Create(
            date: (date ?? new DateTime(2025, 12, 19)).Date,
            amount: money,
            type: type,
            description: description,
            category: category);
    }
}
