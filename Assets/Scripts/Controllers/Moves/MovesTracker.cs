using System;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers.Moves
{
    public class MovesTracker : IMovesTracker
    {
        public event Action<int> MovesUpdatedEvent;
        public int CurrentMoves => _moves;

        private int _moves;

        public void IncrementMoves()
        {
            _moves++;
            MovesUpdatedEvent?.Invoke(_moves);
        }

        public void ResetMoves()
        {
            _moves = 0;
            MovesUpdatedEvent?.Invoke(_moves);
        }
    }
}
