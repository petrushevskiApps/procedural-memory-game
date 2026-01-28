using System;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public interface ITimerController
    {
        event Action TimeExpiredEvent;
        event Action<float> TimerUpdatedEvent;
        void Setup();
        void StartTimer();
        void StopTimer();
    }
}
