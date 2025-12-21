using CashFlow.Transactions.Application.Interfaces;
using CashFlow.Transactions.Domain.Interfaces;
using CashFlow.Transactions.Infrastructure.Interfaces;
using CashFlow.Transactions.Infrastructure.Messaging;
using CashFlow.Transactions.Infrastructure.Outbox;
using CashFlow.Transactions.Infrastructure.Persistence;
using CashFlow.Transactions.Infrastructure.Persistence.Interceptors;
using CashFlow.Transactions.Infrastructure.Read;
using CashFlow.Transactions.Infrastructure.Repositories;
using CashFlow.Transactions.Infrastructure.Resilience;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CashFlow.Transactions.Infrastructure.DI;

public static class TransactionsInfrastructureModule
{
    public static IServiceCollection AddTransactionsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<DomainEventsInterceptor>();

        services.AddDbContext<TransactionsDbContext>((sp, options) =>
        {
            var provider = configuration["Database:Provider"] ?? "postgres";
            var conn = configuration.GetConnectionString("TransactionsDb")
                       ?? throw new InvalidOperationException("Missing TransactionsDb connection string.");

            DbContextOptionsFactory.Configure(options, provider, conn);

            // ✅ adiciona interceptor sem colocar ele no construtor do DbContext
            options.AddInterceptors(sp.GetRequiredService<DomainEventsInterceptor>());
        });

        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        services.AddScoped<IOutboxMessageRepository, OutboxMessageRepository>();
        services.AddScoped<IOutboxWriter, OutboxWriter>();

        services.AddScoped<IOutboxPublisher, DefaultOutboxPublisher>();
        services.AddScoped<IOutboxDispatcher, OutboxDispatcher>();
        services.AddSingleton<IExecutionStrategy>(_ => new PollyExecutionStrategy(retries: 3));
        services.AddHostedService<OutboxDispatcherHostedService>();
        services.AddScoped<DomainEventsInterceptor>();
        services.AddScoped<ITransactionReadRepository, TransactionReadRepository>();
        return services;
    }
}
