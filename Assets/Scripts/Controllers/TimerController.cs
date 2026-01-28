using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public class TimerController : ITimerController
    {
        private const int SECONDS_PER_DIFFICULTY = 5;
        
        // Events
        public event Action TimeExpiredEvent;
        public event Action<float> TimerUpdatedEvent;

        private float _remainingSeconds;
        private CancellationTokenSource _cancellationTokenSource;
        
        private readonly IDifficultyController _difficultyController;

        public TimerController(IDifficultyController difficultyController)
        {
            _difficultyController = difficultyController;
        }
        
        public void Setup()
        {
            _remainingSeconds = _difficultyController.GetDifficulty() * SECONDS_PER_DIFFICULTY;
            TimerUpdatedEvent?.Invoke(_remainingSeconds);
        }

        public void StartTimer()
        {
            StartTimerAsync().Forget();
        }

        private async UniTaskVoid StartTimerAsync()
        {
            StopTimer();
            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                while (_remainingSeconds > 0)
                {
                    await UniTask.WaitForSeconds(1, cancellationToken: _cancellationTokenSource.Token);
                    _remainingSeconds -= 1;
                    TimerUpdatedEvent?.Invoke(_remainingSeconds);
                }

                TimeExpiredEvent?.Invoke();
            }
            catch (OperationCanceledException)
            {
            }
        }

        public void StopTimer()
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }
    }
}