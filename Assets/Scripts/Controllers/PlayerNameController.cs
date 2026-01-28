using System;
using PetrushevskiApps.MemoryGame.Scripts.Data;
using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public class PlayerNameController : IPlayerNameController
    {
        public event Action<string> PlayerNameChangedEvent;
        
        private string _currentPlayerName;

        public PlayerNameController()
        {
            LoadPlayerName();
        }
        
        public void SetPlayerName(string playerName)
        {
            if (_currentPlayerName != playerName)
            {
                _currentPlayerName = playerName;
                SavePlayerName();
                PlayerNameChangedEvent?.Invoke(_currentPlayerName);
            }
        }

        public string GetPlayerName()
        {
            return _currentPlayerName;
        }

        private void LoadPlayerName()
        {
            _currentPlayerName = PlayerPrefs.GetString(Keys.PLAYER_NAME_KEY, string.Empty);
        }

        private void SavePlayerName()
        {
            PlayerPrefs.SetString(Keys.PLAYER_NAME_KEY, _currentPlayerName);
            PlayerPrefs.Save();
        }
    }
}
