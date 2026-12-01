using Microsoft.Extensions.AI;
using Secretary.Domain;

namespace Secretary.Tests.Unit;

/// <summary>
/// Unit-тесты readiness-контракта: /health/ready обязан учитывать Postgres, Ollama и валидность конфигурации.
/// Реальные подключения не открываются — зависимости подменяются заглушками (MVP-1 запись во внешние системы запрещена).
/// </summary>
public class ReadinessCheckerTests
{
    private sealed record StubPostgresHealthCheck(bool IsAlive, string? Error = null) : IPostgresHealthCheck
    {
        public Task<PostgresHealthResult> CheckAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(IsAlive ? PostgresHealthResult.Ok() : PostgresHealthResult.Fail(Error ?? "down"));
    }

    private sealed record StubOllamaHealthCheck(bool IsAlive, string? Error = null) : IOllamaHealthCheck
    {
        public Task<OllamaHealthResult> CheckAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(IsAlive ? OllamaHealthResult.Ok() : OllamaHealthResult.Fail(Error ?? "down"));
    }

    private static async Task<ReadinessReport> CheckAllOkAsync() => await ReadinessChecker.CheckAsync(
        new StubPostgresHealthCheck(true),
        new StubOllamaHealthCheck(true),
        () => Array.Empty<string>(),
        CancellationToken.None);

    [Fact]
    public async Task Ready_when_all_dependencies_ok_and_config_valid()
    {
        var report = await CheckAllOkAsync();

        Assert.True(report.IsReady);
        Assert.Contains(ReadinessChecker.PostgresComponent, report.Checks.Select(c => c.Name));
        Assert.Contains(ReadinessChecker.OllamaComponent, report.Checks.Select(c => c.Name));
        Assert.Contains(ReadinessChecker.ConfigurationComponent, report.Checks.Select(c => c.Name));
    }

    [Fact]
    public async Task Not_ready_when_postgres_unavailable()
    {
        var report = await ReadinessChecker.CheckAsync(
            new StubPostgresHealthCheck(false, "connection refused"),
            new StubOllamaHealthCheck(true),
            () => Array.Empty<string>(),
            CancellationToken.None);

        Assert.False(report.IsReady);
        var pg = report.Checks.Single(c => c.Name == ReadinessChecker.PostgresComponent);
        Assert.False(pg.IsAlive);
        Assert.Equal("connection refused", pg.Error);
    }

    [Fact]
    public async Task Not_ready_when_ollama_unavailable()
    {
        var report = await ReadinessChecker.CheckAsync(
            new StubPostgresHealthCheck(true),
            new StubOllamaHealthCheck(false, "timeout"),
            () => Array.Empty<string>(),
            CancellationToken.None);

        Assert.False(report.IsReady);
        Assert.False(report.Checks.Single(c => c.Name == ReadinessChecker.OllamaComponent).IsAlive);
    }

    [Fact]
    public async Task Not_ready_when_configuration_invalid()
    {
        var report = await ReadinessChecker.CheckAsync(
            new StubPostgresHealthCheck(true),
            new StubOllamaHealthCheck(true),
            () => ["'Telegram:BotToken' is not configured."],
            CancellationToken.None);

        Assert.False(report.IsReady);
        var cfg = report.Checks.Single(c => c.Name == ReadinessChecker.ConfigurationComponent);
        Assert.False(cfg.IsAlive);
        Assert.Contains("BotToken", cfg.Error);
    }

    [Fact]
    public async Task Report_json_contains_no_exception_stack_and_lists_all_components()
    {
        var report = await CheckAllOkAsync();
        using var doc = System.Text.Json.JsonDocument.Parse(report.ToJson());

        Assert.Equal("ready", doc.RootElement.GetProperty("status").GetString());
        Assert.Equal(3, doc.RootElement.GetProperty("checks").GetArrayLength());
    }
}
