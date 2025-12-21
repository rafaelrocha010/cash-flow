using CashFlow.DailySummary.Application.Interfaces;
using CashFlow.DailySummary.Worker.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CashFlow.DailySummary.Worker;

public sealed class DailySummaryHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DailySummaryHostedService> _logger;
    private readonly WorkerOptions _options;

    public DailySummaryHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<DailySummaryHostedService> logger,
        IOptions<WorkerOptions> options)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DailySummary worker started. Interval={Interval}s Batch={Batch}",
            _options.PollIntervalSeconds, _options.BatchSize);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<IDailySummaryProcessor>();

                await processor.ProcessPendingAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // shutdown normal
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DailySummary worker loop error.");
            }

            var delay = Math.Max(1, _options.PollIntervalSeconds);
            await Task.Delay(TimeSpan.FromSeconds(delay), stoppingToken);
        }

        _logger.LogInformation("DailySummary worker stopped.");
    }
}
