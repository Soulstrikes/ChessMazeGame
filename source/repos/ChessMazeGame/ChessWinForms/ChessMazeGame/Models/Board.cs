using ChessMazeGame.Models.Enums;
using ChessMazeGame.Models.Interfaces;


namespace ChessMazeGame.Models
{
    public class Board : IBoard
    {
        public int Rows { get; }
        public int Columns { get; }
        private readonly IPiece[,] _grid;
        public IPiece[,] Grid => _grid;

        // Create a new board with given rows and columns
        public Board(int rows, int columns)
        { 
            Rows = rows;
            Columns = columns;
            _grid = new ChessPiece[Rows, Columns];
            ResetBoard(); // fills grid with empty pieces for now
        }

        // Sets a piece at a given position on the board
        public void SetPiece(IPiece piece, IPosition position)
        {
            if (!IsValidPosition(position))
                throw new ArgumentException("Invalid set position.");

            _grid[position.Row, position.Column] = piece;
        }

        // Gets the piece at a location
        public IPiece GetPieceAt(IPosition position)
        {
            if (!IsValidPosition(position))
                throw new ArgumentException("Invalid get position.");

            return _grid[position.Row, position.Column]!;
        }

        // Tries to move player from one position to another
        public bool TryMovePlayer(IPosition from, IPosition to)
        {
            // Check positions are valid
            if (!IsValidPosition(from) || !IsValidPosition(to))
                return false;

            IPiece piece = _grid[from.Row, from.Column];

            // Cannot move an empty square
            if (piece.Type == PieceType.Empty)
                return false;

            // In Chess Maze, we do not move the piece on the board — only simulate
            return true;
        }

        // Checks if a position is within the boundary
        public bool IsValidPosition(IPosition position)
        {
            return position != null &&
           position.Row >= 0 && position.Row < Rows &&
           position.Column >= 0 && position.Column < Columns;
        }

        // Checks if a move is legal using a validator
        public bool IsMoveLegal(IPosition from, IPosition to, IMoveValidator validator)
        {
            if (!IsValidPosition(from) || !IsValidPosition(to))
                return false;

            IPiece piece = GetPieceAt(from);
            if (piece == null)
                return false;

            return validator.IsValidMove(piece.Type, from, to, this);
        }

        // Resetting board by placing empty piece for now
        public void ResetBoard()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++)
                    _grid[r, c] = new ChessPiece(PieceType.Empty, false);
        }
    }
}
