using ChessMazeGame.Models.Enums;
using ChessMazeGame.Models.Interfaces;

namespace ChessMazeGame.Models
{
    public class MoveValidator : IMoveValidator
    {
        public bool IsValidMove(PieceType pieceType, IPosition from, IPosition to, IBoard board)
        {
            if (!board.IsValidPosition(from) || !board.IsValidPosition(to))
                return false;

            if (from.Row == to.Row && from.Column == to.Column)
                return false;

            // RULE: Cannot move onto empty square
            var targetPiece = board.GetPieceAt(to);
            if (targetPiece.Type == PieceType.Empty)
                return false;

            switch (pieceType)
            {
                case PieceType.King: return ValidateKingMove(from, to);
                case PieceType.Queen: return ValidateQueenMove(from, to, board);
                case PieceType.Rook: return ValidateRookMove(from, to, board);
                case PieceType.Bishop: return ValidateBishopMove(from, to, board);
                case PieceType.Knight: return ValidateKnightMove(from, to);
                case PieceType.Pawn: return ValidatePawnMove(from, to, board);
                default: return false;
            }
        }


        private static bool IsPathClear(IBoard board, IPosition from, IPosition to)
        {
            int rowStep = Math.Sign(to.Row - from.Row);
            int colStep = Math.Sign(to.Column - from.Column);

            int currentRow = from.Row + rowStep;
            int currentCol = from.Column + colStep;

            while (currentRow != to.Row || currentCol != to.Column)
            {
                var pos = new Position(currentRow, currentCol);
                var piece = board.GetPieceAt(pos);

                if (piece.Type != PieceType.Empty)
                    return false;

                currentRow += rowStep;
                currentCol += colStep;
            }

            return true;
        }

        private static bool ValidateKingMove(IPosition from, IPosition to)
        {
            int rowDiff = Math.Abs(to.Row - from.Row);
            int colDiff = Math.Abs(to.Column - from.Column);
            return rowDiff <= 1 && colDiff <= 1;
        }

        private static bool ValidateRookMove(IPosition from, IPosition to, IBoard board)
        {
            if (from.Row != to.Row && from.Column != to.Column) return false;
            return IsPathClear(board, from, to);
        }

        private static bool ValidateBishopMove(IPosition from, IPosition to, IBoard board)
        {
            if (Math.Abs(to.Row - from.Row) != Math.Abs(to.Column - from.Column)) return false;
            return IsPathClear(board, from, to);
        }

        private static bool ValidateQueenMove(IPosition from, IPosition to, IBoard board)
        {
            bool straight = from.Row == to.Row || from.Column == to.Column;
            bool diagonal = Math.Abs(to.Row - from.Row) == Math.Abs(to.Column - from.Column);
            if (!straight && !diagonal) return false;

            return IsPathClear(board, from, to);
        }

        private static bool ValidateKnightMove(IPosition from, IPosition to)
        {
            int rowDiff = Math.Abs(to.Row - from.Row);
            int colDiff = Math.Abs(to.Column - from.Column);
            return (rowDiff == 2 && colDiff == 1) || (rowDiff == 1 && colDiff == 2);
        }

        private static bool ValidatePawnMove(IPosition from, IPosition to, IBoard board)
        {
            var fromPiece = board.GetPieceAt(from);
            var targetPiece = board.GetPieceAt(to);

            int rowDiff = to.Row - from.Row;
            int colDiff = Math.Abs(to.Column - from.Column);
            int direction = fromPiece.IsWhite ? -1 : 1;

            // Only diagonal captures allowed
            return rowDiff == direction && colDiff == 1 &&
                   targetPiece.Type != PieceType.Empty &&
                   targetPiece.IsWhite != fromPiece.IsWhite;
        }
    }
}
