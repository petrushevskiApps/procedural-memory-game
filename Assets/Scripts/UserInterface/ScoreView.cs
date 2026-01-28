using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using TMPro;
using UnityEngine;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class ScoreView: MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _scoreText;
        
        [Inject]
        private ILevelScoreProvider _levelScoreProvider;

        private void OnEnable()
        {
            SetMovesText(_levelScoreProvider.Score);
        }

        private void SetMovesText(int score)
        {
            if (_scoreText != null)
            {
                _scoreText.text = score.ToString();
            }
        }
    }
}