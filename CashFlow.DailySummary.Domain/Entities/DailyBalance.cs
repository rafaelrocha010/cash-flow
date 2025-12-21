namespace CashFlow.DailySummary.Domain.Entities;

public sealed class DailyBalance
{
    private DailyBalance() { } // EF

    public DailyBalance(DateTime date)
    {
        Date = date.Date;
        TotalCredits = 0m;
        TotalDebits = 0m;
        Balance = 0m;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public DateTime Date { get; private set; } // PK
    public decimal TotalCredits { get; private set; }
    public decimal TotalDebits { get; private set; }
    public decimal Balance { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public void Apply(decimal signedAmount)
    {
        if (signedAmount >= 0)
            TotalCredits += signedAmount;
        else
            TotalDebits += Math.Abs(signedAmount);

        Balance = TotalCredits - TotalDebits;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
