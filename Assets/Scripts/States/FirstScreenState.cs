using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.States
{
    public class FirstScreenState : IGameState
    {
        private readonly GameObject _screenGameObject;

        public FirstScreenState(GameObject screenGameObject)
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
