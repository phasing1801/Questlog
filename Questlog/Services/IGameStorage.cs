using Questlog.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Questlog.Services
{
    public interface IGameStorage
    {
        bool SaveGames(IEnumerable<Game> games);
        (bool Success, IEnumerable<Game> Games) LoadGames();
    }
}
