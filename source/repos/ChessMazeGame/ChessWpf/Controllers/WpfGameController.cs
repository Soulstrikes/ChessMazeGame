using ChessMazeGame.Models;
using ChessMazeGame.Models.Enums;
using ChessMazeGame.Models.Interfaces;
using ChessWpf.Services;
using System;

namespace ChessWPF.Controllers
{
    public sealed class WpfGameController
    {
        public Game Model { get; private set; }
        public int MoveCount => undoManager.MoveCount;       // Move counter delegated to UndoManager

        private readonly IMoveValidator validator;           // Move validation service
        private readonly UndoManager undoManager;            // Handles undo/redo

        public event Action LevelCompleted;

        public WpfGameController(Game game, IMoveValidator validator)
        {
            Model = game ?? throw new ArgumentNullException(nameof(game));
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
            undoManager = new UndoManager(Model.CurrentLevel.Player); // Pass the player to UndoManager
        }

        // Move the player to a new position if valid
        public bool MovePlayerTo(IPosition newPos)
        {
            if (newPos == null) return false;

            var player = Model.CurrentLevel.Player;
            if (player.CurrentPosition.Equals(Model.CurrentLevel.EndPosition))
                return false;

            var board = Model.CurrentLevel.Board;
            var from = player.CurrentPosition;
            var currentPiece = board.GetPieceAt(from);
            var targetPiece = board.GetPieceAt(newPos);

            if (targetPiece.Type != PieceType.Empty && targetPiece.IsWhite == currentPiece.IsWhite)
                return false;

            if (!validator.IsValidMove(currentPiece.Type, from, newPos, board))
                return false;

            // Record move in UndoManager
            undoManager.RecordMove(from, newPos);

            // Perform move
            player.SetPosition(newPos);

            // Sync move count with model
            Model.SetMoveCount(MoveCount);

            // Check for level completion
            if (player.CurrentPosition.Equals(Model.CurrentLevel.EndPosition))
                LevelCompleted?.Invoke();

            return true;
        }

        // Undo the last move
        public bool UndoLastMove()
        {
            var lastPos = undoManager.UndoLastMove();
            if (lastPos == null) return false;

            Model.CurrentLevel.Player.SetPosition(lastPos);
            Model.SetMoveCount(MoveCount);

            return true;
        }

        // Get the piece at a board position
        public IPiece GetPieceAt(Position pos)
        {
            if (pos == null) return null;
            return Model.CurrentLevel.Board.GetPieceAt(pos);
        }

        // Reset the current level
        public void ResetLevel()
        {
            Model.ResetLevel();
            undoManager.Clear();
        }

        // Load a new level
        public void LoadLevel(ILevel level)
        {
            if (level == null) return;
            Model.LoadLevel(level);

            // Clear undo history and reset move count
            undoManager.Clear();
            SetMoveCount(Model.GetMoveCount());
        }

        // Set move count manually (used after loading saved game)
        public void SetMoveCount(int count)
        {
            undoManager.SetMoveCount(count); // sync UndoManager
            Model.SetMoveCount(MoveCount);   // sync Game model
        }

        // Clear undo history (optional)
        public void ClearHistory()
        {
            undoManager.Clear();
        }
    }
}
