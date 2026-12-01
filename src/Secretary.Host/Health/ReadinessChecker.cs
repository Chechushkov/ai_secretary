using System.Text.Json;
using Secretary.AgentRuntime.Health;
using Secretary.Persistence.Health;

namespace Secretary.Host.Health;

/// <summary>Один компонент readiness-пробы.</summary>
public sealed record HealthComponentCheck(string Name, bool IsAlive, string? Error = null);

/// <summary>Итоговый результат readiness.</summary>
public sealed record ReadinessReport(bool IsReady, IReadOnlyList<HealthComponentCheck> Checks)
{
    public static ReadinessReport From(IReadOnlyList<HealthComponentCheck> checks) =>
        new(checks.All(c => c.IsAlive), checks);
}

/// <summary>JSON-сериализация отчёта (без секретов: только имена компонентов и сообщения об ошибках).</summary>
public static class ReadinessReportJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string ToJson(this ReadinessReport report) => JsonSerializer.Serialize(new
    {
        status = report.IsReady ? "ready" : "not_ready",
        checks = report.Checks.Select(c => new
        {
            name = c.Name,
            status = c.IsAlive ? "ok" : "fail",
            error = c.Error,
        }),
    }, Options);
}

/// <summary>
/// Readiness-проверка: Postgres доступен, Ollama доступен, конфигурация валидна.
/// Live-проверка — отдельная и всегда успешна, пока процесс жив.
/// </summary>
public static class ReadinessChecker
{
    public const string PostgresComponent = "postgres";
    public const string OllamaComponent = "ollama";
    public const string ConfigurationComponent = "configuration";

    public static async Task<ReadinessReport> CheckAsync(
        IPostgresHealthCheck postgres,
        IOllamaHealthCheck ollama,
        Func<IReadOnlyList<string>> validateConfiguration,
        CancellationToken cancellationToken)
    {
        var configErrors = validateConfiguration();
        var configCheck = new HealthComponentCheck(
            ConfigurationComponent,
            configErrors.Count == 0,
            configErrors.Count == 0 ? null : string.Join("; ", configErrors));

        var pgResult = await postgres.CheckAsync(cancellationToken).ConfigureAwait(false);
        var ollamaResult = await ollama.CheckAsync(cancellationToken).ConfigureAwait(false);

        return ReadinessReport.From(
        [
            configCheck,
            new HealthComponentCheck(PostgresComponent, pgResult.IsAlive, pgResult.Error),
            new HealthComponentCheck(OllamaComponent, ollamaResult.IsAlive, ollamaResult.Error),
        ]);
    }
}
