using System.Globalization;
using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using TMPro;
using UnityEngine;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class TimerView : MonoBehaviour
    {
    [SerializeField]
    private TextMeshProUGUI _timerText;

    // Injected
    private ITimerController _timerController;

    [Inject]
    public void Initialize(ITimerController timerController)
    {
        _timerController = timerController;
    }

    private void OnEnable()
    {
        if (_timerController != null)
        {
            _timerController.TimerUpdatedEvent += UpdateDisplay;
        }
    }

    private void OnDisable()
    {
        if (_timerController != null)
        {
            _timerController.TimerUpdatedEvent -= UpdateDisplay;
        }
    }

    public void UpdateDisplay(float seconds)
    {
        if (_timerText != null)
        {
            _timerText.text = seconds.ToString(CultureInfo.InvariantCulture);
        }
    }
    }
}
