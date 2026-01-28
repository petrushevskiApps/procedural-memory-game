using System;

namespace PetrushevskiApps.MemoryGame.Scripts.Data
{
    [Serializable]
    public class SessionData
    {
        public string playerName;
        public int difficulty;
        public int score;
        public long timestamp;

        public SessionData(string playerName, int difficulty, int score)
        {
            this.playerName = playerName;
            this.difficulty = difficulty;
            this.score = score;
            this.timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
    }
}
