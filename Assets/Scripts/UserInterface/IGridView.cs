using System.Collections.Generic;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public interface IGridView
    {
        void ToggleCardInteractivity(bool isInteractive);
        void RevealAllCards();
        void HideAllCards();
        void SetupGrid(int gridSize);
        void LoadCardViews(List<CardViewData> cardDataSet);
        void Reset();
    }
}