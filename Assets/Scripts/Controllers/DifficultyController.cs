using PetrushevskiApps.MemoryGame.Scripts.Data;
using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public class DifficultyController: IDifficultyController
    {
        private int _maxDifficulty = 20;

        public int MaxDifficulty => _maxDifficulty;
        
        private int _currentDifficulty;

        public DifficultyController()
        {
            LoadDifficulty();
        }
        
        public void SetDifficulty(int difficulty)
        {
            _currentDifficulty = Mathf.Min(difficulty, _maxDifficulty);
            SaveDifficulty();
        }

        public int GetDifficulty()
        {
            return _currentDifficulty;
        }

        public void IncrementDifficulty()
        {
            SetDifficulty(_currentDifficulty + 1);
        }
        private void LoadDifficulty()
        {
            _currentDifficulty = PlayerPrefs.GetInt(Keys.DIFFICULTY_KEY, 1);
        }

        private void SaveDifficulty()
        {
            PlayerPrefs.SetInt(Keys.DIFFICULTY_KEY, _currentDifficulty);
            PlayerPrefs.Save();
        }
    }
}
