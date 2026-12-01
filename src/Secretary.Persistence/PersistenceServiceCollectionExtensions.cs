using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Secretary.Persistence.Health;

namespace Secretary.Persistence;

/// <summary>DI-регистрация уровня Persistence.</summary>
public static class PersistenceServiceCollectionExtensions
{
    /// <summary>Ключ строки подключения Postgres в конфигурации.</summary>
    public const string ConnectionStringKey = "ConnectionStrings:Postgres";

    public static IServiceCollection AddSecretaryPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton<IPostgresHealthCheck>(new NpgsqlPostgresHealthCheck(
            configuration[ConnectionStringKey] ?? string.Empty));

        return services;
    }
}
