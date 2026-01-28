namespace PetrushevskiApps.MemoryGame.Scripts.Utilities
{
    public interface IScoreCalculator
    {
        int CalculateScore(int pairs, int moves);
    }
}