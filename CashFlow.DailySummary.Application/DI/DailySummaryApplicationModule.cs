using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CashFlow.DailySummary.Application.DI;

public static class DailySummaryApplicationModule
{
    public static IServiceCollection AddDailySummaryApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        return services;
    }
}
