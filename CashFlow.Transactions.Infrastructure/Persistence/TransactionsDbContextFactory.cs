using CashFlow.Transactions.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CashFlow.Transactions.Infrastructure.Persistence;

public sealed class TransactionsDbContextFactory : IDesignTimeDbContextFactory<TransactionsDbContext>
{
    public TransactionsDbContext CreateDbContext(string[] args)
    {
        // A ideia é achar a pasta do projeto da API (onde está o appsettings.json)
        var apiProjectDir = FindUpwardsForFolder(Directory.GetCurrentDirectory(), "CashFlow.Transactions.Api");

        if (apiProjectDir is null)
            throw new InvalidOperationException(
                "Could not locate 'CashFlow.Transactions.Api' folder upwards from current directory. " +
                "Start from solution folder or ensure the folder exists.");

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiProjectDir)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var provider = configuration["Database:Provider"] ?? "sqlite";

        // IMPORTANTE: manter o mesmo nome que você já usa no appsettings.json
        var conn = configuration.GetConnectionString("TransactionsDb");
        if (string.IsNullOrWhiteSpace(conn))
            throw new InvalidOperationException("Missing ConnectionStrings:TransactionsDb in appsettings.json");

        var builder = new DbContextOptionsBuilder<TransactionsDbContext>();

        DbContextOptionsFactory.Configure(builder, provider, conn);

        return new TransactionsDbContext(builder.Options);
    }

    private static string? FindUpwardsForFolder(string startPath, string folderName)
    {
        var dir = new DirectoryInfo(startPath);

        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, folderName);
            if (Directory.Exists(candidate))
                return candidate;

            dir = dir.Parent;
        }

        return null;
    }
}
