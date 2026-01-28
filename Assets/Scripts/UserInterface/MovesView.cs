using PetrushevskiApps.MemoryGame.Scripts.Controllers.Moves;
using TMPro;
using UnityEngine;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class MovesView: MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _movesCountText;
        
        [Inject]
        private IMovesTracker _movesTracker;

        private void OnEnable()
        {
            _movesTracker.MovesUpdatedEvent += SetMovesText;
            SetMovesText(_movesTracker.CurrentMoves);
        }

        private void OnDisable()
        {
            _movesTracker.MovesUpdatedEvent -= SetMovesText;
        }

        private void SetMovesText(int moves)
        {
            if (_movesCountText != null)
            {
                _movesCountText.text = moves.ToString();
            }
        }
    }
}