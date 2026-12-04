using Questlog.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Questlog.Services
{
    public class GameLibrary
    {
        public readonly ObservableCollection<Game> Games = new();

        public void AddGame(Game value)
        {
            Games.Add(value);
        }

        public bool RemoveGame(Game game)
        {
            var foundGame = Games.FirstOrDefault(x => x == game);
            if (foundGame != null)
            {
                Games.Remove(foundGame);
                return true;
            }
            else return false;
        }
    }
}
