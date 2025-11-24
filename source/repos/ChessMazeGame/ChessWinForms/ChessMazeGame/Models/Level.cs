using ChessMazeGame.Models.Interfaces;

namespace ChessMazeGame.Models
{
    public class Level : ILevel
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public IBoard Board { get; }
        public IPosition StartPosition { get; set; }
        public IPosition EndPosition { get; set; }
        public IPlayer Player { get; }

        // sets up the level and places the player at start
        public Level(string name, int id, IBoard board, IPosition start, IPosition end, IPlayer player)
        {
            Name = name;
            Id = id;
            Board = board;
            StartPosition = start;
            EndPosition = end;
            Player = player;

            Player.SetPosition(start);
        }

        // A level is completed if the player reaches the end
        public bool IsCompleted
        {
            get
            {
                if (Player.CurrentPosition == null || EndPosition == null)
                    return false;

                return Player.CurrentPosition.Equals(EndPosition);
            }
        }

        // Check if the given position is at the end
        public bool CheckCompletion(IPosition playerPosition)
        {
            if (playerPosition == null || EndPosition == null)
                return false;

            return playerPosition.Equals(EndPosition);
        }

        // Reset the board and player back to the start
        public void Reset()
        { 
            Player.ResetPosition(StartPosition);
        }
    }
}
