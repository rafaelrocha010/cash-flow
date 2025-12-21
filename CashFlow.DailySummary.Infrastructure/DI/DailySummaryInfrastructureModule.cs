using CashFlow.DailySummary.Application.Interfaces;
using CashFlow.DailySummary.Infrastructure.Persistence;
using CashFlow.DailySummary.Infrastructure.Processing;
using CashFlow.DailySummary.Infrastructure.Read;
using CashFlow.DailySummary.Infrastructure.Resilience;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CashFlow.DailySummary.Infrastructure.DI;

public static class DailySummaryInfrastructureModule
{
    public static IServiceCollection AddDailySummaryInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DailySummaryDbContext>(options =>
        {
            var provider = configuration["Database:Provider"] ?? "postgres";
            var conn = configuration.GetConnectionString("TransactionsDb")
                       ?? throw new InvalidOperationException("Missing TransactionsDb connection string.");

            DbContextOptionsFactory.Configure(options, provider, conn);
        });

        services.AddSingleton<IExecutionStrategy>(_ => new PollyExecutionStrategy(retries: 3));
        services.AddScoped<IDailySummaryProcessor, DailySummaryProcessor>();
        services.AddScoped<IDailyBalanceReadRepository, DailyBalanceReadRepository>();


        return services;
    }
}
