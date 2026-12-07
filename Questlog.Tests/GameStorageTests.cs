using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Questlog.Models;
using Questlog.Services;

namespace Questlog.Tests
{
    public class GameStorageTests
    {
        public string TempPath()
        {
            string tempFolder = Path.GetTempPath();
            string fileName = $"{Guid.NewGuid()}.json";
            string tempFilePath = Path.Combine(tempFolder, fileName);
            return tempFilePath;
        }

        [Fact]
        public void SaveGames_CreatesFile()
        {
            string path = TempPath();
            try
            {
                
                GameLibrary library = new GameLibrary();
                Game game = new Game("Dota 2", "MOBA", 17000);
                library.AddGame(game);
                GameStorage gameStorage = new(path);
                
                Assert.True(gameStorage.SaveGames(library.Games));
                Assert.True(File.Exists(path));
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                    File.Delete(path + ".tmp");
                }
            }
            
        }

        [Fact]
        public void LoadGames_ReturnsSavedGames()
        {
            string path = TempPath();
            try
            {

                GameLibrary library = new GameLibrary();
                Game game = new Game("Dota 2", "MOBA", 17000);
                game.Status = GameStatus.Completed;
                library.AddGame(game);
                GameStorage gameStorage = new(path);
                gameStorage.SaveGames(library.Games);

                var result = gameStorage.LoadGames();

                Assert.True(gameStorage.SaveGames(library.Games));
                Assert.True(result.Success);
                Game loadedGame = Assert.Single(result.Games);
                Assert.Equal(game.Title, loadedGame.Title);
                Assert.Equal(game.Genre, loadedGame.Genre);
                Assert.Equal(game.Hours, loadedGame.Hours);
                Assert.Equal(game.Status, loadedGame.Status);



            }
            finally
            {
                File.Delete(path);
                File.Delete(path + ".tmp");
            }
        }

        [Fact]
        public void LoadGames_FileNotFound_ReturnsEmptyCollection()
        {
            string path = TempPath();
            GameStorage gameStorage = new(path);

            var result = gameStorage.LoadGames();

            Assert.True(result.Success);
            Assert.Empty(result.Games);
        }

        [Fact]
        public void LoadGames_InvalidJson_ReturnsFailure()
        {
            string path = TempPath();
            try
            {
                
                File.WriteAllText(path, "cucucacapupupapa");

                GameStorage gameStorage = new(path);
                var result = gameStorage.LoadGames();

                Assert.False(result.Success);
                Assert.Empty(result.Games);
            }
            finally
            {
                File.Delete(path);
                File.Delete(path + ".tmp");
            }

        }

        [Fact]
        public void SaveGames_EmptyCollection_SavesSuccessfully()
        {
            string path = TempPath();

            try
            {
                GameStorage gameStorage = new(path);
                GameLibrary library = new GameLibrary();
                gameStorage.SaveGames(library.Games);
                var result = gameStorage.LoadGames();


                Assert.True(gameStorage.SaveGames(library.Games));
                Assert.True(File.Exists(path));
                Assert.True(result.Success);
                Assert.Empty(result.Games);
            }
            finally
            {
                File.Delete(path);
                File.Delete(path + ".tmp");
            }
        }
    }
}
