using System.Reflection;
using NetArchTest.Rules;

namespace Secretary.Tests.Arch;

/// <summary>
/// Архитектурный гейт: Secretary.Domain не должен зависеть от инфраструктурных библиотек.
/// Правило из QWEN.md: домен не ссылается на Microsoft.Agents.*, Microsoft.Extensions.AI.*,
/// Telegram.Bot, Whisper.net, EF Core (Microsoft.EntityFrameworkCore.* / Npgsql).
/// </summary>
public class DomainDependencyTests
{
    private static readonly Assembly DomainAssembly = typeof(Secretary.Domain.AssemblyMarker).Assembly;

    // Префиксы запрещённых для домена пространств имён / сборок.
    private static readonly string[] ForbiddenRoots =
    [
        "Microsoft.Agents",          // Microsoft Agent Framework — изолирован в Secretary.AgentRuntime
        "Microsoft.Extensions.AI",   // MEAI — только за пределами домена
        "Telegram.Bot",              // Telegram — только Secretary.Telegram
        "Whisper.net",               // Speech — только Secretary.Speech
        "Microsoft.EntityFrameworkCore", // EF Core — только Secretary.Persistence
        "Npgsql",                    // прямой драйвер Postgres — только Secretary.Persistence
    ];

    [Fact]
    public void Domain_does_not_depend_on_infrastructure_namespaces()
    {
        var result = Types
            .InAssembly(DomainAssembly)
            .That()
            .DoNotHaveName(nameof(Secretary.Domain.AssemblyMarker))
            .ShouldNot()
            .HaveDependencyOnAny(ForbiddenRoots)
            .GetResult();

        Assert.True(
            (result.FailingTypes?.Count ?? 0) == 0,
            "Secretary.Domain нарушает правило зависимостей. Проблемные типы: " +
            string.Join(", ", result.FailingTypes?.Select(t => t.FullName) ?? []));
    }

    [Fact]
    public void Domain_has_no_project_references_to_infrastructure_assemblies()
    {
        // Defense-in-depth: проверяем фактические загружаемые сборки-зависимости домена.
        var referenced = DomainAssembly.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty);
        var forbidden = referenced.Where(n => ForbiddenRoots.Any(f => n.StartsWith(f, StringComparison.OrdinalIgnoreCase)));
        Assert.Empty(forbidden);
    }
}
