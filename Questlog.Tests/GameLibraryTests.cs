using Questlog.Models;
using Questlog.Services;
using System.Collections.ObjectModel;
namespace Questlog.Tests
{
    public class GameLibraryTests
    {
        [Fact]
        public void Constructor_CreatesEmptyLibrary()
        {
            GameLibrary library = new GameLibrary();

            Assert.Empty(library.Games);
        }

        [Fact]
        public void AddGame_AddsGameToLibrary()
        {
            GameLibrary library = new GameLibrary();
            Game game = new Game("Dota 2", "MOBA", 100);

            library.AddGame(game);

            Assert.Single(library.Games);
            Assert.Contains(game, library.Games);
        }

        [Fact]
        public void RemoveGame_RemovesGameFromLibrary()
        {
            GameLibrary library = new GameLibrary();
            Game game = new Game("Dota 2", "MOBA", 100);

            library.AddGame(game);
            library.RemoveGame(game);

            Assert.Empty(library.Games);
        }
    }
}
