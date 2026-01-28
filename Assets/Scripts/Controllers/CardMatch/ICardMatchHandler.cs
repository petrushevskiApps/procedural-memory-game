using System;
using Cysharp.Threading.Tasks;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers.CardMatch
{
    public interface ICardMatchHandler
    {
        event Action MatchesCompleted;
        UniTask HandleCardSelection(CardView card);
        void Setup();
        void ResetState();
    }
}
