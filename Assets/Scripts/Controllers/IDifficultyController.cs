namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public interface IDifficultyController
    {
        int MaxDifficulty { get; }
        void SetDifficulty(int difficulty);
        int GetDifficulty();
        void IncrementDifficulty();
    }
}
