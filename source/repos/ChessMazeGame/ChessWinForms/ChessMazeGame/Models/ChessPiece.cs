using ChessMazeGame.Models.Enums;
using ChessMazeGame.Models.Interfaces;

namespace ChessMazeGame.Models
{
    public class ChessPiece : IPiece
    {
        public PieceType Type { get; }
        public bool IsWhite { get; }

        // Creates a new chess piece with specific type and color
        public ChessPiece(PieceType type, bool isWhite)
        {
            Type = type;
            IsWhite = isWhite;
        }
    }
}
