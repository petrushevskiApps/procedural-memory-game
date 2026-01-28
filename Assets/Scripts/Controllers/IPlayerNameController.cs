using System;

namespace PetrushevskiApps.MemoryGame.Scripts.Controllers
{
    public interface IPlayerNameController
    {
        event Action<string> PlayerNameChangedEvent;
        void SetPlayerName(string name);
        string GetPlayerName();
    }
}
