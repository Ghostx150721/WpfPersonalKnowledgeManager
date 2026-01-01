using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PKM.Wpf.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private object? currentViewModel;

    [ObservableProperty]
    private PageType selectedPage;

    public MainViewModel()
    {
        ShowNotes();
    }

    [RelayCommand]
    private void ShowNotes()
    {
        CurrentViewModel = new NotesViewModel();
        SelectedPage = PageType.Notes;
    }

    [RelayCommand]
    private void ShowSettings()
    {
        CurrentViewModel = new SettingsViewModel();
        SelectedPage = PageType.Settings;
    }
}
