namespace Secretary.AgentRuntime.Health;

/// <summary>Проверка доступности Ollama (локальная LLM) для readiness-зонда.</summary>
public interface IOllamaHealthCheck
{
    Task<OllamaHealthResult> CheckAsync(CancellationToken cancellationToken = default);
}

/// <summary>Результат проверки Ollama (без секретов: только статус и сообщение).</summary>
public sealed record OllamaHealthResult(bool IsAlive, string? Error = null)
{
    public static OllamaHealthResult Ok() => new(true);

    public static OllamaHealthResult Fail(string error) => new(false, error);
}
