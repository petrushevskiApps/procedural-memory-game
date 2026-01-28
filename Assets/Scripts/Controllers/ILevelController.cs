using System;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public interface ILevelController
    {
        event Action LevelStartedEvent;
        void StartLevel();
        void RestartLevel();
    }
}