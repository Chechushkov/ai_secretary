namespace Secretary.Persistence.Health;

/// <summary>Проверка доступности Postgres для readiness-зонда.</summary>
public interface IPostgresHealthCheck
{
    Task<PostgresHealthResult> CheckAsync(CancellationToken cancellationToken = default);
}

/// <summary>Результат проверки Postgres (без секретов: только статус и сообщение).</summary>
public sealed record PostgresHealthResult(bool IsAlive, string? Error = null)
{
    public static PostgresHealthResult Ok() => new(true);

    public static PostgresHealthResult Fail(string error) => new(false, error);
}
