using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Secretary.AgentRuntime.Health;

namespace Secretary.AgentRuntime;

/// <summary>DI-регистрация уровня AgentRuntime (Ollama-совместимый runtime).</summary>
public static class AgentRuntimeServiceCollectionExtensions
{
    /// <summary>Секция конфигурации AgentRuntime.</summary>
    public const string SectionName = "AgentRuntime";

    /// <summary>Ключ базового URL Ollama в конфигурации.</summary>
    public const string OllamaBaseUrlKey = SectionName + ":OllamaBaseUrl";

    public static IServiceCollection AddSecretaryAgentRuntime(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var baseUrl = configuration[OllamaBaseUrlKey];

        services.AddHttpClient<IOllamaHealthCheck, HttpOllamaHealthCheck>(client =>
        {
            if (!string.IsNullOrWhiteSpace(baseUrl) && Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
            {
                client.BaseAddress = uri;
            }

            client.Timeout = TimeSpan.FromSeconds(3);
        });

        return services;
    }
}
