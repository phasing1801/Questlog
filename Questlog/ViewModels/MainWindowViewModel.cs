using Questlog.Services;
using Questlog.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Questlog.ViewModels
{
    public class MainWindowViewModel
    {
        
        private readonly GameLibrary _gameLibrary;
        private readonly GameLibraryService _gameLibraryService;
        public ObservableCollection<Game> Games { get { return _gameLibrary.Games; } }

        public MainWindowViewModel(GameLibrary gameLibrary, GameLibraryService gameLibraryService)
        {
            _gameLibrary = gameLibrary;
            _gameLibraryService = gameLibraryService;
        }

        public bool LoadLibrary()
        {
            return _gameLibraryService.LoadLibrary();
        }

        public bool SaveLibrary()
        {
            return _gameLibraryService.SaveLibrary();
        }

    }
}
