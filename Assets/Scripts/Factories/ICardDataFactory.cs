using System.Collections.Generic;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;

namespace PetrushevskiApps.MemoryGame.Scripts.Factories
{
    public interface ICardDataFactory
    {
        List<CardViewData> CreateCardDataSet(int totalSlots);
    }
}
