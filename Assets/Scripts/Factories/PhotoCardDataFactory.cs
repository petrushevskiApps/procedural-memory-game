using System;
using System.Collections.Generic;
using PetrushevskiApps.MemoryGame.Scripts.Data;
using PetrushevskiApps.MemoryGame.Scripts.UserInterface;
using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Factories
{
    public class PhotoCardDataFactory : BaseCardDataFactory
    {
        private readonly CardThemeData _themeData;

        public PhotoCardDataFactory(CardThemeData themeData)
        {
            _themeData = themeData;
        }

        public override List<CardViewData> CreateCardDataSet(int totalSlots)
        {
            if (_themeData == null || _themeData.TotalTextures == 0)
            {
                throw new InvalidOperationException("TextureCardDataFactory: No theme data or textures available. Cannot create card set.");
            }

            int pairs = totalSlots / 2;
            int requiredTextures = totalSlots % 2 == 1 ? pairs + 1 : pairs;

            if (_themeData.TotalTextures < requiredTextures)
            {
                throw new InvalidOperationException(
                    $"TextureCardDataFactory: Insufficient textures. Required: {requiredTextures}, Available: {_themeData.TotalTextures}");
            }

            List<CardViewData> cardDataList = new List<CardViewData>(totalSlots);
            List<int> matchIds = GenerateMatchIds(totalSlots, pairs);
            ShuffleList(matchIds);

            foreach (int matchId in matchIds)
            {
                cardDataList.Add(new CardViewData(matchId, _themeData.GetSpriteAt(matchId)));
            }
            
            return cardDataList;
        }

        private List<int> GenerateMatchIds(int totalSlots, int pairs)
        {
            List<int> textureIndices = new List<int>(totalSlots);

            for (int i = 0; i < pairs; i++)
            {
                textureIndices.Add(i);
                textureIndices.Add(i);
            }

            if (totalSlots % 2 == 1)
            {
                textureIndices.Add(pairs);
            }

            return textureIndices;
        }
    }
}
