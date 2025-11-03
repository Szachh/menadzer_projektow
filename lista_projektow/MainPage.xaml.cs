using System.Collections.ObjectModel;
using System.ComponentModel.Design;
using System.Windows.Input;

namespace lista_projektow
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Project> Projects { get; set; }
        public MainPage()
        {
            InitializeComponent();
            Projects = new ObservableCollection<Project>
            {
                new Project {Title="Aplikacja ankietowa",Technology=".Net MAUI",Difficulty=3,Status="Ukończony"},
                new Project {Title="Paka",Technology=".Net MAUI",Difficulty=3,Status="Ukończony"},
                new Project {Title="Bohaterowie i Potwory",Technology="C#",Difficulty=2,Status="Ukończony"},
                new Project {Title="Lista",Technology=".Net MAUI",Difficulty=4,Status="W trakcie"},
                new Project {Title="Rejestracja",Technology=".Net MAUI",Difficulty=2,Status="Nieukończono"},
            };
            BindingContext = this;
        }

        private void Klik(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = e.CurrentSelection.FirstOrDefault() as Project;
            if (selectedItem == null)
                return;

            DisplayAlert("Wybrano Projekt", $"Tytuł: {selectedItem.Title}\nTechnologia: {selectedItem.Technology}\nStatus: {selectedItem.Status}", "OK");

            ((CollectionView)sender).SelectedItem = null;
        }

    }
}
