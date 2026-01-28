using System.Globalization;
using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using TMPro;
using UnityEngine;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class HighscoreView : MonoBehaviour
    {
    [SerializeField]
    private TextMeshProUGUI _highscoreText;

    private IHighscoreController _highscoreController;

    [Inject]
    public void Initialize(IHighscoreController highscoreController)
    {
        _highscoreController = highscoreController;
    }

    private void OnEnable()
    {
        if (_highscoreController != null)
        {
            _highscoreController.HighscoreUpdatedEvent += OnHighscoreUpdated;
        }
        
        UpdateHighscoreDisplay();
    }

    private void OnDisable()
    {
        if (_highscoreController != null)
        {
            _highscoreController.HighscoreUpdatedEvent -= OnHighscoreUpdated;
        }
    }

    private void OnHighscoreUpdated(int newHighscore)
    {
        SetHighscoreText(newHighscore);
    }

    private void UpdateHighscoreDisplay()
    {
        SetHighscoreText(_highscoreController.GetHighscore());
    }

    private void SetHighscoreText(int highscore)
    {
        if (_highscoreText != null)
        {
            _highscoreText.text = highscore.ToString(CultureInfo.InvariantCulture);
        }
    }
    }
}
