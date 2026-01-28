using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class RestartButtonView: ButtonView
    {
        [Inject]
        private ILevelController _levelController;

        protected override void ButtonClicked()
        {
            _levelController.RestartLevel();
        }
    }
}