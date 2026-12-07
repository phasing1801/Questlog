using Questlog.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace Questlog.Services
{
    public class GameStorage : IGameStorage
    {
        private readonly string FilePath;

        private readonly string TempFilePath;

        public GameStorage(string filePath)
        {
            FilePath = filePath;
            TempFilePath = filePath + ".tmp";
        }
        public static class JsonSettings
        {
            public static readonly JsonSerializerOptions Default = new()
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }


        public bool SaveGames(IEnumerable<Game> games)
        {
            try
            {   
                string json = JsonSerializer.Serialize(games, JsonSettings.Default);
                File.WriteAllText(TempFilePath, json);
                File.Move(TempFilePath, FilePath, overwrite: true);
                return true;
            }
            catch (UnauthorizedAccessException) 
            {
                return false;
            }
            catch (IOException)
            {
                return false;
            }
        }

        public (bool Success, IEnumerable<Game> Games) LoadGames() 
        {
            
                try
                {
                    string gamesList = File.ReadAllText(FilePath);
                    IEnumerable<Game>? games =
                    JsonSerializer.Deserialize<IEnumerable<Game>>(gamesList, JsonSettings.Default);
                    if (games == null)
                    {
                        return (false, new List<Game>());
                    }
                    else
                    {
                        return (true, games);
                    }
                    
                }
                catch (JsonException)
                {
                    return (false, new List<Game>());
                }
                catch (FileNotFoundException)
                {
                    return (true, new List<Game>());
            }
                catch (IOException)
                {
                    return (false, new List<Game>());
                }
                catch (UnauthorizedAccessException)
                {
                    return (false, new List<Game>());
                }
           
            
        }
    }
}
