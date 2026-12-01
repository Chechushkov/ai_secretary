// Secretary Host — composition root (web).
// MVP-1: здесь будет DI-композиция (AgentRuntime, Persistence, Telegram, Speech, Connectors).
// Бизнес-логика и запись во внешние системы на этапе скелета отсутствуют намеренно.
// Уже доступны инфраструктурные зонды: /health/live и /health/ready (см. docs/RUNBOOK-local.md).
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Secretary.AgentRuntime;
using Secretary.AgentRuntime.Health;
using Secretary.Host.Health;
using Secretary.Persistence;
using Secretary.Persistence.Health;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSecretaryPersistence(builder.Configuration);
builder.Services.AddSecretaryAgentRuntime(builder.Configuration);

// OpenTelemetry: трейсы в otel-collector (OTLP). Без collector приложение работает — экспорт просто не доходит.
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(
        serviceName: builder.Configuration["Otel:ServiceName"] ?? "secretary-host"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation(options =>
        {
            // Зонды здоровья не должны засорять трейсы.
            options.Filter = ctx => !ctx.Request.Path.StartsWithSegments("/health");
        })
        .AddHttpClientInstrumentation()
        .AddOtlpExporter());

var app = builder.Build();

// /health/live — процесс жив. Никаких внешних зависимостей: 200 означает, что контейнер можно не перезапускать.
app.MapGet("/health/live", () => Results.Ok(new { status = "alive" }));

// /health/ready — готовность к приёму нагрузки:
// конфигурация валидна + Postgres доступен + Ollama доступен. Ответ без секретов.
app.MapGet("/health/ready", async (
    IPostgresHealthCheck postgres,
    IOllamaHealthCheck ollama,
    IConfiguration configuration,
    HttpContext http) =>
{
    var report = await ReadinessChecker.CheckAsync(
        postgres,
        ollama,
        () => ConfigurationValidator.Validate(configuration),
        http.RequestAborted).ConfigureAwait(false);

    return report.IsReady
        ? Results.Ok(report.ToJson())
        : Results.Text(
            report.ToJson(),
            "application/json",
            System.Text.Encoding.UTF8,
            StatusCodes.Status503ServiceUnavailable);
});

app.Run();

/// <summary>Маркер для интеграционных тестов (WebApplicationFactory).</summary>
public partial class Program;
