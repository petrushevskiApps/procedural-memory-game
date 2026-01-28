using System.Collections.Generic;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;
using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Factories
{
    public abstract class BaseCardDataFactory : ICardDataFactory
    {
        public abstract List<CardViewData> CreateCardDataSet(int totalSlots);

        protected void ShuffleList<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int randomIndex = Random.Range(0, i + 1);
                (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
            }
        }
    }
}
