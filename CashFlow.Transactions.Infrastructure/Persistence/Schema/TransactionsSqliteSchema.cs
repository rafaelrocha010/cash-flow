using Microsoft.EntityFrameworkCore;

namespace CashFlow.Transactions.Infrastructure.Persistence.Schema;

public static class TransactionsSqliteSchema
{
    public static async Task EnsureAsync(DbContext db)
    {
        // 1) garante a pasta do .db existir
        await EnsureSqliteFileFolderExistsAsync(db);

        // 2) TRANSACTIONS (tabela principal do seu mapeamento EF)
        await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE IF NOT EXISTS transactions (
    id TEXT NOT NULL PRIMARY KEY,
    date TEXT NOT NULL,
    type INTEGER NOT NULL,
    description TEXT NOT NULL,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL,

    amount NUMERIC NOT NULL,
    currency TEXT NOT NULL,

    category_code TEXT NOT NULL,
    category_name TEXT NOT NULL
);");

        // 2.1) índices conforme seu EntityConfiguration
        await db.Database.ExecuteSqlRawAsync(@"
CREATE INDEX IF NOT EXISTS ix_transactions_date
ON transactions (date);");

        await db.Database.ExecuteSqlRawAsync(@"
CREATE INDEX IF NOT EXISTS ix_transactions_date_created_at
ON transactions (date, created_at);");

        // índice do owned Category.Code (como você nomeou)
        await db.Database.ExecuteSqlRawAsync(@"
CREATE INDEX IF NOT EXISTS ix_transactions_category_code
ON transactions (category_code);");

        // 3) OUTBOX MESSAGES
        await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE IF NOT EXISTS outbox_messages (
    id TEXT NOT NULL PRIMARY KEY,
    aggregate_id TEXT NOT NULL,
    event_type TEXT NOT NULL,
    payload TEXT NOT NULL,
    occurred_on_utc TEXT NOT NULL
);");

        // 3.1) evoluções do schema (colunas novas)
        await TryAddColumnAsync(db, "outbox_messages", "status", "INTEGER NOT NULL DEFAULT 0");
        await TryAddColumnAsync(db, "outbox_messages", "processed_on_utc", "TEXT NULL");
        await TryAddColumnAsync(db, "outbox_messages", "retry_count", "INTEGER NOT NULL DEFAULT 0");
        await TryAddColumnAsync(db, "outbox_messages", "last_error", "TEXT NULL");

        // 3.2) índice do outbox
        await db.Database.ExecuteSqlRawAsync(@"
CREATE INDEX IF NOT EXISTS ix_outbox_messages_status_occurred
ON outbox_messages (status, occurred_on_utc);");
    }

    private static async Task EnsureSqliteFileFolderExistsAsync(DbContext db)
    {
        var conn = db.Database.GetDbConnection().ConnectionString;

        // Ex: Data Source=C:\Projetos\cash-flow\data\cashflow.db
        const string prefix = "Data Source=";
        var start = conn.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
        if (start < 0) return;

        var path = conn[(start + prefix.Length)..].Trim().Trim('"');
        var folder = Path.GetDirectoryName(path);

        if (!string.IsNullOrWhiteSpace(folder) && !Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        await Task.CompletedTask;
    }

    private static async Task TryAddColumnAsync(DbContext db, string table, string column, string ddl)
    {
        try
        {
            await db.Database.ExecuteSqlRawAsync($"ALTER TABLE {table} ADD COLUMN {column} {ddl};");
        }
        catch
        {
            // SQLite lança erro se a coluna já existe -> ignorar
        }
    }
}
