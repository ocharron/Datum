namespace Datum.Core.Tests;

public sealed class CoreBaselineTests
{
    [Fact(DisplayName = "Datum.Core assembly does not reference any Avalonia assembly")]
    public void DatumCore_Assembly_Does_Not_Reference_Avalonia()
    {
        var referencedAssemblies = typeof(DatumApplicationInfo).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(
            referencedAssemblies,
            assembly => assembly.Name is not null
                && assembly.Name.StartsWith("Avalonia", StringComparison.OrdinalIgnoreCase));
    }

    [Fact(DisplayName = "DatumApplicationInfo exposes Datum as the application name")]
    public void DatumApplicationInfo_Name_Is_Datum()
    {
        Assert.Equal("Datum", DatumApplicationInfo.Name);
    }
}
