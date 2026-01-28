using System;
using Cysharp.Threading.Tasks;
using PetrushevskiApps.MemoryGame.Scripts.Controllers.CardMatch;
using PetrushevskiApps.MemoryGame.Scripts.Controllers.Moves;
using PetrushevskiApps.MemoryGame.Scripts.Data;
using PetrushevskiApps.MemoryGame.Scripts.Firebase;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;
using PetrushevskiApps.MemoryGame.Scripts.Utilities;
using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public class LevelController : 
        ILevelController,
        ILevelScoreProvider
    {
        
        public event Action LevelStartedEvent;
        
        public int Score => _currentScore;

        // Internal
        private int _currentDifficulty;
        private int _currentScore;
        
        // Injected
        private readonly ITimerController _timerController;
        private readonly IDifficultyController _difficultyController;
        private readonly ICardMatchHandler _cardMatchHandler;
        private readonly IMovesTracker _movesTracker;
        private readonly IScoreCalculator _scoreCalculator;
        private readonly IScreensManager _screenManager; 
        private readonly IPlayerNameController _playerNameController;
        private readonly IFirebaseService _firebaseService;
        private readonly IHighscoreController _highscoreController;
        private readonly IGridController _gridController;

        public LevelController(
            ITimerController timerController,
            IDifficultyController difficultyController,
            ICardMatchHandler cardMatchHandler,
            IMovesTracker movesTracker,
            IScoreCalculator scoreCalculator,
            IScreensManager screenManager,
            IPlayerNameController playerNameController,
            IFirebaseService firebaseService,
            IHighscoreController highscoreController,
            IGridController gridController)
        {
            _timerController = timerController;
            _difficultyController = difficultyController;
            _cardMatchHandler = cardMatchHandler;
            _movesTracker = movesTracker;
            _scoreCalculator = scoreCalculator;
            _screenManager = screenManager;
            _playerNameController = playerNameController;
            _firebaseService = firebaseService;
            _highscoreController = highscoreController;
            _gridController = gridController;
        }
        
        public void RestartLevel()
        {
            StartLevel();
        }

        public void StartLevel()
        {
            ResetLevelState();
            SubscribeToEvents();

            _currentDifficulty = _difficultyController.GetDifficulty();
            _gridController.Setup();
            _cardMatchHandler.Setup();
            _timerController.Setup();
            LevelStartedEvent?.Invoke();
            _screenManager.ShowMainScreen();
        }

        private void OnGridReady()
        {
            _timerController.StartTimer();
        }
        private void ResetLevelState()
        {
            _timerController.StopTimer();
            _cardMatchHandler.ResetState();
            _currentScore = 0;
            _movesTracker.ResetMoves();
            UnsubscribeFromEvents();
        }

        private void SubscribeToEvents()
        {
            if (_timerController != null)
            {
                _timerController.TimeExpiredEvent += OnTimerExpired;
            }
            if (_cardMatchHandler != null)
            {
                _cardMatchHandler.MatchesCompleted += CompleteLevelSuccessfully;
            }
            if (_gridController != null)
            {
                _gridController.GridReadyEvent += OnGridReady;
            }
        }

        private void UnsubscribeFromEvents()
        {
            if (_timerController != null)
            {
                _timerController.TimeExpiredEvent -= OnTimerExpired;
            }
            if (_cardMatchHandler != null)
            {
                _cardMatchHandler.MatchesCompleted -= CompleteLevelSuccessfully;
            }
            if (_gridController != null)
            {
                _gridController.GridReadyEvent -= OnGridReady;
            }
        }

        private void OnTimerExpired()
        {
            UnsubscribeFromEvents();
            _screenManager.ShowLevelFailedScreen();
        }

        private void CompleteLevelSuccessfully()
        {
            _timerController.StopTimer();
            UnsubscribeFromEvents();
            _currentScore = _scoreCalculator.CalculateScore(_currentDifficulty, _movesTracker.CurrentMoves);
            _highscoreController.SetScore(_currentScore);
            SaveSessionToFirebase(_currentDifficulty, _currentScore);
            _screenManager.ShowLevelCompletedScreen();
        }

        private void SaveSessionToFirebase(int difficulty, int score)
        {
            string playerName = _playerNameController.GetPlayerName();

            if (string.IsNullOrEmpty(playerName))
            {
                Debug.LogWarning("Player name is empty. Session data will not be saved.");
                return;
            }

            SessionData sessionData = new SessionData(playerName, difficulty, score);
            _firebaseService.SaveSessionData(sessionData);
        }
    }
}