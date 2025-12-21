namespace CashFlow.DailySummary.Worker.Options;

public sealed class WorkerOptions
{
    public int PollIntervalSeconds { get; init; } = 5;
    public int BatchSize { get; init; } = 100;
}
