namespace CashFlow.Transactions.Application.DTOs;

public sealed class TransactionResponseDto
{
    public Guid Id { get; init; }
    public DateTime Date { get; init; }

    // Mantém o contrato simples pra API/JSON.
    public int Type { get; init; }

    public decimal Amount { get; init; }
    public string Currency { get; init; } = default!;

    public string Description { get; init; } = default!;
    public string CategoryCode { get; init; } = default!;
    public string CategoryName { get; init; } = default!;

    // AutoMapper / serialização
    public TransactionResponseDto() { }
}
