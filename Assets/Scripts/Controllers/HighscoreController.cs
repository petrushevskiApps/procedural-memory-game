using System;
using PetrushevskiApps.MemoryGame.Scripts.Data;
using UnityEngine;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public class HighscoreController : IHighscoreController, IDisposable
    {
        // Events
        public event Action<int> HighscoreUpdatedEvent;
        
        // Internal
        private int _currentHighscore;
        
        // Injected
        private readonly IPlayerNameController _playerNameController;

        public HighscoreController(IPlayerNameController playerNameController)
        {
            _playerNameController = playerNameController;
            
            if (_playerNameController != null)
            {
                _playerNameController.PlayerNameChangedEvent += OnPlayerNameChanged;
            }
            LoadHighscore();
        }
        
        private void OnPlayerNameChanged(string newPlayerName)
        {
            LoadHighscore();
        }

        public void SetScore(int score)
        {
            if (score > _currentHighscore)
            {
                _currentHighscore = score;
                SaveHighscore();
                HighscoreUpdatedEvent?.Invoke(_currentHighscore);
            }
        }

        public int GetHighscore()
        {
            return _currentHighscore;
        }

        private void LoadHighscore()
        {
            string playerName = _playerNameController.GetPlayerName();
            
            if (string.IsNullOrEmpty(playerName))
            {
                _currentHighscore = 0;
                return;
            }

            string key = GetHighscoreKey(playerName);
            _currentHighscore = PlayerPrefs.GetInt(key, 0);
            HighscoreUpdatedEvent?.Invoke(_currentHighscore);
        }

        private void SaveHighscore()
        {
            string playerName = _playerNameController.GetPlayerName();
            
            if (string.IsNullOrEmpty(playerName))
            {
                Debug.LogWarning("Cannot save highscore: Player name is empty");
                return;
            }

            string key = GetHighscoreKey(playerName);
            PlayerPrefs.SetInt(key, _currentHighscore);
            PlayerPrefs.Save();
        }

        private string GetHighscoreKey(string playerName)
        {
            return $"{Keys.HIGHSCORE_KEY}_{playerName}";
        }

        public void Dispose()
        {
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            if (_playerNameController != null)
            {
                _playerNameController.PlayerNameChangedEvent -= OnPlayerNameChanged;
            }
        }
    }
}
