using System;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public interface IGridController
    {
        void CardClicked(CardView cardView);
        event Action GridReadyEvent;
        void Setup();
    }
}