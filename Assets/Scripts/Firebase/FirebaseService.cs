using System;
using System.Collections.Generic;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;
using PetrushevskiApps.MemoryGame.Scripts.Data;
using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.Firebase
{
    public class FirebaseService : IFirebaseService
    {
        private const string SESSIONS_COLLECTION = "sessions";
        
        public event Action OnAuthenticationComplete;
        public event Action<string> OnAuthenticationFailed;
        
        public bool IsAuthenticated => _firebaseAuth != null && _firebaseAuth.CurrentUser != null;

        private FirebaseAuth _firebaseAuth;
        private FirebaseFirestore _firestore;
        private bool _isInitialized;

        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }

            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                if (task.Result == DependencyStatus.Available)
                {
                    InitializeFirebase();
                }
                else
                {
                    string errorMessage = $"Could not resolve all Firebase dependencies: {task.Result}";
                    Debug.LogError(errorMessage);
                    OnAuthenticationFailed?.Invoke(errorMessage);
                }
            });
        }

        private void InitializeFirebase()
        {
            _firebaseAuth = FirebaseAuth.DefaultInstance;
            _firestore = FirebaseFirestore.DefaultInstance;
            _isInitialized = true;

            if (_firebaseAuth.CurrentUser != null)
            {
                OnAuthenticationComplete?.Invoke();
            }
            else
            {
                SignInAnonymously();
            }
        }

        private void SignInAnonymously()
        {
            _firebaseAuth.SignInAnonymouslyAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.LogError("SignInAnonymouslyAsync was canceled.");
                    OnAuthenticationFailed?.Invoke("Authentication was canceled");
                    return;
                }

                if (task.IsFaulted)
                {
                    Debug.LogError($"SignInAnonymouslyAsync encountered an error: {task.Exception}");
                    OnAuthenticationFailed?.Invoke(task.Exception?.Message);
                    return;
                }

                AuthResult authResult = task.Result;
                FirebaseUser user = authResult.User;
                Debug.Log($"User signed in successfully: {user.UserId}");
                OnAuthenticationComplete?.Invoke();
            });
        }

        public void SaveSessionData(SessionData sessionData)
        {
            if (!IsAuthenticated)
            {
                Debug.LogWarning("Cannot save session data: User is not authenticated");
                return;
            }

            if (_firestore == null)
            {
                Debug.LogError("Firestore is not initialized");
                return;
            }

            Dictionary<string, object> sessionDict = new Dictionary<string, object>
            {
                { "playerName", sessionData.playerName },
                { "difficulty", sessionData.difficulty },
                { "score", sessionData.score },
                { "timestamp", sessionData.timestamp },
                { "userId", _firebaseAuth.CurrentUser.UserId }
            };

            _firestore.Collection(SESSIONS_COLLECTION).AddAsync(sessionDict).ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError($"Failed to save session data: {task.Exception}");
                    return;
                }

                Debug.Log($"Session data saved successfully for player: {sessionData.playerName}");
            });
        }

        private void OnDestroy()
        {
            _firebaseAuth = null;
        }
    }
}
