using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;

namespace ChessWpf.Services
{
    public class UndoManager
    {
        private readonly IPlayer player;              // Reference to player
        private readonly Stack<(IPosition from, IPosition to)> history; // Undo stack

        public int MoveCount { get; private set; }    // Current move count

        public UndoManager(IPlayer player)
        {
            this.player = player ?? throw new ArgumentNullException(nameof(player));
            history = new Stack<(IPosition, IPosition)>();
            MoveCount = 0;
        }

        // Record a move (from -> to)
        public void RecordMove(IPosition from, IPosition to)
        {
            if (from == null || to == null) return;   // Ensure both positions are valid
            history.Push((from, to));
            MoveCount++;
        }

        // Undo last move, returns previous position for player
        public IPosition UndoLastMove()
        {
            if (history.Count == 0) return null;

            var lastMove = history.Pop();
            MoveCount--;
            return lastMove.from;                     // Move player back to 'from'
        }

        // Clear history and reset move count (used for restart/load)
        public void Clear()
        {
            history.Clear();
            MoveCount = 0;
        }

        // Manually set move count (used after loading saved game)
        public void SetMoveCount(int count)
        {
            MoveCount = Math.Max(0, count);
        }
    }
}
