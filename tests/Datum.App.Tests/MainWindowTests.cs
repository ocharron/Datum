using Avalonia.Headless.XUnit;
using Datum.App.ViewModels;
using Datum.App.Views;

namespace Datum.App.Tests;

public sealed class MainWindowTests
{
    [AvaloniaFact(DisplayName = "MainWindow opens headlessly with Datum title and MainViewModel")]
    public void MainWindow_Opens_With_Datum_Title_And_ViewModel()
    {
        var viewModel = new MainViewModel();
        var window = new MainWindow
        {
            DataContext = viewModel,
        };

        window.Show();
        try
        {
            Assert.Equal("Datum", window.Title);
            Assert.Same(viewModel, window.DataContext);
        }
        finally
        {
            window.Close();
        }
    }

    [Fact(DisplayName = "MainViewModel provides a non-empty initial greeting mentioning Datum")]
    public void MainViewModel_Provides_NonEmpty_Initial_Greeting()
    {
        var viewModel = new MainViewModel();

        Assert.False(string.IsNullOrWhiteSpace(viewModel.Greeting));
        Assert.Contains("Datum", viewModel.Greeting, StringComparison.Ordinal);
    }
}
