using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PKM.Wpf.Services;

namespace PKM.Wpf.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    [RelayCommand]
    private void LightTheme() => ThemeService.SetTheme("Light");

    [RelayCommand]
    private void DarkTheme() => ThemeService.SetTheme("Dark");
}
