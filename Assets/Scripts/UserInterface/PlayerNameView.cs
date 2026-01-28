using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using TMPro;
using UnityEngine;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class PlayerNameView : MonoBehaviour
    {
    [SerializeField]
    private TMP_InputField _playerNameInputField;

    // Injected
    private IPlayerNameController _playerNameController;

    [Inject]
    public void Initialize(IPlayerNameController playerNameController)
    {
        _playerNameController = playerNameController;
    }

    private void OnEnable()
    {
        if (_playerNameInputField != null)
        {
            _playerNameInputField.onValueChanged.AddListener(OnInputValueChanged);
        }
    }

    private void OnDisable()
    {
        if (_playerNameInputField != null)
        {
            _playerNameInputField.onValueChanged.RemoveListener(OnInputValueChanged);
        }
    }

    private void Start()
    {
        SetPlayerNameInput(_playerNameController.GetPlayerName());
    }

    private void OnInputValueChanged(string value)
    {
        _playerNameController?.SetPlayerName(value);
    }

    private void SetPlayerNameInput(string playerName)
    {
        if (_playerNameInputField != null)
        {
            _playerNameInputField.text = playerName;
        }
    }
    }
}
