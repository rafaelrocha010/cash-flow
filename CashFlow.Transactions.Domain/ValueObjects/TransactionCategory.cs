namespace CashFlow.Transactions.Domain.ValueObjects;

public sealed class TransactionCategory
{
    private TransactionCategory() { } // EF Core

    public TransactionCategory(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Category code is required.", nameof(code));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.", nameof(name));

        Code = code.Trim();
        Name = name.Trim();
    }

    public string Code { get; private set; } = default!;
    public string Name { get; private set; } = default!;
}
