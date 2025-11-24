using ChessMazeGame.Models.Interfaces;

namespace ChessMazeGame.Models
{
    public class Player : IPlayer
    {
        private IPosition _currentPosition;
        public IPosition CurrentPosition => _currentPosition;

        // Creates player at a starting position
        public Player(IPosition currentPosition)
        {
            if (currentPosition == null)
                throw new ArgumentNullException(nameof(currentPosition));

            _currentPosition = currentPosition;
        }

        // Resets the player's position back to starting position
        public void ResetPosition(IPosition startPosition)
        { 
            if (startPosition == null)
                throw new ArgumentNullException(nameof(startPosition));

            _currentPosition = startPosition;
        }

        // Sets the players position to new location
        public void SetPosition(IPosition newPosition)
        { 
            if (newPosition == null)
                throw new ArgumentNullException(nameof(newPosition));
            _currentPosition = newPosition;
        }
    }
}
