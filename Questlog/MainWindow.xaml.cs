using Questlog.Models;
using Questlog.Services;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Questlog
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly GameLibrary library = new();
        private readonly ICollectionView gamesView;
        private readonly GameStorage gameStorage = new("games.json");
        private bool isLibraryLoaded;
        public MainWindow()
        {
            InitializeComponent();
            gamesView = CollectionViewSource.GetDefaultView(library.Games);
            GamesTable.ItemsSource = gamesView;


            StatusFilter.ItemsSource = new object[] { "All" }
            .Concat(Enum.GetValues<GameStatus>().Cast<object>());
            StatusFilter.SelectedIndex = 0;
            NewStatusInput.ItemsSource = Enum.GetValues<GameStatus>();
            NewStatusInput.SelectedIndex = 0;
            var result = gameStorage.LoadGames();
            isLibraryLoaded = result.Success;
            if (result.Success)
            {
                foreach (var item in result.Games)
                {
                    library.AddGame(item);
                }
            }
            else MessageBox.Show(
                "Loading error!",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
                );
        }

        private void SaveLibrary()
        {
            if (!isLibraryLoaded) 
            {
                MessageBox.Show(
                    "Saving error! Please try again",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
                return;
            }
            if (!gameStorage.SaveGames(library.Games))
            {
                MessageBox.Show(
                    "Not saved! Something went wrong!",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
            }
        }

        private void AddGameButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleInput.Text;
            string genre = GenreInput.Text;
            string hoursPlayed = HoursInput.Text;

            if (double.TryParse(hoursPlayed, out double hours) && !string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(genre) && hours >= 0 && double.IsFinite(hours))
            {
                library.AddGame(new Game(title, genre, hours));
                SaveLibrary();
                TitleInput.Clear();
                GenreInput.Clear();
                HoursInput.Clear();
            }
            else
            {
                MessageBox.Show(
                    "Invalid input!",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private void RemoveGameButton_Click(object sender, RoutedEventArgs e)
        {
            if (GamesTable.SelectedItem is Game selectedGame)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to remove this game from the list?",
                    "Remove game",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                    );
                if (result == MessageBoxResult.Yes)
                {
                    library.RemoveGame(selectedGame);
                    SaveLibrary();
                }

            }
            else
            {
                MessageBox.Show(
                    "Nothing selected!",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
            }
        }

        private void SearchGame_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
        private void ApplyFilters()
        {
            string query = SearchGame.Text;
            if (gamesView is null) return;

            gamesView.Filter = item =>
            {

                if (item is Game game)
                {
                    bool matchesTitle = game.Title.Contains(query, StringComparison.OrdinalIgnoreCase);
                    bool matchesStatus = true;
                    if(StatusFilter.SelectedItem is GameStatus status)
                    {
                        matchesStatus = game.Status.Equals(status);
                    }
                    return matchesTitle && matchesStatus;
                }
                return false;
            };
        }

        private void ChangeStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (NewStatusInput.SelectedItem is GameStatus status)
            {
                if (GamesTable.SelectedItem is Game game)
                {
                    game.Status = status;
                    SaveLibrary();
                    gamesView.Refresh();
                }

            }
        }

        private void EditGameButton_Click(object sender, RoutedEventArgs e)
        {
            if (GamesTable.SelectedItem is Game game)
            {
                var editWindow = new EditGameWindow(game);
                if (editWindow.ShowDialog() == true)
                {
                    SaveLibrary();
                    gamesView.Refresh();
                }
            }
        }
    }
        
    
}