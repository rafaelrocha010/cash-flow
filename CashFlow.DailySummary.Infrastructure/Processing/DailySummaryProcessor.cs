using System.Text.Json;
using CashFlow.DailySummary.Application.Interfaces;
using CashFlow.DailySummary.Domain.Entities;
using CashFlow.DailySummary.Infrastructure.Persistence;
using CashFlow.DailySummary.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CashFlow.DailySummary.Infrastructure.Processing;

public sealed class DailySummaryProcessor : IDailySummaryProcessor
{
    private const string ConsumerName = "daily_summary_worker";
    private readonly DailySummaryDbContext _db;
    private readonly IExecutionStrategy _executionStrategy;
    private readonly ILogger<DailySummaryProcessor> _logger;

    public DailySummaryProcessor(
        DailySummaryDbContext db,
        IExecutionStrategy executionStrategy,
        ILogger<DailySummaryProcessor> logger)
    {
        _db = db;
        _executionStrategy = executionStrategy;
        _logger = logger;
    }

    public Task ProcessPendingAsync(CancellationToken cancellationToken)
        => _executionStrategy.ExecuteAsync(ProcessInternalAsync, cancellationToken);

    private async Task ProcessInternalAsync(CancellationToken cancellationToken)
    {
        // busca mensagens ainda não consumidas por este consumer
        var pending = await _db.OutboxMessages
            .AsNoTracking()
            .Where(m => !_db.OutboxConsumptions.Any(c => c.OutboxMessageId == m.Id && c.ConsumerName == ConsumerName))
            .OrderBy(m => m.OccurredOnUtc)
            .Take(200)
            .ToListAsync(cancellationToken);

        if (pending.Count == 0)
            return;

        foreach (var msg in pending)
        {
            try
            {
                await ProcessOneAsync(msg, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed processing outbox message {MessageId} ({EventType}).", msg.Id, msg.EventType);
                // Não marca consumo -> tenta de novo depois
            }
        }
    }

    private async Task ProcessOneAsync(OutboxMessageRow msg, CancellationToken cancellationToken)
    {
        // Só processa TransactionRecorded (nome pode vir como FullName ou Name)
        if (!IsTransactionRecorded(msg.EventType))
        {
            await MarkConsumedAsync(msg.Id, cancellationToken);
            return;
        }

        var ev = JsonSerializer.Deserialize<TransactionRecordedEventDto>(
    msg.Payload,
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
);

        if (ev is null || ev.TransactionId == Guid.Empty)
        {
            await MarkConsumedAsync(msg.Id, cancellationToken);
            return;
        }

        // Faz tudo em transação (idempotente)
        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);

        // Se já consumiu (race), sai
        var alreadyConsumed = await _db.OutboxConsumptions
            .AnyAsync(c => c.OutboxMessageId == msg.Id && c.ConsumerName == ConsumerName, cancellationToken);

        if (alreadyConsumed)
        {
            await tx.CommitAsync(cancellationToken);
            return;
        }

        // Busca a transação gravada pelo serviço Transactions
        var tr = await _db.Transactions
            .AsNoTracking()
            .Where(t => t.Id == ev.TransactionId)
            .Select(t => new { t.Id, t.Date, t.Type, t.Amount })
            .FirstOrDefaultAsync(cancellationToken);

        if (tr is null)
        {
            // Não achou a transação ainda? deixa pra próxima tentativa.
            await tx.RollbackAsync(cancellationToken);
            throw new InvalidOperationException($"Transaction {ev.TransactionId} not found for outbox message {msg.Id}.");
        }

        var signedAmount = tr.Type == 0 ? -tr.Amount : tr.Amount; // 0 debit, 1 credit

        // Idempotência por transactionId (não aplica duas vezes)
        var entryExists = await _db.DailyBalanceEntries
            .AnyAsync(e => e.TransactionId == tr.Id, cancellationToken);

        if (!entryExists)
        {
            var entry = new DailyBalanceEntry(tr.Id, tr.Date, signedAmount);
            await _db.DailyBalanceEntries.AddAsync(entry, cancellationToken);

            var balance = await _db.DailyBalances
                .FirstOrDefaultAsync(b => b.Date == tr.Date.Date, cancellationToken);

            if (balance is null)
            {
                balance = new DailyBalance(tr.Date);
                await _db.DailyBalances.AddAsync(balance, cancellationToken);
            }

            balance.Apply(signedAmount);

            await _db.SaveChangesAsync(cancellationToken);
        }

        await _db.OutboxConsumptions.AddAsync(new OutboxConsumption(msg.Id, ConsumerName), cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        await tx.CommitAsync(cancellationToken);
    }

    private static bool IsTransactionRecorded(string eventType)
        => eventType.EndsWith("TransactionRecordedDomainEvent", StringComparison.OrdinalIgnoreCase)
           || eventType.Contains("TransactionRecordedDomainEvent", StringComparison.OrdinalIgnoreCase);

    private async Task MarkConsumedAsync(Guid messageId, CancellationToken cancellationToken)
    {
        var already = await _db.OutboxConsumptions
            .AnyAsync(c => c.OutboxMessageId == messageId && c.ConsumerName == ConsumerName, cancellationToken);

        if (already) return;

        await _db.OutboxConsumptions.AddAsync(new OutboxConsumption(messageId, ConsumerName), cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
