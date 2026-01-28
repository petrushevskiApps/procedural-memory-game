using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class GridView: MonoBehaviour, IGridView
    {
        
        [SerializeField]
        private GridLayoutGroup _gridLayout;
        
        // Internal
        private readonly List<CardView> _allCards = new();
        
        // Injected
        private CardView.Pool _cardViewsPool;
        private IGridController _gridController;

        [Inject]
        public void Initialize(
            CardView.Pool cardsViewPool,
            IGridController gridController)
        {
            _cardViewsPool = cardsViewPool;
            _gridController = gridController;
        }

        public void ToggleCardInteractivity(bool isInteractive)
        {
            _allCards.ForEach(card => card.SetBlocked(!isInteractive));
        }

        public void RevealAllCards()
        {
            _allCards.ForEach(card => card.Reveal());
        }

        public void HideAllCards()
        {
            _allCards.ForEach(card => card.Reset());
        }

        public void SetupGrid(int gridSize)
        {
            _gridLayout.constraintCount = gridSize;
            CalculateAndSetCellSizeAsync(gridSize).Forget();
        }

        private async UniTaskVoid CalculateAndSetCellSizeAsync(int gridSize)
        {
            await UniTask.Yield();
            
            Canvas.ForceUpdateCanvases();
            
            RectTransform rectTransform = _gridLayout.GetComponent<RectTransform>();
            RectTransform parentRect = rectTransform.parent as RectTransform;
            
            if (parentRect == null)
            {
                return;
            }
            
            float availableWidth =  parentRect.rect.width - _gridLayout.padding.left - _gridLayout.padding.right;
            float availableHeight = parentRect.rect.height - _gridLayout.padding.top - _gridLayout.padding.bottom;
            
            float spacingWidth = _gridLayout.spacing.x * (gridSize - 1);
            float spacingHeight = _gridLayout.spacing.y * (gridSize - 1);
            
            float cellWidth = (availableWidth - spacingWidth) / gridSize;
            float cellHeight = (availableHeight - spacingHeight) / gridSize;
            
            float cellSize = Mathf.Min(cellWidth, cellHeight);
            cellSize = Mathf.Max(cellSize, 1f);
            
            _gridLayout.cellSize = new Vector2(cellSize, cellSize);
        }

        public void LoadCardViews(List<CardViewData> cardDataSet)
        {
            _allCards.Clear();
            
            foreach (CardViewData cardData in cardDataSet)
            {
                var card = _cardViewsPool.Spawn(cardData);

                card.transform.SetParent(transform, false);
                card.CardClickedEvent += _gridController.CardClicked;

                _allCards.Add(card);
            }
        }

        public void Reset()
        {
            if (_allCards != null && _allCards.Count > 0)
            {
                _allCards.ForEach(card =>
                {
                    card.CardClickedEvent -= _gridController.CardClicked;
                    _cardViewsPool.Despawn(card);
                });
                _allCards.Clear();    
            }
        }
    }
}