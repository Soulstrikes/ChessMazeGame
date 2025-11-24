using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models
{
    public class GameSaveData
    {
        public int LevelId { get; set; }
        public int PlayerRow { get; set; }
        public int PlayerColumn { get; set; }
        public int MoveCount { get; set; }

        public int ElapsedSeconds { get; set; }

    }
}
