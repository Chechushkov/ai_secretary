namespace Secretary.Domain;

/// <summary>
/// Маркер сборки домена. Домен не должен зависеть от инфраструктурных библиотек
/// (Microsoft.Agents.*, Microsoft.Extensions.AI.*, Telegram.Bot, Whisper.net, EF Core).
/// Правило проверяется архтестом Secretary.Tests.Arch.
/// </summary>
public static class AssemblyMarker;
