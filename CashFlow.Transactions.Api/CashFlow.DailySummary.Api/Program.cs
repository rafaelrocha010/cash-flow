using CashFlow.DailySummary.Application.DI;
using CashFlow.DailySummary.Infrastructure.DI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ? Mantém padrão: Application + Infrastructure
builder.Services.AddDailySummaryApplication();
builder.Services.AddDailySummaryInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

public partial class Program { }
