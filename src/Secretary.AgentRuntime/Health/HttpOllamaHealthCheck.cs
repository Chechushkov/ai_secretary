using System.Text.Json;

namespace Secretary.AgentRuntime.Health;

/// <summary>
/// Проверка через GET {baseUrl}/api/version — лёгкий эндпоинт Ollama, не нагружающий модель.
/// Таймаут короткий, чтобы readiness не зависал.
/// </summary>
public sealed class HttpOllamaHealthCheck(HttpClient httpClient) : IOllamaHealthCheck
{
    public async Task<OllamaHealthResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        if (httpClient.BaseAddress is null)
        {
            return OllamaHealthResult.Fail("Ollama base URL is not configured.");
        }

        try
        {
            using var response = await httpClient.GetAsync("api/version", cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return OllamaHealthResult.Fail($"Ollama returned HTTP {(int)response.StatusCode}.");
            }

            using var doc = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false),
                cancellationToken: cancellationToken).ConfigureAwait(false);

            return doc.RootElement.TryGetProperty("version", out _)
                ? OllamaHealthResult.Ok()
                : OllamaHealthResult.Fail("Ollama /api/version response is malformed.");
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested
                                   && (ex is HttpRequestException or TaskCanceledException or JsonException))
        {
            return OllamaHealthResult.Fail(ex.Message);
        }
    }
}
