using System.Collections.Generic;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;
using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Factories
{
    public class ColorCardDataFactory : BaseCardDataFactory
    {
        public override List<CardViewData> CreateCardDataSet(int totalSlots)
        {
            List<CardViewData> cardDataList = new List<CardViewData>(totalSlots);
            Dictionary<int, Color> matchIdToColor = new Dictionary<int, Color>();
            int pairs = totalSlots / 2;

            List<int> cardIds = GenerateCardIds(totalSlots, pairs, matchIdToColor);
            ShuffleList(cardIds);

            foreach (int matchId in cardIds)
            {
                cardDataList.Add(new CardViewData(matchId, matchIdToColor[matchId]));
            }

            return cardDataList;
        }

        private List<int> GenerateCardIds(int totalSlots, int pairs, Dictionary<int, Color> matchIdToColor)
        {
            List<int> cardIds = new List<int>(totalSlots);

            for (int matchId = 0; matchId < pairs; matchId++)
            {
                cardIds.Add(matchId);
                cardIds.Add(matchId);
                matchIdToColor[matchId] = GenerateRandomColor();
            }

            if (totalSlots % 2 == 1)
            {
                int unpairedId = pairs;
                cardIds.Add(unpairedId);
                matchIdToColor[unpairedId] = GenerateRandomColor();
            }

            return cardIds;
        }

        private Color GenerateRandomColor()
        {
            return Random.ColorHSV();
        }
    }
}
