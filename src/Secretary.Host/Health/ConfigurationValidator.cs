namespace Secretary.Host.Health;

/// <summary>
/// Валидация конфигурации для readiness-зонда. Fail-closed: без обязательных значений
/// сервис не считается готовым. Возвращает список ошибок (пустой список = конфигурация валидна).
/// Значения секреты в сообщениях не выводятся — только имена ключей.
/// </summary>
public static class ConfigurationValidator
{
    public static IReadOnlyList<string> Validate(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var errors = new List<string>();

        RequireNonEmpty(configuration, Persistence.ConnectionStringKey, errors,
            placeholderValue: "REPLACE_ME");
        RequireNonEmpty(configuration, AgentRuntime.AgentRuntimeServiceCollectionExtensions.OllamaBaseUrlKey, errors);
        RequireNonEmpty(configuration, "Telegram:BotToken", errors, placeholderValue: "REPLACE_ME");

        // Если задан явный whitelist разрешённых хостов — он обязан быть непустым.
        var allowedHosts = configuration["AllowedHosts"];
        if (string.IsNullOrWhiteSpace(allowedHosts))
        {
            errors.Add("AllowedHosts must not be empty (use '*' only for local development).");
        }

        return errors;
    }

    private static void RequireNonEmpty(
        IConfiguration configuration,
        string key,
        List<string> errors,
        string? placeholderValue = null)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add($"'{key}' is not configured.");
        }
        else if (placeholderValue is not null
                 && value.Contains(placeholderValue, StringComparison.OrdinalIgnoreCase))
        {
            errors.Add($"'{key}' still contains the placeholder value '{placeholderValue}'.");
        }
    }
}
