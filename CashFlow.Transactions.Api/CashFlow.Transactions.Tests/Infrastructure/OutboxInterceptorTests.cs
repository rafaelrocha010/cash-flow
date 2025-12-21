using CashFlow.Transactions.Infrastructure.Outbox;
using CashFlow.Transactions.Infrastructure.Persistence;
using CashFlow.Transactions.Infrastructure.Persistence.Interceptors;
using CashFlow.Transactions.Tests.Shared;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CashFlow.Transactions.Tests.Infrastructure;

public sealed class OutboxInterceptorTests
{
    [Fact]
    public async Task SaveChanges_ShouldPersistOutboxMessages_WhenDomainEventsExist()
    {
        var options = new DbContextOptionsBuilder<TransactionsDbContext>()
            .UseSqlite("Data Source=:memory:")
            .AddInterceptors(new DomainEventsInterceptor())
            .Options;

        await using var db = new TransactionsDbContext(options);

        await db.Database.OpenConnectionAsync();
        await db.Database.EnsureCreatedAsync();

        var tx = TransactionTestBuilder.CreateDefault();
        db.Transactions.Add(tx);

        await db.SaveChangesAsync();

        var outbox = await db.OutboxMessages.ToListAsync();

        outbox.Should().HaveCount(1);
        outbox[0].AggregateId.Should().Be(tx.Id);
        outbox[0].EventType.Should().Contain("TransactionRecordedDomainEvent");
        outbox[0].Payload.Should().NotBeNullOrWhiteSpace();
    }
}
