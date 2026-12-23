using Avalonia;
using Avalonia.Headless;
using Datum.App.Tests;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace Datum.App.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<Datum.App.App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
