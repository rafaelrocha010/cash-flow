namespace CashFlow.DailySummary.Application.DTOs;

public sealed record DailyBalanceResponseDto(
    DateTime Date,
    decimal Balance,
    decimal TotalCredits,
    decimal TotalDebits,
    DateTime UpdatedAtUtc
);
