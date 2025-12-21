using Microsoft.EntityFrameworkCore;

namespace CashFlow.Transactions.Infrastructure.Persistence;

public static class DbContextOptionsFactory
{
    public static void Configure(
        DbContextOptionsBuilder options,
        string provider,
        string connectionString)
    {
        if (string.IsNullOrWhiteSpace(provider))
            throw new ArgumentException("Database provider must be provided.", nameof(provider));

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Connection string must be provided.", nameof(connectionString));

        switch (provider.Trim().ToLowerInvariant())
        {
            case "postgres":
            case "postgresql":
                options.UseNpgsql(connectionString);
                break;

            case "sqlite":
                options.UseSqlite(connectionString);
                break;

            default:
                throw new NotSupportedException($"Database provider '{provider}' is not supported.");
        }
    }
}
