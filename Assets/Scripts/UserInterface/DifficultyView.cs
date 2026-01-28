using System;
using System.Globalization;
using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class DifficultyView : MonoBehaviour
    {
    [SerializeField]
    private Slider _difficultySlider;

    [SerializeField]
    private TextMeshProUGUI _difficultyLevelText;

    // Injected
    private IDifficultyController _difficultyController;

    [Inject]
    public void Initialize(IDifficultyController difficultyController)
    {
        _difficultyController = difficultyController;
    }

    private void OnEnable()
    {
        if (_difficultySlider != null)
        {
            _difficultySlider.onValueChanged.AddListener(OnSliderValueChanged);
        }
    }

    private void OnDisable()
    {
        if (_difficultySlider != null)
        {
            _difficultySlider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }

    private void Start()
    {
        int difficulty = _difficultyController.GetDifficulty();
        SetDifficultySlider(difficulty);
        SetDifficultyLevelText(difficulty);
    }

    private void OnSliderValueChanged(float value)
    {
        int difficulty = Mathf.RoundToInt(value);
        SetDifficultyLevelText(difficulty);
        _difficultyController?.SetDifficulty(difficulty);
    }

    private void SetDifficultySlider(int difficulty)
    {
        if (_difficultySlider != null)
        {
            _difficultySlider.value = difficulty;
            _difficultySlider.maxValue = _difficultyController.MaxDifficulty;
        }
    }

    private void SetDifficultyLevelText(int value)
    {
        if (_difficultyLevelText != null)
        {
            _difficultyLevelText.text = value.ToString(CultureInfo.InvariantCulture);
        }
    }
    }
}
