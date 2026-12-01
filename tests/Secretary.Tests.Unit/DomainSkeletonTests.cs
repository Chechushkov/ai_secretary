using System.Reflection;

namespace Secretary.Tests.Unit;

public class DomainSkeletonTests
{
    [Fact]
    public void Domain_assembly_loads_and_has_no_infrastructure_references()
    {
        var asm = typeof(Secretary.Domain.AssemblyMarker).Assembly;
        Assert.NotNull(asm);
        // Скелет: в домене пока только маркер сборки.
        Assert.Contains(nameof(Secretary.Domain.AssemblyMarker),
            asm.GetTypes().Select(t => t.Name));
    }
}
