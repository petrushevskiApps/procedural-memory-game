using System;
using PetrushevskiApps.MemoryGame.Scripts.Data;

namespace PetrushevskiApps.MemoryGame.Scripts.Firebase
{
    public interface IFirebaseService
    {
        event Action OnAuthenticationComplete;
        event Action<string> OnAuthenticationFailed;
        
        bool IsAuthenticated { get; }
        void Initialize();
        void SaveSessionData(SessionData sessionData);
    }
}
