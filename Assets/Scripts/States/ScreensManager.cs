using PetrushevskiApps.MemoryGame.Scripts.States;
using UnityEngine;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class ScreensManager: MonoBehaviour,
        IScreensManager
    {
        [SerializeField]
        private GameObject _firstScreen;
        [SerializeField]
        private GameObject _mainScreen;
        [SerializeField]
        private GameObject _levelCompletedScreen;
        [SerializeField]
        private GameObject _levelFailedScreen;

        private GameStateMachine _stateMachine;
        
        private FirstScreenState _firstScreenState;
        private MainGameState _mainGameState;
        private LevelCompletedState _levelCompletedState;
        private LevelFailedState _levelFailedState;
        
        private void Awake()
        {
            InitializeStateMachine();
        }

        private void OnEnable()
        {
            ShowFirstScreen();
        }

        private void InitializeStateMachine()
        {
            _stateMachine = new GameStateMachine();
            
            _firstScreenState = new FirstScreenState(_firstScreen);
            _mainGameState = new MainGameState(_mainScreen);
            _levelCompletedState = new LevelCompletedState(_levelCompletedScreen);
            _levelFailedState = new LevelFailedState(_levelFailedScreen);
        }

        public void ShowFirstScreen()
        {
            _stateMachine.ChangeState(_firstScreenState);
        }

        public void ShowMainScreen()
        {
            _stateMachine.ChangeState(_mainGameState);
        }

        public void ShowLevelCompletedScreen()
        {
            _stateMachine.ChangeState(_levelCompletedState);
        }

        public void ShowLevelFailedScreen()
        {
            _stateMachine.ChangeState(_levelFailedState);
        }
    }
}