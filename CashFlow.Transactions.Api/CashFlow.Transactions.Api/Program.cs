using CashFlow.DailySummary.Infrastructure.Persistence;
using CashFlow.DailySummary.Infrastructure.Persistence.Schema;
using CashFlow.Transactions.Api.Middlewares;
using CashFlow.Transactions.Application.DI;
using CashFlow.Transactions.Infrastructure.DI;
using CashFlow.Transactions.Infrastructure.Persistence;
using CashFlow.Transactions.Infrastructure.Persistence.Schema;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ExceptionHandlingMiddleware>();

builder.Services.AddTransactionsApplication();
builder.Services.AddTransactionsInfrastructure(builder.Configuration);

// ? ATENÇÃO: se você quer manter DailySummaryDbContext na API (opcional),
// ele precisa apontar pro MESMO DB e também precisa do schema correto.
builder.Services.AddDbContext<DailySummaryDbContext>(options =>
{
    var conn = builder.Configuration.GetConnectionString("TransactionsDb")
               ?? throw new InvalidOperationException("Missing TransactionsDb connection string.");

    options.UseSqlite(conn);
});

var app = builder.Build();

// ? Corrige schema do SQLite (sem migrations), antes de subir a API
using (var scope = app.Services.CreateScope())
{
    var transactionsDb = scope.ServiceProvider.GetRequiredService<TransactionsDbContext>();
    await TransactionsSqliteSchema.EnsureAsync(transactionsDb);

    var dailyDb = scope.ServiceProvider.GetRequiredService<DailySummaryDbContext>();
    await DailySummarySqliteSchema.EnsureAsync(dailyDb);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.MapControllers();

app.Run();

public partial class Program { }
