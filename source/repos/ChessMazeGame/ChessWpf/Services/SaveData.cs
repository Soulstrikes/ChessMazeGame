using System;

namespace ChessWPF.Services
{
    // Minimal state to restore a saved game
    public class SaveData
    {
        public int LevelId { get; set; }             // which level
        public int PlayerRow { get; set; }           // player row
        public int PlayerColumn { get; set; }        // player column
        public int MoveCount { get; set; }           // moves so far
        public DateTime SavedAt { get; set; }        // optional meta
        public int ElapsedTimeSeconds { get; set; }  // Store gameplay time
    }
}
