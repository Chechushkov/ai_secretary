using Npgsql;

namespace Secretary.Persistence.Health;

/// <summary>
/// Проверка через короткое подключение к Postgres и выполнение "SELECT 1".
/// Строка подключения передаётся извне (Host/appsettings/env), секреты не логируются.
/// </summary>
public sealed class NpgsqlPostgresHealthCheck(string connectionString) : IPostgresHealthCheck
{
    public async Task<PostgresHealthResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return PostgresHealthResult.Fail("Connection string is not configured.");
        }

        try
        {
            var csb = new NpgsqlConnectionStringBuilder(connectionString)
            {
                // Readiness-проба должна быть быстрой и не ждать дефолтных таймаутов.
                Timeout = 5,
                CommandTimeout = 5,
            };

            await using var conn = new NpgsqlConnection(csb.ConnectionString);
            await conn.OpenAsync(cancellationToken).ConfigureAwait(false);
            await using var cmd = new NpgsqlCommand("SELECT 1;", conn)
            {
                CommandTimeout = 5,
            };
            await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
            return PostgresHealthResult.Ok();
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested
                                   && (ex is NpgsqlException or InvalidOperationException or ArgumentException))
        {
            return PostgresHealthResult.Fail(ex.Message);
        }
    }
}
