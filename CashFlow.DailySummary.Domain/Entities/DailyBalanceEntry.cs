public sealed class DailyBalanceEntry
{
    public Guid Id { get; private set; }
    public Guid TransactionId { get; private set; }
    public DateTime Date { get; private set; }

    public decimal Amount { get; private set; }        // absoluto
    public decimal SignedAmount { get; private set; }  // com sinal

    public DateTime CreatedAtUtc { get; private set; }

    private DailyBalanceEntry() { }

    public DailyBalanceEntry(Guid transactionId, DateTime date, decimal signedAmount)
    {
        Id = Guid.NewGuid();
        TransactionId = transactionId;
        Date = date.Date;
        SignedAmount = signedAmount;
        Amount = Math.Abs(signedAmount); // ✅ preenche
        CreatedAtUtc = DateTime.UtcNow;
    }
}
