using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.States
{
    public class LevelCompletedState : IGameState
    {
        private readonly GameObject _screenGameObject;

        public LevelCompletedState(GameObject screenGameObject)
        {
            _screenGameObject = screenGameObject;
        }

        public void Enter()
        {
            if (_screenGameObject != null)
            {
                _screenGameObject.SetActive(true);
            }
        }

        public void Exit()
        {
            if (_screenGameObject != null)
            {
                _screenGameObject.SetActive(false);
            }
        }
    }
}
