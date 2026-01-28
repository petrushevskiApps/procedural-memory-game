using PetrushevskiApps.MemoryGame.Scripts.Controllers;
using Zenject;

namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public class StartButtonView: ButtonView
    {
        [Inject]
        private ILevelController _levelController;

        protected override void ButtonClicked()
        {
            _levelController.StartLevel();
        }
    }
}