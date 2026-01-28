namespace PetrushevskiApps.MemoryGame.Scripts.UserInterface
{
    public interface IScreensManager
    {
        void ShowFirstScreen();
        void ShowMainScreen();
        void ShowLevelCompletedScreen();
        void ShowLevelFailedScreen();
    }
}