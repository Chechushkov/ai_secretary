namespace Secretary.Tests.Integration;

/// <summary>
/// Заглушка интеграционного контура. Реальные интеграции (Postgres/Testcontainers,
/// WireMock для внешних API) появятся на этапах MVP-1/MVP-2.
/// В MVP-1 запись во внешние системы запрещена — тесты не должны выполнять реальные вызовы.
/// </summary>
public class SkeletonPlaceholderTests
{
    [Fact]
    public void Placeholder_solution_skeleton_is_wired()
    {
        Assert.NotNull(typeof(Secretary.Host.AssemblyProbe).Assembly);
    }
}
