using System;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public interface IHighscoreController
    {
        event Action<int> HighscoreUpdatedEvent;
        void SetScore(int score);
        int GetHighscore();
    }
}
