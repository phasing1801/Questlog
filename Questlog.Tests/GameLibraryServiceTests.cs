using System;
using System.Collections.Generic;
using System.Text;
using Questlog.Models;
using Questlog.Services;

namespace Questlog.Tests
{
    public class GameLibraryServiceTests
    {
        [Fact]
        public void SaveLibrary_ShouldReturnTrue_WhenStorageSavesSuccessfully()
        {
            var fakeStorage = new FakeGameStorage();
            var library = new GameLibrary();
            var service = new GameLibraryService(library, fakeStorage);

            Assert.True(service.LoadLibrary());
            var result = service.SaveLibrary();

            Assert.Equal(1, fakeStorage.SaveCallCount);
            Assert.True(result);
        }

        [Fact]
        public void SaveLibrary_ReturnsFalse_WhenLibraryNotLoaded()
        {
            var fakeStorage = new FakeGameStorage();
            var library = new GameLibrary();
            var service = new GameLibraryService(library, fakeStorage);

            Assert.False(service.SaveLibrary());

        }
        [Fact]
        public void SaveLibrary_ReturnsFalse_WhenStorageFails()
        {
            var fakeStorage = new FakeGameStorage { SaveResult = false };
            var library = new GameLibrary();
            var service = new GameLibraryService(library, fakeStorage);

            Assert.True(service.LoadLibrary());
            Assert.False(service.SaveLibrary()); 
        }
        [Fact]
        public void LoadLibrary_ReturnsFalse_WhenStorageFails()
        {
            var fakeStorage = new FakeGameStorage {LoadResult = false };
            var library = new GameLibrary();
            var service = new GameLibraryService(library, fakeStorage);

            Assert.False(service.LoadLibrary());
            Assert.Empty(library.Games);
            Assert.False(service.SaveLibrary());
            Assert.Equal(0, fakeStorage.SaveCallCount);
        }

        [Fact]
        public void LoadLibrary_AddsGames_WhenStorageLoadsSuccessfully()
        {
            var fakeStorage = new FakeGameStorage();
            var library = new GameLibrary();
            var g1 = new Game("Dota 2", "MOBA", 2000);
            var g2 = new Game("PUBG", "Battle royal", 333);
            fakeStorage.GamesToLoad = new List<Game> { g1, g2 };

            var service = new GameLibraryService(library, fakeStorage);

            Assert.True(service.LoadLibrary());

            Assert.Equal(2, library.Games.Count);
            Assert.Contains(g1, library.Games);
            Assert.Contains(g2, library.Games);
        }

        [Fact]
        public void SaveLibrary_PassesCorrectGamesToStorage()
        {
            var fakeStorage = new FakeGameStorage();
            var library = new GameLibrary();
            var service = new GameLibraryService(library, fakeStorage);

            Assert.True(service.LoadLibrary());
            var g1 = new Game("Dota 2", "MOBA", 2000);
            var g2 = new Game("PUBG", "Battle royal", 333);
            library.AddGame(g1);
            library.AddGame(g2);
            Assert.True(service.SaveLibrary());

            Assert.Equal(2, fakeStorage.SavedGames.Count());
            Assert.Equal(1, fakeStorage.SaveCallCount);
            Assert.Contains(g1, fakeStorage.SavedGames);
            Assert.Contains(g2, fakeStorage.SavedGames);
        }

    }
}
