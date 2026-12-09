using System;
using System.Collections.Generic;
using System.Text;
using Questlog.Models;

namespace Questlog.Services
{
    public class GameLibraryService
    {
        private readonly GameLibrary _gameLibrary;
        private readonly IGameStorage _gameStorage;
        private bool isLibraryLoaded;

        public GameLibraryService(GameLibrary gameLibrary, IGameStorage gameStorage)
        {
            _gameLibrary = gameLibrary;
            _gameStorage = gameStorage;
        }

        public bool LoadLibrary()
        {
            var result = _gameStorage.LoadGames();
            isLibraryLoaded = result.Success;
            if (result.Success)
            {
                foreach (var item in result.Games)
                {
                    _gameLibrary.AddGame(item);
                }
                return true;
            }
            return false;
        }

        public bool SaveLibrary()
        {
            if (!isLibraryLoaded)
            {
                return false;
            }
            return _gameStorage.SaveGames(_gameLibrary.Games);

        }

        public bool AddGame()
        {
            return _gameLibrary.AddGame();
        }
    }
}
