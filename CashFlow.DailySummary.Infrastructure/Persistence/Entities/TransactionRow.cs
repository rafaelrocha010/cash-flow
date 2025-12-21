using Microsoft.EntityFrameworkCore;

namespace CashFlow.DailySummary.Infrastructure.Persistence.Entities;

[Keyless]
public sealed class TransactionRow
{
    public Guid Id { get; set; }
    public DateTime Date { get; set; }
    public int Type { get; set; } // 0 debit, 1 credit
    public decimal Amount { get; set; }
    public string Currency { get; set; } = default!;
}
