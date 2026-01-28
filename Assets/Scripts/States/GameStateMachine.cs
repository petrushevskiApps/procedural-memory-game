namespace PetrushevskiApps.MemoryGame.Scripts.States
{
    public class GameStateMachine
    {
        private IGameState _currentState;

        public IGameState CurrentState => _currentState;

        public void ChangeState(IGameState newState)
        {
            if (newState == null || newState == _currentState)
            {
                return;
            }

            _currentState?.Exit();
            _currentState = newState;
            _currentState.Enter();
        }

        public void ExitCurrentState()
        {
            _currentState?.Exit();
            _currentState = null;
        }
    }
}
