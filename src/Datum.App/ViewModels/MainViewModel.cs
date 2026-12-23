using CommunityToolkit.Mvvm.ComponentModel;
using Datum.Core;

namespace Datum.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = $"Welcome to {DatumApplicationInfo.Name}";
}
