using ChessMazeGame.Models.Interfaces;

namespace ChessMazeGame.Models
{
    public class Position : IPosition
    {
        public int Row {  get; }
        public int Column { get; }

        // sets a new position with the given row and column
        public Position(int row, int column)
        {
            Row = row;
            Column = column;
        }

        // checks if position is equal to another position
        public bool Equals(IPosition other)
        {
            if (other == null)
                return false;
            return Row == other.Row && Column == other.Column;
        }

        // validates if this position is within the boundary
        public bool IsValid(int maxRows, int maxColumns)
        {
            return Row >= 0 && Row < maxRows && Column >= 0 && Column < maxColumns;
        }
    }
}
