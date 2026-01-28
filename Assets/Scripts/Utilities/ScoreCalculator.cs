using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Utilities
{
    public class ScoreCalculator
        : IScoreCalculator
    {
        public int CalculateScore(int pairs, int moves)
        {
            if (moves <= 0)
            {
                Debug.LogWarning("Moves count must be greater than 0 for score calculation");
                return 0;
            }

            if (pairs <= 0)
            {
                Debug.LogWarning("Pairs count must be greater than 0 for score calculation");
                return 0;
            }

            float baseScore = pairs * pairs * 100;
            float efficiency = (pairs * 2.0f) / moves;
            int finalScore = Mathf.RoundToInt(baseScore * efficiency);

            return finalScore;
        }
    }
}
