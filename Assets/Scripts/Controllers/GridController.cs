using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using PetrushevskiApps.MemoryGame.Scripts.Controllers.CardMatch;
using PetrushevskiApps.MemoryGame.Scripts.Controllers.Moves;
using PetrushevskiApps.MemoryGame.Scripts.Factories;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;
using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public class GridController : IGridController
    {
        private const int REVEAL_DURATION_SECONDS = 3;
        private const float REVEAL_DELAY_SECONDS = 0.5f;
        
        // Events
        public event Action GridReadyEvent;
        
        // Injected
        private readonly IGridView _gridView;
        private readonly IDifficultyController _difficultyController;
        private readonly ICardDataFactory _cardDataFactory;
        private readonly IMovesTracker _movesTracker;
        private readonly ICardMatchHandler _cardMatchHandler;

        public GridController(
            IGridView gridView,
            IDifficultyController difficultyController,
            ICardDataFactory cardDataFactory,
            IMovesTracker movesTracker,
            ICardMatchHandler cardMatchHandler)
        {
            _gridView = gridView;
            _difficultyController = difficultyController;
            _cardDataFactory = cardDataFactory;
            _movesTracker = movesTracker;
            _cardMatchHandler = cardMatchHandler;
        }
        
        public void CardClicked(CardView cardView)
        {
            if (cardView == null)
            {
                return;
            }

            UniTask.Create(async () =>
            {
                _gridView.ToggleCardInteractivity(false);
                _movesTracker.IncrementMoves();
                await _cardMatchHandler.HandleCardSelection(cardView);
                _gridView.ToggleCardInteractivity(true);
            });
        }
        
        public void Setup()
        {
            int difficulty = _difficultyController.GetDifficulty();
            int gridSize = CalculateGridSize(difficulty * 2);

            int totalSlots = gridSize * gridSize;
            List<CardViewData> cardDataSet = _cardDataFactory.CreateCardDataSet(totalSlots);
            
            _gridView.Reset();
            _gridView.SetupGrid(gridSize);
            _gridView.LoadCardViews(cardDataSet);

            UniTask.Create(async () =>
            {
                await RevealCardsSequence();
                GridReadyEvent?.Invoke();
            });
        }
        
        private int CalculateGridSize(int minimumCards)
        {
            int gridSize = Mathf.CeilToInt(Mathf.Sqrt(minimumCards));
            return Mathf.Max(2, gridSize);
        }
        
        private async UniTask RevealCardsSequence()
        {
            _gridView.ToggleCardInteractivity(false);
            
            await UniTask.WaitForSeconds(REVEAL_DELAY_SECONDS);
            _gridView.RevealAllCards();
            await UniTask.WaitForSeconds(REVEAL_DURATION_SECONDS);
            _gridView.HideAllCards();
            
            _gridView.ToggleCardInteractivity(true);
        }
    }
}