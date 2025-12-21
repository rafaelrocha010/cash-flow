using CashFlow.DailySummary.Infrastructure.DI;
using CashFlow.DailySummary.Infrastructure.Persistence;
using CashFlow.DailySummary.Infrastructure.Persistence.Schema;
using CashFlow.DailySummary.Worker.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CashFlow.DailySummary.Worker;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((ctx, services) =>
            {
                services.Configure<WorkerOptions>(ctx.Configuration.GetSection("Worker"));

                services.AddDailySummaryInfrastructure(ctx.Configuration);

                services.AddHostedService<DailySummaryHostedService>();
            })
            .Build();

        using (var scope = host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DailySummaryDbContext>();
            await DailySummarySqliteSchema.EnsureAsync(db);
        }

        await host.RunAsync();
    }
}
