using AutoMapper;
using AutoMapper.Configuration;
using CashFlow.Transactions.Application.Mappings;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CashFlow.Transactions.Application.DI;

public static class TransactionsApplicationModule
{
    public static IServiceCollection AddTransactionsApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(TransactionsApplicationModule).Assembly);
        });

        services.AddValidatorsFromAssembly(typeof(TransactionsApplicationModule).Assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Pipeline.ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Pipeline.LoggingBehavior<,>));

        // ✅ AutoMapper 16 - registro "definitivo" (sem AddAutoMapper)
        services.AddSingleton(provider =>
        {
            var expr = new MapperConfigurationExpression();

            // registra seus profiles (mantendo seu padrão atual)
            expr.AddProfile<TransactionsMappingProfile>();

            // o AutoMapper 16 pede ILoggerFactory no construtor
            var loggerFactory = provider.GetService<ILoggerFactory>();

            var config = new MapperConfiguration(expr, loggerFactory);
            config.AssertConfigurationIsValid();

            return config;
        });

        services.AddScoped<IMapper>(provider =>
        {
            var config = provider.GetRequiredService<MapperConfiguration>();
            return new Mapper(config, t => provider.GetService(t));
        });

        services.AddScoped<Services.ITransactionService, Services.TransactionService>();

        return services;
    }
}
