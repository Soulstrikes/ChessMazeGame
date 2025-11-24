using ChessMazeGame.Models.Enums;
using ChessMazeGame.Models.Interfaces;

namespace ChessMazeGame.Models
{
    public class Game : IGame
    {
        // The current level being played
        public ILevel CurrentLevel { get; private set; }

        // The current status of the game (Ongoing, Won, Lost)
        public GameStatus Status { get; private set; }

        // Internal counter for the number of valid moves made
        private int _moveCount;

        public int ElapsedTimeSeconds { get; set; }
        public DateTime LastStartTime { get; set; }
        public bool IsTimerRunning { get; set; }

        // Constructor
        public Game(ILevel level, int moveCount)
        {
            if (level != null)
            {
                LoadLevel(level, moveCount);
            }
        }

        // Implement interface: Load level (default move count = 0)
        public void LoadLevel(ILevel level)
        {
            LoadLevel(level, 0); // call overload
        }

        // Overload: Load level with specified starting move count
        public void LoadLevel(ILevel level, int startingMoveCount)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            CurrentLevel = level;
            Status = GameStatus.Ongoing;

            CurrentLevel.Reset();
            _moveCount = startingMoveCount;
        }

        // Start the game by resetting level and status
        public void StartGame()
        {
            if (CurrentLevel == null) throw new InvalidOperationException("No level loaded.");
            CurrentLevel.Reset();
            _moveCount = 0;
            Status = GameStatus.Ongoing;
        }

        // Tries to move the player to a new position
        public bool Move(IPosition newPosition)
        {
            if (Status != GameStatus.Ongoing || CurrentLevel == null)
                return false;

            var player = CurrentLevel.Player;
            var board = CurrentLevel.Board;

            // Validate move legality
            var validator = new MoveValidator();
            if (!board.IsMoveLegal(player.CurrentPosition, newPosition, validator))
                return false;

            // Get target piece
            var targetPiece = board.GetPieceAt(newPosition);
            var playerPiece = board.GetPieceAt(player.CurrentPosition);

            // Prevent moving onto same-colored piece
            if (targetPiece.Type != PieceType.Empty && targetPiece.IsWhite == playerPiece.IsWhite)
                return false;

            // Move player (board pieces remain unchanged)
            player.SetPosition(newPosition);
            _moveCount++;

            // Check completion
            if (CurrentLevel.CheckCompletion(player.CurrentPosition))
                Status = GameStatus.Won;

            return true;
        }

        // Get current move count
        public int GetMoveCount() => _moveCount;

        // Reset the level
        public void ResetLevel()
        {
            if (CurrentLevel != null)
            {
                CurrentLevel.Reset();
                _moveCount = 0;
                Status = GameStatus.Ongoing;
            }
        }

        // Allows setting move count (for loading saved game)
        public void SetMoveCount(int count)
        {
            _moveCount = count;
        }
    }
}
