using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CashFlow.DailySummary.Infrastructure.Persistence.Schema;

public static class DailySummarySqliteSchema
{
    public static async Task EnsureAsync(DailySummaryDbContext db)
    {
        // Garante que o arquivo/DB existe e conecta
        await db.Database.OpenConnectionAsync();

        // 1) Cria tabelas se não existirem (mínimo)
        await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE IF NOT EXISTS daily_balances (
    date TEXT NOT NULL PRIMARY KEY
);
");

        await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE IF NOT EXISTS daily_balance_entries (
    id TEXT NOT NULL PRIMARY KEY,
    transaction_id TEXT NOT NULL,
    date TEXT NOT NULL,
    amount NUMERIC NOT NULL,
    created_at_utc TEXT NOT NULL
);
");

        await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE IF NOT EXISTS outbox_consumption (
    id TEXT NOT NULL PRIMARY KEY,
    outbox_message_id TEXT NOT NULL,
    consumer_name TEXT NOT NULL,
    consumed_at_utc TEXT NOT NULL
);
");

        // 2) Garante colunas (ALTER TABLE se faltarem)
        await EnsureColumnAsync(db, "daily_balances", "balance", "NUMERIC NOT NULL DEFAULT 0");
        await EnsureColumnAsync(db, "daily_balances", "total_credits", "NUMERIC NOT NULL DEFAULT 0");
        await EnsureColumnAsync(db, "daily_balances", "total_debits", "NUMERIC NOT NULL DEFAULT 0");
        await EnsureColumnAsync(db, "daily_balances", "updated_at_utc", "TEXT NOT NULL DEFAULT (CURRENT_TIMESTAMP)");

        await EnsureColumnAsync(db, "daily_balance_entries", "transaction_id", "TEXT NOT NULL");
        await EnsureColumnAsync(db, "daily_balance_entries", "date", "TEXT NOT NULL");
        await EnsureColumnAsync(db,
    "daily_balance_entries",
    "signed_amount",
    "NUMERIC NOT NULL DEFAULT 0");

        await EnsureColumnAsync(db, "daily_balance_entries", "created_at_utc", "TEXT NOT NULL DEFAULT (CURRENT_TIMESTAMP)");

        await EnsureColumnAsync(db, "outbox_consumption", "outbox_message_id", "TEXT NOT NULL");
        await EnsureColumnAsync(db, "outbox_consumption", "consumer_name", "TEXT NOT NULL");
        await EnsureColumnAsync(db, "outbox_consumption", "consumed_at_utc", "TEXT NOT NULL DEFAULT (CURRENT_TIMESTAMP)");

        // 3) Índices úteis
        await db.Database.ExecuteSqlRawAsync(@"
CREATE UNIQUE INDEX IF NOT EXISTS ux_outbox_consumption_msg_consumer
ON outbox_consumption(outbox_message_id, consumer_name);
");

        await db.Database.ExecuteSqlRawAsync(@"
CREATE UNIQUE INDEX IF NOT EXISTS ux_daily_balance_entries_transaction_id
ON daily_balance_entries(transaction_id);
");

        await db.Database.CloseConnectionAsync();
    }

    private static async Task EnsureColumnAsync(DbContext db, string table, string column, string columnSql)
    {
        // PRAGMA table_info retorna lista de colunas
        var exists = await db.Database.ExecuteScalarAsync<int>($@"
SELECT COUNT(1)
FROM pragma_table_info('{table}')
WHERE name = '{column}';
");

        if (exists == 0)
        {
            await db.Database.ExecuteSqlRawAsync($@"ALTER TABLE {table} ADD COLUMN {column} {columnSql};");
        }
    }

    // Helper simples pra executar scalar (EF não tem nativo direto, então usamos SQL raw + reader)
    private static async Task<T> ExecuteScalarAsync<T>(this DatabaseFacade database, string sql)
    {
        await using var cmd = database.GetDbConnection().CreateCommand();
        cmd.CommandText = sql;

        if (cmd.Connection!.State != System.Data.ConnectionState.Open)
            await cmd.Connection.OpenAsync();

        var result = await cmd.ExecuteScalarAsync();
        return (T)Convert.ChangeType(result, typeof(T));
    }
}
