using Questlog.Models;
using Questlog.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Questlog.Tests
{
    public class FakeGameStorage : IGameStorage
    {
        public bool SaveResult { get; set; } = true;
        public bool SaveGames(IEnumerable<Game> games)
        {
            return SaveResult;
        }
        public (bool Success, IEnumerable<Game> Games) LoadGames()
        {
            return (true, new List<Game>());
        }
    }
}
