// ⚠️ Ajuste conforme seu projeto (MediatR command/handler)
using CashFlow.Transactions.Application; // só para exemplo
using CashFlow.Transactions.Domain.ValueObjects;
using CashFlow.Transactions.Infrastructure.Persistence;
using CashFlow.Transactions.Infrastructure.Persistence.Interceptors;
using CashFlow.Transactions.Tests.Shared;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
// using CashFlow.Transactions.Application.Transactions.Record; // ex
// using MediatR;

namespace CashFlow.Transactions.Tests.Application;

public sealed class RecordTransactionUseCaseTests
{
    [Fact]
    public async Task RecordTransaction_ShouldPersistTransaction_AndCreateOutbox()
    {
        await using var conn = new SqliteConnection("Data Source=:memory:");
        await conn.OpenAsync();

        var services = new ServiceCollection();

        services.AddDbContext<TransactionsDbContext>(opt =>
            opt.UseSqlite(conn)
               .AddInterceptors(new DomainEventsInterceptor()));

        // ⚠️ se você usa MediatR:
        // services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(RecordTransactionCommand).Assembly));
        // services.AddTransactionsApplication(); // se existir

        var sp = services.BuildServiceProvider();

        using (var scope = sp.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TransactionsDbContext>();
            await db.Database.EnsureCreatedAsync();
        }

        using (var scope = sp.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TransactionsDbContext>();

            // ✅ Caminho rápido se você NÃO quer depender do handler agora:
            // cria uma entidade Transaction como o App faz e salva.
            // (Se você quiser via handler, substitua por mediator.Send(command))
            var tx = TransactionTestBuilder.CreateDefault(
                     amountValue: 50m,
                     currency: "BRL",
                     type: TransactionType.Debit,
                     categoryCode: "FOOD",
                     categoryName: "Alimentação");


            db.Transactions.Add(tx);
            await db.SaveChangesAsync();

            (await db.Transactions.CountAsync()).Should().Be(1);
            (await db.OutboxMessages.CountAsync()).Should().BeGreaterThan(0);
        }
    }
}
