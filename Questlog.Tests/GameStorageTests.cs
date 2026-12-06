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


    }
}
