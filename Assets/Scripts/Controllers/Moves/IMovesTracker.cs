using System;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers.Moves
{
    public interface IMovesTracker
    {
        event Action<int> MovesUpdatedEvent;
        int CurrentMoves { get; }
        void IncrementMoves();
        void ResetMoves();
    }
}
