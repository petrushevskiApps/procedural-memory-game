using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.States
{
    public class MainGameState : IGameState
    {
        private readonly GameObject _screenGameObject;

        public MainGameState(GameObject screenGameObject)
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
