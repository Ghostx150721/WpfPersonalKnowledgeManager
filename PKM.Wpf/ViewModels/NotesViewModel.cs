using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using PKM.Wpf.Models;
using System.Collections.ObjectModel;

namespace PKM.Wpf.ViewModels
{
    public partial class NotesViewModel : ObservableObject
    {
        public ObservableCollection<Note> Notes { get; } = new();

        [ObservableProperty]
        private Note? selectedNote;

        public NotesViewModel()
        {
            Notes.Add(new Note { Title = "Welcome", Content = "This is your first note." });
            Notes.Add(new Note { Title = "WPF", Content = "WPF is powerful when used with MVVM." });

            SelectedNote = Notes[0];
        }

        [RelayCommand]
        private void AddNote()
        {
            var note = new Note();
            Notes.Add(note);
            SelectedNote = note;
        }

        [RelayCommand(CanExecute = nameof(CanDelete))]
        private void DeleteNote()
        {

            if (SelectedNote == null) return;

            var index = Notes.IndexOf(SelectedNote);
            Notes.Remove(SelectedNote);

            SelectedNote = Notes.Count > 0
                ? Notes[Math.Max(0, index - 1)]
                : null;
        }

        private bool CanDelete() => SelectedNote != null;
    }
}
