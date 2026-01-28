using UnityEngine;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.Firebase
{
    public class FirebaseInitializer : MonoBehaviour
    {
        private IFirebaseService _firebaseService;

        [Inject]
        public void Initialize(IFirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        private void Start()
        {
            _firebaseService.Initialize();
            _firebaseService.OnAuthenticationComplete += OnAuthSuccess;
            _firebaseService.OnAuthenticationFailed += OnAuthFailed;
        }

        private void OnAuthSuccess()
        {
            Debug.Log("Firebase authentication successful!");
        }

        private void OnAuthFailed(string error)
        {
            Debug.LogError($"Firebase authentication failed: {error}");
        }

        private void OnDestroy()
        {
            if (_firebaseService != null)
            {
                _firebaseService.OnAuthenticationComplete -= OnAuthSuccess;
                _firebaseService.OnAuthenticationFailed -= OnAuthFailed;
            }
        }
    }
}
