using System;
using Cysharp.Threading.Tasks;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers.CardMatch
{
    public class CardMatchHandler : ICardMatchHandler
    {
        private const float MATCH_CHECK_DELAY_SECONDS = 0.5f;

        // Events
        public event Action MatchesCompleted;
        
        // Internal
        private CardView _firstSelectedCard;
        private CardView _secondSelectedCard;
        private int _requiredMatches;

        // Injected
        private readonly IDifficultyController _difficultyController;
        
        public CardMatchHandler(IDifficultyController difficultyController)
        {
            _difficultyController = difficultyController;
        }
        
        public void Setup()
        {
            _requiredMatches = _difficultyController.GetDifficulty();;
        }
        
        public void ResetState()
        {
            ClearSelection();
            _requiredMatches = 0;
        }
        
        public async UniTask HandleCardSelection(CardView card)
        {
            if (card == null)
            {
                return;
            }

            if (_firstSelectedCard == null)
            {
                _firstSelectedCard = card;
            }
            else if (_secondSelectedCard == null && card != _firstSelectedCard)
            {
                _secondSelectedCard = card;
                await CheckMatch();
            }
        }

        private async UniTask CheckMatch()
        {
            if (_firstSelectedCard.MatchId != _secondSelectedCard.MatchId)
            {
                await UniTask.WaitForSeconds(MATCH_CHECK_DELAY_SECONDS);
                _firstSelectedCard.Reset();
                _secondSelectedCard.Reset();
            }
            else
            {
                _requiredMatches--;
            }

            ClearSelection();
            
            if (_requiredMatches == 0)
            {
                MatchesCompleted?.Invoke();
            }
        }

        private void ClearSelection()
        {
            _firstSelectedCard = null;
            _secondSelectedCard = null;
        }
    }
}
