using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class NextLevelButtonView: ButtonView
    {
        // Injected
        private ILevelController _levelController;
        private IDifficultyController _difficultyController;

        [Inject]
        public void Initialize(
            ILevelController levelController,
            IDifficultyController difficultyController)
        {
            _levelController = levelController;
            _difficultyController = difficultyController;
        }
        protected override void ButtonClicked()
        {
            _difficultyController.IncrementDifficulty();
            _levelController.StartLevel();
        }
    }
}