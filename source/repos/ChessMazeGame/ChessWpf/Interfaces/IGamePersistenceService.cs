using ChessMazeGame.Models;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessWpf.Interfaces
{
    public interface IGamePersistence
    {
        void Save(Game game, string path);
        bool Load(Game game, string path, ILevel level);
    }

}
