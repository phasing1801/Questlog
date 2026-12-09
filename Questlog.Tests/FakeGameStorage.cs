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
        public bool LoadResult { get; set; } = true;
        public int SaveCallCount { get; private set; } = 0;
        public IEnumerable<Game> GamesToLoad { get; set; } = Enumerable.Empty<Game>();
        public IEnumerable<Game> SavedGames { get; private set;} = Enumerable.Empty<Game>();
        public bool SaveGames(IEnumerable<Game> games)
        {
            SaveCallCount++;
            SavedGames = games.ToList();
            return SaveResult;
        }
        public (bool Success, IEnumerable<Game> Games) LoadGames()
        {
            return (LoadResult, GamesToLoad);
        }
    }
}
