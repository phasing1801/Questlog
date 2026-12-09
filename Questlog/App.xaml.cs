using System.Configuration;
using System.Data;
using System.Windows;
using Questlog.Models;
using Questlog.Services;
using Questlog.ViewModels;

namespace Questlog
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);


            IGameStorage storage = new GameStorage("games.json");
            GameLibrary gameLibrary = new GameLibrary();
            GameLibraryService gameLibraryService = new GameLibraryService(gameLibrary, storage);
            MainWindowViewModel mainWindowViewModel = new MainWindowViewModel(gameLibrary, gameLibraryService);
            MainWindow mainWindow = new MainWindow(mainWindowViewModel);
            mainWindow.Show();
        }
    }

}
